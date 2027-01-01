using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class UnityCrossVersionFacade
{
    public const bool IS_NEW_VERSION = true;
    public const bool USE_OPTIMIZED_TEXT_VERTS = true;

    public static bool Physics2DAutoSimulation
    {
        [Rva(0x6aa4520)] get { throw new NoImpl(0x6aa4520); }
        [Rva(0x6aa4570)] set { throw new NoImpl(0x6aa4570); }
    }
    [Rva(0x5477a0)] public static bool EnableOpenHarmony() { return true; }
    [Rva(0x5477a0)] public static bool EnableReleaseStandalone() { return true; }
    [Rva(0x52acc0)] public UnityCrossVersionFacade() { }
}
