using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PotatoLib.MasterData
{
    public enum MasterDataType
    {
        None,
        CSV,
        JSON
    }

    [CreateAssetMenu(fileName = "MasterDataConfiguration", menuName = "PotatoLib/Configuration/MasterDataConfiguration")]
    public class MasterDataConfiguration : ScriptableObject
    {
        public bool AutoSetup = true;
        public string AddressableLabel = "DataBase";
        public MasterDataType DataType = MasterDataType.CSV;
        public string CSVAssetPath = "Assets/CSV/MasterData";
        public string JsonAssetPath = "Assets/Json/MasterData";
    }


#if UNITY_EDITOR
    [CustomEditor(typeof(MasterDataConfiguration))]
    public class MasterDataConfigurationEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.LabelField("MasterData Configuration", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            base.OnInspectorGUI();
        }
    }
#endif
}
