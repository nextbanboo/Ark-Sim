using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerStoryReviewUnlockInfo
{
    public long rts;
    public List<StoryReviewUnlockInfo> stories;
    public List<string> trailRewards;

    [Rva(0x52acc0)] public PlayerStoryReviewUnlockInfo() { }
}
