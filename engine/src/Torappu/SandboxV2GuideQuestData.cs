using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2GuideQuestData
{
    public string questId;
    public string storyId;
    public string triggerKey;

    [Rva(0x52acc0)] public SandboxV2GuideQuestData() { }
}
