using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3TrapData
{
    public string trapCfgId;
    public string trapId;
    public int trapPhase;
    public int trapLevel;
    public int skillIndex;
    public int skillLevel;
    public string itemId;
    public SandboxV3TrapType trapType;
    public string trapIcon;
    public int prosperity;
    public int aesthetics;
    public string trapGroup;
    public int overrideMaxDeployCnt;
    public string handCoverItemId;

    [Rva(0x257a200)] public SandboxV3TrapData() { throw new NoImpl(0x257a200); }
}
