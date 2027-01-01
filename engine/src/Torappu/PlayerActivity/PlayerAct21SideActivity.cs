using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct21SideActivity
    {
        public bool isOpen;
        public int coin;
        public List<string> favorList;

        [Rva(0x224d9f0)] public PlayerAct21SideActivity() { throw new NoImpl(0x224d9f0); }
    }
}
