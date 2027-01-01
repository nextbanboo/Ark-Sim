using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerPushFlags
{
    public bool hasGifts;
    public bool hasFriendRequest;
    public bool hasClues;
    public bool hasFreeLevelGP;
    public long status;

    [Rva(0x52acc0)] public PlayerPushFlags() { }
}
