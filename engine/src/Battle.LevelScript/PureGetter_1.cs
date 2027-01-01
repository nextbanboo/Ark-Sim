using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public abstract partial class PureGetter<T> : GetterNodeBase
{
    public abstract T GetResult();
    public PureGetter() { throw new NoImpl(0x0); }
}
