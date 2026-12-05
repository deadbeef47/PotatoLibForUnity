using Cysharp.Threading.Tasks;
using PotatoLib.MasterData;
using System.Threading.Tasks;
using UnityEngine;

public class Test : MonoBehaviour
{
    private async void Start()
    {
        await UniTask.WaitUntil(() => MasterData.Instance.IsSetuped);

        if (!MasterData.Instance.MasterDataContainer.TryGetValue("TestMaster", out var master))
            return;

        var testMaster = (master as TestMaster);

        foreach (var record in testMaster.Records)
            Debug.Log($"id({record.ID}), memo({record.Memo})");
    }
}
