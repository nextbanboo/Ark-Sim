using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerMedalBoard
{
    public NameCardMedalType type;
    public string customIndex;
    public string templateGroupId;

    [Rva(0x52acc0)] public PlayerMedalBoard() { }
}
