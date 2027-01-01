using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DataBind;

public abstract partial class DataBinder<T> : DataBinder where T : IBindProperty
{
    public sealed override Type GetPropertyType() { throw new NoImpl(0x0); }
    public sealed override void OnValueChanged(object property) { throw new NoImpl(0x0); }
    public abstract void OnValueChanged(T property);
    public DataBinder() { throw new NoImpl(0x0); }
}
