using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class MapThemeData
{
    public string themeId;
    public string unitColor;
    public string buildableColor;
    public string themeType;
    public string trapTintColor;
    public string emissionColor;
    public string highlandBuildableColor;
    public string highlandEmissionColor;

    [Rva(0x52acc0)] public MapThemeData() { }
}
