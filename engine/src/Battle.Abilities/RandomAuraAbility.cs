using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class RandomAuraAbility : AuraAbility
{
    public int _maxNum;
    public int m_affectTargetNum;
    public List<KeyValuePair<ObjectPtr<Entity>, TargetMeta>> m_pendingTargets;
    public bool m_waitForFirstBatch;
    public bool m_isDuringFirstBatch;
    public CoroutineId m_coroutine;

    [Rva(0xfe5560)] public override void OnAttached() { base.OnAttached(); m_affectTargetNum=0; m_waitForFirstBatch=true; m_isDuringFirstBatch=true; }
    [Rva(0xfe55d0)] public override void OnDetached() { throw new NoImpl(0xfe55d0); }
    [Rva(0xfe5190)] public override bool DealTargetTouched(Entity target, TargetMeta meta) { if(_selfOption==SelfOption.INCLUDE && target==owner){if(m_targetMap.ContainsKey(target) || !base.DealTargetTouched(target,meta)) return false; m_targetMap[target]=meta; return false;} if(m_affectTargetNum>=_maxNum)return false; if(m_isDuringFirstBatch){m_pendingTargets.Add(new KeyValuePair<ObjectPtr<Entity>,TargetMeta>(target,meta));if(!m_waitForFirstBatch)return false;m_waitForFirstBatch=false;m_coroutine=AsyncUtil.InvokeNextFixedFrame(this,new System.Action(_DealWithPendingTask));return false;}if(!base.DealTargetTouched(target,meta))return false;++m_affectTargetNum;return true; }
    [Rva(0xfe56e0)] public void _DealWithPendingTask() { throw new NoImpl(0xfe56e0); }
    [Rva(0xfe5bd0)] public RandomAuraAbility() { throw new NoImpl(0xfe5bd0); }
}
