using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public abstract partial class ParamParser<T> : IParamParser
{
    public abstract ParamRealType[] paramRealTypeMask { get; }
    public abstract ParamValueType[] paramValueTypeMask { get; }
    public abstract ParamRealType[] paramListRealTypeMask { get; }
    public abstract ParamValueType[] paramListValueTypeMask { get; }
    public Type systemType
    {
        get { return typeof(T); }
    }
    public Type systemListType
    {
        get { return typeof(List<T>); }
    }
    public abstract int lengthPerItem { get; }
    public ParamRealType paramRealType
    {
        get { return paramRealTypeMask[0]; }
    }
    public ParamValueType paramValueType
    {
        get { return paramValueTypeMask[0]; }
    }
    public ParamRealType paramListRealType
    {
        get { return paramListRealTypeMask[0]; }
    }
    public ParamValueType paramListValueType
    {
        get { return paramListValueTypeMask[0]; }
    }
    public Type GetSystemType(ParamRealType paramRealType) { throw new NoImpl(0x0); }
    public ParamVariable ToVariable(ParamValue paramValue) { throw new NoImpl(0x0); }
    public bool CheckParamRealType(ParamRealType targetType, bool showWarning) { throw new NoImpl(0x0); }
    public bool CheckParamListRealType(ParamRealType targetType, bool showWarning) { throw new NoImpl(0x0); }
    public virtual T ValueAtIndexGetter(ParamValue paramValue, int index) { throw new NoImpl(0x0); }
    public abstract void ValueAtIndexSetter(ParamValue paramValue, T value, int index);
    public int GetListItemLength(ParamValue paramValue) { throw new NoImpl(0x0); }
    public ParamValue NewValue(T value) { throw new NoImpl(0x0); }
    public ParamValue NewListValue(List<T> value) { throw new NoImpl(0x0); }
    public void SetRaw(ParamValue paramValue, object value) { throw new NoImpl(0x0); }
    public void Set(ParamValue paramValue, T value, bool force) { throw new NoImpl(0x0); }
    public void Set(ParamValue paramValue, List<T> valueList, bool force) { throw new NoImpl(0x0); }
    public void SetValueAtIndex(ParamValue paramValue, T value, int index) { throw new NoImpl(0x0); }
    public T Get(ParamValue paramValue, T defaultValue) { throw new NoImpl(0x0); }
    public T GetOrNew(ParamValue paramValue, T defaultValue) { throw new NoImpl(0x0); }
    public List<T> Get(ParamValue paramValue) { throw new NoImpl(0x0); }
    public List<T> Get(ParamValue paramValue, ref List<T> refList) { throw new NoImpl(0x0); }
    public bool TryGet(ParamValue paramValue, out T result, bool showWarning) { throw new NoImpl(0x0); }
    public bool TryGet(ParamValue paramValue, ref List<T> refList, bool showWarning) { throw new NoImpl(0x0); }
    public T GetListItem(ParamValue paramValue, int index, T defaultValue, bool showWarning) { throw new NoImpl(0x0); }
    public bool TryGetListItem(ParamValue paramValue, int index, out T result, bool showWarning) { throw new NoImpl(0x0); }
    public object GetOrNewValueObject(ParamValue paramValue) { throw new NoImpl(0x0); }
    public void ToStringSingle(ParamValue paramValue, out string result, bool force) { throw new NoImpl(0x0); }
    public void ToStringList(ParamValue paramValue, List<string> resultList) { throw new NoImpl(0x0); }
    public abstract string ToStringPerItem(ParamValue paramValue, int itemIndex);
    public ParamParser() {  }
}
