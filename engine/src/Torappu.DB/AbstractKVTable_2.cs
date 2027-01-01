using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public abstract partial class AbstractKVTable<TValue, TSingleton> : SingletonAbstractTable<TSingleton>, IEnumerable, IEnumerable<KeyValuePair<string, TValue>> where TSingleton : ScriptableObject
{
    public List<TValue> m_sharedList;

    public abstract bool TryGetValue(string key, out TValue value);
    IEnumerator IEnumerable.GetEnumerator() { throw new NoImpl(0x0); }
    public abstract IEnumerator<KeyValuePair<string, TValue>> GetEnumerator();
    public TValue GetValue(string key) { throw new NoImpl(0x0); }
    public TValue GetValueOrDefault(string key) { throw new NoImpl(0x0); }
    public virtual IList<TValue> GetValues(IList<string> keys) { throw new NoImpl(0x0); }
    public bool ContainsKey(string key) { throw new NoImpl(0x0); }
    public override string ToString() { throw new NoImpl(0x0); }
    public AbstractKVTable() { throw new NoImpl(0x0); }
    public override Type GetDataType() { throw new NoImpl(0x0); }
}
