using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2EventData
{
    public string eventId;
    public SandboxV2EventType type;
    public string iconId;
    public string iconName;
    public string enterSceneId;

    [Rva(0x52acc0)] public SandboxV2EventData() { }
}
