using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BaseTrapData
{
    public string trapCfgId;
    public string trapId;
    public int trapPhase;
    public int trapLevel;
    public int skillIndex;
    public int skillLevel;
    public string itemId;
    public string upgradeItemId;
    public SandboxV3BaseTrapType trapType;
    public SandboxV3BaseBuildType buildType;
    public int buildScore;
    public List<string> derivedBuildType;
    public Dictionary<string, int> derivedItemNMaxCnt;

    [Rva(0x25777e0)] public SandboxV3BaseTrapData() { throw new NoImpl(0x25777e0); }
}
