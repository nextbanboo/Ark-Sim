using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Config;

public abstract partial class SingletonDynGameConfig<TSelf, TData> : Singleton<TSelf>, IDynGameConfig, IDisposable where TSelf : class where TData : class
{
    public TData data { get; set; }
    public abstract string ConfigName();
    public abstract bool DistinctChannel();
    public abstract bool DistinctPlatform();
    public virtual void BeforeReset() { throw new NoImpl(0x0); }
    public Type GetDataType() { throw new NoImpl(0x0); }
    public void SetData(object data) { throw new NoImpl(0x0); }
    public void ResetData() { throw new NoImpl(0x0); }
    public void Dispose() { throw new NoImpl(0x0); }
    public SingletonDynGameConfig() {  }
}
