using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LGlobalEnvSystem : BasicLevelRune
{
    public Torappu.GlobalEnvSystemData m_envSystemData;
    public override Rune.RuneTarget targetMask { [Rva(0xda6b10)] get { throw new NoImpl(0xda6b10); } }
    public override bool switchable { [Rva(0xda6ab0)] get { throw new NoImpl(0xda6ab0); } }
    [Rva(0xda65f0)] public override void OnPreprocessFinished() { throw new NoImpl(0xda65f0); }
    [Rva(0xda68e0)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda68e0); }
    [Rva(0xda69f0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda69f0); }
    [Rva(0xda6790)] public override void OnRuntimeEnabledChanged() { throw new NoImpl(0xda6790); }
    [Rva(0xda6a50)] public LGlobalEnvSystem() { }
}
