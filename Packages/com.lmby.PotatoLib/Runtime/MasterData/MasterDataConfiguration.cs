using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PotatoLib.MasterData
{
    [CreateAssetMenu(fileName = "MasterDataConfiguration", menuName = "PotatoLib/Configuration/MasterDataConfiguration")]
    public class MasterDataConfiguration : ScriptableObject
    {
        public bool AutoSetup = true;
        public string AddressableLabel = "DataBase";
        public string CSVAssetPath = "Assets/CSV/MasterData";
    }


#if UNITY_EDITOR
    [CustomEditor(typeof(MasterDataConfiguration))]
    public class MasterDataConfigurationEditor : UnityEditor.Editor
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
