using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RacingData
{
    public Dictionary<string, SandboxV2RacerBasicInfo> racerBasicInfo;
    public Dictionary<string, SandboxV2RacerTalentInfo> racerTalentInfo;
    public Dictionary<string, SandboxV2RacerNameInfo> racerNameInfo;
    public Dictionary<string, SandboxV2RacerMedalInfo> racerMedalInfo;
    public Dictionary<string, string> enemyItemMap;
    public Dictionary<string, SandboxV2RacingItemInfo> racingItemInfo;
    public SandboxV2RacingConstData constData;

    [Rva(0x2577030)] public SandboxV2RacingData() { throw new NoImpl(0x2577030); }
}
