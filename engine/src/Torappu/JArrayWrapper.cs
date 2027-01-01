using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct JArrayWrapper
{
    public Newtonsoft.Json.Linq.JArray m_obj;

    public Newtonsoft.Json.Linq.JArray rawObj
    {
        [Rva(0x6a843a0)] get { throw new NoImpl(0x6a843a0); }
    }
    [Rva(0x6a84330)] public JArrayWrapper(Newtonsoft.Json.Linq.JArray obj) : this() { throw new NoImpl(0x6a84330); }
    [Rva(0x6a841d0)] public bool IsNull() { throw new NoImpl(0x6a841d0); }
    [Rva(0x6a83fa0)] public long GetLong(int index) { throw new NoImpl(0x6a83fa0); }
    [Rva(0x6a83f10)] public int GetInt(int index) { throw new NoImpl(0x6a83f10); }
    [Rva(0x6a83e80)] public float GetFloat(int index) { throw new NoImpl(0x6a83e80); }
    [Rva(0x6a83df0)] public double GetDouble(int index) { throw new NoImpl(0x6a83df0); }
    [Rva(0x6a83cf0)] public bool GetBool(int index) { throw new NoImpl(0x6a83cf0); }
    [Rva(0x6a84140)] public string GetString(int index) { throw new NoImpl(0x6a84140); }
    [Rva(0x6a84030)] public JObjectWrapper GetObject(int index) { throw new NoImpl(0x6a84030); }
    [Rva(0x6a83c00)] public JArrayWrapper GetArray(int index) { throw new NoImpl(0x6a83c00); }
    [Rva(0x6a83d80)] public int GetCount() { throw new NoImpl(0x6a83d80); }
    [Rva(0x6a84230)] public override string ToString() { throw new NoImpl(0x6a84230); }
    public T _GetValue<T>(int index) { throw new NoImpl(0x0); }
}
