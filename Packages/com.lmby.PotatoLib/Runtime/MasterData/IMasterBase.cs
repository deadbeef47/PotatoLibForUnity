using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PotatoLib.MasterData
{
    public interface IMasterBase
    {
        void Clear();
        void Add(IMasterRecordBase record);

        IMasterRecordBase GetInstance();

        Type RecordType { get; }
    }

    public interface IMasterRecordBase
    {
        int Id { get; }
    }
}
