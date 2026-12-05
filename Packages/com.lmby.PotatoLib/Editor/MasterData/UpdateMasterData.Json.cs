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
        }
    }
}
