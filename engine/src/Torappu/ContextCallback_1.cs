using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct ContextCallback<T>
{
    public Action<T, ValueBundle> m_callback;
    public ValueBundle m_context;

    public ContextCallback(Action<T, ValueBundle> callback, ValueBundle context) : this() { throw new NoImpl(0x0); }
    public void Invoke(T value) { throw new NoImpl(0x0); }
}
