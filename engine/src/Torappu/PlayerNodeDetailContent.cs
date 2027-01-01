using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerNodeDetailContent
{
    public string scene;
    public BattleShop battleShop;
    public List<string> wish;
    public List<string> battle;
    public bool hasShopBoss;

    [Rva(0x225c670)] public PlayerNodeDetailContent() { throw new NoImpl(0x225c670); }

    public partial class BattleShop
    {
        public bool hasShopBoss;
        public List<string> goods;

        [Rva(0x52acc0)] public BattleShop() { }
    }
}
