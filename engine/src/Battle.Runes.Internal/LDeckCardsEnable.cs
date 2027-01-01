using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LDeckCardsEnable : BasicLevelRune
{
    [Rva(0xda3b90)] public LDeckCardsEnable() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda3bf0)] get { throw new NoImpl(0xda3bf0); } }
    [Rva(0xda3860)] public override void PreprocessBattlePlayerData(Torappu.Battle.BattlePlayerData playerData) { throw new NoImpl(0xda3860); }
    [Rva(0xda3a40)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda3a40); }
    [Rva(0xda3ad0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda3ad0); }
}
