using UnityEditor;

namespace PotatoLib.Editor
{
    public static class PotatoLibSettings
    {
        private static UnityEditor.Editor mMasterDataConfigEditor = null;

        [SettingsProvider]
        public static SettingsProvider CreatePotatoLibMasterDataSettingsProvider()
        {
            var provider = new SettingsProvider("Project/PotatoLib/MasterData", SettingsScope.Project)
            {
                label = "MasterData",
                guiHandler = (searchContext) =>
                {
                    ShowMasterDataSettings();
                },
                keywords = new System.Collections.Generic.HashSet<string>(new[] { "PotatoLib", "Settings" })
            };
            return provider;
        }

        private static void ShowMasterDataSettings()
        {
            if (ConfigGetter.MasterDataConfiguration == null)
            {
                EditorGUILayout.HelpBox("MasterDataConfiguration asset not found. Please create it in the Resources folder.", MessageType.Warning);
                return;
            }

            if (mMasterDataConfigEditor == null)
                mMasterDataConfigEditor = UnityEditor.Editor.CreateEditor(ConfigGetter.MasterDataConfiguration);

            mMasterDataConfigEditor?.OnInspectorGUI();
        }
    }
}
