using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerNameCardStyle
{
    public List<string> componentOrder;
    public PlayerNameCardSkin skin;
    public PlayerNameCardMisc misc;

    [Rva(0x225c420)] public PlayerNameCardStyle() { throw new NoImpl(0x225c420); }
}
