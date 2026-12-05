using PotatoLib.MasterData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace PotatoLib.Editor
{
    public partial class UpdateMasterData
    {
        private enum DataIndex
        {
            Field = 0, // フィールド部
            Memo = 1,  // メモ部
            Data = 2,  // データ部 ※3移行
        }

        [MenuItem("PotatoLib/MasterData/UpdateMasterData(CSV)")]
        public static void UpdateMasterDataCSV()
        {
            var config = ConfigGetter.MasterDataConfiguration;
            if (config == null) return;

            var masterList = GetScriptableObjects();
            var csvGuids = AssetDatabase.FindAssets("*", new[] { config.CSVAssetPath });
            foreach (var guid in csvGuids)
            {
                var csvPath = AssetDatabase.GUIDToAssetPath(guid);
                var csv = AssetDatabase.LoadAssetAtPath<TextAsset>(csvPath);
                var master = masterList.FirstOrDefault(master => Path.GetFileNameWithoutExtension(csvPath) == master.name);
                if (master == null)
                {
                    Debug.LogError($"CSVファイル {csvPath} は Addressable に登録されていません。");
                    continue;
                }

                CSVToScriptableObject(master, csv.text);
            }
        }

        private static void CSVToScriptableObject(ScriptableObject master, string text)
        {
            StringReader reader = new StringReader(text);
            DataIndex dataIndex = DataIndex.Field;

            List<RecordBase> data = new List<RecordBase>();
            var masterExtension = (master as MasterBase);

            masterExtension.ClearRecords();

            List<string> fieldNames = new List<string>();

            var recordType = masterExtension.GetRecordType();

            // ファイル全体
            while (reader.Peek() != -1)
            {
                string line = reader.ReadLine();

                switch (dataIndex)
                {
                    case DataIndex.Field:
                        fieldNames = line.Split(',').ToList();
                        break;
                    case DataIndex.Memo:
                        break;
                    case DataIndex.Data:
                    default:
                        var record = System.Activator.CreateInstance(recordType) as RecordBase;
                        int index = 0;

                        var elements = line.Split(',');
                        elements = elements.OrderBy(element => element == "ID" ? 0 : 1).ToArray();

                        foreach (var element in elements)
                        {
                            var fieldName = fieldNames[index];
                            SetPropertyByString(record, fieldName, element);

                            ++index;
                        }
                        masterExtension.AddRecord(record);
                        break;
                }
                ++dataIndex;
            }

            var properties = recordType.GetProperties();

            bool isNone = false;
            // カラム存在チェック
            foreach (var property in properties)
            {
                if (!fieldNames.Contains(property.Name))
                {
                    Debug.LogError($"{master.name}.{property.Name}がCSV側で定義されていません");
                    isNone = true;
                }
            }

            foreach (var fieldName in fieldNames)
            {
                if (properties.Any(property => property.Name == fieldName))
                    Debug.LogWarning($"{master.name}.{fieldName}はC#側で定義されていません");
            }

            EditorUtility.SetDirty(master);
            AssetDatabase.SaveAssetIfDirty(master);

            if (!isNone)
                Debug.Log($"<color=cyan>{master.name} マスターデータアップデート完了(CSV)</color>");
        }
    }
}
