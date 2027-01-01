using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class MapThemeFactory
{
    public const string WATER_THEME_TYPE = "WATER";

    [Rva(0x90d120)] public static MapThemeController CreateMapThemeController(string themeId, Map map) { throw new NoImpl(0x90d120); }

    public partial class DefaultThemeController : MapThemeController
    {
        [Rva(0x9052e0)] public DefaultThemeController(MapThemeData data, Map map) { throw new NoImpl(0x9052e0); }
        [Rva(0x905280)] public override void OnInit() { }
        protected DefaultThemeController() { } // Placeholder: for subclasses and for loading snapshots
    }
}
