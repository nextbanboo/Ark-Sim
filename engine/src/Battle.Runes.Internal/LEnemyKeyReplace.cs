using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LEnemyKeyReplace : BasicLevelRune
{
    [Rva(0xda41d0)] public LEnemyKeyReplace() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda4230)] get { throw new NoImpl(0xda4230); } }
    [Rva(0xda3ea0)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda3ea0); }
    [Rva(0xda4170)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda4170); }
}
