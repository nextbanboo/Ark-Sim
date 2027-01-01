using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3PowerMilestoneData : IComparable
{
    public string milestoneId;
    public SandboxV3MilestoneStage stage;
    public int targetPowerValue;
    public int choiceSlotCnt;
    public bool allowRefresh;
    public bool allowGiveUpChoice;
    public string defaultPool;
    public string refreshPool;

    [Rva(0x2579a60)] public int CompareTo(object obj) { throw new NoImpl(0x2579a60); }
    [Rva(0x52acc0)] public SandboxV3PowerMilestoneData() { }
}
