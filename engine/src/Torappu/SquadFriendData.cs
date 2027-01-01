using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SquadFriendData : FriendCommonData
{
    public SharedCharData assistChar;
    public int assistSlotIndex;

    [Rva(0x2263f30)] public SquadFriendData() { throw new NoImpl(0x2263f30); }
}
