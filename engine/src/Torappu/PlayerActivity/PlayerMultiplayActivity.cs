using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerMultiplayActivity
    {
        public Dictionary<string, Troop> troop;
        public Dictionary<string, Stage> stages;

        [Rva(0x225bf50)] public PlayerMultiplayActivity() { throw new NoImpl(0x225bf50); }

        public partial class Troop
        {
            public int init;
            public List<PlayerSquad> squads;

            [Rva(0x2265ec0)] public Troop() { throw new NoImpl(0x2265ec0); }
        }

        public partial class Stage
        {
            public string stageId;
            public PlayerStageState state;
            public int completeTimes;

            [Rva(0x52acc0)] public Stage() { }
        }
    }
}
