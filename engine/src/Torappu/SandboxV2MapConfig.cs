using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2MapConfig
{
    public static SandboxV2MapConfig DEFAULT;
    public static SandboxV2MapConfig RIFT_DEFAULT;
    public bool isRift;
    public bool isGuide;
    public Vector2 cameraBoundMin;
    public Vector2 cameraBoundMax;
    public float cameraMaxNormalizedZoom;
    public string backgroundId;

    [Rva(0x52acc0)] public SandboxV2MapConfig() { }
    static SandboxV2MapConfig() { } // .cctor 0x2576cf0: static data is imported from original memory
}
