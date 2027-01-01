using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LMaxLifePointAdd : BasicLevelRune
{
    [Rva(0xda88c0)] public LMaxLifePointAdd() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda8920)] get { throw new NoImpl(0xda8920); } }
    [Rva(0xda8800)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda8800); }
    [Rva(0xda8770)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda8770); }
}
