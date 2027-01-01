using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DynamicBuffTileFixed : DynamicBuffTile
{
    [Rva(0x905990)] public override bool SwitchMode(int modeIndex) { if(_modeIndex==modeIndex)return false;_modeIndex=modeIndex;var c=GetCharacter();if(c!=null&&_targetOptions.VerifyTarget(c,false))_ApplyDynamicBuffs(c,m_charDynamicBuffUids);if(_applyToEnemyWhenSwitchMode){foreach(var e in m_enemies){var t=e.Lock();if(t!=null&&_targetOptions.VerifyTarget(t,false))_ApplyDynamicBuffs(t,EnsureEnemyBuffList(t,m_enemyDynamicBuffUids));}}_UpdateEffects();OnSwitchMode(modeIndex);return true; }
    [Rva(0x905ce0)] public DynamicBuffTileFixed() { throw new NoImpl(0x905ce0); }
}
