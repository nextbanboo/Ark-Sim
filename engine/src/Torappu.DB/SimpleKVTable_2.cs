using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public partial class SimpleKVTable<TValue, TSingleton> : AbstractKVTable<TValue, TSingleton> where TSingleton : ScriptableObject
{
    public bool m_inited;
    public Dictionary<string, TValue> m_dataMap;
    public bool m_isValid;

    public override bool inited
    {
        get { throw new NoImpl(0x0); }
    }
    public Dictionary<string, TValue> data
    {
        get { throw new NoImpl(0x0); }
    }
    public int Count
    {
        get { throw new NoImpl(0x0); }
    }
    public override bool Validate() { throw new NoImpl(0x0); }
    public override bool Init(System.IO.Stream reader, IConverter converter) { throw new NoImpl(0x0); }
    public override bool Init(TextAsset rawData, IConverter converter) { throw new NoImpl(0x0); }
    public override IAsyncLoadRequest InitAsync(IConverter converter) { throw new NoImpl(0x0); }
    public void _InitWithData(Dictionary<string, TValue> data, IConverter converter) { throw new NoImpl(0x0); }
    public void _InitDataFailed() { throw new NoImpl(0x0); }
    public override string SerializeToString(bool intended) { throw new NoImpl(0x0); }
    public override string GetDebugString() { throw new NoImpl(0x0); }
    public override IEnumerator<KeyValuePair<string, TValue>> GetEnumerator() { if (m_dataMap == null) m_dataMap = new Dictionary<string, TValue>(); return m_dataMap.GetEnumerator(); }
    public override bool TryGetValue(string key, out TValue value) { if (m_dataMap == null) { value = default; return false; } return m_dataMap.TryGetValue(key, out value); }
    public virtual void OnInit() { throw new NoImpl(0x0); }
    public SimpleKVTable() { throw new NoImpl(0x0); }
}
