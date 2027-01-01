using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerRoguelikeActivity
    {
        public int buffToken;
        public MileStone milestone;
        public GameStatus game;

        [Rva(0x225d180)] public PlayerRoguelikeActivity() { throw new NoImpl(0x225d180); }

        public partial class MileStone
        {
            public int token;
            public Dictionary<string, long> rewards;

            [Rva(0x224abe0)] public MileStone() { throw new NoImpl(0x224abe0); }
        }

        public partial class GameStatus
        {
            public long lastTs;

            [Rva(0x2249d10)] public GameStatus() { throw new NoImpl(0x2249d10); }
        }
    }
}
