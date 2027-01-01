using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerYear5GeneralActivity
    {
        public int unconfirmedPoints;
        public int nextRewardIndex;
        public int coin;
        public List<string> favorList;

        [Rva(0x2261010)] public PlayerYear5GeneralActivity() { throw new NoImpl(0x2261010); }
    }
}
