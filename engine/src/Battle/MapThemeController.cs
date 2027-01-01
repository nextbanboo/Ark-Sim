using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class MapThemeController
{
    public MapThemeData data { get; set; }
    public Map map { get; set; }
    [Rva(0x90ce30)] public MapThemeController(MapThemeData data_, Map map_) { throw new NoImpl(0x90ce30); }
    [Rva(0x90caf0)] public Color GetThemeUnitColor() { throw new NoImpl(0x90caf0); }
    [Rva(0x90c250)] public Color GetThemeBuildableColor() { throw new NoImpl(0x90c250); }
    [Rva(0x90cc90)] public Color GetTrapTintColor() { throw new NoImpl(0x90cc90); }
    [Rva(0x90c3f0)] public Color GetThemeEmissionColor() { throw new NoImpl(0x90c3f0); }
    [Rva(0x90c590)] public Color GetThemeHighlandBuildableColor() { throw new NoImpl(0x90c590); }
    [Rva(0x90c840)] public Color GetThemeHighlandEmissionColor() { throw new NoImpl(0x90c840); }
    public abstract void OnInit();
    protected MapThemeController() { } // Placeholder: for subclasses and for loading snapshots
}
