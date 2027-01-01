using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ExploreStageData
{
    public string stageId;
    public string subStagePoolId;
    public int stageDifficultyMax;
    public List<string> displayEnemyIdList;

    [Rva(0x2579750)] public SandboxV3ExploreStageData() { throw new NoImpl(0x2579750); }
}
