using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DataBind;

public abstract partial class DataBinder : MonoBehaviour, IDataBinder
{
    public BindPosition m_bindPosition;

    public abstract Type GetPropertyType();
    public abstract void OnValueChanged(object property);
    [Rva(0x2ab4bd0)] public DataBinder() { throw new NoImpl(0x2ab4bd0); }
}
