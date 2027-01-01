using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class WangVisualStoneMarkAbility : ProjectileToTileWithExtraActionsAbility
{
    public ActionArray _actionsOnMarkFailed;
    public WangStoneTriggerManager m_stoneManager;
    public int m_stoneCnt;
    public int m_maxStoneCnt;
    public WangStoneTriggerManager.StoneType m_stoneType;

    [Rva(0x10619c0)] public override void OnAttached() {
        base.OnAttached();
        var character = owner as Character;
        m_stoneManager = BattleController.instance.GetEnvSystemManager<WangStoneTriggerManager>();
        m_maxStoneCnt = blackboard.GetIntOrDefault("max_cnt", 1, true);
        m_stoneType = (WangStoneTriggerManager.StoneType)character.data.mainSkillIndex;
    }
    [Rva(0x1061b70)] public override void OnDetached() { foreach(var p in projectiles)if(p.isValid){m_stoneManager.ClearMark(m_stoneType,p.Lock().gridPosition);p.Lock().Interrupt();}projectiles.Clear();m_stoneManager=null;base.OnDetached(); }
    [Rva(0x1061e70)] public void RemoveStoneMark(GridPosition pos, bool isOverlapped) { foreach (var ptr in projectiles.FindAll(p => p.isValid && p.Lock().gridPosition == pos))
        {
            ptr.Lock().Interrupt();
            projectiles.Remove(ptr);
        }
        if (isOverlapped)
            RunFailedActions(); }
    [Rva(0x1062140)] public void RunFailedActions() { if (owner == null) return; var guard = BattleController.instance.context.BeginChangeGard(); try { guard.ability = this; guard.target = owner; guard.source = owner; Torappu.Battle.Action.ActionUtil.RunActions(_actionsOnMarkFailed.Value, (Torappu.Battle.Action.ActionNode.SourceType)2, blackboard); } finally { guard.Dispose(); } }
    [Rva(0x1061e00)] public override bool OnSpellStart() { m_stoneCnt = 0; return base.OnSpellStart(); }
    [Rva(0x10617d0)] public override bool DoOnHasNoTarget(IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { throw new NoImpl(0x10617d0); }
    [Rva(0x1061480)] public override void CreateProjectileOnTile(Tile tile) { if (m_stoneManager == null || !m_stoneManager.TryMarkVisualStone(m_stoneType, tile.gridPosition, this))
        {
            RunFailedActions();
            return;
        }
        m_stoneCnt++;
        var projectile = BattleController.instance.CreateProjectile(GetProjectileKey(), owner, owner.GetMountPoint(mountPointType), tile, this, out var fake);
        projectiles.Add(projectile);
        if (fake != null)
            projectiles.Add(fake);
        m_stoneManager.AddMarkProjectile(m_stoneType, tile.gridPosition, projectile, fake); }
    [Rva(0x1061950)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0x10618b0)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0x10618b0); }
    [Rva(0x1062350)] public WangVisualStoneMarkAbility() { throw new NoImpl(0x1062350); }
}
