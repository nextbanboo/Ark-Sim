using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act7FunStageAdditionData
{
    public string homepageSpineGroupId;
    public string battleSpineGroupId;
    public string settleWinSpineGroupId;
    public string settleLoseSpineGroupId;
    public int trapMaxNum;
    public int trapTargetNum;

    [Rva(0x52acc0)] public Act7FunStageAdditionData() { }
}
