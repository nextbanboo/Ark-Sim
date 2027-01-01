using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class StealAttributeAbility : EmptyAbility
{
    public AttributeType _attributeType;
    public AttributeModifierData.AttributeModifier.FormulaItemType _formulaType;
    public string _stealOnceBBKey;
    public string _stealMaxBBKey;
    public string _stealMaxScaleBBKey;
    public bool _finishTargetBuffWhenInvalid;
    public bool _finishOwnerBuffWhenTargetInvalid;
    public bool _keepTargetAttributeAtLeastOneAfterSteal;
    public bool _refreshStealValuesBeforeCast;
    public BuffData[] _passiveBuffs;
    public float m_stealOnceValue;
    public float m_stealMaxValue;
    public float m_stealedTotalValue;
    public string m_stealTargetBuffKey;
    public string m_stealSelfBuffKey;
    public string m_stealTargetBBKey;
    public const string STEAL_ONCE_BB_KEY = "steal";
    public const string STEAL_MAX_BB_KEY = "steal_max";
    public const string STEAL_ATTR_TARGET = "steal_attr_target";
    public const string STEAL_ATTR_SELF = "steal_attr_self";
    public Dictionary<uint, StealAttributeBuff> m_stealStatus;
    public List<KeyValuePair<ObjectPtr<Entity>, Buff>> m_stealCacheStatus;
    public ObjectPtr<Buff> m_ownerStealBuff;

    public float stealedTotalValue
    {
        [Rva(0x1053ec0)] get { return m_stealedTotalValue; }
    }
    public float stealMaxValue
    {
        [Rva(0x1053e60)] get { return m_stealMaxValue; }
    }
    public AttributeType attributeType
    {
        [Rva(0x1053cd0)] get { return _attributeType; }
    }
    public Buff ownerStealBuff
    {
        [Rva(0x1053d30)] get { if(!m_ownerStealBuff.isValid)m_ownerStealBuff=owner.AddBuffById(m_stealSelfBuffKey,owner,this,null);return m_ownerStealBuff.Lock(); }
    }
    [Rva(0x1052a40)] public override IList<BuffData> GetPassiveBuffs() { return _passiveBuffs; }
    [Rva(0x1052850)] public override void DoSetData(Entity owner, Options options)
    {
        base.DoSetData(owner, options);
        if (blackboard == null)
        {
            DLog.LogError(string.Format("StealAttributeAbility bb is empty! Owner: {1}.", owner.name));
            return;
        }
        _RefreshStealValuesFromBlackboard(!_refreshStealValuesBeforeCast);
        m_stealedTotalValue = 0f;
        m_stealStatus.Clear();
        m_stealTargetBuffKey = string.Empty;
        _ResetParamKeys();
        blackboard.Assign("ability_name", searchName);
    }
    [Rva(0x1052d70)] public override void Reset() { base.Reset();m_stealedTotalValue=0f;m_stealStatus.Clear(); }
    [Rva(0x1053490)] public void _ResetParamKeys() {
        switch ((int)_attributeType)
        {
            case 0: m_stealTargetBBKey = "max_hp"; break;
            case 1: m_stealTargetBBKey = "atk"; break;
            case 2: m_stealTargetBBKey = "def"; break;
            case 7: m_stealTargetBBKey = "attack_speed"; break;
            default:
                DLog.LogError(string.Format("StealAttributeAbility attribute invalid! Type: {0}, Owner: {1}.", HGString.Enum2Str(_attributeType), owner.name));
                break;
        }
        m_stealTargetBuffKey = _SetStealTargetBuffStr(m_stealTargetBBKey, AttrTargetType.TARGET);
        m_stealSelfBuffKey = _SetStealTargetBuffStr(m_stealTargetBBKey, AttrTargetType.SELF);
    }
    [Rva(0x10536c0)] public string _SetStealTargetBuffStr(string attr, AttrTargetType type) { return HGString.Format("{0}[{1}]",type==AttrTargetType.TARGET?"steal_attr_target":"steal_attr_self",attr); }
    [Rva(0x1053280)] public bool _RefreshStealValuesFromBlackboard(bool showWarning) { m_stealOnceValue=blackboard.GetFloatOrDefault(_stealOnceBBKey,0f,showWarning);if(string.IsNullOrEmpty(_stealMaxScaleBBKey))m_stealMaxValue=blackboard.GetFloatOrDefault(_stealMaxBBKey,0f,showWarning);else{float scale=blackboard.GetFloatOrDefault(_stealMaxScaleBBKey,0f,showWarning);float v=(float)owner.attributes.GetValue(_attributeType);float old=m_stealedTotalValue;if(m_stealMaxValue<=old)old=m_stealMaxValue;m_stealMaxValue=(v-old)*scale;}return m_stealOnceValue<=m_stealMaxValue; }
    [Rva(0x1053040)] public float _CalcStealMaxByScale(bool showWarning) { throw new NoImpl(0x1053040); }
    [Rva(0x1052aa0)] public override void OnAttached() { base.OnAttached();m_ownerStealBuff=owner.AddBuffById(m_stealSelfBuffKey,owner,this,null); }
    [Rva(0x1052ba0)] public override void OnDetached() { base.OnDetached();if(m_ownerStealBuff!=(ObjectPtr<Buff>)(Buff)null){owner.RemoveBuff(m_ownerStealBuff.instanceUid);m_ownerStealBuff=(Buff)null;} }
    [Rva(0x1052e00)] public void TriggerByTarget(Entity target, Buff targetBuff) { if(target==null||!owner.alive||!m_stealStatus.TryGetValue(target.instanceUid,out var state)||!state.buff.isValid||!state.buff.Lock().Equals(targetBuff))return;if(_finishOwnerBuffWhenTargetInvalid)m_stealedTotalValue-=state.value;m_stealStatus.Remove(target.instanceUid);target.RemoveBuff(state.buff.Lock().instanceUid);_RefreshOwnerStatus(); }
    [Rva(0x10521e0)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack)
    {
        if (target == null || !target.alive || !owner.alive || string.IsNullOrEmpty(m_stealTargetBuffKey)) return false;
        if (_refreshStealValuesBeforeCast)
        {
            if (!_RefreshStealValuesFromBlackboard(true)) return false;
            _RefreshOwnerStatus();
        }
        float value = m_stealOnceValue;
        if (m_stealStatus.TryGetValue(target.instanceUid, out var previous))
        {
            if (!previous.buff.isValid)
            {
                DLog.LogError(string.Format("StealAttributeAbility buff invalid! Owner: {0}.", owner.name));
                return false;
            }
            if (m_stealMaxValue <= previous.value) return false;
            value = previous.value + value;
            m_stealedTotalValue -= previous.value;
            if (m_stealMaxValue <= value) value = m_stealMaxValue;
            m_stealStatus.Remove(target.instanceUid);
            target.RemoveBuff(previous.buff.Lock().instanceUid);
        }
        if (_keepTargetAttributeAtLeastOneAfterSteal)
        {
            float current = (float)target.attributes.GetValue(_attributeType);
            if (current - value < 1f)
            {
                value = current - 1f;
                if (value <= 0f) value = 0f;
            }
        }
        m_stealedTotalValue = value + m_stealedTotalValue;
        blackboard.Assign(m_stealTargetBBKey, -value);
        var added = target.AddBuffById(m_stealTargetBuffKey, owner, this, blackboard);
        m_stealStatus.Add(target.instanceUid, new StealAttributeBuff { buff = added, value = value });
        if (_finishTargetBuffWhenInvalid) Buff.AddDerivedBuffSafe(ownerStealBuff, added, true);
        _RefreshOwnerStatus();
        m_stealCacheStatus.Add(new KeyValuePair<ObjectPtr<Entity>, Buff>(target, added));
        return true;
    }
    [Rva(0x10520e0)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0x10520e0); }
    [Rva(0x1052cf0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);_VerifyCachedStatus(); }
    [Rva(0x1053830)] public void _VerifyCachedStatus() { foreach(var pair in m_stealCacheStatus){var p=pair.Key;if(!p.isValid||!p.Lock().alive)TriggerByTarget(p.Lock(),pair.Value);}m_stealCacheStatus.Clear(); }
    [Rva(0x1053170)] public void _RefreshOwnerStatus() { if(ownerStealBuff!=null){float n=m_stealedTotalValue;if(m_stealMaxValue<=n)n=m_stealMaxValue;ownerStealBuff.TryUpdateAttributeModifier(_attributeType,_formulaType,(FP)n);} }
    [Rva(0x1053ab0)] public StealAttributeAbility() { throw new NoImpl(0x1053ab0); }

    public enum AttrTargetType
    {
        TARGET = 0,
        SELF = 1,
    }

    public partial struct StealAttributeBuff
    {
        public ObjectPtr<Buff> buff;
        public float value;

    }
}
