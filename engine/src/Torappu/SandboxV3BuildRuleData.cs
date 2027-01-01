using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BuildRuleData
{
    public SandboxV3BaseBuildType buildType1;
    public List<string> buildType2;
    public int extraBuildScore;
    public string extraScoreDesc;
    public int sortId;

    [Rva(0x52acc0)] public SandboxV3BuildRuleData() { }
}
