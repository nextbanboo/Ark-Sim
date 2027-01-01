using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3StoryStageData
{
    public string stageId;
    public List<string> subStageIdList;
    public List<int> initialSubStageIndexList;

    [Rva(0x2579fd0)] public SandboxV3StoryStageData() { throw new NoImpl(0x2579fd0); }
}
