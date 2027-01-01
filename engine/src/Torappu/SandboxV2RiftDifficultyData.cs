using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RiftDifficultyData
{
    public string id;
    public string riftId;
    public string desc;
    public int difficultyLevel;
    public string rewardGroupId;

    [Rva(0x52acc0)] public SandboxV2RiftDifficultyData() { }
}
