using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamParser : Singleton<ParamParser>
{
    public Dictionary<ParamRealType, IParamParser> m_valueTypeParserDict;
    public Dictionary<Type, IParamParser> m_typeParserAllDict;
    public Dictionary<Type, IParamParser> m_typeParserBasicDict;

    [Rva(0xd7b0e0)] public ParamParser()
    {
        m_valueTypeParserDict = new Dictionary<ParamRealType, IParamParser>();
        m_typeParserAllDict = new Dictionary<Type, IParamParser>();
        m_typeParserBasicDict = new Dictionary<Type, IParamParser>();
        Type generic = typeof(ParamParser<>);
        foreach (Type candidate in generic.Assembly.GetTypes())
        {
            if (!candidate.IsClass || candidate.IsAbstract) continue;
            Type parent = candidate.BaseType;
            if (parent == null || !parent.IsGenericType || parent.GetGenericTypeDefinition() != generic) continue;
            IParamParser parser = Activator.CreateInstance(candidate) as IParamParser;
            if (parser == null) continue;
            foreach (var valueType in parser.paramRealTypeMask) m_valueTypeParserDict[valueType] = parser;
            foreach (var valueType in parser.paramListRealTypeMask) m_valueTypeParserDict[valueType] = parser;
            m_typeParserBasicDict[parser.systemType] = parser;
            m_typeParserAllDict[parser.systemType] = parser;
            m_typeParserAllDict[parser.systemListType] = parser;
        }
    }
    [Rva(0xd7ad10)] public static Dictionary<Type, IParamParser> GetAllParser() { throw new NoImpl(0xd7ad10); }
    [Rva(0xd7b000)] public static bool TryGetRawParser(ParamRealType valueType, out IParamParser result) { throw new NoImpl(0xd7b000); }
    public static bool TryGetParser<T>(ParamRealType valueType, out ParamParser<T> result) { if (TryGetRawParser(valueType, out var p) && p is ParamParser<T> parsed) { result = parsed; return true; } result = null; return false; }
    public static bool TryGetParser<T>(out ParamParser<T> result, bool showWarning) { if(TryGetParser(typeof(T),out var p,showWarning) && p is ParamParser<T> parsed){result=parsed;return true;}result=null;return false; }
    [Rva(0xd7aee0)] public static bool TryGetParser(Type type, out IParamParser result, bool showWarning) { if (instance.m_typeParserAllDict.TryGetValue(type, out var p)) { result = p; return true; } result = null; return false; }
    [Rva(0xd7ae40)] public static ParamVariable ToVariable(ParamValue paramValue) { throw new NoImpl(0xd7ae40); }
    [Rva(0xd7ad80)] public static void SetRaw(ParamValue paramValue, object value) { throw new NoImpl(0xd7ad80); }
    public static void Set<T>(ParamValue paramValue, T value, bool force) { throw new NoImpl(0x0); }
    public static void Set<T>(ParamValue paramValue, List<T> value, bool force) { throw new NoImpl(0x0); }
    public static void SetValueAtIndex<T>(ParamValue paramValue, T value, int index) { throw new NoImpl(0x0); }
    public static T Get<T>(ParamValue paramValue, T defaultValue) { throw new NoImpl(0x0); }
    public static T GetOrNew<T>(ParamValue paramValue, T defaultValue) { throw new NoImpl(0x0); }
    public static bool TryGet<T>(ParamValue paramValue, out T value) { throw new NoImpl(0x0); }
    public static List<T> Get<T>(ParamValue paramValue, ref List<T> refList) { throw new NoImpl(0x0); }
    public static T GetListItem<T>(ParamValue paramValue, int index, T defaultValue, bool showWarning) { throw new NoImpl(0x0); }
    public static bool TryGetListItem<T>(ParamValue paramValue, int index, out T value, bool showWarning) { throw new NoImpl(0x0); }
}
