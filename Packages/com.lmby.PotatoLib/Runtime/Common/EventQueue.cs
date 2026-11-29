using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PotatoLib.Common
{
    public class EventQueue<T>
    {
        private class Data
        {
            public T Arg;
            public Func<T, Awaitable> Func;
        }

        private Queue<Data> mQueue = new();

        public void AddEvent(Func<T, Awaitable> func, T args)
        {
            mQueue.Enqueue(new Data() { Arg = args, Func = func });
        }

        public async Awaitable ExecuteEvents()
        {
            while (mQueue.Any())
            {
                var data = mQueue.Dequeue();
                await data.Func.Invoke(data.Arg);
            }
        }
    }
}
