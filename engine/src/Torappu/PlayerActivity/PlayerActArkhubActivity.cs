using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerActArkhubActivity
    {
        public int coin;
        public string secretary;
        public string secretarySkinId;
        public bool secretarySkinSp;
        public long protectTs;
        public List<PlayerSquad> squads;
        public bool globalBan;
        public Scene scene;

        [Rva(0x224f2c0)] public PlayerActArkhubActivity() { throw new NoImpl(0x224f2c0); }

        public partial class Scene
        {
            public List<string> lastMate;

            [Rva(0x52acc0)] public Scene() { }
        }
    }
}
