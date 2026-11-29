using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PotatoLib.MasterData
{
    public abstract class MasterBase<T> : ScriptableObject, IMasterBase
        where T : class, IMasterRecordBase, new()
    {
        public Type RecordType => typeof(T);

        public IMasterRecordBase GetInstance() => new T();

        public void Clear() => Datas.Clear();
        public void Add(IMasterRecordBase record) => Datas.Add(record as T);

        public T GetByID(int id) => Datas.FirstOrDefault(record => record.Id == id);

        public bool TryGetByID(int id, out T record)
        {
            var r = GetByID(id);
            record = r;
            return r != null;
        }

        [field: SerializeField]
        public List<T> Datas { get; private set; } = new List<T>();
    }
}
