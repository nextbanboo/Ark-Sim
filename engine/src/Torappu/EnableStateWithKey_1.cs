using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EnableStateWithKey<TEnumKey> where TEnumKey : struct
{
    public ListSet<int> m_keys;

    public bool SetState(TEnumKey key, bool isEnable) { bool was = m_keys.isEmpty; if (isEnable) m_keys.Add(UnityEngine._Enum.Int(key)); else m_keys.Remove(UnityEngine._Enum.Int(key)); return was != m_keys.isEmpty; }
    public bool IsEnable() { return !m_keys.isEmpty; }
    public void Reset() { m_keys.Clear(); }
    public EnableStateWithKey() { throw new NoImpl(0x0); }
}
