using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LInputCardDelete : BasicLevelRune
{
    [Rva(0xda7860)] public LInputCardDelete() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda78c0)] get { throw new NoImpl(0xda78c0); } }
    [Rva(0xda7560)] public override void PreprocessBattlePlayerData(Torappu.Battle.BattlePlayerData playerData) { throw new NoImpl(0xda7560); }
    [Rva(0xda7770)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda7770); }
    [Rva(0xda7800)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda7800); }
}
