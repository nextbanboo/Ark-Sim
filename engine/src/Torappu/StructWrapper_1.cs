using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class StructWrapper<T> where T : struct
{
    public T value;

    public StructWrapper() { throw new NoImpl(0x0); }
}
