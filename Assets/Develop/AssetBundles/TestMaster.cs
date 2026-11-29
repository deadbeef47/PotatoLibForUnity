using UnityEngine;

namespace PotatoLib.MasterData
{
    [CreateAssetMenu(fileName = "TestMaster", menuName = "PotatoLib/Master/TestMaster")]
    public class TestMaster : MasterBase<TestMasterRecord> { }

    [System.Serializable]
    public class TestMasterRecord : IMasterRecordBase
    {
        [field: SerializeField]
        public int Id { get; private set; } = 0;

        [field: SerializeField]
        public string Memo { get; private set; } = string.Empty;
    }
}
