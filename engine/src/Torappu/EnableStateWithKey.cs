using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EnableStateWithKey
{
    public HashSet<string> m_keys;

    [Rva(0x6a73950)] public bool SetState(string key, bool isEnable) { bool empty = m_keys.Count == 0; if (isEnable) m_keys.Add(key); else m_keys.Remove(key); return (m_keys.Count == 0) != empty; }
    [Rva(0x6a738b0)] public bool IsEnable() { return m_keys.Count > 0; }
    [Rva(0x6a73900)] public void Reset() { m_keys.Clear(); }
    [Rva(0x6a73a10)] public EnableStateWithKey() { m_keys = new HashSet<string>(); }
}
