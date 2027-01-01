using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct45SideActivity
    {
        public int coin;
        public List<string> favorList;
        public bool platformUnlock;
        public Dictionary<string, State> charState;
        public Dictionary<string, State> mailState;

        [Rva(0x224ebd0)] public PlayerAct45SideActivity() { throw new NoImpl(0x224ebd0); }

        public enum State
        {
            LOCKED = 0,
            UNLOCK = 1,
            ACCEPTED = 2,
        }
    }
}
