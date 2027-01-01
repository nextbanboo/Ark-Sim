using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class KeyFrames<TData> : KeyFrames<TData, TData>
{
    public KeyFrames() { throw new NoImpl(0x0); }
}
