using PotatoLib.MasterData;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;

namespace PotatoLib.Editor
{
    public partial class UpdateMasterData
    {
        /// <summary>
        /// 対象のScriptableObjectを取得
        /// </summary>
        /// <returns></returns>
        private static List<ScriptableObject> GetScriptableObjects()
        {
            var config = ConfigGetter.MasterDataConfiguration;
            if (config == null) return new();

            List<ScriptableObject> masterList = new List<ScriptableObject>();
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

                            var master = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                            masterList.Add(master);
                        }
                    }
                    else
                    {
                        var master = AssetDatabase.LoadAssetAtPath<ScriptableObject>(entry.AssetPath);
                        masterList.Add(master);
                    }
                }
            }

            return masterList;
        }

        /// <summary>
        /// 指定したkeyに相当するプロパティにvalueをセットする
        /// </summary>
        /// <param name="type"></param>
        /// <param name="record"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        private static void SetPropertyByString(RecordBase record, string key, string value)
        {
            if (key == "ID")
            {
                if (int.TryParse(value, out var intValue))
                {
                    var property = record.GetType().BaseType.GetProperty(key);
                    property.SetValue(record, intValue);
                }
                else
                {
                    Debug.LogError($"string → intへのパースに失敗しました. {record.GetType().Name}.{key}の値({value})を確認してください");
                }
            }
            else
            {
                var property = record.GetType().GetProperty(key);
                if (property == null) return;

                var recordName = record.GetType().Name;

                bool found = false;
                if (property.PropertyType == typeof(Int32) && int.TryParse(value, out int res))
                {
                    if (int.TryParse(value, out var resInt))
                        if (property.PropertyType == typeof(int))
                            property.SetValue(record, resInt);
                        else
                            Debug.LogError($"{recordName}.{key}の型({property.PropertyType})がint型ではありません");
                    else
                        Debug.LogError($"string → intへのパースに失敗しました. {recordName}.{key}.ID({record.ID})の値({value})を確認してください");
                    found = true;
                }

                if (property.PropertyType == typeof(Boolean))
                {
                    if (bool.TryParse(value, out var resBool))
                        if (property.PropertyType == typeof(bool))
                            property.SetValue(record, resBool);
                        else
                            Debug.LogError($"{recordName}.{key}の型({property.PropertyType})がbool型ではありません");
                    else
                        Debug.LogError($"string → boolへのパースに失敗しました. {recordName}.{key}.ID({record.ID})の値({value})を確認してください");
                    found = true;
                }

                if (property.PropertyType == typeof(String))
                {
                    property.SetValue(record, value);
                    found = true;
                }

                if (property.PropertyType == typeof(Single))
                {
                    if (float.TryParse(value, out var resFloat))
                        if (property.PropertyType == typeof(float))
                            property.SetValue(record, resFloat);
                        else
                            Debug.LogError($"{recordName}.{key}の型({property.PropertyType})がfloat型ではありません");
                    else
                        Debug.LogError($"string → floatへのパースに失敗しました. {recordName}.{key}.ID({record.ID})の値({value})を確認してください");
                    found = true;
                }

                if (property.PropertyType == typeof(Double))
                {
                    if (float.TryParse(value, out var resFloat))
                        if (property.PropertyType == typeof(double))
                            property.SetValue(record, resFloat);
                        else
                            Debug.LogError($"{recordName}.{key}の型({property.PropertyType})がdouble型ではありません");
                    else
                        Debug.LogError($"string → doubleへのパースに失敗しました. {recordName}.{key}.ID({record.ID})の値({value})を確認してください");
                    found = true;
                }

                if (property.PropertyType.IsEnum)
                {
                    var isSuccess = Enum.TryParse(property.PropertyType, value, out var eValue);
                    if (isSuccess)
                    {
                        var isDefined = Enum.IsDefined(property.PropertyType, eValue);
                        if (isDefined)
                            property.SetValue(record, value);
                        else
                        {
                            Debug.LogError($"マスタ {recordName} の ID {record.ID} のデータ {value} は 列挙型 {property.PropertyType}に定義されていません");
                            property.SetValue(record, 0);
                        }
                    }
                    else
                    {
                        Debug.LogError($"マスタ {recordName} の ID {record.ID} のデータ {value} を 列挙型 {property.PropertyType}でパースするのに失敗しました");
                        property.SetValue(record, 0);
                    }
                    found = true;
                }
                Debug.Assert(found, $"想定外の型です ({property.PropertyType})");

            }
        }
    }
}
