using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(SingletonMonoBehaviour<T>));
    public static T s_instance;

    public static T instance
    {
        get { if (s_instance == null) throw new NoImpl(0x56735b0); return s_instance; }
    }
    public static T instanceOrNull
    {
        get { return s_instance; }
    }
    public static bool hasInstance
    {
        get { return s_instance != null; }
    }
    public static T CreateInstanceIfNot() { throw new NoImpl(0x0); }
    public virtual void OnInit() { throw new NoImpl(0x0); }
    public virtual void OnDuplicated() { throw new NoImpl(0x0); }
    public virtual void Awake() { throw new NoImpl(0x0); }
    public virtual void OnDestroy() { throw new NoImpl(0x0); }
    public static T _CreateNewInstance() { throw new NoImpl(0x0); }
    public SingletonMonoBehaviour() { throw new NoImpl(0x0); }
}
