using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class EventPool
{
    public static void NullableEmit<TEnum>(EventPool<TEnum> pool, TEnum enumEv, object arg) where TEnum : struct { throw new NoImpl(0x0); }

    public delegate void EventCallbackDelegate(object arg);
}
