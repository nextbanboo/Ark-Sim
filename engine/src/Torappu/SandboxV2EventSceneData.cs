using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2EventSceneData
{
    public string eventSceneId;
    public string title;
    public string desc;
    public List<string> choiceIds;

    [Rva(0x52acc0)] public SandboxV2EventSceneData() { }
}
