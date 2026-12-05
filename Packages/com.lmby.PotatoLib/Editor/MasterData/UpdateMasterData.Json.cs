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
        [MenuItem("PotatoLib/MasterData/UpdateMasterData(Json)")]
        public static void UpdateMasterDataJson()
        {
            var config = ConfigGetter.MasterDataConfiguration;
            if (config == null) return;

            var masterList = GetScriptableObjects();
            var jsonGuids = AssetDatabase.FindAssets("*", new[] { config.JsonAssetPath });
            foreach (var guid in jsonGuids)
            {
                var jsonPath = AssetDatabase.GUIDToAssetPath(guid);
                var json = AssetDatabase.LoadAssetAtPath<TextAsset>(jsonPath);
                var master = masterList.FirstOrDefault(master => Path.GetFileNameWithoutExtension(jsonPath) == master.name);
                if (master == null)
                {
                    Debug.LogError($"JSONファイル {jsonPath} は Addressable に登録されていません。");
                    continue;
                }

                JsonToScriptableObject(master, json.text);
            }

            //    /************************************************/

            //    List<ScriptableObject> dataBaseAssets = new();
            //    var settings = AddressableAssetSettingsDefaultObject.Settings;
            //    var entries = settings.groups.FirstOrDefault(group => group.Name == "DataBase").entries;
            //    foreach (var entry in entries)
            //    {
            //        if (entry.AssetPath != "Assets/AssetBundle/DataBase")
            //            continue;

            //        List<AddressableAssetEntry> assets = new();
            //        entry.GatherAllAssets(assets, false, true, true);
            //        foreach (var asset in assets)
            //        {
            //            var instance = AssetDatabase.LoadAssetAtPath<ScriptableObject>(asset.AssetPath);

            //            if (!instance)
            //            {
            //                Debug.Log($"{asset.address}はロードできませんでした");
            //                continue;
            //            }


            //            dataBaseAssets.Add(instance);

            //            // 存在チェック
            //            bool found = false;
            //            foreach (var obj in json.AsObject.Linq)
            //            {
            //                if (instance.name == obj.Key)
            //                {
            //                    found = true;
            //                    break;
            //                }
            //            }

            //            Debug.Assert(found, $"{instance.name}はスプレッドシート側に定義されていません");
            //        }

            //    }

            //    var allCount = json.AsObject.Count;
            //    int index = 0;
            //    foreach (var masterData in json.AsObject)
            //    {
            //        EditorUtility.DisplayProgressBar("マスター更新中", "ロード中...", ((float)index / json.AsObject.Count));
            //        //Debug.Log($"マスターデータの更新中: {index} / {json.AsObject.Count}");

            //        var dataBase = dataBaseAssets.FirstOrDefault(asset => asset.name == masterData.Key);
            //        if (dataBase == null)
            //        {
            //            Debug.LogError($"{masterData.Key}はUnityクライアント上に定義されていません");
            //            continue;
            //        }

            //        var masterBaseType = dataBase.GetType().BaseType;
            //        #region ClearRecords()
            //        var clearMethod = masterBaseType.GetMethod("ClearRecords",
            //            System.Reflection.BindingFlags.NonPublic |
            //            System.Reflection.BindingFlags.Instance);
            //        clearMethod?.Invoke(dataBase, null);
            //        #endregion

            //        Dictionary<string, string> typeConverter = new();
            //        foreach (var type in masterData.Value["Type"])
            //            typeConverter.Add(type.Key, type.Value);

            //        foreach (var record in masterData.Value["Records"])
            //        {                    
            //        }

            //        EditorUtility.SetDirty(dataBase);

            //        ++index;
            //        //EditorUtility.DisplayProgressBar("マスターデータ更新中", "マスターデータを更新しています...", ((float)index / allCount));
            //        await UniTask.Yield();
            //    }

            //    Debug.Log($"マスターデータの更新が完了しました");
            //    EditorUtility.ClearProgressBar();

            //    AssetDatabase.SaveAssets();

        }


        private static void JsonToScriptableObject(ScriptableObject master, string text)
        {
            var json = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, List<Dictionary<string, string>>>>(text);

            List<RecordBase> data = new List<RecordBase>();
            var masterExtension = (master as MasterBase);

            masterExtension.ClearRecords();
            var recordType = masterExtension.GetRecordType();

            if (json.TryGetValue("Records", out var records))
            {
                foreach (var record in records)
                {
                    var recordInstance = System.Activator.CreateInstance(recordType) as RecordBase;
                    foreach (var field in record)
                    {
                        SetPropertyByString(recordInstance, field.Key, field.Value);
                    }
                    masterExtension.AddRecord(recordInstance);
                }
            }

            var properties = recordType.GetProperties();

            EditorUtility.SetDirty(master);
            AssetDatabase.SaveAssetIfDirty(master);

            Debug.Log($"<color=cyan>{master.name} マスターデータアップデート完了(JSON)</color>");



            //    #region GetRecordType()
            //    var getRecordTypeMethod = masterBaseType.GetMethod("GetRecordType",
            //        System.Reflection.BindingFlags.NonPublic |
            //        System.Reflection.BindingFlags.Instance);
            //    var recordType = getRecordTypeMethod.Invoke(dataBase, null) as System.Type;
            //    #endregion
            //    var recordInstance = System.Activator.CreateInstance(recordType);

            //    foreach (var field in record.Value)
            //    {
            //        if (field.Key == "ID")
            //        {
            //            var property = recordType.BaseType.GetProperty(field.Key);
            //            property.SetValue(recordInstance, field.Value.AsInt);
            //        }
            //        else
            //        {
            //            var property = recordType.GetProperty(field.Key);

            //            if (property == null)
            //            {
            //                Debug.LogError($"{masterData.Key}.{field.Key}がC#側でプロパティとして定義されていません");
            //                continue;
            //            }

            //            if (typeConverter.TryGetValue(field.Key, out var typeStr))
            //            {
            //                switch (typeStr)
            //                {
            //                    case "int":
            //                        if (int.TryParse(field.Value.Value, out var resInt))
            //                            if (property.PropertyType == typeof(int))
            //                                property.SetValue(recordInstance, resInt);
            //                            else
            //                                Debug.LogError($"{masterData.Key}.{field.Key}の型({property.PropertyType})がint型ではありません");
            //                        else
            //                            Debug.LogError($"string → intへのパースに失敗しました. {masterData.Key}.{field.Key}.ID({record.Value["ID"]})の値({field.Value.Value})を確認してください");
            //                        break;
            //                    case "bool":
            //                        if (bool.TryParse(field.Value.Value, out var resBool))
            //                            if (property.PropertyType == typeof(bool))
            //                                property.SetValue(recordInstance, resBool);
            //                            else
            //                                Debug.LogError($"{masterData.Key}.{field.Key}の型({property.PropertyType})がbool型ではありません");
            //                        else
            //                            Debug.LogError($"string → boolへのパースに失敗しました. {masterData.Key}.{field.Key}.ID({record.Value["ID"]})の値({field.Value.Value})を確認してください");
            //                        break;
            //                    case "string":
            //                        property.SetValue(recordInstance, field.Value.Value);
            //                        break;
            //                    case "enum":
            //                        if (Enum.TryParse(property.PropertyType, field.Value.Value, out var resEnum))
            //                            if (property.PropertyType.IsEnum)
            //                                property.SetValue(recordInstance, resEnum);
            //                            else
            //                                Debug.LogError($"{masterData.Key}.{field.Key}の型({property.PropertyType})がEnum型ではありません");
            //                        else
            //                            Debug.LogError($"string → {property.PropertyType}(enum)へのパースに失敗しました. {masterData.Key}.{field.Key}.ID({record.Value["ID"]})の値({field.Value.Value})を確認してください");
            //                        break;
            //                    default:
            //                        Debug.LogError($"想定外の型指定です : {typeStr}");
            //                        break;
            //                }
            //            }
            //        }
            //    }

            //    #region AddRecord()
            //    var addMethod = masterBaseType.GetMethod("AddRecord",
            //        System.Reflection.BindingFlags.NonPublic |
            //        System.Reflection.BindingFlags.Instance);
            //    addMethod?.Invoke(dataBase, new object[] { recordInstance });
            //    #endregion
        }
    }
}
