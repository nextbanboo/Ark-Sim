using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public partial class PreloadConfigAsset : ScriptableObject
{
    public PoolManager.ObjectConfig[] configs;

    [Rva(0x2ac2700)] public PreloadConfigAsset() { throw new NoImpl(0x2ac2700); }
}
