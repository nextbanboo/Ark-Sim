using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SingletonScriptableObject<T> : ScriptableObject where T : ScriptableObject
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(SingletonScriptableObject<T>));
    public static T s_instance;

    public static T instance
    {
        get { if (s_instance == null) throw new NoImpl(0x5673cb0); return s_instance; }
    }
    public static T GetInstanceSafe() { return instance; }
    public virtual void OnEnable() { throw new NoImpl(0x0); }
    public virtual void OnDisable() { throw new NoImpl(0x0); }
    public SingletonScriptableObject() { throw new NoImpl(0x0); }
}
