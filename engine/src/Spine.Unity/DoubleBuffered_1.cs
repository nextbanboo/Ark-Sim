using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class DoubleBuffered<T> where T : new()
{
    public T a;
    public T b;
    public bool usingA;

    public T GetCurrent() { throw new NoImpl(0x0); }
    public T GetNext() { throw new NoImpl(0x0); }
    public DoubleBuffered() { throw new NoImpl(0x0); }
}
