using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2ChallengeModeData
{
    public SandboxV2ChallengeConst challengeConst;
    public Dictionary<string, SandboxV2ChallengeModeUnlockData> challengeModeUnlockData;
    public Dictionary<string, SandboxV2ChallengeModeRewardData> challengeModeRewardData;
    public List<SandboxV2ChallengeModeDifficultyData> challengeModeDifficultyData;

    [Rva(0x25750b0)] public SandboxV2ChallengeModeData() { throw new NoImpl(0x25750b0); }
}
