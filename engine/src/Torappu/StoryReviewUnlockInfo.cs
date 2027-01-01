using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class StoryReviewUnlockInfo
{
    public string id;
    public long uts;
    public int rc;

    [Rva(0x52acc0)] public StoryReviewUnlockInfo() { }
}
