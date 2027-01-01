using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class Param<T> : IParam, IParamBindable
{
    public int paramSource;
    public string path;
    public int idRef;
    public T constValue;
    public Func<T> getter;
    public Action<T> setter;
    public bool m_variableBind;

    public bool isConst
    {
        get { throw new NoImpl(0x0); }
    }
    public bool isFromTemp
    {
        get { throw new NoImpl(0x0); }
    }
    public bool isFromGetter
    {
        get { throw new NoImpl(0x0); }
    }
    public ActionContext context { get; set; }
    public Type paramType
    {
        get { throw new NoImpl(0x0); }
    }
    public string bindingPath
    {
        get { throw new NoImpl(0x0); }
    }
    public bool variableBind
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public bool TryGetGetterValue(out T result) { throw new NoImpl(0x0); }
    public void SetterSetValue(T value) { throw new NoImpl(0x0); }
    public bool Bind(ParamVariable variable) { throw new NoImpl(0x0); }
    public void ClearBind() { throw new NoImpl(0x0); }
    public Param() { throw new NoImpl(0x0); }
}
