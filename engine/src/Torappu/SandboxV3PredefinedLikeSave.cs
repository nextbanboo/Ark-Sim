using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3PredefinedLikeSave
{
    public LevelData.PredefinedData.PredefinedCharacter inst;
    public string itemId;
    public FP hpRatio;
    public int sp;
    public bool isPredefine;

    [Rva(0x52acc0)] public SandboxV3PredefinedLikeSave() { }
}
