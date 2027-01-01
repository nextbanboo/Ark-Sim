using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class SingletonWithMonoHost<TSingleton, THost> where TSingleton : class where THost : SingletonMonoBehaviour<THost>, ISingletonMonoHost
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(SingletonWithMonoHost<TSingleton, THost>));
    public static Func<TSingleton> s_creator;

    public static TSingleton instanceOrNull
    {
        get { if (SingletonMonoBehaviour<THost>.s_instance == null) return null; if (s_creator == null) s_creator = new Func<TSingleton>(_CreateInstance); return SingletonMonoBehaviour<THost>.s_instance.GetOrCreateSingleton<TSingleton, THost>(s_creator); }
    }
    public static TSingleton _CreateInstance() { SingletonUtils.CheckConstructor(typeof(TSingleton)); return (TSingleton)Activator.CreateInstance(typeof(TSingleton), true); }
    public SingletonWithMonoHost() {  }
    static SingletonWithMonoHost() { } // .cctor 0x0: static data is imported from original memory
}
