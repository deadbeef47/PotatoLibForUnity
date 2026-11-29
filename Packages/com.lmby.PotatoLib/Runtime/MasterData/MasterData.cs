using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PotatoLib.MasterData
{
    public class MasterData : Common.SingletonBase<MasterData>
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void LoadMaster()
        {
            if (Instance.MasterDataConfiguration == null)
                return;

            if (Instance.MasterDataConfiguration.AutoSetup)
                Instance.Setup().Forget();
        }

        public bool IsSetuped { get; private set; } = false;

        private Dictionary<string, IMasterBase> mMasterDataContainer = new();
        public IReadOnlyDictionary<string, IMasterBase> MasterDataContainer => mMasterDataContainer;

        private MasterDataConfiguration mMasterDataConfiguration = null;
        public MasterDataConfiguration MasterDataConfiguration
        {
            get
            {
                if (mMasterDataConfiguration == null)
                    mMasterDataConfiguration = Resources.Load<MasterDataConfiguration>(Paths.GetMasterDataConfigPath());
                return mMasterDataConfiguration;
            }
        }

        public async UniTask Setup()
        {
            if (IsSetuped) return; ;

            await Addressables.InitializeAsync().Task;

            var assets = await Addressables.LoadAssetsAsync<ScriptableObject>(MasterDataConfiguration.AddressableLabel).Task;
            foreach (var asset in assets)
                if (!mMasterDataContainer.TryAdd(asset.name, (IMasterBase)asset))
                    Debug.Log($"Failed to add MasterData: {asset.name}");

            IsSetuped = true;
        }
    }
}
