using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LPredefinesSkillReplace : BasicLevelRune
{
    [Rva(0xda9a40)] public LPredefinesSkillReplace() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda9aa0)] get { throw new NoImpl(0xda9aa0); } }
    [Rva(0xda92d0)] public override void PreprocessBattlePlayerData(Torappu.Battle.BattlePlayerData playerData) { throw new NoImpl(0xda92d0); }
    [Rva(0xda96a0)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda96a0); }
    [Rva(0xda99e0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda99e0); }
}
