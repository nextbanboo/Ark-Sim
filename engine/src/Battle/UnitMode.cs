using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class UnitMode : MonoBehaviour, ITalentOwner, IEffectSource
{
    public const string COMBAT_DESCRIPTION_SUFFIX = ".combat";
    public const string ATTACK_DESCRIPTION_SUFFIX = ".attack";
    public Transform _bodyTransform;
    public UnitAnimatorHooker _animatorHooker;
    public string _overrideStartEffect;
    public string _overrideDeadEffect;
    public Ability _combat;
    public Ability _attack;
    public TargetTrigger _attackTrigger;
    public bool _hideUIAttackRange;
    public bool _updateAttackRangeExtendByAttributeDirty;
    public TargetSelector _rangeToShow;
    public TargetSelector[] _extraRangesToShow;
    public Ability[] _generalAbilities;
    public bool _addIndexToSignalId;
    public bool _includeIndexZero;
    public SerializedBool _alwaysHideHp;
    public SerializedBool _alwaysHideSp;
    public bool m_inited;
    public List<Ability> m_abilities;
    public List<KeyValuePair<Ability, Blackboard>> m_dynaimcAbilites;
    public string m_rangeId;
    public IDrawableRange[] m_extraRangesToShow;

    public Unit host { get; set; }
    public int index { get; set; }
    public Transform bodyTransform
    {
        [Rva(0x523c50)] get { return _bodyTransform; }
    }
    public Ability combat
    {
        [Rva(0x52cd20)] get { return _combat; }
    }
    public bool hasCombat
    {
        [Rva(0xb40890)] get { throw new NoImpl(0xb40890); }
    }
    public Ability attack
    {
        [Rva(0x5307e0)] get { return _attack; }
    }
    public bool hasAttack
    {
        [Rva(0xb40840)] get { throw new NoImpl(0xb40840); }
    }
    public TargetTrigger attackTrigger
    {
        [Rva(0x5307d0)] get { return _attackTrigger; }
    }
    public bool? alwaysHideHp
    {
        [Rva(0xb407d0)] get { throw new NoImpl(0xb407d0); }
    }
    public bool? alwaysHideSp
    {
        [Rva(0xb407e0)] get { throw new NoImpl(0xb407e0); }
    }
    public string rangeId
    {
        [Rva(0x53c990)] get { return m_rangeId; }
    }
    public IDrawableRange rangeToShow
    {
        [Rva(0xb40900)] get { return _rangeToShow!=null ? _rangeToShow : _attackTrigger; }
    }
    public IDrawableRange[] extraRangesToShow
    {
        [Rva(0xb407f0)] get { if (_extraRangesToShow == null) return null; return m_extraRangesToShow ??= _extraRangesToShow; }
    }
    public bool hideUIAttackRange
    {
        [Rva(0xb408e0)] get { return _hideUIAttackRange; }
    }
    public SourceApplyWay allApplyWay { get; set; }
    public List<Ability> abilities
    {
        [Rva(0xb407b0)] get { return m_abilities; }
    }
    public UnitAnimatorHooker animatorHooker
    {
        [Rva(0x523c40)] get { return _animatorHooker; }
    }
    public string overrideStartEffect
    {
        [Rva(0x5222c0)] get { return _overrideStartEffect; }
    }
    public string overrideDeadEffect
    {
        [Rva(0x522390)] get { return _overrideDeadEffect; }
    }
    public BasicTalent[] talents { get; set; }
    [Rva(0xb3ef90)] public virtual bool InitOnce(Unit host, int index) { throw new NoImpl(0xb3ef90); }
    [Rva(0xb3f550)] public virtual void OnInit() { var bb=host.GetAttackBlackboard(this); allApplyWay=SourceApplyWay.NONE; float radius=host.GetModeRangeRadius(this); if(bb!=null && bb.TryGetFloat("range_scale",out var scale)) radius=radius<0f?scale:radius*scale; m_rangeId=host.GetModeRangeId(this,RangeIdUsage.ATTACK_OR_COMBAT); float effective=bb==null?radius:bb.GetFloatOrDefault("ability_range_radius",radius,false);
        if(_combat!=null){_combat.SetData(host,new Ability.Options{blackboard=bb,signalId=GenerateSignalId(host.id,host.tmplId,COMBAT_DESCRIPTION_SUFFIX,index),rangeId=m_rangeId,rangeRadius=effective,familyGroup=Ability.FamilyGroup.COMBAT}); allApplyWay|=_combat.applyWay;}
        if(_attack!=null){_attack.SetData(host,new Ability.Options{blackboard=bb,signalId=GenerateSignalId(host.id,host.tmplId,ATTACK_DESCRIPTION_SUFFIX,index),rangeId=m_rangeId,rangeRadius=effective,familyGroup=Ability.FamilyGroup.ATTACK}); _attackTrigger.SetData(bb); allApplyWay|=_attack.applyWay;}
        int n=_generalAbilities.Length; for(int i=0;i<n;i++){var ability=_generalAbilities[i]; if(ability!=null) ability.SetData(host,new Ability.Options{blackboard=bb,signalId=string.Empty,rangeId=host.GetModeRangeId(this,RangeIdUsage.GENERAL_ABILITY),rangeRadius=effective,familyGroup=Ability.FamilyGroup.GENERAL});}
        for(int i=0,count=m_dynaimcAbilites?.Count??0;i<count;i++){var item=m_dynaimcAbilites[i]; if(item.Key!=null)_SetAbilityDataAndAttachIfNeed(item.Key,item.Value,radius,false);} if(_attackTrigger!=null)_attackTrigger.Reset(host,_attack); }
    [Rva(0xb3fd50)] public void RuntimeSetDynamicAbilityData(Ability ability, Blackboard targetBlackboard) { throw new NoImpl(0xb3fd50); }
    [Rva(0xb40450)] public void _SetAbilityDataAndAttachIfNeed(Ability ability, Blackboard targetBlackboard, float rangeRadius, bool doAttach) { ability.SetData(host, new Ability.Options {
            blackboard = targetBlackboard, signalId = string.Empty,
            rangeId = targetBlackboard.GetStringOrDefault("range_id", m_rangeId, true),
            rangeRadius = targetBlackboard.GetFloatOrDefault("range_radius", rangeRadius, true), familyGroup = (Ability.FamilyGroup)4 });
        if (doAttach && host.currentModeIndex == index) ability.Attach(host); }
    [Rva(0xb3f210)] public virtual void OnActivate(UnitMode oldMode, bool isInit) { if(!isInit){for(int i=0;i<talents.Length;i++){if(talents[i].isValid && !talents[i].isAttached) talents[i].Attach(host);}} for(int i=0;i<(m_dynaimcAbilites?.Count??0);i++) m_dynaimcAbilites[i].Key.Attach(host); }
    [Rva(0xb3f3e0)] public virtual void OnInactivate() { throw new NoImpl(0xb3f3e0); }
    [Rva(0xb3f080)] public void OnAbilityRangeForwardExtendUpdate() { if(!_updateAttackRangeExtendByAttributeDirty || host==null) return; if(_attack!=null && _attack.selector!=null) _attack.selector.OnAbilityExtendUpdated(host.abilityRangeForwardExtend); else if(_attackTrigger!=null) _attackTrigger.OnAbilityExtendUpdated(host.abilityRangeForwardExtend); }
    [Rva(0xb3eeb0)] public string GenerateSignalId(string hostId, string tmplId, string suffix, int index) { if(!string.IsNullOrEmpty(tmplId))hostId=tmplId; return !_addIndexToSignalId || (index<1 && !_includeIndexZero) ? string.Format("{0}{1}",hostId,suffix) : string.Format("{0}{1}.{2}",hostId,suffix,index); }
    [Rva(0xb3fcb0)] public void RegisterDynamicAbility(Ability ability, Blackboard blackboard) { m_dynaimcAbilites.Add(new KeyValuePair<Ability, Blackboard>(ability, blackboard)); }
    [Rva(0xb40060)] public bool UnregisterDynamicAbility(Ability ability) { throw new NoImpl(0xb40060); }
    [Rva(0xb3fe90)] public void UnregisterDynamicAbilityByAlias(string alias) { throw new NoImpl(0xb3fe90); }
    [Rva(0xb3ed00)] public void ClearDynamicAbilities() { throw new NoImpl(0xb3ed00); }
    [Rva(0xb401c0)] public void _InitAbilities()
    {
        foreach (var ability in _generalAbilities)
            if (ability != null) m_abilities.Add(ability);
        if (_combat != null) m_abilities.Add(_combat);
        if (_attack != null) m_abilities.Add(_attack);
        CollectionExtensions.RemoveDuplicationsInplace(m_abilities);
    }
    [Rva(0xb40380)] public void _InitTalents() { talents=GetComponentsInChildren<BasicTalent>(true); for(int i=0;i<talents.Length;i++) talents[i].SetParentMode(this); }
    [Rva(0xb3fca0)] public void RecollectTalents() { throw new NoImpl(0xb3fca0); }
    [Rva(0xb3ee40)] public void GatherEffects(List<string> effects) { throw new NoImpl(0xb3ee40); }
    [Rva(0xb405e0)] public UnitMode() { throw new NoImpl(0xb405e0); }
}
