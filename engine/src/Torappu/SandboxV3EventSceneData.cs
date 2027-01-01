using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3EventSceneData
{
    public string sceneId;
    public string title;
    public string desc;
    public List<string> choiceIdList;

    [Rva(0x52acc0)] public SandboxV3EventSceneData() { }
}
