using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LInsertTokenCardRune : BasicLevelRune
{
    public override Rune.RuneTarget targetMask { [Rva(0xda7e90)] get { throw new NoImpl(0xda7e90); } }
    [Rva(0xda7e30)] public LInsertTokenCardRune() { }
    [Rva(0xda7920)] public override void PreprocessBattlePlayerData(Torappu.Battle.BattlePlayerData playerData) { throw new NoImpl(0xda7920); }
    [Rva(0xda7bc0)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda7bc0); }
    [Rva(0xda7c50)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda7c50); }
}
