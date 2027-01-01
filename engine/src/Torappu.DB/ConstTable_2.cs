using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public partial class ConstTable<TValue, TSingleton> : SingletonAbstractTable<TSingleton> where TValue : new() where TSingleton : ConstTable<TValue, TSingleton>
{
    public bool m_inited;
    public TValue m_data;
    public bool m_isValid;

    public override bool inited
    {
        get { throw new NoImpl(0x0); }
    }
    public static TValue data
    {
        get { return instance.m_data; }
    }
    public TValue instData
    {
        get { throw new NoImpl(0x0); }
    }
    public override bool Validate() { throw new NoImpl(0x0); }
    public override bool Init(System.IO.Stream stream, IConverter converter) { throw new NoImpl(0x0); }
    public override bool Init(TextAsset rawData, IConverter converter) { throw new NoImpl(0x0); }
    public override IAsyncLoadRequest InitAsync(IConverter converter) { throw new NoImpl(0x0); }
    public void _InitWithData(TValue data, IConverter converter) { throw new NoImpl(0x0); }
    public void _InitDataFailed() { throw new NoImpl(0x0); }
    public override string SerializeToString(bool intended) { throw new NoImpl(0x0); }
    public override string GetDebugString() { throw new NoImpl(0x0); }
    public override Type GetDataType() { throw new NoImpl(0x0); }
    public virtual void OnInit() { throw new NoImpl(0x0); }
    public ConstTable() { throw new NoImpl(0x0); }
}
