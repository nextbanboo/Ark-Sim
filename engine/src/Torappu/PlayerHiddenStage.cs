using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerHiddenStage
{
    public List<MissionCalcState> missions;
    public int unlock;

    [Rva(0x52acc0)] public PlayerHiddenStage() { }
}
