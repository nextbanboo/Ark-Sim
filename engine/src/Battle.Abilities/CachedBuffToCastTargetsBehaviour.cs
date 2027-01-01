using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class CachedBuffToCastTargetsBehaviour : AbilityStandard.Behaviour, IBuffSource
{
    public AbilityStandard.Event _updateEvent;
    public BuffData[] _buffs;
    public bool _notCacheTime;
    public float _maxCacheTime;
    public ListDict<ObjectPtr<Entity>, List<uint>> m_cachedTargets;
    public FP m_elapsedTime;
    public bool m_timing;
    public HashSet<Entity> m_currentTargets;

    [Rva(0x1069bb0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1069bb0); }
    [Rva(0x1069dc0)] public void UpdateBuffs() { throw new NoImpl(0x1069dc0); }
    [Rva(0x1069c40)] public override void OnEvent(AbilityStandard.Event ev) { if(ev==_updateEvent)_OnUpdateEvent();if((int)ev==1)_RemoveAllBuffsAndClear(); }
    [Rva(0x1069cd0)] public override void OnTick(FP deltaTime) { if(!_notCacheTime && m_timing){m_elapsedTime+=deltaTime;if(m_elapsedTime>=(FP)_maxCacheTime){_RemoveAllBuffsAndClear();m_timing=false;}} }
    [Rva(0x106a070)] public void _OnUpdateEvent() { m_elapsedTime=FP.Zero;m_timing=!_notCacheTime;m_currentTargets.Clear();for(int i=0;i<(castTargets?.Count??0);i++){var e=castTargets[i].Lock();if(BattleUtil.ValidAndAlive(castTargets[i]))m_currentTargets.Add(e);}for(int i=m_cachedTargets.Count-1;i>=0;i--){var p=m_cachedTargets[i];var e=p.Key.Lock();if(!m_currentTargets.Contains(e)){_RemoveBuffsFromTarget(p.Key,p.Value);m_cachedTargets.RemoveAt(i);}}foreach(var e in m_currentTargets){ObjectPtr<Entity> p=e;if(BattleUtil.ValidAndAlive(p) && !m_cachedTargets.ContainsKey(p))_AddBuffsToTarget(e,p);}m_currentTargets.Clear(); }
    [Rva(0x1069e20)] public void _AddBuffsToTarget(Entity target, ObjectPtr<Entity> targetPtr) { var ids=new List<uint>();for(int i=0;i<_buffs.Length;i++){var b=target.AddBuff(_buffs[i],owner,ability,ability.blackboard,null,null,null);if(b!=null)ids.Add(b.instanceUid);}m_cachedTargets[targetPtr]=ids; }
    [Rva(0x106a7f0)] public void _RemoveBuffsFromTarget(ObjectPtr<Entity> targetPtr, List<uint> buffUids) { var e=targetPtr.Lock();if(e!=null)e.RemoveBuffs(buffUids);buffUids.Clear(); }
    [Rva(0x106a5a0)] public void _RemoveAllBuffsAndClear() { for(int i=0;i<m_cachedTargets.Count;i++){var pair=m_cachedTargets[i];_RemoveBuffsFromTarget(pair.Key,pair.Value);}m_cachedTargets.Clear(); }
    [Rva(0x106a900)] public CachedBuffToCastTargetsBehaviour() { throw new NoImpl(0x106a900); }
}
