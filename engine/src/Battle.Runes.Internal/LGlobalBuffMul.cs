using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LGlobalBuffMul : BasicLevelRune
{
    [Rva(0xda5160)] public LGlobalBuffMul() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda5220)] get { throw new NoImpl(0xda5220); } }
    public override int priorityQueue { [Rva(0xda51c0)] get { throw new NoImpl(0xda51c0); } }
    [Rva(0xda4f90)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda4f90); }
    [Rva(0xda5100)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda5100); }
}
