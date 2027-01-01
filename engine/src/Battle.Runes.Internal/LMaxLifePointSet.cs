using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LMaxLifePointSet : BasicLevelRune
{
    [Rva(0xda8ad0)] public LMaxLifePointSet() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda8b30)] get { throw new NoImpl(0xda8b30); } }
    [Rva(0xda8a10)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda8a10); }
    [Rva(0xda8980)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda8980); }
}
