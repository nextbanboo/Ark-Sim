using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class MissionPlayerState
{
    public MissionHoldingState state;
    public List<MissionCalcState> progress;

    [Rva(0x224b8d0)] public MissionPlayerState() { throw new NoImpl(0x224b8d0); }
}
