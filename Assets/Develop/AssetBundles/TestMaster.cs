using UnityEngine;

namespace PotatoLib.MasterData
{
    [CreateAssetMenu(fileName = "TestMaster", menuName = "PotatoLib/Master/TestMaster")]
    public class TestMaster : MasterBase<TestMasterRecord> { }

    [System.Serializable]
    public class TestMasterRecord : RecordBase
    {
        [field: SerializeField]
        public string Memo { get; private set; } = string.Empty;
    }
}
