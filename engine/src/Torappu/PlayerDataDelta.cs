using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct PlayerDataDelta
{
    public const string DELTA_FIELD = "playerDataDelta";
    public const string MODIFY_FIELD = "modified";
    public const string DELETED_FIELD = "deleted";
    public Newtonsoft.Json.Linq.JObject modified;
    public Newtonsoft.Json.Linq.JObject deleted;

    [Rva(0x2254a00)] public bool IsEmpty() { throw new NoImpl(0x2254a00); }
    [Rva(0x2254850)] public void Apply(Newtonsoft.Json.Linq.JObject prevRawData, PlayerDataModel prevModel, bool useFastDelta, IncrementalDelta context, out PlayerDataModel resultModel) { throw new NoImpl(0x2254850); }
    [Rva(0x2254da0)] public static PlayerDataModel _ShallowDeltaPlayerDataModel(Newtonsoft.Json.Linq.JObject rawData, PlayerDataModel prevModel, Newtonsoft.Json.Linq.JObject modified, Newtonsoft.Json.Linq.JObject deleted, IncrementalDelta context) { throw new NoImpl(0x2254da0); }
    [Rva(0x2254aa0)] public static PlayerDataModel _FullDeltaPlayerDataModel(Newtonsoft.Json.Linq.JObject rawData, PlayerDataModel prevModel, Newtonsoft.Json.Linq.JObject modified, Newtonsoft.Json.Linq.JObject deleted, IncrementalDelta context) { throw new NoImpl(0x2254aa0); }
    [Rva(0x22553a0)] public static void _Test_BeginProfiling(string label) { throw new NoImpl(0x22553a0); }
    [Rva(0x2255400)] public static void _Test_EndProfiling() { throw new NoImpl(0x2255400); }

    public enum TypeCategory
    {
        NONE = 0,
        CLS = 1,
        MAP = 2,
        JOBJ = 3,
        MISC = 4,
    }

    public partial class DataReflectionInfo
    {
        public const System.Reflection.BindingFlags JSON_FIELDS = (System.Reflection.BindingFlags)(52);
        public Dictionary<string, System.Reflection.FieldInfo> m_clsFields;
        public Torappu.Reflection.DictReflectionInfo m_dictInfo;

        public Type targetType { get; set; }
        public TypeCategory category { get; set; }
        public Torappu.Reflection.DictReflectionInfo dictInfo
        {
            [Rva(0x2249290)] get { throw new NoImpl(0x2249290); }
        }
        [Rva(0x2248fa0)] public System.Reflection.FieldInfo GetClosedMatchField(string propertyName) { throw new NoImpl(0x2248fa0); }
        [Rva(0x2248de0)] public string DumpDebugInfo() { throw new NoImpl(0x2248de0); }
        [Rva(0x22491d0)] public DataReflectionInfo() { throw new NoImpl(0x22491d0); }

        public partial class Store
        {
            public Dictionary<string, System.Reflection.FieldInfo> m_emptyFields;
            public DataReflectionInfo m_emptyInfo;
            public List<System.Reflection.FieldInfo> m_sharedFields;
            public Dictionary<Type, DataReflectionInfo> m_infoDict;
            public Dictionary<Type, int> m_typeCategoryMemo;

            [Rva(0x2264700)] public Dictionary<string, System.Reflection.FieldInfo>.Enumerator EnumClsFields(DataReflectionInfo info) { throw new NoImpl(0x2264700); }
            [Rva(0x2264840)] public DataReflectionInfo GetOrCreateInfo(Type type) { throw new NoImpl(0x2264840); }
            [Rva(0x2264ca0)] public DataReflectionInfo _CreateInfo(Type type) { throw new NoImpl(0x2264ca0); }
            [Rva(0x2264f80)] public TypeCategory _GetTypeCategory(Type type) { throw new NoImpl(0x2264f80); }
            [Rva(0x22649b0)] public static TypeCategory _CalcTypeCategoryImpl(Type type) { throw new NoImpl(0x22649b0); }
            [Rva(0x2265080)] public void _PopulateClsFields(DataReflectionInfo info, Type type) { throw new NoImpl(0x2265080); }
            [Rva(0x22653c0)] public Store() { throw new NoImpl(0x22653c0); }
        }
    }

    public partial struct DirtyPath
    {
        public Newtonsoft.Json.Linq.JObject m_modified;
        public object m_deleted;

        [Rva(0x237cfa0)] public bool IsEmpty() { throw new NoImpl(0x237cfa0); }
        [Rva(0x237ce00)] public static DirtyPath Create(Newtonsoft.Json.Linq.JObject modified, object deleted) { throw new NoImpl(0x237ce00); }
        [Rva(0x237d3b0)] public DirtyPath SubPath(string key) { throw new NoImpl(0x237d3b0); }
        [Rva(0x237ceb0)] public bool HasDeletedFieldCurrentLayer() { throw new NoImpl(0x237ceb0); }
        [Rva(0x237cd00)] public bool CheckFieldModified(string key) { throw new NoImpl(0x237cd00); }
        [Rva(0x237d020)] public void PopulateModifiedFields(HashSet<string> output) { throw new NoImpl(0x237d020); }
    }

    public partial class IncrementalDelta
    {
        public Hypergryph.ToolKits.LocalGenericPool<HashSet<string>> stringSetPool;
        public System.Reflection.MethodInfo m_memberwiseCloneMethod;
        public Newtonsoft.Json.JsonSerializer m_jsonSerializer;
        public DataReflectionInfo.Store m_dataInfoStore;

        public object[] object2 { get; set; }
        [Rva(0x237eb70)] public object _MemberwiseClone(object target) { throw new NoImpl(0x237eb70); }
        [Rva(0x237ea80)] public object _JsonDeserialize(Newtonsoft.Json.Linq.JToken json, Type type) { throw new NoImpl(0x237ea80); }
        [Rva(0x237eab0)] public static void _LogError(DataReflectionInfo info, string message) { throw new NoImpl(0x237eab0); }
        [Rva(0x5222c0)] public Newtonsoft.Json.JsonSerializer GetSerializer() { return m_jsonSerializer; }
        [Rva(0x522390)] public DataReflectionInfo.Store GetReflectInfoStore() { return m_dataInfoStore; }
        [Rva(0x237ec60)] public IncrementalDelta(Newtonsoft.Json.JsonSerializerSettings jsonSettings) { throw new NoImpl(0x237ec60); }
        [Rva(0x237dcb0)] public Dictionary<string, System.Reflection.FieldInfo>.Enumerator EnumPlayerDataFields() { throw new NoImpl(0x237dcb0); }
        [Rva(0x237e250)] public object FastCloneModel(Newtonsoft.Json.Linq.JToken token, DirtyPath dirty, object model, DataReflectionInfo info) { throw new NoImpl(0x237e250); }
        [Rva(0x237dd80)] public object FastCloneDict(Newtonsoft.Json.Linq.JToken token, DirtyPath dirty, object dict, DataReflectionInfo info) { throw new NoImpl(0x237dd80); }
        [Rva(0x237e8c0)] public bool TryCopyDictValue(object fromDict, object toDict, string strKey, object typedKey, Newtonsoft.Json.Linq.JToken token, in DirtyPath dirty, Torappu.Reflection.DictReflectionInfo dictInfo, DataReflectionInfo valueInfo) { throw new NoImpl(0x237e8c0); }
        protected IncrementalDelta() { } // Placeholder: for subclasses and for loading snapshots
    }
}
