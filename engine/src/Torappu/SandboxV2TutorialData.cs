using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2TutorialData
{
    public Dictionary<int, SandboxV2TutorialRepoCharData> charRepoData;
    public Dictionary<string, SandboxV2QuestData> questData;
    public Dictionary<string, SandboxV2GuideQuestData> guideQuestData;
    public Dictionary<string, SandboxV2QuestLineData> questLineData;
    public SandboxV2TutorialBasicConst basicConst;

    [Rva(0x2577630)] public SandboxV2TutorialData() { throw new NoImpl(0x2577630); }
}
