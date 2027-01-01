using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerMiniStoryActivity
    {
        public int coin;
        public List<string> favorList;

        [Rva(0x225baf0)] public PlayerMiniStoryActivity() { throw new NoImpl(0x225baf0); }
    }
}
