using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class LegacyInLevelRuneData
{
    public LevelData.Difficulty difficultyMask;
    public static List<List<string>> SIX_STAR_RUNE_NAMES;
    public string key;
    public ProfessionCategory professionMask;
    public BuildableType buildableMask;
    public Blackboard blackboard;

    [Rva(0x2567470)] public bool CheckValidForDifficulty(LevelData.Difficulty difficulty) { throw new NoImpl(0x2567470); }
    [Rva(0x2567650)] public LegacyInLevelRuneData() { throw new NoImpl(0x2567650); }
    static LegacyInLevelRuneData() { } // .cctor 0x2567480: static data is imported from original memory
}
