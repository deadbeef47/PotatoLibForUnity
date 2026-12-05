using UnityEngine;

namespace PotatoLib.MasterData
{
    [CreateAssetMenu(fileName = "Template", menuName = "Master/Template")]
    public class Template : MasterBase<TemplateRecord> { }

    [System.Serializable]
    public class TemplateRecord : RecordBase
    {
        [field: SerializeField]
        public string Memo { get; private set; } = string.Empty;
    }
}
