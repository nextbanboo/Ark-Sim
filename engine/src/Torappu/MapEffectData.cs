using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class MapEffectData
{
    public string key;
    public Vector3 offset;
    public SharedConsts.Direction direction;

    [Rva(0x24701c0)] public override string ToString() { throw new NoImpl(0x24701c0); }
    [Rva(0x2470120)] public MapEffectData DeepClone() { throw new NoImpl(0x2470120); }
    [Rva(0x24702a0)] public MapEffectData() { throw new NoImpl(0x24702a0); }
}
