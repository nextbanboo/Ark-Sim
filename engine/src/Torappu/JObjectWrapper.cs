using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct JObjectWrapper
{
    public static JObjectWrapper EMPTY;
    public Newtonsoft.Json.Linq.JObject m_obj;

    public Newtonsoft.Json.Linq.JObject rawObj
    {
        [Rva(0x6a84d00)] get { throw new NoImpl(0x6a84d00); }
    }
    [Rva(0x6a84c70)] public JObjectWrapper(Newtonsoft.Json.Linq.JObject obj) : this() { throw new NoImpl(0x6a84c70); }
    [Rva(0x6a84ad0)] public bool IsEmpty() { throw new NoImpl(0x6a84ad0); }
    [Rva(0x6a84840)] public long GetLong(string name) { throw new NoImpl(0x6a84840); }
    [Rva(0x6a84770)] public int GetInt(string name, int defVal) { throw new NoImpl(0x6a84770); }
    [Rva(0x6a846a0)] public float GetFloat(string name, float defVal) { throw new NoImpl(0x6a846a0); }
    [Rva(0x6a845d0)] public double GetDouble(string name, double defVal) { throw new NoImpl(0x6a845d0); }
    [Rva(0x6a84520)] public bool GetBool(string name) { throw new NoImpl(0x6a84520); }
    [Rva(0x6a84a20)] public string GetString(string name) { throw new NoImpl(0x6a84a20); }
    [Rva(0x6a848f0)] public JObjectWrapper GetObject(string name) { throw new NoImpl(0x6a848f0); }
    [Rva(0x6a84400)] public JArrayWrapper GetArray(string name) { throw new NoImpl(0x6a84400); }
    [Rva(0x6a84b50)] public override string ToString() { throw new NoImpl(0x6a84b50); }
    public T _GetValue<T>(string name, T defVal) { throw new NoImpl(0x0); }
    static JObjectWrapper() { } // .cctor 0x527f60: static data is imported from original memory
}
