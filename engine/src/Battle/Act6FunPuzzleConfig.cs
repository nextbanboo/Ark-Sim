using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Act6FunPuzzleConfig : ScriptableObject
{
    public List<LevelPuzzlePack> characterActionPacks;

    [Rva(0x61d6d0)] public Act6FunPuzzleConfig() { throw new NoImpl(0x61d6d0); }

    public partial class CharacterAction : IComparable<CharacterAction>
    {
        public float timestamp;
        public string charId;
        public PlayerOperationType op;
        public SharedConsts.Direction direction;
        public GridPosition pos;

        [Rva(0x61ede0)] public int CompareTo(CharacterAction other) { throw new NoImpl(0x61ede0); }
        [Rva(0x61ee60)] public System.Text.StringBuilder ToStringBuilder() { throw new NoImpl(0x61ee60); }
        [Rva(0x61f0c0)] public override string ToString() { throw new NoImpl(0x61f0c0); }
        [Rva(0x61f170)] public CharacterAction() { }
    }

    public partial class LevelPuzzlePack
    {
        public string levelId;
        public List<CharacterAction> characterActions;
        public List<GridActionBundle> triggerPuzzles;

        [Rva(0x62d4e0)] public LevelPuzzlePack() { throw new NoImpl(0x62d4e0); }

        public partial class GridActionBundle
        {
            public List<GridPosition> triggerGrids;
            public List<CharacterAction> characterActions;
            public string branchId;

            [Rva(0x627340)] public GridActionBundle() { throw new NoImpl(0x627340); }
        }
    }
}
