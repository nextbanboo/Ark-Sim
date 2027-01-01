using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LGlobalBuffNew : BasicLevelRune
{
    public Torappu.LevelData.GlobalBuffData m_globalBuffData;
    public Torappu.Battle.GlobalBuff m_globalBuff;
    public bool m_switchable;
    [Rva(0xda64d0)] public LGlobalBuffNew() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda6590)] get { throw new NoImpl(0xda6590); } }
    [Rva(0xda5ec0)] public override void OnPreprocessFinished() { throw new NoImpl(0xda5ec0); }
    [Rva(0xda6360)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda6360); }
    [Rva(0xda6470)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda6470); }
    public override bool switchable { [Rva(0xda6530)] get { throw new NoImpl(0xda6530); } }
    [Rva(0xda61c0)] public override void OnRuntimeEnabledChanged() { throw new NoImpl(0xda61c0); }
    [Rva(0xda5da0)] public void OnGlobalBuffInit(Torappu.Battle.GlobalBuff globalBuff) { throw new NoImpl(0xda5da0); }
    [Rva(0xda5e40)] public void OnGlobalBuffRemoved(Torappu.Battle.GlobalBuff globalBuff) { throw new NoImpl(0xda5e40); }
}
