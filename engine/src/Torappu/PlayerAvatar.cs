using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerAvatar
{
    public ListDict<string, PlayerAvatarBlock> playerAvatarIcons;

    [Rva(0x2251030)] public PlayerAvatar() { throw new NoImpl(0x2251030); }
}
