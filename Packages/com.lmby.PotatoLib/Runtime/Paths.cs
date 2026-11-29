using UnityEngine;

namespace PotatoLib
{
    public static class Paths
    {
        public const string SettingsPathFormat = "Settings/{0}";
        public static string GetMasterDataConfigPath()
        {
            return string.Format(SettingsPathFormat, typeof(MasterData.MasterDataConfiguration).Name);
        }
    }
}
