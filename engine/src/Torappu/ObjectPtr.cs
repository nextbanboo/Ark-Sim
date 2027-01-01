using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class ObjectPtr
{
    public static ObjectPtr<T> Wrap<T>(T obj) where T : class, IPtrObject { return new ObjectPtr<T>(obj); }
}
