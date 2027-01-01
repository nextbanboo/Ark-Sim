using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LLevelConfigBlackboardAdd : BasicLevelRune
{
    public override Rune.RuneTarget targetMask { [Rva(0xda81d0)] get { throw new NoImpl(0xda81d0); } }
    [Rva(0xda7ef0)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda7ef0); }
    [Rva(0xda8110)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda8110); }
    [Rva(0xda8170)] public LLevelConfigBlackboardAdd() { }
}
