using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamVariablePool : SingletonWithMonoHost<ParamVariablePool, BattleController>, IDisposable
{
    public Dictionary<Type, IParamVariablePool> m_poolDict;

    [Rva(0xd7d2c0)] public ParamVariablePool() { m_poolDict=new Dictionary<Type,IParamVariablePool>(); }
    [Rva(0xd7cb30)] public void AddToMainPool(Type type, IParamVariablePool pool) { m_poolDict[type] = pool; }
    [Rva(0xd7cbe0)] public static ParamVariable Allocate(Type type, bool fromPool) { throw new NoImpl(0xd7cbe0); }
    [Rva(0xd7d020)] public static void Recycle(ParamVariable variable)
    {
        if (instanceOrNull == null) return;
        var type = variable.type;
        if (!instanceOrNull.m_poolDict.TryGetValue(type, out var pool))
        {
            Activator.CreateInstance(typeof(ParamVariablePool<>).MakeGenericType(type), true);
            if (!instanceOrNull.m_poolDict.TryGetValue(type, out pool)) return;
        }
        pool.RecycleFromMainPool(variable);
    }
    [Rva(0xd7cfa0)] public void Dispose() { throw new NoImpl(0xd7cfa0); }
}
