using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamVariablePool<T> : SingletonWithMonoHost<ParamVariablePool<T>, BattleController>, IParamVariablePool, IDisposable
{
    public Stack<ParamVariable<T>> m_pool;
    public ParamRealType m_realType;
    public ParamValueType m_valueType;

    public ParamVariablePool()
    {
        m_pool = new Stack<ParamVariable<T>>(); ParamVariablePool.instanceOrNull?.AddToMainPool(typeof(T), this);
        if (ParamParser.TryGetParser<T>(out var parser, false)) { m_realType = parser.paramRealType; m_valueType = parser.paramValueType; }
    }
    public static ParamVariable<T> Allocate(bool fromPool)
    {
        var v = fromPool && instanceOrNull != null && instanceOrNull.m_pool.Count > 0 ? instanceOrNull.m_pool.Pop() : new ParamVariable<T>();
        v.OnAllocate(); if (instanceOrNull != null) { v.realType = instanceOrNull.m_realType; v.valueType = instanceOrNull.m_valueType; } return v;
    }
    public static void Recycle(ParamVariable<T> variable) { if (instanceOrNull == null || variable == null) return; variable.OnRecycle(); instanceOrNull.m_pool.Push(variable); }
    public static void Recycle(ParamVariable variable) { Recycle(variable as ParamVariable<T>); }
    public ParamVariable AllocateFromMainPool() { return Allocate(true); }
    public void RecycleFromMainPool(ParamVariable variable) { var v = variable as ParamVariable<T>; if (instanceOrNull == null) return; if (v == null) return; v.OnRecycle(); instanceOrNull.m_pool.Push(v); }
    public void Dispose() { throw new NoImpl(0x0); }
}
