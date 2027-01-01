using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerStage
{
    public string stageId;
    public int completeTimes;
    public PlayerStageState state;
    public bool hasBattleReplay;
    public int noCostCnt;

    [Rva(0x52acc0)] public PlayerStage() { }
}
