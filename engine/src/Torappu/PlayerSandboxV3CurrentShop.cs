using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3CurrentShop
{
    public string shopId;
    public List<Slot> slots;
    public Recruit recruit;
    public int refreshPrice;
    public Dictionary<string, int> sellPrice;
    public bool showBattleShop;

    [Rva(0x52acc0)] public PlayerSandboxV3CurrentShop() { }

    public partial class Slot
    {
        public string goodId;
        public int sortId;
        public int stock;
        public int nowPrice;
        public int oriPrice;

        [Rva(0x52acc0)] public Slot() { }
    }

    public partial class Recruit
    {
        public bool show;
        public int price;

        [Rva(0x52acc0)] public Recruit() { }
    }
}
