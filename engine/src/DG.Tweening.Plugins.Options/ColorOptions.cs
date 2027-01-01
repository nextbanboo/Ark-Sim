using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Options;

public partial struct ColorOptions : IPlugOptions
{
    public bool alphaOnly;

    [Rva(0x450e2a0)] public void Reset() { alphaOnly=false; }
}
