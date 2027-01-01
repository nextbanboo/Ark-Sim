using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LAssignGlobalBlackboardString : BasicLevelRune
{
    [Rva(0xda3350)] public LAssignGlobalBlackboardString() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda33d0)] get { throw new NoImpl(0xda33d0); } }
    [Rva(0xda3070)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda3070); }
    [Rva(0xda3260)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda3260); }
}
