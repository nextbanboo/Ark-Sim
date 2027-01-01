using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActFun6Stage
{
    public string stageId;
    public Dictionary<string, int> achievements;
    public long speedRunning;
    public PlayerStageState state;

    [Rva(0x52acc0)] public PlayerActFun6Stage() { }
}
