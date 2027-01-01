using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class RangeSelector : TargetSelector
{
    public Range m_range;
    public TargetOptions m_targetOptions;
    public List<int> m_ExtraLogIds;

    public abstract SideType targetSide { get; }
    public abstract MotionMask targetMotion { get; }
    public abstract EntityCategory targetCategory { get; }
    public abstract bool ignoreTargetFree { get; }
    public virtual bool ignoreAllyTargetFree
    {
        [Rva(0xa92770)] get { return false; }
    }
    public virtual bool ignoreHealFree
    {
        [Rva(0xa908f0)] get { return false; }
    }
    public virtual bool ignoreMotionMode
    {
        [Rva(0xa927d0)] get { return false; }
    }
    public virtual bool onlyIgnoreSomeOfTargetFreeCase
    {
        [Rva(0xa92830)] get { return false; }
    }
    public virtual AbnormalFlag abnormalFlag
    {
        [Rva(0xa925f0)] get { return AbnormalFlag.E_NUM; }
    }
    public virtual AbnormalCombo abnormalCombo
    {
        [Rva(0xa92590)] get { return AbnormalCombo.E_NUM; }
    }
    public virtual ProfessionCategory professionMask
    {
        [Rva(0xa90950)] get { return ProfessionCategory.NONE; }
    }
    public virtual bool excludeSomeAbnormalFlags
    {
        [Rva(0xa92710)] get { return false; }
    }
    public virtual AbnormalFlag excludeAbnormalFlag
    {
        [Rva(0xa926b0)] get { return AbnormalFlag.E_NUM; }
    }
    public virtual bool checkUnitType
    {
        [Rva(0xa92650)] get { return false; }
    }
    public virtual UnitTypeMask unitTypeMask
    {
        [Rva(0xa92aa0)] get { return UnitTypeMask.NONE; }
    }
    public TargetOptions targetOptions
    {
        [Rva(0xa929c0)] get { return m_targetOptions; }
    }
    public Range range
    {
        [Rva(0xa92890)] get { return m_range; }
    }
    public override ActionPurposeMask sourcePurposeMask
    {
        [Rva(0xa928f0)] get { return m_targetOptions.purposeMask; }
    }
    [Rva(0xa918b0)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { throw new NoImpl(0xa918b0); }
    [Rva(0xa917b0)] public override void OnAbilityExtendUpdated(FP extend) { m_range.UpdateExtend(extend);owner.OnAttackRangeChanged(); }
    [Rva(0xa91090)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var range=m_range;var opt=m_targetOptions;var targets=range.FindTargets_DISPOSE(pos,opt,m_validateTargetFunc??=ValidateTarget);var ctl=BattleController.instance;ctl.logger.LogExtraBattleInfoMaxCount(ExtraLogType.SELECTOR,m_ExtraLogIds,targets?.Count??0);bool multilayer=ctl.gameMode.isMultiLayerMap;if(multilayer)ctl.context.m_source.Push(owner);OnPostFilter(targets);if(multilayer)ctl.context.m_source.Pop();return targets; }
    [Rva(0xa914c0)] public override List<Tile> FindTiles(Vector2 pos) { var tiles=m_range.FindTiles(pos,m_validateTileFunc??=ValidateTile);bool multi=BattleController.instance.gameMode.isMultiLayerMap;if(multi){BattleController.instance.context.m_source.Push(owner);_PostFilterViaGameMode(pos,tiles);}OnPostFilter(tiles);if(multi)BattleController.instance.context.m_source.Pop();return tiles; }
    [Rva(0xa922a0)] public void _PostFilterViaGameMode(Vector2 pos, List<Tile> candidates) { throw new NoImpl(0xa922a0); }
    [Rva(0xa90fe0)] public override bool CheckTargetIn(ILocatable target) { return m_range.CheckTargetIn(target); }
    [Rva(0xa90f30)] public override bool CheckTargetInOriginRange(ILocatable target) { return m_range.CheckTargetInOriginRange(target); }
    [Rva(0xa92150)] public override bool VerifyTarget(List<Entity> candidates) { throw new NoImpl(0xa92150); }
    public abstract void OnPostFilter(List<Entity> candidates);
    public abstract void OnPostFilter(List<Tile> candidates);
    [Rva(0xa90eb0)] public virtual void Awake() { m_range=GetComponent<Range>(); }
    [Rva(0xa92490)] public RangeSelector() { throw new NoImpl(0xa92490); }
}
