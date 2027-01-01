using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelector : RangeSelector, IExcludeTarget
{
    public SideType _targetSide;
    public MotionMask _targetMotion;
    public EntityCategory _targetCategory;
    public FilterUtil.FilterType _postFilter;
    public bool _ignoreTargetFree;
    public bool _onlyIgnoreSomeOfTargetFreeCase;
    public AbnormalFlag _abnormalFlag;
    public AbnormalCombo _abnormalCombo;
    public bool _ignoreAllyTargetFree;
    public bool _ignoreHealFree;
    public bool _ignoreMotionMode;
    public bool _forceIgnoreCamouflage;
    public bool _needProfessionMask;
    public ProfessionCategory _professionMask;
    public bool _excludeSomeAbnormalFlags;
    public AbnormalFlag _excludeAbnormalFlag;
    public bool _limitTargetNum;
    public string _maxTargetKey;
    public string _maxTargetExtraKey;
    public int _maxNum;
    public bool _excludeOwner;
    public bool _sortByTauntAtLast;
    public bool _ignoreHitRange;
    public bool _checkUnitType;
    public UnitTypeMask _unitTypeMask;
    public bool _abilityInputTargetAsSortSource;
    public string[] _targetOptionHookedKeys;
    public int m_maxTargetNum;
    public bool m_ignoreTargetFree;
    public bool m_onlyIgnoreSomeOfTargetFreeCase;
    public AbnormalFlag m_abnormalFlag;
    public ListSet<Entity> m_excludeTargetList;
    public HashSet<string> m_hookedTargetOptionKeysHash;
    public static Comparison<Entity> s_compareEntityTauntLevel;

    public bool limitTargetNum
    {
        [Rva(0xa34ae0)] get { return _limitTargetNum; }
    }
    public override SideType targetSide
    {
        [Rva(0xa34ea0)] get { return _targetSide; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xa34e30)] get { return _targetMotion; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xa34dc0)] get { return _targetCategory; }
    }
    public int maxTargetNum
    {
        [Rva(0xa34b60)] get { return m_maxTargetNum; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xa349e0)] get { return m_ignoreTargetFree; }
    }
    public override bool ignoreAllyTargetFree
    {
        [Rva(0xa347d0)] get { return _ignoreAllyTargetFree; }
    }
    public override bool ignoreHealFree
    {
        [Rva(0xa34850)] get { return _ignoreHealFree; }
    }
    public override bool ignoreMotionMode
    {
        [Rva(0xa34960)] get { return _ignoreMotionMode; }
    }
    public override bool forceIgnoreCamouflage
    {
        [Rva(0xa34750)] get { return _forceIgnoreCamouflage; }
    }
    public override bool ignoreHitRange
    {
        [Rva(0xa348d0)] get { return base.ignoreHitRange||_ignoreHitRange; }
    }
    public override bool onlyIgnoreSomeOfTargetFreeCase
    {
        [Rva(0xa34c50)] get { return m_ignoreTargetFree&&m_onlyIgnoreSomeOfTargetFreeCase; }
    }
    public bool needProfessionMask
    {
        [Rva(0xa34bd0)] get { return _needProfessionMask; }
    }
    public override AbnormalFlag abnormalFlag
    {
        [Rva(0xa343d0)] get { return m_abnormalFlag; }
    }
    public override AbnormalCombo abnormalCombo
    {
        [Rva(0xa34360)] get { return _abnormalCombo; }
    }
    public override ProfessionCategory professionMask
    {
        [Rva(0xa34ce0)] get { return _needProfessionMask?_professionMask:ProfessionCategory.NONE; }
    }
    public bool excludeSomeAbnormalFlagsEnabled
    {
        [Rva(0xa345c0)] get { return _excludeSomeAbnormalFlags; }
    }
    public override bool excludeSomeAbnormalFlags
    {
        [Rva(0xa34640)] get { return _excludeSomeAbnormalFlags; }
    }
    public override AbnormalFlag excludeAbnormalFlag
    {
        [Rva(0xa34540)] get { return _excludeAbnormalFlag; }
    }
    public bool filterTypeAllAndLimitTargetNum
    {
        [Rva(0xa346c0)] get { throw new NoImpl(0xa346c0); }
    }
    public bool isAlly
    {
        [Rva(0xa34a60)] get { throw new NoImpl(0xa34a60); }
    }
    public bool dontExcludeOwner
    {
        [Rva(0xa344c0)] get { return _excludeOwner == false; }
    }
    public override bool checkUnitType
    {
        [Rva(0xa34440)] get { return _checkUnitType; }
    }
    public override UnitTypeMask unitTypeMask
    {
        [Rva(0xa34f10)] get { return _unitTypeMask; }
    }
    [Rva(0xa333a0)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { var blackboard=ability.options.blackboard;m_ignoreTargetFree=_ignoreTargetFree;m_onlyIgnoreSomeOfTargetFreeCase=_onlyIgnoreSomeOfTargetFreeCase;m_abnormalFlag=_abnormalFlag;if(_targetOptionHookedKeys!=null&&_targetOptionHookedKeys.Length>0&&blackboard!=null)_UpdateTargetOptionsByBlackboard(blackboard);base.Reset(owner,ability,validator);m_excludeTargetList.Clear(); }
    [Rva(0xa335d0)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_maxTargetNum=_limitTargetNum?_maxNum:128;if(_limitTargetNum && blackboard!=null){m_maxTargetNum=blackboard.GetIntOrDefault(_maxTargetKey,m_maxTargetNum,false);int extra=blackboard.GetIntOrDefault(_maxTargetExtraKey,0,false);m_maxTargetNum=Math.Clamp(m_maxTargetNum+extra,0,128);}if(_targetOptionHookedKeys==null||_targetOptionHookedKeys.Length==0 || blackboard==null)return;_UpdateTargetOptionsByBlackboard(blackboard); }
    [Rva(0xa33b80)] public static int _CompareEntityTauntLevel(Entity a, Entity b) { throw new NoImpl(0xa33b80); }
    [Rva(0xa33070)] public override void OnPostFilter(List<Entity> candidates) { if((_targetSide&SideType.ALLY)!=0 && _excludeOwner && owner!=null)candidates.Remove(owner);var source=owner;if(_abilityInputTargetAsSortSource&&_CheckAbilityInputTargetValid())source=((AbilityStandard)ability).inputTarget.Value.Lock();if(_sortByTauntAtLast)FilterUtil.FilterWithFilterByPriorCompFunc(candidates,source,maxTargetNum,_postFilter,s_compareEntityTauntLevel);else FilterUtil.Filter(candidates,source,maxTargetNum,_postFilter); }
    [Rva(0xa32ff0)] public override void OnPostFilter(List<Tile> candidates) { }
    [Rva(0xa32eb0)] public override void Awake() { base.Awake();m_maxTargetNum=_limitTargetNum?_maxNum:0x80; }
    [Rva(0xa338a0)] public override bool ValidateTarget(Entity target) { return base.ValidateTarget(target)&&!m_excludeTargetList.Contains(target); }
    [Rva(0xa33970)] public bool _CheckAbilityInputTargetValid() { throw new NoImpl(0xa33970); }
    [Rva(0xa33d30)] public void _ResetTargetOptionParams(Blackboard blackboard) { throw new NoImpl(0xa33d30); }
    [Rva(0xa33e10)] public void _UpdateTargetOptionsByBlackboard(Blackboard blackboard) { if(m_hookedTargetOptionKeysHash==null)m_hookedTargetOptionKeysHash=new HashSet<string>(_targetOptionHookedKeys);if(m_hookedTargetOptionKeysHash.Contains("ignore_target_free")&&blackboard.ContainsKey("ignore_target_free")){m_ignoreTargetFree=blackboard.GetBoolOrDefault("ignore_target_free",m_targetOptions.ignoreTargetFree,false);m_targetOptions.ignoreTargetFree=m_ignoreTargetFree;}if(m_hookedTargetOptionKeysHash.Contains("only_ignore_some_of_target_free_case")&&blackboard.ContainsKey("only_ignore_some_of_target_free_case")){m_onlyIgnoreSomeOfTargetFreeCase=blackboard.GetBoolOrDefault("only_ignore_some_of_target_free_case",m_targetOptions.onlyIgnoreSomeOfTargetFreeCase,false);m_targetOptions.onlyIgnoreSomeOfTargetFreeCase=m_onlyIgnoreSomeOfTargetFreeCase;}if(m_hookedTargetOptionKeysHash.Contains("abnormal_flag")&&blackboard.ContainsKey("abnormal_flag")){m_abnormalFlag=blackboard.GetEnumOrDefault<AbnormalFlag>("abnormal_flag",m_targetOptions.abnormalFlag.ToString());m_targetOptions.abnormalFlag=m_abnormalFlag;} }
    [Rva(0xa33c40)] public void _InitHookedKeyHashSet() { throw new NoImpl(0xa33c40); }
    [Rva(0xa32e00)] public void AddExcludeTarget(Entity target) { m_excludeTargetList.Add(target); }
    [Rva(0xa32f50)] public void ClearExcludeTarget() { m_excludeTargetList.Clear(); }
    [Rva(0xa341d0)] public AdvancedSelector() { throw new NoImpl(0xa341d0); }
    static AdvancedSelector() { } // .cctor 0xa34130: static data is imported from original memory
}
