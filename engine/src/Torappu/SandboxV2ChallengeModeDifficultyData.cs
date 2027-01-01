using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2ChallengeModeDifficultyData
{
    public int challengeDay;
    public string diffDesc;

    [Rva(0x52acc0)] public SandboxV2ChallengeModeDifficultyData() { }
}
