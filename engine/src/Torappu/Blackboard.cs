using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Blackboard : List<Blackboard.DataPair>
{
    [Rva(0x237b3e0)] public Blackboard() { /* List<DataPair> base constructor. */ }
    [Rva(0x237b320)] public Blackboard(IList<DataPair> another) { AddRange(another); }
    [Rva(0x237b7f0)] public Blackboard(IList<DataPair> another, float scale, IList<string> exceptKeys, bool isScaleDeltaToOne) { for(int i=0;i<another.Count;i++){var d=another[i]; if(string.IsNullOrEmpty(d.valueStr) && !exceptKeys.Contains(d.key)) d.value=isScaleDeltaToOne?(d.value-1f)*scale+1f:d.value*scale; Add(d);} }
    [Rva(0x237b470)] public Blackboard(IList<DataPair> another, float scale, IList<string> certainKeys, bool isCertain, bool isScaleDeltaToOne) { for(int i=0;i<another.Count;i++){var d=another[i]; if(string.IsNullOrEmpty(d.valueStr) && certainKeys!=null && certainKeys.Contains(d.key)) d.value=isScaleDeltaToOne?(d.value-1f)*scale+1f:d.value*scale; Add(d);} }
    [Rva(0x237a750)] public void Reset(IList<DataPair> another) { Clear(); if (another != null) AddRange(another); }
    [Rva(0x2378aa0)] public void Assign(IList<DataPair> another) { if(another==null)return; if(Count==0){AddRange(another);return;} for(int i=0;i<another.Count;i++)_AssignInternal(another[i]); }
    /// <summary>Compare key names ignoring case. With Globalization.Invariant on, string.Compare(…, true) is an ordinal case-insensitive compare; check length and reference first here and avoid CompareInfo</summary>
    static bool _Same(string a, string b) => ReferenceEquals(a, b) || a != null && b != null && a.Length == b.Length && string.Equals(a, b, System.StringComparison.OrdinalIgnoreCase);
    [Rva(0x2379000)] public void Assign(string key, float value) { var item = new DataPair(key.ToLower(), value); for (int i = 0; i < Count; ++i) if (_Same(this[i].key, key)) { this[i] = item; return; } Add(item); }
    [Rva(0x237a650)] public void RemoveKey(string key) { for (int i = Count - 1; i >= 0; --i) if (_Same(this[i].key, key)) { RemoveAt(i); return; } }
    [Rva(0x23789e0)] public void Assign(string key, FP value) { Assign(key, value.AsFloat()); }
    [Rva(0x2378e50)] public void Assign(string key, string value) { var item = new DataPair(key.ToLower(), value); for (int i = 0; i < Count; ++i) if (_Same(this[i].key, key)) { this[i] = item; return; } Add(item); }
    [Rva(0x23791b0)] public bool ContainsKey(string key) { for (int i = 0; i < Count; ++i) if (_Same(this[i].key, key)) return true; return false; }
    [Rva(0x237af40)] public void _AssignInternal(DataPair item) { for (int i = 0; i < Count; ++i) if (_Same(this[i].key, item.key)) { this[i] = item; return; } Add(item); }
    [Rva(0x237a5c0)] public static Blackboard Of(IList<DataPair> data) { return data == null ? null : new Blackboard(data); }
    [Rva(0x237a2d0)] public static void MergeTo(ref Blackboard to, Blackboard from) { if(from==null)return; if(to==null)to=new Blackboard(); to.Assign(from); }
    [Rva(0x237a390)] public static void MergeTo(ref List<DataPair> to, List<DataPair> from) { if(from==null)return; if(to==null)to=new List<DataPair>(); for(int i=0;i<from.Count;i++){var item=from[i]; int j=0; for(;j<to.Count;j++) if(_Same(to[j].key, item.key))break; if(j<to.Count)to[j]=item; else to.Add(item);} }
    [Rva(0x237ae80)] public static Blackboard Union(Blackboard lhs, Blackboard rhs) { var result=new Blackboard(); if(lhs!=null)result.Assign(lhs); if(rhs!=null)result.Assign(rhs); return result; }
    [Rva(0x2379d70)] public float GetFloat(string key) { if (_TryGetNumber(key, out float n)) return n; throw new ArgumentOutOfRangeException("[Blackboard] invalid key: " + key); }
    [Rva(0x2379bb0)] public FP GetFP(string key) { return (FP)GetFloat(key); }
    [Rva(0x237a060)] public int GetInt(string key) { return unchecked((int)Math.Floor((double)GetFloat(key))); }
    [Rva(0x2379af0)] public bool GetBool(string key) { return !MathUtil.IsZero(GetFloat(key)); }
    [Rva(0x237a1e0)] public string GetString(string key) { if (TryGetString(key, out string s)) return s; throw new ArgumentOutOfRangeException("[Blackboard] invalid key: " + key); }
    [Rva(0x237aa00)] public bool TryGetFloat(string key, out float value) { return _TryGetNumber(key, out value); }
    [Rva(0x237a910)] public bool TryGetFP(string key, out FP value) { bool ok = _TryGetNumber(key, out float n); value = n; return ok; }
    [Rva(0x237aaa0)] public bool TryGetInt(string key, out int value) { if (_TryGetNumber(key, out float n)) { value = unchecked((int)Math.Floor((double)n)); return true; } value = 0; return false; }
    [Rva(0x237a810)] public bool TryGetBool(string key, out bool value) { if (_TryGetNumber(key, out float n)) { value = !MathUtil.IsZero(n); return true; } value = false; return false; }
    [Rva(0x237ace0)] public bool TryGetString(string key, out string value) { if (!string.IsNullOrEmpty(key)) for (int i = 0; i < Count; ++i) if (_Same(this[i].key, key) && !string.IsNullOrEmpty(this[i].valueStr)) { value = this[i].valueStr; return true; } value = null; return false; }
    public bool TryGetEnum<TEnum>(string key, out TEnum value) where TEnum : struct { throw new NoImpl(0x0); }
    [Rva(0x237abb0)] public bool TryGetInternalData(string key, out DataPair data) { for (int i = 0; i < Count; ++i) if (_Same(this[i].key, key)) { data = this[i]; return true; } data = default; return false; }
    public TEnum GetEnumOrDefault<TEnum>(string key, string defaultStr) where TEnum : struct { var s = GetStringOrDefault(key, defaultStr, true); return string.IsNullOrEmpty(s) ? default : EnumInfoCache<TEnum>.ConvertFromString(s.ToUpper()); }
    [Rva(0x2379c60)] public float GetFloatOrDefault(string key, float defaultValue, bool showWarning) { return _TryGetNumber(key, out float n) ? n : defaultValue; }
    [Rva(0x2379e60)] public FP GetFpOrDefault(string key, FP defaultValue, bool showWarning) { return TryGetFP(key, out FP v) ? v : defaultValue; }
    [Rva(0x2379a30)] public bool GetBoolOrDefault(string key, bool defaultValue, bool showWarning) { return TryGetBool(key, out bool v) ? v : defaultValue; }
    [Rva(0x2379fb0)] public int GetIntOrDefault(string key, int defaultValue, bool showWarning) { return TryGetInt(key, out int v) ? v : defaultValue; }
    [Rva(0x237a130)] public string GetStringOrDefault(string key, string defaultValue, bool showWarning) { return TryGetString(key, out string v) ? v : defaultValue; }
    [Rva(0x2379350)] public float EnsureFloat(string key) { throw new NoImpl(0x2379350); }
    [Rva(0x23792a0)] public bool EnsureBool(string key) { if (TryGetBool(key, out bool v)) return v; Assign(key, 0f); return false; }
    [Rva(0x2379460)] public int EnsureInt(string key) { throw new NoImpl(0x2379460); }
    [Rva(0x2379510)] public string EnsureString(string key) { throw new NoImpl(0x2379510); }
    [Rva(0x23797c0)] public void GenerateBlackboardWithPrefix(ref Blackboard blackboard, string prefix) { if(blackboard!=null)blackboard.Clear(); for(int i=0;i<Count;i++){if(!this[i].key.StartsWith(prefix))continue; if(blackboard==null)blackboard=new Blackboard(); if(!string.IsNullOrEmpty(this[i].valueStr))blackboard.Assign(this[i].key.Substring(prefix.Length),this[i].valueStr); else blackboard.Assign(this[i].key.Substring(prefix.Length),this[i].value);} }
    [Rva(0x23795f0)] public Blackboard GenerateBlackboardWithPrefix(string prefix) { var result=new Blackboard(); for(int i=0;i<Count;i++){if(!this[i].key.StartsWith(prefix))continue; string k=this[i].key.Substring(prefix.Length); if(!string.IsNullOrEmpty(this[i].valueStr))result.Assign(k,this[i].valueStr); else result.Assign(k,this[i].value);} return result; }
    [Rva(0x23782f0)] public void AssignByPrefix(IList<DataPair> another, string prefixToStrip) { if(another==null)return; for(int i=0;i<another.Count;i++) if(_TryToStripPrefix(another[i].key,prefixToStrip,out string key))Assign(key,another[i].value); }
    [Rva(0x2378650)] public void AssignValueStrByPrefix(IList<DataPair> another, string prefixToStrip) { if(another==null)return; for(int i=0;i<another.Count;i++) if(_TryToStripPrefix(another[i].key,prefixToStrip,out string key) && !string.IsNullOrEmpty(another[i].valueStr))Assign(key,another[i].valueStr); }
    [Rva(0x2378050)] public void AddBlackboardStrictly(Blackboard other) { throw new NoImpl(0x2378050); }
    [Rva(0x2377d90)] public void AddBlackboardBaseOneStrictly(Blackboard other) { throw new NoImpl(0x2377d90); }
    [Rva(0x237b0b0)] public bool _TryGetNumber(string key, out float value) { if (!string.IsNullOrEmpty(key)) for (int i = 0; i < Count; ++i) if (_Same(this[i].key, key) && string.IsNullOrEmpty(this[i].valueStr)) { value = this[i].value; return true; } value = 0f; return false; }
    [Rva(0x237b230)] public bool _TryToStripPrefix(string key, string prefixToStrip, out string outKey) { if(key.StartsWith(prefixToStrip,StringComparison.OrdinalIgnoreCase)){outKey=key.Substring(prefixToStrip.Length);return true;} outKey=null;return false; }

    public partial struct DataPair
    {
        public string key;
        public float value;
        public string valueStr;

        public bool isNumericValue
        {
            [Rva(0x2233010)] get { return string.IsNullOrEmpty(valueStr); }
            [Rva(0x237cb60)] set { valueStr=value?string.Empty:"#"; }
        }
        public bool isStringValue
        {
            [Rva(0x71f890)] get { return !string.IsNullOrEmpty(valueStr); }
        }
        [Rva(0x237cb20)] public DataPair(string key, float value) : this() { this.key = key; this.value = value; valueStr = null; }
        [Rva(0x237cae0)] public DataPair(string key, string value) : this() { this.key = key; this.value = 0f; valueStr = value; }
        [Rva(0x237ca50)] public override string ToString() { return string.Format("{0}: {1}",key,string.IsNullOrEmpty(valueStr)?(object)value:valueStr); }
    }
}
