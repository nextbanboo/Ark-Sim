using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamVariable<T> : ParamVariable
{
    public T m_value;

    public virtual T value
    {
        get { return GetValue(); }
        set { SetValue(value); }
    }
    public override object rawValue
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public override Type type
    {
        get { return typeof(T); }
    }
    public virtual void SetValue(T newValue) { if (hasOnBBVariableChangedEvent && !m_value.Equals(newValue)) { T old = m_value; m_value = newValue; var a = ParamVariablePool<T>.Allocate(true); a.SetValue(old); var b = ParamVariablePool<T>.Allocate(true); b.SetValue(m_value); InvokeOnBBVariableChangedEvent(a, b); return; } m_value = newValue; }
    public virtual T GetValue() { return m_value; }
    public override ParamVariable Copy() { throw new NoImpl(0x0); }
    public override void RawSetValue(ParamVariable other) { throw new NoImpl(0x0); }
    public override void Clear() { base.Clear(); m_value = default; }
    public ParamVariable() { }
}
