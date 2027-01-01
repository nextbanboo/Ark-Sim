using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2MonthRushData : ITimeValidInfo
{
    public string monthlyRushId;
    public long startTime;
    public long endTime;
    public bool isLast;
    public int sortId;
    public string rushGroupKey;
    public string monthlyRushName;
    public string monthlyRushDes;
    public string weatherId;
    public string nodeId;
    public string conditionGroup;
    public string conditionDesc;
    public List<ItemBundle> rewardItemList;

    [Rva(0x2576ea0)] public long GetStartTs() { throw new NoImpl(0x2576ea0); }
    [Rva(0x2576e40)] public long GetEndTs() { throw new NoImpl(0x2576e40); }
    [Rva(0x2576f00)] public SandboxV2MonthRushData() { throw new NoImpl(0x2576f00); }
}
