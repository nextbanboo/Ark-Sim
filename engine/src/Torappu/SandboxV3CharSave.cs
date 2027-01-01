using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3CharSave
{
    public string id;
    public string tmpId;
    public GridPosition position;
    public SharedConsts.Direction direction;
    public FP hpRatio;
    public int sp;
    public FP createTime;
    public string itemId;

    [Rva(0x52acc0)] public SandboxV3CharSave() { }
}
