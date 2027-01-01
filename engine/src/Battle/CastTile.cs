using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CastTile : Tile, IActionNodeSource
{
    public TargetOptions _targetOptions;
    public SideType _sourceSide;
    public ActionArray _actions;
    public ActionArray _actionsOnTrigger;
    public ActionArray _actionsToSlot;
    public string _castEffect;
    public string _hitEffect;
    public int _castMaxCnt;
    public Range _extraTargetRange;
    public bool _onlyCombatEnemyInExtraRange;
    public int m_maxTriggerCnt;

    public override int maxTriggerCnt
    {
        [Rva(0x9038b0)] get { return m_maxTriggerCnt; }
    }
    [Rva(0x902540)] public override void Init(TileData tileData, GridPosition pos) { throw new NoImpl(0x902540); }
    [Rva(0x902490)] public void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0x902490); }
    [Rva(0x902820)] public override void OnTrigger() { 
        base.OnTrigger();
        var guard = BattleController.instance.context.BeginChangeGard(); try { guard.tile = this; Torappu.Battle.Action.ActionUtil.RunActions(_actionsOnTrigger.Value, (Torappu.Battle.Action.ActionNode.SourceType)0, blackboard); } finally { guard.Dispose(); }
        _TryCastOnTarget(buildSlot.Lock(), true);
        if ((_targetOptions.m_targetSideMask & SideType.ENEMY) != 0) foreach (var enemy in m_enemies) _TryCastOnTarget(enemy.Lock(), false);
        _TryFindExtraTargets();
        if (!string.IsNullOrEmpty(_castEffect)) BattleController.instance.CreateEffectAtMapPos(_castEffect, mapPositionV3, null, 1f);
        BattleController.PlayAudioAtPos("ON_TILE_TRIGGER", !string.IsNullOrEmpty(_tileKey) ? _tileKey : name, worldPosition, null);
    }
    [Rva(0x903230)] public void _TryCastOnTarget(Entity target, bool isBuildSlot) { 
        if (target == null || !_targetOptions.VerifyTarget(target, false)) return;
        if (isBuildSlot) { var slot = BattleController.instance.context.BeginChangeGard(); try { slot.tile = this; slot.target = target; Torappu.Battle.Action.ActionUtil.RunActions(_actionsToSlot.Value, (Torappu.Battle.Action.ActionNode.SourceType)0, blackboard); } finally { slot.Dispose(); } }
        var guard = BattleController.instance.context.BeginChangeGard(); try { guard.tile = this; guard.target = target; Torappu.Battle.Action.ActionUtil.RunActions(_actions.Value, (Torappu.Battle.Action.ActionNode.SourceType)0, blackboard); } finally { guard.Dispose(); }
        if (!string.IsNullOrEmpty(_hitEffect)) BattleController.instance.CreateEffect(_hitEffect, target, null, 1f);
    }
    [Rva(0x903540)] public void _TryFindExtraTargets() { 
        if (_extraTargetRange == null) return;
        using (var found = _extraTargetRange.FindTargets_DISPOSE(mapPosition, _targetOptions)) for (int i = 0; i < found.Count; i++) if (_CheckExtraTarget(found[i])) _TryCastOnTarget(found[i], false);
    }
    [Rva(0x902e40)] public bool _CheckExtraTarget(Entity candidate) { 
        if (candidate == null) return false;
        if (candidate is Enemy enemy) { foreach (var ptr in m_enemies) if (ptr.Lock() == enemy) return false; return !_onlyCombatEnemyInExtraRange || enemy.isInCombat; }
        return candidate is Character && candidate != buildSlot.Lock();
    }
    [Rva(0x902d30)] public override void PreloadAssets() { throw new NoImpl(0x902d30); }
    [Rva(0x903770)] public CastTile() { _actions = new ActionArray(); _actionsOnTrigger = new ActionArray(); _actionsToSlot = new ActionArray(); _castMaxCnt = -1; _onlyCombatEnemyInExtraRange = true; m_maxTriggerCnt = -1; }
}
