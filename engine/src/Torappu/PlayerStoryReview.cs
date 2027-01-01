using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerStoryReview
{
    public Dictionary<string, PlayerStoryReviewUnlockInfo> groups;
    public Dictionary<string, int> tags;

    [Rva(0x52acc0)] public PlayerStoryReview() { }
}
