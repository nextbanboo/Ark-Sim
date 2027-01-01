using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LGlobalBuffAddWithHigherPriority : BasicLevelRune
{
    [Rva(0xda4be0)] public LGlobalBuffAddWithHigherPriority() { }
    public override int priorityQueue { [Rva(0xda4c40)] get { throw new NoImpl(0xda4c40); } }
    public override Rune.RuneTarget targetMask { [Rva(0xda4ca0)] get { throw new NoImpl(0xda4ca0); } }
    [Rva(0xda4a10)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda4a10); }
    [Rva(0xda4b80)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda4b80); }
}
