using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class DataBundle
{
    public ListDict<string, object> m_storage;

    [Rva(0x1e3dd10)] public void SetInt(string key, int value) { throw new NoImpl(0x1e3dd10); }
    [Rva(0x1e3d340)] public int GetInt(string key, int defValue) { throw new NoImpl(0x1e3d340); }
    [Rva(0x1e3ddc0)] public void SetLong(string key, long value) { throw new NoImpl(0x1e3ddc0); }
    [Rva(0x1e3d3f0)] public long GetLong(string key, long defValue) { throw new NoImpl(0x1e3d3f0); }
    [Rva(0x1e3e080)] public void SetULong(string key, ulong value) { throw new NoImpl(0x1e3e080); }
    [Rva(0x1e3d6b0)] public ulong GetULong(string key, ulong defValue) { throw new NoImpl(0x1e3d6b0); }
    [Rva(0x1e3dbb0)] public void SetFloat(string key, float value) { throw new NoImpl(0x1e3dbb0); }
    [Rva(0x1e3d1e0)] public float GetFloat(string key, float defValue) { throw new NoImpl(0x1e3d1e0); }
    [Rva(0x1e3d8f0)] public void SetBool(string key, bool value) { throw new NoImpl(0x1e3d8f0); }
    [Rva(0x1e3cf20)] public bool GetBool(string key, bool defValue) { throw new NoImpl(0x1e3cf20); }
    [Rva(0x1e3db00)] public void SetDouble(string key, double value) { throw new NoImpl(0x1e3db00); }
    [Rva(0x1e3d130)] public double GetDouble(string key, double defValue) { throw new NoImpl(0x1e3d130); }
    [Rva(0x1e3df20)] public void SetString(string key, string value) { throw new NoImpl(0x1e3df20); }
    [Rva(0x1e3d550)] public string GetString(string key, string defValue) { throw new NoImpl(0x1e3d550); }
    [Rva(0x1e3e130)] public void SetVector3(string key, Vector3 value) { throw new NoImpl(0x1e3e130); }
    [Rva(0x1e3d760)] public Vector3 GetVector3(string key, Vector3 defValue) { throw new NoImpl(0x1e3d760); }
    [Rva(0x1e3da50)] public void SetDataBundle(string key, DataBundle value) { throw new NoImpl(0x1e3da50); }
    [Rva(0x1e3d080)] public DataBundle GetDataBundle(string key, DataBundle defValue) { throw new NoImpl(0x1e3d080); }
    [Rva(0x1e3d9a0)] public void SetDataBundleList(string key, List<DataBundle> bundles) { throw new NoImpl(0x1e3d9a0); }
    [Rva(0x1e3cfd0)] public List<DataBundle> GetDataBundleList(string key, List<DataBundle> defValue) { throw new NoImpl(0x1e3cfd0); }
    [Rva(0x1e3de70)] public void SetStringList(string key, List<string> strs) { throw new NoImpl(0x1e3de70); }
    [Rva(0x1e3d4a0)] public List<string> GetStringList(string key, List<string> defValue) { throw new NoImpl(0x1e3d4a0); }
    [Rva(0x1e3dc60)] public void SetIntList(string key, List<int> ints) { throw new NoImpl(0x1e3dc60); }
    [Rva(0x1e3d290)] public List<int> GetIntList(string key, List<int> defValue) { throw new NoImpl(0x1e3d290); }
    [Rva(0x1e3dfd0)] public void SetTypeParam(string key, Type type) { throw new NoImpl(0x1e3dfd0); }
    [Rva(0x1e3d600)] public Type GetTypeParam(string key, Type defValue) { throw new NoImpl(0x1e3d600); }
    [Rva(0x1e3d850)] public bool Remove(string key) { throw new NoImpl(0x1e3d850); }
    [Rva(0x1e3ce80)] public void Clear() { throw new NoImpl(0x1e3ce80); }
    public void _Set<TValue>(string key, TValue value) { throw new NoImpl(0x0); }
    public TValue _Get<TValue>(string key, TValue defValue) { throw new NoImpl(0x0); }
    [Rva(0x1e3e1f0)] public DataBundle() { throw new NoImpl(0x1e3e1f0); }
}
