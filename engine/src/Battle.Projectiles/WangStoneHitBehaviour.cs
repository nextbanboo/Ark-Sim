using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class WangStoneHitBehaviour : SelectorHitBehaviour
{
    public const string IS_ROW_BB = "is_row";
    public const string IS_COL_BB = "is_col";
    public TargetSelector _explodeSelector;
    public TargetSelector _extraExplodeSelector;
    public TargetSelector _combineExplodeSelector;
    public string _triggeredEffect;
    public bool _checkTargetRootTile;
    public bool m_isTriggered;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_triggeredEffectPtr;
    public WangStoneTriggerManager m_stoneManager;
    public WangStoneTriggerManager.StoneType m_stoneType;
    public string m_triggeredEffectKey;
    public TargetSelector m_selectorToUse;
    public ObjectPtr<Entity> m_triggerTargetPtr;

    public WangStoneTriggerManager stoneManager
    {
        [Rva(0xe2ec00)] get { if (m_stoneManager == null) m_stoneManager = BattleController.instance.GetEnvSystemManager<WangStoneTriggerManager>(); return m_stoneManager; }
    }
    public override bool checkHitWhenTick
    {
        [Rva(0xe2ea90)] get { return m_isTriggered && base.checkHitWhenTick; }
    }
    public TargetSelector explodeSelector
    {
        [Rva(0xe2eb00)] get { if (m_selectorToUse == null) m_selectorToUse = _explodeSelector == null ? selector : _explodeSelector; return m_selectorToUse; }
    }
    [Rva(0xe2def0)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start, target, projectile);
        m_isTriggered = false;
        m_stoneType = (WangStoneTriggerManager.StoneType)((projectile.ability?.owner as Character)?.data.mainSkillIndex).Value;
        if (_explodeSelector != null) { _explodeSelector.SetData(projectile.blackboard); _explodeSelector.Reset(source, projectile.ability, null); }
        if (_extraExplodeSelector != null) { _extraExplodeSelector.SetData(projectile.blackboard); _extraExplodeSelector.Reset(source, projectile.ability, null); }
        if (_combineExplodeSelector != null) { _combineExplodeSelector.SetData(projectile.blackboard); _combineExplodeSelector.Reset(source, projectile.ability, null); }
        m_triggeredEffectKey = _triggeredEffect;
        if (projectile.effectReplacePairs != null)
            foreach (var pair in projectile.effectReplacePairs)
                if (pair.fromEffect == _triggeredEffect)
                    m_triggeredEffectKey = pair.toEffect; }
    [Rva(0xe2e8e0)] public void RefreshExplodeSelector(bool isRow, bool isCol) { m_selectorToUse = isRow ? isCol ? _combineExplodeSelector : _explodeSelector : _extraExplodeSelector; }
    [Rva(0xe2e9a0)] public void SetStoneTriggered() { if (!m_isTriggered) m_isTriggered = true; }
    [Rva(0xe2e770)] public void PlayStoneTriggeredEffect() { if (!m_triggeredEffectPtr.isValid && !string.IsNullOrEmpty(m_triggeredEffectKey)) m_triggeredEffectPtr = BattleController.instance.CreateEffect(m_triggeredEffectKey, projectile, projectile.source, 1f); }
    [Rva(0xe2d300)] public override void DoOnTimerUpdated() { if (limitedTimeUsedUp || !checkHitWhenTick || selector == null)
            return;
        using var list = selector.FindTargets_DISPOSE(projectile.mapPosition);
        if (list == null || list.Count == 0)
            return;
        Entity hit = null;
        if (!_checkTargetRootTile)
            hit = list[0];
        else
        {
            if (!Map.instance.TryGetTile(projectile.gridPosition, out var tile))
                return;
            foreach (var e in list)
                if (e != null && e.rootTile != null && e.rootTile == tile)
                {
                    hit = e;
                    break;
                }
            if (hit is null)
                return;
        }
        m_triggerTargetPtr = hit;
        m_currentHitTimes++;
        projectile.Trigger(); }
    [Rva(0xe2d8d0)] public override void DoSelectTargetToHit(Vector2 inputPos) { if(m_effectsWhenSelectPredict<=0f){if(m_effectsWhenSelect!=null && m_effectsWhenSelect.Count>0)_PlayEffectsWhenSelect();}else m_effectsWhenSelectPredictPlayed=false;
if(_playAudioWhenSelect)projectile.PlayBehaviourAudio(projectile.worldPosition);
if(m_selectorToUse==null)m_selectorToUse=_explodeSelector==null?selector:_explodeSelector;
using(var found=m_selectorToUse.FindTargets_DISPOSE(inputPos)){
if(m_triggerTargetPtr!=(Entity)null && m_triggerTargetPtr.Lock().alive && !found.Contains(m_triggerTargetPtr.Lock())){if(CollectionExtensions.SafeCount(found)>=1)found.RemoveAt(found.Count-1);found.Add(m_triggerTargetPtr.Lock());}
for(int i=0;i<found.Count;i++)DealHitTarget(found[i],false);} }
    [Rva(0xe2e3a0)] public override void OnProjectileStop() { base.OnProjectileStop(); var manager = stoneManager; if (manager is not null) manager.ClearMark(m_stoneType, projectile.gridPosition); if (m_triggeredEffectPtr.isValid) { m_triggeredEffectPtr.Lock().FinishMe(false); m_triggeredEffectPtr = (Torappu.Battle.Effects.Effect)null; } }
    [Rva(0xe2e5c0)] public override void OnProjectileTrigger() { if (isStopped) return; if (projectile.blackboard.TryGetBool(IS_ROW_BB, out bool row) && projectile.blackboard.TryGetBool(IS_COL_BB, out bool col)) m_selectorToUse = row && col ? _combineExplodeSelector : col ? _extraExplodeSelector : _explodeSelector; DoSelectTargetToHit(projectile.mapPosition); }
    [Rva(0xe2ddd0)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xe2ddd0); }
    [Rva(0xe2ea20)] public WangStoneHitBehaviour() { throw new NoImpl(0xe2ea20); }
}
