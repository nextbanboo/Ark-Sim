using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCrossAppShare
{
    public Dictionary<string, ShareMissionData> shareMissions;

    [Rva(0x22547c0)] public PlayerCrossAppShare() { throw new NoImpl(0x22547c0); }

    public partial class ShareMissionData
    {
        public int counter;

        [Rva(0x52acc0)] public ShareMissionData() { }
    }
}
