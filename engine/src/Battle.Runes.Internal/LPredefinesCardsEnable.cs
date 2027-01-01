using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LPredefinesCardsEnable : BasicLevelRune
{
    [Rva(0xda8e70)] public LPredefinesCardsEnable() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda8ed0)] get { throw new NoImpl(0xda8ed0); } }
    [Rva(0xda8b90)] public override void PreprocessBattlePlayerData(Torappu.Battle.BattlePlayerData playerData) { throw new NoImpl(0xda8b90); }
    [Rva(0xda8d80)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda8d80); }
    [Rva(0xda8e10)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda8e10); }
}
