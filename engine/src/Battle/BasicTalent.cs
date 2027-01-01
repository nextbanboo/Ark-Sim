using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class BasicTalent : MonoBehaviour, IBuffSource, IEffectSource
{
    public string _overwriteTalentKey;
    public bool _overwriteParentRangeId;
    public List<int> _checkValidBySkillIndex;
    public Unit m_owner;
    public Ability m_ability;

    public bool isValid
    {
        [Rva(0x9df6e0)] get { return data!=null; }
    }
    public virtual bool isAttached
    {
        [Rva(0x9df4b0)] get { return m_ability.isAttached; }
    }
    public virtual bool attachInDummy
    {
        [Rva(0x9df2e0)] get { return false; }
    }
    public virtual bool affectInDeck
    {
        [Rva(0x9df0a0)] get { return false; }
    }
    public virtual bool overrideDefaultRangeId
    {
        [Rva(0x9df790)] get { return false; }
    }
    public virtual bool applyTalentScale
    {
        [Rva(0x9df280)] get { return false; }
    }
    public virtual bool scaleCertainKeyFlag
    {
        [Rva(0x9df9c0)] get { return false; }
    }
    public virtual string[] scaleCertainKeyList
    {
        [Rva(0x9dfa20)] get { return null; }
    }
    public virtual bool applyTalentRangeBySkill
    {
        [Rva(0x9df220)] get { return false; }
    }
    public virtual bool applyBlackboardBySkill
    {
        [Rva(0x9df160)] get { return false; }
    }
    public virtual bool applyStrBlackboardBySkill
    {
        [Rva(0x9df1c0)] get { return false; }
    }
    public virtual bool writeRangeIdToProjectileBlackboard
    {
        [Rva(0x9dfb80)] get { return false; }
    }
    public bool isRootTalent
    {
        [Rva(0x9df520)] get { return parentMode==null; }
    }
    public virtual bool affectWhenNotRootTalent
    {
        [Rva(0x9df100)] get { return false; }
    }
    public bool isValidRootTalent
    {
        [Rva(0x9df5f0)] get { return isValid && parentMode==null; }
    }
    public virtual int defaultModeIndex
    {
        [Rva(0x9df3a0)] get { return -1; }
    }
    public virtual string talentKey
    {
        [Rva(0x9dfa80)] get { return string.IsNullOrEmpty(_overwriteTalentKey) ? name : _overwriteTalentKey; }
    }
    public string overwriteTalentKey
    {
        [Rva(0x9df7f0)] get { return _overwriteTalentKey; }
    }
    public string rangeId
    {
        [Rva(0x9df910)] get { throw new NoImpl(0x9df910); }
    }
    public UnitMode parentMode { get; set; }
    public TalentData data { get; set; }
    public Unit owner
    {
        [Rva(0x9df850)] get { return m_owner; }
        [Rva(0x9dfc60)] set { m_owner = value; }
    }
    public Blackboard internalBlackboard
    {
        [Rva(0x9df400)] get { return m_ability.blackboard; }
    }
    public Ability ability
    {
        [Rva(0x9df040)] get { return m_ability; }
    }
    [Rva(0x9dd8f0)] public virtual void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { this.data=data; string rid=data.rangeId; if(applyTalentRangeBySkill && !string.IsNullOrEmpty(owner.talentRange))rid=owner.talentRange; else if(string.IsNullOrEmpty(rid))rid=parentMode==null ? owner.defaultRangeId : owner.GetModeRangeId(parentMode,RangeIdUsage.TALENT);
        var bb=_CreateBlackboard(data.blackboard,owner); if(writeRangeIdToProjectileBlackboard && bb!=null && !string.IsNullOrEmpty(rid)) bb.Assign("projectile_range",rid); if(!modifier.IsNull()){Blackboard.MergeTo(ref bb,modifier.blackboard);if(!string.IsNullOrEmpty(modifier.rangeId))rid=modifier.rangeId;}
        var options=new Ability.Options{blackboard=bb,signalId=Unit.GenerateTalentSignalId(owner.id,owner.tmplId,talentKey),rangeId=rid,rangeRadius=owner.GetModeRangeRadius(parentMode),familyGroup=Ability.FamilyGroup.TALENT}; if(data.blackboard!=null)options.rangeRadius=data.blackboard.GetFloatOrDefault("range_radius",options.rangeRadius,false); m_ability.SetData(owner,options); }
    [Rva(0x9de420)] public virtual Blackboard GenerateAttackBlackboard(UnitMode mode) { return null; }
    [Rva(0x9de640)] public virtual Blackboard GetSkillBlackboardFromRawData(TalentData talentData) { return null; }
    [Rva(0x9dddc0)] public void Attach(Unit owner) { gameObject.SetActive(true); m_owner=owner; DoAttach(); }
    [Rva(0x9de2b0)] public void Detach() { DoDetach(); m_owner=null; gameObject.SetActive(false); }
    [Rva(0x9de7c0)] public virtual bool OnBeforeAttack(Ability ability, bool isCombat) { return true; }
    [Rva(0x9de730)] public virtual void OnAfterAttack(Ability ability, bool isCombat, Ability.FinishReason reason) { }
    [Rva(0x9ddf10)] public virtual bool CheckReborn(out Unit.RebornData respawnData) { respawnData = default; return false; }
    [Rva(0x9de6b0)] public void MarkInvalid() { data=null; m_owner=null; }
    [Rva(0x9de0f0)] public bool CheckValidBySkillIndex(int index) { return _checkValidBySkillIndex==null || _checkValidBySkillIndex.Count==0 || _checkValidBySkillIndex.Contains(index); }
    [Rva(0x9de910)] public void SetParentMode(UnitMode mode) { parentMode = mode; }
    [Rva(0x9de1b0)] public bool CheckValidModeTalent(UnitMode mode) { return isValid && parentMode==mode; }
    [Rva(0x9ddfa0)] public bool CheckRootOrValidModeTalent(UnitMode mode) { return isValid && (parentMode==null || parentMode==mode); }
    [Rva(0x9de8b0)] public virtual void ProcessTraitBlackboard(Blackboard blackboard) { }
    [Rva(0x9de850)] public virtual void OnRecycle() { }
    [Rva(0x9de490)] public string GetOverrideAttackRangeID() { if(data.blackboard!=null && data.blackboard.TryGetFloat("talent_override_rangeid_flag",out var flag)){if(flag<=0f)return string.Empty;}else if(!_overwriteParentRangeId)return string.Empty; return data.rangeId; }
    [Rva(0x9dcfb0)] public virtual void DoAttach() { m_ability.Attach(m_owner); }
    [Rva(0x9dd020)] public virtual void DoDetach() { m_ability.Detach(); }
    [Rva(0x9dee90)] public float _GetRangeRadius(TalentData data, Unit owner) { throw new NoImpl(0x9dee90); }
    [Rva(0x9de9c0)] public Blackboard _CreateBlackboard(Blackboard dataSource, Unit owner) { var character=owner as Character; if(character==null || !character.hasSkill)return new Blackboard(dataSource); var skill=character.skill.blackboard; var result=applyTalentScale ? _GenerateBlackboardByTalentScale(dataSource,skill) : new Blackboard(dataSource); if(applyBlackboardBySkill)result.AssignByPrefix(skill,"talent@"); if(applyStrBlackboardBySkill)result.AssignValueStrByPrefix(skill,"talent@"); return result; }
    [Rva(0x9dec60)] public Blackboard _GenerateBlackboardByTalentScale(Blackboard dataSource, Blackboard skillBlackboard) { bool d=skillBlackboard.ContainsKey("scale_delta_to_one");float scale=d?skillBlackboard.GetFloatOrDefault("scale_delta_to_one",1f,true):skillBlackboard.GetFloatOrDefault("talent_scale",1f,false);if(!scaleCertainKeyFlag)return new Blackboard(dataSource,scale,BlackboardKeys.EXCEPT_BLACKBOARD_KEYS_FROM_SCALE,d);return new Blackboard(dataSource,scale,scaleCertainKeyList,true,d); }
    [Rva(0x9dde90)] public void Awake() { m_ability=GetComponent<Ability>(); }
    [Rva(0x9de360)] public virtual void GatherBuffs(List<BuffData> results) { }
    [Rva(0x9de3c0)] public virtual void GatherEffects(List<string> effects) { }
    [Rva(0x9defe0)] public BasicTalent() { throw new NoImpl(0x9defe0); }
}
