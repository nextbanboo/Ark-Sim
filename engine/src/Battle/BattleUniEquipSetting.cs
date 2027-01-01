using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleUniEquipSetting : MonoBehaviour, IEffectSource
{
    public string[] _effects;

    public string[] effects
    {
        [Rva(0x758730)] get { return _effects; }
    }
    [Rva(0x758620)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x758620); }
    [Rva(0x7586d0)] public BattleUniEquipSetting() { throw new NoImpl(0x7586d0); }
}
