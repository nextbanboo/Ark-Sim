using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle;

public partial class ManualTriggerRebornTalent : RebornTalent
{
    [Rva(0x9feba0)] public override bool CheckReborn(out Unit.RebornData respawnData) { respawnData = default; return false; }
    [Rva(0x9fe9d0)] public bool CanBeManualTriggered(out Unit.RebornData respawnData)
    {
        if (m_respawnCnt >= m_maxRespawnCnt && m_maxRespawnCnt >= 0) { respawnData = default; return false; }
        m_respawnCnt++;
        owner.respawnCnt = owner.respawnCnt + 1;
        respawnData = CollectionExtensions.SafeCount(m_respawnDataList) < m_respawnCnt ? m_defaultRespawnData : m_respawnDataList[m_respawnCnt - 1];
        return true;
    }
    [Rva(0x9fee00)] public ManualTriggerRebornTalent() { throw new NoImpl(0x9fee00); }
}
