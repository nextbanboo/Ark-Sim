using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class CallbackExtensions
{
    public static Output NullableInvoke<Output>(Func<Output> callback) { return callback == null ? default : callback(); }
    public static Output NullableInvoke<Input, Output>(Func<Input, Output> callback, Input input) { return callback == null ? default : callback(input); }
    [Rva(0x6a3a820)] public static void NullableInvoke(Action callback) { if (callback != null) callback(); }
    public static void NullableInvoke<Input>(Action<Input> callback, Input input) { if (callback != null) callback(input); }
    public static void NullableInvoke<P1, P2>(Action<P1, P2> callback, P1 p1, P2 p2) { callback?.Invoke(p1,p2); }
    public static void NullableInvoke<P1, P2, P3>(Action<P1, P2, P3> callback, P1 p1, P2 p2, P3 p3) { if (callback != null) callback(p1, p2, p3); }
}
