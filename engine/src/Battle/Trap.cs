using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Trap : Token
{
    public bool _withdrawable;
    public bool _ignoreParentWithdrawable;
    public float _blockRadiusSquare;
    public string[] _filterTag;
    public bool _hideSpBarWhenEmpty;
    public bool _hideSpBarWhenFull;
    public bool _hideSpBarWhenSkill;
    public bool _hideSpBarWhenNotHaveSkill;
    public bool _syncSpViaTiles;
    public bool _disableUIHub;
    public bool _disableUIHubExceptCustom;
    public string _hitRangeId;
    public bool _alwaysBlockFreeOptimize;
    public bool _customInitHpRatio;
    public float _initHpRatio;
    public bool _customRecycleDelay;
    public float _overrideRecycleDelay;
    public List<GridPosition> m_hitRangeGrids;
    public SideType m_sideType;
    public bool m_dynamicallyDisableUIHub;
    public ListSet<Entity> m_syncSpList;

    public bool isGiantTrap
    {
        [Rva(0xb35de0)] get { throw new NoImpl(0xb35de0); }
    }
    public bool syncSpViaTiles
    {
        [Rva(0xb35f80)] get { return _syncSpViaTiles; }
    }
    public bool hideSpBarWhenEmpty
    {
        [Rva(0xb356f0)] get { return _hideSpBarWhenEmpty; }
    }
    public bool hideSpBarWhenFull
    {
        [Rva(0xb35750)] get { return _hideSpBarWhenFull; }
    }
    public bool hideSpBarWhenSkill
    {
        [Rva(0xb35810)] get { return _hideSpBarWhenSkill; }
    }
    public bool hideSpBarWhenNotHaveSkill
    {
        [Rva(0xb357b0)] get { return _hideSpBarWhenNotHaveSkill; }
    }
    public override string hitRangeId
    {
        [Rva(0xb35870)] get { return _hitRangeId; }
    }
    public override bool alwaysBlockFree
    {
        [Rva(0xb35430)] get { return _alwaysBlockFreeOptimize; }
    }
    public override FP initHp
    {
        [Rva(0xb35c10)] get { var full=attributes.GetValue(AttributeType.MAX_HP);if(!_customInitHpRatio)return full;var hp=full*(FP)_initHpRatio;if(hp>full)hp=full;return hp<(FP)1?(FP)1:hp; }
    }
    public override float delayToRecycle
    {
        [Rva(0xb354f0)] get { return _customRecycleDelay?_overrideRecycleDelay:m_delayToRecycle; }
    }
    public override SideType initSideType
    {
        [Rva(0xb35d40)] get { return m_sideType!=SideType.NONE?m_sideType:_sideType; }
    }
    public bool disableUIHub
    {
        [Rva(0xb355d0)] get { throw new NoImpl(0xb355d0); }
    }
    public bool disableUIHubExceptCustom
    {
        [Rva(0xb35570)] get { return _disableUIHubExceptCustom; }
    }
    public override bool showShield
    {
        [Rva(0xb35ec0)] get { return false; }
    }
    public bool fogHideUIFlag { get; set; }
    public override bool withdrawable
    {
        [Rva(0xb35fe0)] get { throw new NoImpl(0xb35fe0); }
    }
    public override float blockRadiusSquare
    {
        [Rva(0xb229d0)] get { return _blockRadiusSquare; }
    }
    public override string startEffect
    {
        [Rva(0xb35f20)] get { return _startEffect; }
    }
    public override string deadEffect
    {
        [Rva(0xb35490)] get { return _deadEffect; }
    }
    public override Torappu.Battle.UI.HudPluginMask hudPluginMask
    {
        [Rva(0xb358d0)] get { throw new NoImpl(0xb358d0); }
    }
    [Rva(0xb34a40)] public override bool SetSpInternal(FP value, bool force) { if(!_syncSpViaTiles)return base.SetSpInternal(value,force);foreach(var e in m_syncSpList)e.DoSetSpInternal(value,false);return true; }
    [Rva(0xb34420)] public override void OnInit(float initHeight) { base.OnInit(initHeight);m_sideType=_sideType;if(_syncSpViaTiles&&rootTile!=null){var tiles=Map.instance.GetBindingTiles(rootTile);if((tiles?.Count??0)<2)DLog.LogError("Trying to get |bindingTiles| but there is no others.");foreach(var tile in tiles){if(tile==rootTile)continue;var other=tile.GetCharacter() as Trap;if(other==null){m_syncSpList=new ListSet<Entity>();m_syncSpList.Add(this);}else if(other.m_syncSpList!=null){m_syncSpList=other.m_syncSpList;m_syncSpList.Add(this);}}}_ResetHitRangeGrids(); }
    [Rva(0xb34e30)] public override void _PostProcessSharedBlackboard() { base._PostProcessSharedBlackboard();m_dynamicallyDisableUIHub=data!=null&&data.shared!=null&&data.shared.blackboard.GetBoolOrDefault("disable_ui_hub",false,false); }
    [Rva(0xb34180)] public override bool CheckHasFilterTag(string unitTag) { return _filterTag!=null&&Array.IndexOf(_filterTag,unitTag)>=0; }
    [Rva(0xb34350)] public override bool IsStayStill() { return true; }
    [Rva(0xb34220)] public override bool IsInHitRange(HitRangeOption options) { if(!base.IsInHitRange(options))return false;return string.IsNullOrEmpty(hitRangeId)||m_hitRangeGrids.Contains(options.pos); }
    [Rva(0xb34f40)] public void _ResetHitRangeGrids() { m_hitRangeGrids.Clear();if(string.IsNullOrEmpty(hitRangeId))return;if(!RangeDB.instance.TryGetValue(hitRangeId,out var range))DLog.LogError(string.Format("HitRangeId [{0}] not found",hitRangeId));foreach(var grid in range.grids)m_hitRangeGrids.Add(GridPosition.RotateVector(grid,range.direction,direction)+gridPosition); }
    [Rva(0xb34c90)] public override void SwitchSide(SideType newSide) { throw new NoImpl(0xb34c90); }
    [Rva(0xb343b0)] public override void OnDirectionChanged() { base.OnDirectionChanged();_ResetHitRangeGrids(); }
    [Rva(0xb34960)] public override void SetHeight(float height, bool isInit) { if(!isInit&&_filterTag!=null&&CollectionExtensions.ContainsItem(_filterTag,"is_height_unchangeable_trap"))return;base.SetHeight(height,isInit); }
    [Rva(0xb348a0)] public override void OnReset() { m_sideType=SideType.NONE;fogHideUIFlag=false;m_dynamicallyDisableUIHub=false;base.OnReset(); }
    [Rva(0xb35320)] public Trap() { throw new NoImpl(0xb35320); }
}
