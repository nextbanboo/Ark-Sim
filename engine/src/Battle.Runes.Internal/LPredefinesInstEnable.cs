using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LPredefinesInstEnable : BasicLevelRune
{
    [Rva(0xda9210)] public LPredefinesInstEnable() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda9270)] get { throw new NoImpl(0xda9270); } }
    [Rva(0xda8f30)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda8f30); }
    [Rva(0xda91b0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda91b0); }
}
