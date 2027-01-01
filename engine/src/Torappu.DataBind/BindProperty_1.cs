using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DataBind;

public abstract partial class BindProperty<T> : IBindProperty
{
    public DataBinder[] _binders;
    public bool m_isDirty;
    public T m_value;

    public T Value
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public object GetUntypedValue() { throw new NoImpl(0x0); }
    public T GetValueNotNull() { throw new NoImpl(0x0); }
    public void NotifyUpdate() { throw new NoImpl(0x0); }
    public virtual void Update(DataBindSystem system) { throw new NoImpl(0x0); }
    public virtual void LuaDataBinder_AddOrRemove(LuaDataBinder luaDataBinder, bool add) { throw new NoImpl(0x0); }
    public void _TryNotifyUpdate() { throw new NoImpl(0x0); }
    public BindProperty() { throw new NoImpl(0x0); }
}
