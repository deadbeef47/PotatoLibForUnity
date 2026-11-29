using UnityEngine;

namespace PotatoLib.MasterData
{
    [CreateAssetMenu(fileName = "Template", menuName = "Master/Template")]
    public class Template : MasterBase<TemplateRecord> { }

    [System.Serializable]
    public class TemplateRecord : IMasterRecordBase
    {
        [field: SerializeField]
        public int Id { get; private set; } = 0;

        [field: SerializeField]
        public string Memo { get; private set; } = string.Empty;
    }
}
