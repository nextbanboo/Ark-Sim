using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LEnemyTauntLevelPow : BasicLevelRune
{
    [Rva(0xda43e0)] public LEnemyTauntLevelPow() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda4440)] get { throw new NoImpl(0xda4440); } }
    [Rva(0xda4320)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda4320); }
    [Rva(0xda4290)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda4290); }
}
