using PotatoLib.MasterData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;

namespace PotatoLib.Editor
{
    public class UpdateMasterData
    {
        private enum DataIndex
        {
            Field = 0, // フィールド部
            Memo = 1,  // メモ部
            Data = 2,  // データ部 ※3移行
        }

        [MenuItem("PotatoLib/MasterData/UpdateMasterData(CSV)")]
        public static void UpdateMasterDataMethod()
        {
            var config = ConfigGetter.MasterDataConfiguration;
            if (config == null) return;

            Dictionary<string, string> assetPathList = new();
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            foreach (var group in settings.groups)
            {
                foreach (var entry in group.entries)
                {
                    if (!entry.labels.Contains(config.AddressableLabel)) continue;

                    if (AssetDatabase.IsValidFolder(entry.AssetPath))
                    {
                        var guids = AssetDatabase.FindAssets(string.Empty, new[] { entry.AssetPath });
                        foreach (var guid in guids)
                        {
                            string path = AssetDatabase.GUIDToAssetPath(guid);

                            if (AssetDatabase.IsValidFolder(path)) continue;

                            if (!assetPathList.TryAdd(Path.GetFileNameWithoutExtension(path), path))
                                Debug.LogError($"Failed to add addressable asset: {path}");
                        }
                    }
                    else
                    {
                        if (!assetPathList.TryAdd(Path.GetFileNameWithoutExtension(entry.AssetPath), entry.AssetPath))
                            Debug.LogError($"Failed to add addressable asset: {entry.AssetPath}");
                    }
                }
            }


            var csvGuids = AssetDatabase.FindAssets("*", new[] { config.CSVAssetPath });
            foreach (var guid in csvGuids)
            {
                var csvPath = AssetDatabase.GUIDToAssetPath(guid);
                var csv = AssetDatabase.LoadAssetAtPath<TextAsset>(csvPath);
                if (!assetPathList.TryGetValue(Path.GetFileNameWithoutExtension(csvPath), out var assetPath))
                {
                    Debug.LogError($"CSVファイル {csvPath} は Addressable に登録されていません。");
                    continue;
                }

                ReadMasterData(assetPath, csv.text);
            }
        }

        private static void ReadMasterData(string path, string text)
        {
            var master = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
            StringReader reader = new StringReader(text);
            DataIndex dataIndex = DataIndex.Field;

            List<IMasterRecordBase> data = new List<IMasterRecordBase>();
            var masterExtension = (master as IMasterBase);
            var recordType = masterExtension.RecordType;

            // ファイル全体
            while (reader.Peek() != -1)
            {
                string line = reader.ReadLine();

                switch (dataIndex)
                {
                    case DataIndex.Field:
                    case DataIndex.Memo:
                        break;
                    case DataIndex.Data:
                    default:
                        int index = 0;
                        IMasterRecordBase record = masterExtension.GetInstance();
                        foreach (var element in line.Split(','))
                        {
                            if (recordType.GetProperties().Count() <= index)
                            {
                                Debug.LogError($"{master.name}のプロパティ数が一致しません プロパティ数 {recordType.GetProperties().Count()}. 行データ : {line}");
                                break;
                            }

                            var property = recordType.GetProperties()[index];
                            SetPropertyByString(property, record, element, master.name);

                            ++index;
                        }
                        data.Add(record);
                        break;
                }
                ++dataIndex;
            }

            masterExtension.Clear();

            if (data.Any(record => record.Id == 0))
            {
                Debug.LogError($"ID: 0 が マスタ {master.name}に存在します");
                return;
            }

            var duplicateRecords = data.GroupBy(record => record.Id).Where(recordGroup => recordGroup.Count() > 1);
            if (duplicateRecords.Count() > 0)
            {
                var duplicateRecordsStr = string.Join(",", duplicateRecords.Select(record => record.Key.ToString()));
                Debug.LogError($"ID: {duplicateRecordsStr}が マスタ {master.name}に複数存在します。");
                return;
            }

            foreach (var record in data)
                masterExtension.Add(record);

            EditorUtility.SetDirty(master);
            AssetDatabase.SaveAssetIfDirty(master);

            Debug.Log($"<color=cyan>{master.name} マスターデータアップデート完了</color>");
        }

        private static void SetPropertyByString(PropertyInfo propertyInfo, MasterData.IMasterRecordBase target, string element, string masterName)
        {
            var isNull = string.IsNullOrEmpty(element);

            if (propertyInfo.PropertyType == typeof(Int32))
                propertyInfo.SetValue(target, isNull ? 0 : int.Parse(element));

            if (propertyInfo.PropertyType == typeof(String))
                propertyInfo.SetValue(target, element);

            if (propertyInfo.PropertyType == typeof(Single))
                propertyInfo.SetValue(target, isNull ? 0.0f : float.Parse(element));

            if (propertyInfo.PropertyType == typeof(Double))
                propertyInfo.SetValue(target, isNull ? 0.0 : double.Parse(element));

            if (propertyInfo.PropertyType == typeof(Boolean))
                propertyInfo.SetValue(target, isNull ? false : bool.Parse(element));

            if (propertyInfo.PropertyType.IsEnum)
            {
                var isSuccess = Enum.TryParse(propertyInfo.PropertyType, element, out var value);
                if (isSuccess)
                {
                    var isDefined = Enum.IsDefined(propertyInfo.PropertyType, value);
                    if (isDefined)
                        propertyInfo.SetValue(target, value);
                    else
                    {
                        Debug.LogError($"マスタ {masterName} の ID {target.Id} のデータ {value} は 列挙型 {propertyInfo.PropertyType}に定義されていません");
                        propertyInfo.SetValue(target, 0);
                    }
                }
                else
                {
                    Debug.LogError($"マスタ {masterName} の ID {target.Id} のデータ {value} を 列挙型 {propertyInfo.PropertyType}でパースするのに失敗しました");
                    propertyInfo.SetValue(target, 0);
                }
            }
        }
    }
}
