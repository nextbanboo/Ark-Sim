using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Singleton<T> where T : class
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(Singleton<T>));
    public static T s_instance;

    public static T instance
    {
        get { if (s_instance == null) _CreateInstance(); return s_instance; }
    }
    public static bool hasInstance
    {
        get { return s_instance != null; }
    }
    public static void Reset() { throw new NoImpl(0x0); }
    public static void _CreateInstance() { if (s_instance != null) return; SingletonUtils.CheckConstructor(typeof(T)); s_instance = (T)Activator.CreateInstance(typeof(T), true); }
    public Singleton() {  }
}
