using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public abstract partial class SingletonAbstractTable<T> : AbstractTable where T : ScriptableObject
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(SingletonAbstractTable<T>));
    public static T s_instance;

    public static T instance
    {
        get { if (s_instance == null) throw new NoImpl(0x5671da0); return s_instance; }
    }
    public virtual void OnEnable() { throw new NoImpl(0x0); }
    public virtual void OnDisable() { throw new NoImpl(0x0); }
    public SingletonAbstractTable() { throw new NoImpl(0x0); }
}
