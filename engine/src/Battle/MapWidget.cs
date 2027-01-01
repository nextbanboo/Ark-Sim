using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MapWidget : VisualObject
{
    public GridPosition _anchorPos;

    [Rva(0x527f60)] public virtual void Init() { }
    [Rva(0x8eeaf0)] public MapWidget() { }
}
