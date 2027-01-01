using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerInviteData
{
    public bool closeAccept;
    public bool newInvite;
    public List<PlayerInviteInfo> inviteList;

    [Rva(0x52acc0)] public PlayerInviteData() { }
}
