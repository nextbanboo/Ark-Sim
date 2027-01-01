using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LGlobalBuffNewWithUnitVerify : BasicLevelRune, IGlobalBuffSource
{
    public LevelData.GlobalBuffData m_globalBuffData;
    public GlobalBuff m_globalBuff;
    public bool m_switchable;

    public override RuneTarget targetMask
    {
        [Rva(0xda5d40)] get { throw new NoImpl(0xda5d40); }
    }
    public override bool switchable
    {
        [Rva(0xda5ce0)] get { throw new NoImpl(0xda5ce0); }
    }
    [Rva(0xda5c80)] public LGlobalBuffNewWithUnitVerify() { }
    [Rva(0xda53a0)] public override void OnPreprocessFinished() { throw new NoImpl(0xda53a0); }
    [Rva(0xda5870)] public override void PreprocessLevelData(LevelData levelData, MapData mapData, ref RuneLevelExtraOutput extraData) { throw new NoImpl(0xda5870); }
    [Rva(0xda5b00)] public bool UnitVerify(Unit unit, Blackboard blackboard) { if (unit is Character character) return Verify(character); if (unit is Enemy enemy) return Verify(enemy, enemy.data); return false; }
    [Rva(0xda5980)] public override void PreprocessLevelOptions(LevelData.Options options) { }
    [Rva(0xda56d0)] public override void OnRuntimeEnabledChanged() { throw new NoImpl(0xda56d0); }
    [Rva(0xda5280)] public void OnGlobalBuffInit(GlobalBuff globalBuff) { throw new NoImpl(0xda5280); }
    [Rva(0xda5320)] public void OnGlobalBuffRemoved(GlobalBuff globalBuff) { throw new NoImpl(0xda5320); }
}
