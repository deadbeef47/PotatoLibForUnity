using UnityEngine;

namespace PotatoLib
{
    public class ConfigGetter
    {
        private static MasterData.MasterDataConfiguration mMasterDataConfiguration = null;

        public static MasterData.MasterDataConfiguration MasterDataConfiguration
        {
            get
            {
                if (mMasterDataConfiguration == null)
                    mMasterDataConfiguration = Resources.Load<MasterData.MasterDataConfiguration>(Paths.GetMasterDataConfigPath());
                Debug.Assert(mMasterDataConfiguration != null, "MasterDataConfiguration asset not found. Please create it in the Resources folder.");
                return mMasterDataConfiguration;
            }
        }
    }
}
