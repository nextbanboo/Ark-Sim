using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RiftMainTargetData
{
    public string id;
    public string title;
    public string desc;
    public string storyDesc;
    public int targetDayCount;
    public SandboxV2RiftMainTargetType targetType;
    public string questIconId;
    public string questIconName;

    [Rva(0x52acc0)] public SandboxV2RiftMainTargetData() { }
}
