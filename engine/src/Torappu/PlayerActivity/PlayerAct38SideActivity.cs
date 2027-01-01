using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct38SideActivity
    {
        public int coin;
        public List<string> favorList;
        public Dictionary<string, PlayerAct38SidePuzzle> fireworkPuzzleDict;

        [Rva(0x224e620)] public PlayerAct38SideActivity() { throw new NoImpl(0x224e620); }

        public enum PuzzleStatus
        {
            LOCKED = 0,
            UNLOCK = 1,
            COMPLETE = 2,
        }

        public partial class PlayerAct38SidePuzzle
        {
            public PuzzleStatus puzzleStatus;
            public List<FireworkData.PlateSlotData> solutionList;

            [Rva(0x224e6b0)] public PlayerAct38SidePuzzle() { throw new NoImpl(0x224e6b0); }
        }
    }
}
