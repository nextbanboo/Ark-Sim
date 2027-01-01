using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Buff : Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>, Attributes.IAbnormalResistanceModifier, IShieldSource, IReusableObject, Torappu.ObjectPool.IReusable, IPtrObject, IComparable<Buff>
{
    public static uint s_globalCounter;
    public static AbnormalFlag[] ABFLAGS_IS_AUTO_STATUS_RESISTABLE;
    public static AbnormalFlag[] ABFLAGS_ABLE_TO_BE_RESISTED;
    public static FP INFINITY_TIME;
    public const int EVENT_NUM = 112;
    public BuffContainer m_container;
    public ObjectPtr<Entity> m_source;
    public ObjectPtr<Ability> m_ability;
    public ObjectPtr<Projectile> m_sourceProjectile;
    public FP[] m_attributeMultipliers;
    public FP[] m_attributeAdditions;
    public FP[] m_attributeFinalAdditions;
    public FP[] m_attributeFinalScalers;
    public FP[] m_abnormalResistance;
    public long m_abnormalResistanceMask;
    public BuffData m_data;
    public FP m_lifeTime;
    public FP m_remainingTime;
    public FP m_existingTime;
    public int m_triggerCnt;
    public int m_stackCnt;
    public int m_maxValidStackCnt;
    public bool m_refreshRemainingTimeWhenStackMax;
    public bool m_clearAllStackCntWhenTimeUp;
    public PrecisePeriodicTimer m_triggerTimer;
    public Torappu.Battle.Action.ActionNode[][] m_actions;
    public Blackboard m_blackboard;
    public RuntimeAttributesSnapshot m_runtimeAttributesSnapshot;
    public bool m_isDurableBuff;
    public bool m_isDamageMissable;
    public bool m_isSilenceable;
    public bool m_isStunnable;
    public bool m_isFreezable;
    public bool m_isStatusResistable;
    public bool m_canSlowDown;
    public bool m_isLevitatable;
    public bool m_isGroundBoundable;
    public bool m_started;
    public bool m_isFinished;
    public bool m_isActuallyFinished;
    public bool m_isBuffBeforeFinishInvoking;
    public bool m_needRemove;
    public bool m_isActuallyEnabled;
    public bool m_isLateEnabled;
    public bool m_isManuallyEnabled;
    public bool m_isValid;
    public bool m_isEpBreakBuff;
    public List<ObjectPtr<Buff>> m_derivedBuffs;
    public DamageTypeMask m_shieldMask;
    public const byte DEFAULT_DAMAGE_EVENT_REENTRY_LIMIT = 2;
    public const byte DEFAULT_KILL_EVENT_REENTRY_LIMIT = 10;
    public const int MAX_EVENT_REENTRY_BLOCK_LOGS_PER_FRAME = 8;
    public static bool s_enableEventReentryGuard;
    public static byte[] s_eventReentryLimits;
    public static int s_reentryBlockLogFrame;
    public static int s_reentryBlockLogsThisFrame;
    public byte[] m_eventReentryDepth;

    public string key { get; set; }
    public string templateKey
    {
        [Rva(0x6d09d0)] get
        {
            return m_data?.templateKey;
        }
    }
    public string overrideKey { get; set; }
    public uint instanceUid { get; set; }
    public int priority { get; set; }
    public int triggerCnt
    {
        [Rva(0x6d0a50)] get { return m_triggerCnt; }
    }
    public Entity owner
    {
        [Rva(0x6d0430)] get
        {
            return m_container.owner;
        }
    }
    public Entity source
    {
        [Rva(0x6d08c0)] get
        {
            return m_source.Lock();
        }
    }
    public Projectile sourceProjectile
    {
        [Rva(0x6d0830)] get { return m_sourceProjectile.Lock(); }
    }
    public Context context
    {
        [Rva(0x6cfa20)] get
        {
            return m_container.context;
        }
    }
    public long attributeMask { get; set; }
    public long abnormalFlagMask { get; set; }
    public long abnormalImmuneMask { get; set; }
    public long abnormalAntiMask { get; set; }
    public long abnormalComboMask { get; set; }
    public long abnormalComboImmuneMask { get; set; }
    public Blackboard blackboard
    {
        [Rva(0x6cf9a0)] get { return m_blackboard; }
    }
    public RuntimeAttributesSnapshot runtimeAttributesSnapshot
    {
        [Rva(0x6d06d0)] get { throw new NoImpl(0x6d06d0); }
    }
    public FP lifeTime
    {
        [Rva(0x6d0180)] get { return m_lifeTime; }
    }
    public FP remainingTime
    {
        [Rva(0x6d0650)] get { return m_remainingTime; }
    }
    public FP existingTime
    {
        [Rva(0x6cfcc0)] get { return m_existingTime; }
    }
    public FP remainingRatio
    {
        [Rva(0x6d0530)] get { throw new NoImpl(0x6d0530); }
    }
    public FP triggerInterval
    {
        [Rva(0x6d0ad0)] get { throw new NoImpl(0x6d0ad0); }
    }
    public PrecisePeriodicTimer triggerTimer
    {
        [Rva(0x6d0b60)] get { return m_triggerTimer; }
    }
    public string effectKey { get; set; }
    public bool enableInitDirectionFromSource { get; set; }
    public BuffData.OnEventPriority onEventPriority { get; set; }
    public string audioSignal { get; set; }
    public Ability ability
    {
        [Rva(0x6cf510)] get
        {
            return m_ability.Lock();
        }
    }
    public bool triggerable { get; set; }
    public List<ObjectPtr<Buff>> derivedBuffs
    {
        [Rva(0x6cfab0)] get { return m_derivedBuffs; }
    }
    public bool isEnabled
    {
        [Rva(0x6cfe30)] get { return m_isActuallyEnabled; }
        [Rva(0x6d1410)] set
        {
            if (m_isFinished && value) return;
            m_isManuallyEnabled = value;
            _UpdateIsEnabledIfNotFinished();
        }
    }
    public bool isFinished
    {
        [Rva(0x6cff40)] get
        {
            return m_isFinished || (m_started && MathUtil.IsZero(m_lifeTime));
        }
    }
    public bool needRemove
    {
        [Rva(0x6d0200)] get
        {
            return m_needRemove && !isFinished;
        }
        [Rva(0x6d1550)] set { m_needRemove = value; }
    }
    public bool isFinishedOrDisabled
    {
        [Rva(0x6cfeb0)] get
        {
            return isFinished || !isEnabled;
        }
    }
    public int stackCnt
    {
        [Rva(0x6d0950)] get { return m_stackCnt; }
    }
    public int validStackCnt
    {
        [Rva(0x6d0c60)] get { return m_maxValidStackCnt<0?stackCnt:MathUtil.Min(stackCnt,m_maxValidStackCnt); }
    }
    public int overridableStackCnt
    {
        [Rva(0x6d0310)] get { throw new NoImpl(0x6d0310); }
    }
    public bool isValid
    {
        [Rva(0x6d0080)] get { return m_isValid; }
    }
    public bool isStatusResistable
    {
        [Rva(0x6d0000)] get { return m_isStatusResistable; }
    }
    public long abnormalResistanceMask
    {
        [Rva(0x6cf820)] get { return m_abnormalResistanceMask; }
    }
    public bool hasShield { get; set; }
    public static bool enableEventReentryGuard
    {
        [Rva(0x6cfbb0)] get { throw new NoImpl(0x6cfbb0); }
        [Rva(0x6d11d0)] set { throw new NoImpl(0x6d11d0); }
    }
    [Rva(0x6c0590)] public int CompareTo(Buff another)
    {
        return priority == another.priority ? instanceUid.CompareTo(another.instanceUid) : -priority.CompareTo(another.priority);
    }
    [Rva(0x6cf290)] public Buff() { m_attributeMultipliers=new FP[0x26];m_attributeAdditions=new FP[0x26];m_attributeFinalAdditions=new FP[0x26];m_attributeFinalScalers=new FP[0x26];m_abnormalResistance=new FP[0x2e];m_lifeTime=(FP)0;m_remainingTime=(FP)0;m_existingTime=(FP)0;m_triggerTimer=new PrecisePeriodicTimer();m_actions=new Torappu.Battle.Action.ActionNode[0x70][];m_blackboard=new Blackboard();m_eventReentryDepth=new byte[0x70]; }
    [Rva(0x6cc4c0)] public bool _IsActionValid(Event ev)
    {
        var actions = m_actions[(int)ev];
        return actions != null && actions.Length != 0;
    }
    [Rva(0x6c7cb0)] public void Reset(BuffConfig config, BuffContainer container, Entity source, Ability ability, Blackboard extraBlackboard, Blackboard extraBlackboard2, Projectile sourceProjectile)
    {
        _ClearEventReentryDepth();
        m_data = config.data;
        m_container = container;
        key = config.data.buffKey;
        effectKey = config.GetEffectKey();
        enableInitDirectionFromSource = config.data.enableInitDirectionFromSource;
        onEventPriority = config.GetOnEventPriority();
        audioSignal = config.data.audioSignal;
        if (!string.IsNullOrEmpty(audioSignal) && source != null && source is Character)
        {
            foreach (var signal in AudioSignals.SIGNALS_WITH_BUFF)
            {
                if (source.TryHookAudio(signal, audioSignal, out _, out var subSignal))
                {
                    audioSignal = subSignal;
                    break;
                }
            }
        }
        m_source = new ObjectPtr<Entity>(source);
        m_ability = new ObjectPtr<Ability>(ability);
        m_sourceProjectile = new ObjectPtr<Projectile>(sourceProjectile);
        m_isDurableBuff = config.data.isDurableBuff;
        m_isDamageMissable = config.data.isDamageMissable;
        m_isSilenceable = config.data.isSilenceable;
        m_isStunnable = config.data.isStunnable;
        m_isFreezable = config.data.isFreezable;
        m_isLevitatable = config.data.isLevitatable;
        m_isGroundBoundable = config.data.isGroundBoundable;
        if (extraBlackboard != null && extraBlackboard.Equals(m_blackboard))
            extraBlackboard = new Blackboard(extraBlackboard);
        if (extraBlackboard2 != null && extraBlackboard2.Equals(m_blackboard))
            extraBlackboard2 = new Blackboard(extraBlackboard2);
        m_started = false;
        m_isFinished = false;
        m_isActuallyFinished = false;
        m_isBuffBeforeFinishInvoking = false;
        m_needRemove = false;
        m_isActuallyEnabled = false;
        m_isLateEnabled = false;
        m_isManuallyEnabled = false;
        m_derivedBuffs?.Clear();
        string durationKey = string.IsNullOrEmpty(config.data.durationKey) ? "duration" : config.data.durationKey;
        string remainingKey = string.IsNullOrEmpty(config.data.remainingTimeKey) ? "buff_remaining_time" : config.data.remainingTimeKey;
        if (!config.data.stripBlackboardParamsWithBuffKey || string.IsNullOrEmpty(key))
        {
            m_blackboard.Clear();
            if (extraBlackboard != null) m_blackboard.Assign(extraBlackboard);
            if (extraBlackboard2 != null) m_blackboard.Assign(extraBlackboard2);
            m_blackboard.Assign(config.data.blackboard);
        }
        else
        {
            string prefix = HGString.Format("{0}.", key);
            m_blackboard.Clear();
            if (extraBlackboard != null)
            {
                m_blackboard.AssignByPrefix(extraBlackboard, prefix);
                m_blackboard.AssignValueStrByPrefix(extraBlackboard, prefix);
            }
            if (extraBlackboard2 != null)
            {
                m_blackboard.AssignByPrefix(extraBlackboard2, prefix);
                m_blackboard.AssignValueStrByPrefix(extraBlackboard2, prefix);
            }
            m_blackboard.Assign(config.data.blackboard);
            if (!m_blackboard.ContainsKey(durationKey))
            {
                FP value = (FP)(-1);
                bool found = extraBlackboard != null && extraBlackboard.TryGetFP(durationKey, out value);
                if (extraBlackboard2 != null) found |= extraBlackboard2.TryGetFP(durationKey, out value);
                if (found) m_blackboard.Assign(durationKey, value);
            }
        }
        if (!m_blackboard.TryGetFP(durationKey, out m_lifeTime)) m_lifeTime = (FP)config.data.lifeTime;
        m_lifeTime = Misc.GetLifeValue(m_lifeTime, config.data.lifeTimeType, INFINITY_TIME); ++_stir;
        _ModifyLifeTimeFinally();
        m_remainingTime = m_blackboard.TryGetFP(remainingKey, out FP remaining) ? remaining : m_lifeTime;
        m_existingTime = (FP)0;
        m_triggerCnt = Misc.GetLifeValue(config.data.triggerCnt, config.data.triggerLifeType, -1);
        if (config.data.triggerLifeType == LifeType.IMMEDIATELY) m_triggerTimer.MarkInvalid();
        else
        {
            FP interval = m_blackboard.GetFpOrDefault("interval", (FP)config.data.triggerInterval, false);
            m_triggerCnt = m_blackboard.GetIntOrDefault("trig_cnt", m_triggerCnt, false);
            m_triggerTimer.Reset(interval, config.data.waitFirstTriggerInterval);
            FP first = m_blackboard.GetFpOrDefault("first_trigger_interval", (FP)config.data.firstTriggerInterval, false);
            if (MathUtil.GE(first, (FP)0)) m_triggerTimer.SetRemainingTime(first);
        }
        triggerable = m_triggerCnt > 0;
        m_stackCnt = 1;
        m_refreshRemainingTimeWhenStackMax = config.data.refreshRemainingTimeWhenStackMax;
        m_clearAllStackCntWhenTimeUp = config.data.clearAllStackCntWhenTimeUp;
        if (m_abnormalResistanceMask != 0)
        {
            for (int i = 0; i < (int)AbnormalFlag.E_NUM; ++i) m_abnormalResistance[i] = (FP)0;
            m_abnormalResistanceMask = 0;
        }
        _LoadAttributesModifier(config.data.attributes, m_stackCnt);
        _LoadActions(config.template.eventToActions);
        priority = _CalculatePriority(config.data);
        if (!config.data.independentCharacterSource) overrideKey = config.data.GetOverrideKey();
        else
        {
            var character = source as Character;
            var independent = HGString.Format("{0}{1}", config.data.GetOverrideKey(), "^");
            if (character == null) overrideKey = container.GetOverrideKeyCandidate(independent);
            else
            {
                overrideKey = HGString.Format("{0}{1}", independent, character.cardUid);
                container.EnsureOverrideIndependentKey(independent, overrideKey);
            }
        }
        m_isStatusResistable = _InitIsStatusResistable();
        m_canSlowDown = m_isStatusResistable && m_data.templateKey != BattleMiscDB.data.miscConfig.slowDownTemplateKey;
        m_isEpBreakBuff = _InitIsEpBreakBuff();
        _InitShieldSource();
    }
    [Rva(0x6c15c0)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler)
    {
        if (!isEnabled)
        {
            addition = multiplier = finalAddition = (FP)0;
            finalScaler = (FP)1f;
            return false;
        }
        int index = (int)attribute;
        addition = m_attributeAdditions[index];
        multiplier = m_attributeMultipliers[index];
        finalAddition = m_attributeFinalAdditions[index];
        finalScaler = m_attributeFinalScalers[index];
        return true;
    }
    [Rva(0x6c13c0)] public FP GetAbnormalResistance(int abnormalFlagIndex) { return isEnabled?(FP)m_stackCnt*m_abnormalResistance[abnormalFlagIndex]:FP.Zero; }
    [Rva(0x6c9790)] public void TryUpdateAbnormalResistance(AbnormalFlag abnormalFlag, FP perStackValue) { throw new NoImpl(0x6c9790); }
    [Rva(0x6cd430)] public void _MarkAbnormalResistanceDirty(int abnormalFlagIndex) { throw new NoImpl(0x6cd430); }
    [Rva(0x6cdd00)] public void _ResetTriggerTimer() { throw new NoImpl(0x6cdd00); }
    [Rva(0x6c9660)] public bool Trigger(bool force)
    {
        if (isFinished || !isEnabled || (m_triggerCnt == 0 && !force)) return false;
        OnTrigger();
        return true;
    }
    [Rva(0x6c7c00)] public bool OverrideEffectKey(string effectKey)
    {
        if (string.IsNullOrEmpty(effectKey)) return false;
        this.effectKey = effectKey;
        return true;
    }
    [Rva(0x6c18f0)] public void MarkFinish(bool updateOverrideMap)
    {
        if (m_isFinished) return;
        if (!m_isBuffBeforeFinishInvoking && owner != null && _IsActionValid(Event.ON_BUFF_BEFORE_FINISH))
        {
            m_isBuffBeforeFinishInvoking = true;
            _RunActions(Event.ON_BUFF_BEFORE_FINISH, true);
        }
        m_isManuallyEnabled = false;
        _UpdateIsEnabledIfNotFinished();
        m_isFinished = true; ++_stir;
        m_isBuffBeforeFinishInvoking = false;
        ClearDerivedBuffsIfNot(updateOverrideMap);
        if (updateOverrideMap && m_container.TryGetOverrideGroup(this, out var group)) group.UpdateMe();
    }
    [Rva(0x6c0af0)] public void DecStackCntOrMarkFinish(bool updateOverrideMap, bool isTimeUp, int decCnt)
    {
        if (isTimeUp && m_clearAllStackCntWhenTimeUp) m_stackCnt = 0;
        m_stackCnt = MathUtil.Max(m_stackCnt - decCnt, 0);
        if (m_stackCnt < 1)
        {
            m_remainingTime = (FP)0;
            MarkFinish(updateOverrideMap);
        }
        else
        {
            m_remainingTime = m_lifeTime;
            _DoUpdateStack();
        }
    }
    [Rva(0x6ce7e0)] public void _SetAttributeModifier(AttributeType attribute, FP addition, FP scale, FP finalAddition, FP finalScaler) { throw new NoImpl(0x6ce7e0); }
    [Rva(0x6ce940)] public void _SetAttributeModifier(AttributeType attribute, AttributeModifierData.AttributeModifier.FormulaItemType formula, FP value) { throw new NoImpl(0x6ce940); }
    [Rva(0x6c9ad0)] public void TryUpdateAttributeModifier(AttributeType attribute, FP addition, FP scale, FP finalAddition, FP finalScaler)
    {
        int i = (int)attribute;
        if (MathUtil.Equals(m_attributeAdditions[i], addition) && MathUtil.Equals(m_attributeMultipliers[i], scale)
            && MathUtil.Equals(m_attributeFinalAdditions[i], finalAddition) && MathUtil.Equals(m_attributeFinalScalers[i], finalScaler)) return;
        m_attributeAdditions[i] = addition;
        m_attributeMultipliers[i] = scale;
        m_attributeFinalAdditions[i] = finalAddition;
        m_attributeFinalScalers[i] = finalScaler;
        _MarkAttributeDirty(attribute);
    }
    [Rva(0x6ca1d0)] public bool TryUpdatePriorityBlackboardValue(string blackboardKey, FP value) { throw new NoImpl(0x6ca1d0); }
    [Rva(0x6ca320)] public bool TryUpdatePriorityBlackboardValue(string[] blackboardKeys, Blackboard externalblackboard) { throw new NoImpl(0x6ca320); }
    [Rva(0x6cdc20)] public void _RefreshPriorityAfterBlackboardChange() { throw new NoImpl(0x6cdc20); }
    [Rva(0x6c99c0)] public void TryUpdateAttributeModifier(AttributeType attribute, FP addition, FP scale, FP finalAddition) { TryUpdateAttributeModifier(attribute,addition,scale,finalAddition,FP.One); }
    [Rva(0x6c9e30)] public void TryUpdateAttributeModifier(AttributeType attribute, FP addition, FP scale)
    {
        TryUpdateAttributeModifier(attribute, addition, scale, FP.Zero, FP.One);
    }
    [Rva(0x6ca0d0)] public void TryUpdateAttributeModifier(AttributeType attribute, FP addition)
    {
        TryUpdateAttributeModifier(attribute, addition, FP.Zero, FP.Zero, FP.One);
    }
    [Rva(0x6c9f40)] public void TryUpdateAttributeModifier(AttributeType attribute, AttributeModifierData.AttributeModifier.FormulaItemType formula, FP value)
    {
        if (CheckAttributeModifier(attribute, formula, value)) return;
        int index = (int)attribute;
        switch (formula)
        {
            case AttributeModifierData.AttributeModifier.FormulaItemType.ADDITION: m_attributeAdditions[index] = value; break;
            case AttributeModifierData.AttributeModifier.FormulaItemType.MULTIPLIER: m_attributeMultipliers[index] = value; break;
            case AttributeModifierData.AttributeModifier.FormulaItemType.FINAL_ADDITION: m_attributeFinalAdditions[index] = value; break;
            case AttributeModifierData.AttributeModifier.FormulaItemType.FINAL_SCALER: m_attributeFinalScalers[index] = value; break;
        }
        _MarkAttributeDirty(attribute);
    }
    [Rva(0x6c0230)] public bool CheckAttributeModifier(AttributeType attribute, AttributeModifierData.AttributeModifier.FormulaItemType type, FP value)
    {
        int index = (int)attribute;
        switch (type)
        {
            case AttributeModifierData.AttributeModifier.FormulaItemType.ADDITION: return MathUtil.Equals(m_attributeAdditions[index], value);
            case AttributeModifierData.AttributeModifier.FormulaItemType.MULTIPLIER: return MathUtil.Equals(m_attributeMultipliers[index], value);
            case AttributeModifierData.AttributeModifier.FormulaItemType.FINAL_ADDITION: return MathUtil.Equals(m_attributeFinalAdditions[index], value);
            case AttributeModifierData.AttributeModifier.FormulaItemType.FINAL_SCALER: return MathUtil.Equals(m_attributeFinalScalers[index], value);
            default: return false;
        }
    }
    [Rva(0x6c92b0)] public override string ToString() { throw new NoImpl(0x6c92b0); }
    [Rva(0x6c0c50)] public static FP FetchDuration(BuffData data, Blackboard extraBlackboard, Blackboard extraBlackboard2)
    {
        string durationKey = string.IsNullOrEmpty(data.durationKey) ? "duration" : data.durationKey;
        var board = new Blackboard();
        if (!data.stripBlackboardParamsWithBuffKey || string.IsNullOrEmpty(data.buffKey))
        {
            board.Clear();
            if (extraBlackboard != null) board.Assign(extraBlackboard);
            if (extraBlackboard2 != null) board.Assign(extraBlackboard2);
            board.Assign(data.blackboard);
        }
        else
        {
            string prefix = string.Format("{0}.", data.buffKey);
            if (extraBlackboard != null) board.AssignByPrefix(extraBlackboard, prefix);
            if (extraBlackboard2 != null) board.AssignByPrefix(extraBlackboard2, prefix);
            board.Assign(data.blackboard);
            if (!board.ContainsKey(durationKey))
            {
                FP value = (FP)(-1);
                bool found = extraBlackboard != null && extraBlackboard.TryGetFP(durationKey, out value);
                if (extraBlackboard2 != null) found |= extraBlackboard2.TryGetFP(durationKey, out value);
                if (found) board.Assign(durationKey, value);
            }
        }
        if (!board.TryGetFP(durationKey, out FP duration)) duration = (FP)data.lifeTime;
        return Misc.GetLifeValue(duration, data.lifeTimeType, INFINITY_TIME);
    }
    [Rva(0x6bfd10)] public static void AddDerivedBuffSafe(Buff parentBuff, Buff derivedBuff, bool finishDerivedBuffIfParentFinish)
    {
        if (derivedBuff == null || parentBuff == null) return;
        if (!parentBuff.isFinished)
        {
            parentBuff.AddDerivedBuff(new ObjectPtr<Buff>(derivedBuff));
            return;
        }
        parentBuff.MarkFinish(true);
        if (finishDerivedBuffIfParentFinish) derivedBuff.MarkFinish(true);
    }
    [Rva(0x6c12d0)] public void ForceSetLifeTimeAndRemainingTime_Unsafe(FP newLifeTime)
    {
        if (m_data.lifeTimeType == LifeType.LIMITED)
        {
            m_lifeTime = newLifeTime; ++_stir;
            m_remainingTime = newLifeTime;
            return;
        }
        DLog.LogError("ForceSetLifeTimeAndRemainingTime_Unsafe: Attempt to set lifeTime of a non-limited buff.");
    }
    [Rva(0x6c9010)] public void SubtractRemainingTime(FP deltaSeconds) { throw new NoImpl(0x6c9010); }
    /// <summary>Incremented when any buff was just enabled, just finished, had its lifetime or id changed, or when any list gained or lost an entry. If unchanged, the last two passes of Tick would do nothing</summary>
    internal static int _stir;
    [Rva(0x6c2340)] public void OnAllocate()
    {
        instanceUid = ++s_globalCounter;
        m_isValid = true;
    }
    [Rva(0x6c6a80)] public void OnRecycle()
    {
        instanceUid = 0; ++_stir;
        m_isValid = false;
        _ClearEventReentryDepth();
    }
    [Rva(0x6c4270)] public void OnEnable() { owner.attributes.AddModifier(this);if((long)m_abnormalResistanceMask!=0)owner.attributes.AddAbnormalResistanceModifier(this);_RunActions((Event)0x18,true); }
    [Rva(0x6c4000)] public void OnDisable() { owner.attributes.RemoveModifier(this);if((long)m_abnormalResistanceMask!=0)owner.attributes.RemoveAbnormalResistanceModifier(this);_RunActions((Event)0x19,true); }
    [Rva(0x6c7090)] public void OnStart()
    {
        if (m_started) return;
        _RunActions(Event.ON_BUFF_START, true);
        m_started = true; ++_stir;
        owner.OnOtherBuffStart(this);
        owner.OnBuffStart(this);
    }
    [Rva(0x6c4a00)] public bool OnFinish(bool immediatelyFinishEffect)
    {
        if (m_isActuallyFinished) return false;
        m_isActuallyFinished = true;
        ClearDerivedBuffsIfNot(true);
        _RunActions(Event.ON_BUFF_FINISH, true);
        owner.attributes.RemoveModifier(this);
        if (m_abnormalResistanceMask != 0) owner.attributes.RemoveAbnormalResistanceModifier(this);
        owner.OnBuffFinish(this, immediatelyFinishEffect);
        return true;
    }
    [Rva(0x6c7a60)] public void OnTrigger()
    {
        if (!isEnabled) return;
        triggerable = m_triggerCnt > 1;
        _RunActions(Event.ON_BUFF_TRIGGER, true);
        owner.OnBuffTrigger(this);
        if (m_triggerCnt > 0) --m_triggerCnt;
    }
    [Rva(0x6c75a0)] public void OnTick(FP deltaTime)
    {
        if (!isFinished && !m_started) OnStart();
        if (isFinished) return;
        _PreprocessDeltaTime(ref deltaTime);
        if (m_isSilenceable || m_isStunnable || m_isFreezable || m_isLevitatable || m_isGroundBoundable)
            _UpdateIsEnabledIfNotFinished();
        if (isEnabled && m_triggerCnt != 0 && m_triggerTimer.isValid && m_triggerTimer.Update(deltaTime))
        {
            m_triggerTimer.Next();
            OnTrigger();
        }
        if (m_remainingTime >= (FP)0)
        {
            m_remainingTime -= deltaTime;
            if (m_remainingTime <= (FP)0) DecStackCntOrMarkFinish(true, true, 1);
        }
        m_existingTime += deltaTime;
    }
    [Rva(0x6c4e40)] public void OnLateTick()
    {
        if (isFinished || !isEnabled || !m_isLateEnabled) return;
        m_isLateEnabled = false;
        _RunActions(Event.ON_BUFF_LATE_ENABLE, true);
        owner.OnOtherBuffLateEnable(this);
    }
    [Rva(0x6bfe40)] public void AddDerivedBuff(ObjectPtr<Buff> buff)
    {
        if (buff != (ObjectPtr<Buff>)this)
        {
            m_derivedBuffs ??= new List<ObjectPtr<Buff>>();
            m_derivedBuffs.Add(buff);
        }
    }
    [Rva(0x6c06b0)] public bool ContainsAnyDerivedBuff()
    {
        if (m_derivedBuffs == null) return false;
        int count = m_derivedBuffs.Count;
        for (int i = 0; i < count; ++i)
            if (m_derivedBuffs[i].isValid) return true;
        return false;
    }
    [Rva(0x6c0800)] public bool ContainsDerivedBuff(string buffKey)
    {
        if (m_derivedBuffs == null) return false;
        int count = m_derivedBuffs.Count;
        for (int i = 0; i < count; ++i)
            if (m_derivedBuffs[i].isValid && m_derivedBuffs[i].Lock().key == buffKey) return true;
        return false;
    }
    [Rva(0x6c5e40)] public void OnOwnerBorn()
    {
        if (_IsActionValid(Event.ON_OWNER_BORN)) _RunActions(Event.ON_OWNER_BORN, true);
    }
    [Rva(0x6c64e0)] public void OnOwnerPostBorn()
    {
        if (_IsActionValid(Event.ON_OWNER_POST_BORN)) _RunActions(Event.ON_OWNER_POST_BORN, true);
    }
    [Rva(0x6c6380)] public void OnOwnerLocate()
    {
        if (_IsActionValid(Event.ON_OWNER_LOCATE)) _RunActions(Event.ON_OWNER_LOCATE, true);
    }
    [Rva(0x6c5d90)] public void OnOwnerBornExit() { if(_IsActionValid(Event.ON_OWNER_BORN_EXIT))_RunActions(Event.ON_OWNER_BORN_EXIT,true); }
    [Rva(0x6c5fa0)] public void OnOwnerFinish(Entity.FinishReason reason, Entity source)
    {
        if (Entity.IfReasonIsDeath(reason))
        {
            if (_IsActionValid(Event.ON_OWNER_KILLED))
            {
                context.m_mainTarget.Push(source);
                _RunActions(Event.ON_OWNER_KILLED, true);
                context.m_mainTarget.Pop();
            }
            if (reason != Entity.FinishReason.HP_ZERO_WITH_NO_SOURCE && source != null)
            {
                context.m_mainTarget.Push(source);
                if (_IsActionValid(Event.ON_OWNER_KILLED_BY_MAIN_TARGET))
                    _RunActions(Event.ON_OWNER_KILLED_BY_MAIN_TARGET, true);
                context.m_mainTarget.Pop();
            }
        }
        else if (reason == Entity.FinishReason.REACH_EXIT)
        {
            context.m_mainTarget.Push(source);
            if (_IsActionValid(Event.ON_OWNER_REACH_EXIT)) _RunActions(Event.ON_OWNER_REACH_EXIT, true);
            context.m_mainTarget.Pop();
        }
        context.m_mainTarget.Push(source);
        if (_IsActionValid(Event.ON_OWNER_FINISH)) _RunActions(Event.ON_OWNER_FINISH, true);
        context.m_mainTarget.Pop();
    }
    [Rva(0x6c6590)] public void OnOwnerReborn() { if(_IsActionValid(Event.ON_OWNER_REBORN))_RunActions(Event.ON_OWNER_REBORN,true); }
    [Rva(0x6c5ef0)] public void OnOwnerDying() { if (_IsActionValid(Event.ON_OWNER_DYING)) _RunActions(Event.ON_OWNER_DYING, true); }
    [Rva(0x6c4b80)] public void OnGameOver() { if (_IsActionValid(Event.ON_GAME_OVER)) _RunActions(Event.ON_GAME_OVER, true); }
    [Rva(0x6c2b80)] public void OnBeforeApplyingModifier(ref Modifier modifier) { if(_IsActionValid(Event.ON_BEFORE_APPLYING_MODIFIER))modifier=_RunActions(Event.ON_BEFORE_APPLYING_MODIFIER,true).modifier; }
    [Rva(0x6c2610)] public void OnApplyingModifier(ref Modifier modifier) { if(_IsActionValid(Event.ON_APPLYING_MODIFIER))modifier=_RunActions(Event.ON_APPLYING_MODIFIER,true).modifier; }
    [Rva(0x6c2460)] public void OnAppliedModifier(ref Modifier modifier)
    {
        if (_IsActionValid(Event.ON_APPLIED_MODIFIER)) modifier = _RunActions(Event.ON_APPLIED_MODIFIER, true).modifier;
    }
    [Rva(0x6c27c0)] public void OnApplyingSkippedModifier(ref Modifier modifier) { if (_IsActionValid(Event.ON_APPLYING_SKIPPED_MODIFIER)) modifier = _RunActions(Event.ON_APPLYING_SKIPPED_MODIFIER, true).modifier; }
    [Rva(0x6c5920)] public void OnOutputModifier(ref Modifier modifier)
    {
        if (_IsActionValid(Event.ON_OUTPUT_MODIFIER)) modifier = _RunActions(Event.ON_OUTPUT_MODIFIER, true).modifier;
    }
    [Rva(0x6c3360)] public void OnBeforeTargetApplyModifier(ref Modifier modifier)
    {
        if (_IsActionValid(Event.ON_BEFORE_TARGET_APPLY_MODIFIER)) modifier = _RunActions(Event.ON_BEFORE_TARGET_APPLY_MODIFIER, true).modifier;
    }
    [Rva(0x6c20d0)] public void OnAfterOutputDamage(ref Modifier modifier)
    {
        if (_IsActionValid(Event.ON_AFTER_OUTPUT_DAMAGE)) _RunActions(Event.ON_AFTER_OUTPUT_DAMAGE, true);
    }
    [Rva(0x6c2270)] public void OnAfterOutputHeal(ref Modifier modifier) { if(_IsActionValid(Event.ON_AFTER_OUTPUT_HEAL))_RunActions(Event.ON_AFTER_OUTPUT_HEAL,true); }
    [Rva(0x6c21a0)] public void OnAfterOutputElementDamage(ref Modifier modifier)
    {
        if (_IsActionValid(Event.ON_AFTER_OUTPUT_ELEMENT_DAMAGE)) _RunActions(Event.ON_AFTER_OUTPUT_ELEMENT_DAMAGE, true);
    }
    [Rva(0x6c3be0)] public void OnCalculateCachedProjectileDamage(ref BattleFormula.AttackInfo atkInfo)
    {
        if (_IsActionValid(Event.ON_CALCULATE_CACHED_PROJECTILE_DAMAGE)) atkInfo = _RunActions(Event.ON_CALCULATE_CACHED_PROJECTILE_DAMAGE, false).atkInfo;
    }
    [Rva(0x6c3d40)] public void OnCalculateDamage(ref BattleFormula.AttackInfo atkInfo)
    {
        if (_IsActionValid(Event.ON_CALCULATE_DAMAGE)) atkInfo = _RunActions(Event.ON_CALCULATE_DAMAGE, false).atkInfo;
    }
    [Rva(0x6c2020)] public void OnAfterCalculateDamage() { if(_IsActionValid(Event.ON_AFTER_CALCULATE_DAMAGE))_RunActions(Event.ON_AFTER_CALCULATE_DAMAGE,false); }
    [Rva(0x6c3770)] public void OnBeingCalculateDamage(ref BattleFormula.AttackInfo atkInfo) { if(_IsActionValid(Event.ON_BEING_CALCULATE_DAMAGE))atkInfo=_RunActions(Event.ON_BEING_CALCULATE_DAMAGE,true).atkInfo; }
    [Rva(0x6c7170)] public void OnTakeDamage(ref Modifier modifier)
    {
        if (_IsActionValid(Event.ON_TAKE_DAMAGE)) modifier = _RunActions(Event.ON_TAKE_DAMAGE, true).modifier;
    }
    [Rva(0x6c7320)] public void OnTakeEPDamage(ref Modifier modifier)
    {
        if (_IsActionValid(Event.ON_TAKE_EP_DAMAGE)) modifier = _RunActions(Event.ON_TAKE_EP_DAMAGE, true).modifier;
    }
    [Rva(0x6c5770)] public void OnOutputDamage(ref Modifier modifier)
    {
        if (_IsActionValid(Event.ON_OUTPUT_DAMAGE)) modifier = _RunActions(Event.ON_OUTPUT_DAMAGE, true).modifier;
    }
    [Rva(0x6c56c0)] public void OnOutputAtkOrHeal() { if(_IsActionValid(Event.ON_OUTPUT_ATK_OR_HEAL))_RunActions(Event.ON_OUTPUT_ATK_OR_HEAL,true); }
    [Rva(0x6c5610)] public void OnOutputAtkOrHealEachSpell() { if(_IsActionValid(Event.ON_OUTPUT_ATK_OR_HEAL_EACH_SPELL))_RunActions(Event.ON_OUTPUT_ATK_OR_HEAL_EACH_SPELL,true); }
    [Rva(0x6c4850)] public void OnEvadeDamage(ref Modifier modifier) { if(_IsActionValid(Event.ON_EVADE_DAMAGE))modifier=_RunActions(Event.ON_EVADE_DAMAGE,true).modifier; }
    [Rva(0x6c3980)] public void OnBlockDamage(ref Modifier modifier) { if(_IsActionValid(Event.ON_BLOCK_DAMAGE))modifier=_RunActions(Event.ON_BLOCK_DAMAGE,true).modifier; }
    [Rva(0x6c74d0)] public void OnTargetKilled(Entity target)
    {
        if (_IsActionValid(Event.ON_TARGET_KILLED)) _RunActions(Event.ON_TARGET_KILLED, false);
    }
    [Rva(0x6c1ec0)] public void OnAbilityStart() { if(_IsActionValid(Event.ON_ABILITY_START))_RunActions(Event.ON_ABILITY_START,true); }
    [Rva(0x6c54b0)] public void OnOtherBuffStart()
    {
        if (_IsActionValid(Event.ON_OTHER_BUFF_START)) _RunActions(Event.ON_OTHER_BUFF_START, true);
    }
    [Rva(0x6c5400)] public void OnOtherBuffLateEnable()
    {
        if (_IsActionValid(Event.ON_OTHER_BUFF_LATE_ENABLE)) _RunActions(Event.ON_OTHER_BUFF_LATE_ENABLE, true);
    }
    [Rva(0x6c1cb0)] public void OnAbilityFinish() { if(_IsActionValid(Event.ON_ABILITY_FINISH))_RunActions(Event.ON_ABILITY_FINISH,true); }
    [Rva(0x6c2a20)] public void OnBeforeAbilitySpellOn() { if(_IsActionValid(Event.ON_BEFORE_ABILITY_SPELL_ON))_RunActions(Event.ON_BEFORE_ABILITY_SPELL_ON,true); }
    [Rva(0x6c1e10)] public void OnAbilitySpellOn()
    {
        if (_IsActionValid(Event.ON_ABILITY_SPELL_ON)) _RunActions(Event.ON_ABILITY_SPELL_ON, true);
    }
    [Rva(0x6c1c00)] public void OnAbilityCastOnTarget() { if(_IsActionValid(Event.ON_ABILITY_CAST_ON_TARGET))_RunActions(Event.ON_ABILITY_CAST_ON_TARGET,false); }
    [Rva(0x6c6f30)] public void OnSkillStart()
    {
        if (_IsActionValid(Event.ON_SKILL_START)) _RunActions(Event.ON_SKILL_START, true);
    }
    [Rva(0x6c7900)] public void OnToggleSkillStart() { if(_IsActionValid(Event.ON_TOGGLE_SKILL_START))_RunActions(Event.ON_TOGGLE_SKILL_START,true); }
    [Rva(0x6c6e80)] public void OnSkillRetriggered() { if(_IsActionValid(Event.ON_SKILL_RETRIGGERED))_RunActions(Event.ON_SKILL_RETRIGGERED,true); }
    [Rva(0x6c6d20)] public void OnSkillCastSucceed() { if(_IsActionValid(Event.ON_SKILL_CAST_SUCCEED))_RunActions(Event.ON_SKILL_CAST_SUCCEED,true); }
    [Rva(0x6c6dd0)] public void OnSkillFinish()
    {
        if (_IsActionValid(Event.ON_SKILL_FINISH)) _RunActions(Event.ON_SKILL_FINISH, true);
    }
    [Rva(0x6c2d30)] public void OnBeforeAttack() { if(_IsActionValid(Event.ON_BEFORE_ATTACK))_RunActions(Event.ON_BEFORE_ATTACK,true); }
    [Rva(0x6c1f70)] public void OnAfterAttack()
    {
        if (_IsActionValid(Event.ON_AFTER_ATTACK)) _RunActions(Event.ON_AFTER_ATTACK, true);
    }
    [Rva(0x6c35c0)] public void OnBeforeTrySetHpZero(ref Modifier modifier) { if(_IsActionValid(Event.ON_BEFORE_TRY_SET_HP_ZERO))modifier=_RunActions(Event.ON_BEFORE_TRY_SET_HP_ZERO,true).modifier; }
    [Rva(0x6c67a0)] public void OnPostTrySetHpZero() { if(_IsActionValid(Event.ON_POST_TRY_SET_HP_ZERO))_RunActions(Event.ON_POST_TRY_SET_HP_ZERO,true); }
    [Rva(0x6c3510)] public void OnBeforeTrySetEpZero() { if(_IsActionValid(Event.ON_BEFORE_TRY_SET_EP_ZERO))_RunActions(Event.ON_BEFORE_TRY_SET_EP_ZERO,true); }
    [Rva(0x6c2e90)] public void OnBeforeDisappear() { if(_IsActionValid(Event.ON_BEFORE_DISAPPEAR))_RunActions(Event.ON_BEFORE_DISAPPEAR,true); }
    [Rva(0x6c2ad0)] public void OnBeforeAppear() { if(_IsActionValid(Event.ON_BEFORE_APPEAR))_RunActions(Event.ON_BEFORE_APPEAR,true); }
    [Rva(0x6c5ad0)] public void OnOwnerAbnormalFlagDirty()
    {
        if (_IsActionValid(Event.ON_ABNORMAL_FLAG_DIRTY)) _RunActions(Event.ON_ABNORMAL_FLAG_DIRTY, true);
    }
    [Rva(0x6c5ce0)] public void OnOwnerBlockeeChanged()
    {
        if (_IsActionValid(Event.ON_OWNER_BLOCKEE_CHANGED)) _RunActions(Event.ON_OWNER_BLOCKEE_CHANGED, true);
    }
    [Rva(0x6c5c30)] public void OnOwnerBlockModeChanged() { if(_IsActionValid(Event.ON_OWNER_BLOCK_MODE_CHANGED))_RunActions(Event.ON_OWNER_BLOCK_MODE_CHANGED,true); }
    [Rva(0x6c3ea0)] public void OnCollideWithHighLand() { if(_IsActionValid(Event.ON_COLLIDE_WITH_HIGHLAND))_RunActions(Event.ON_COLLIDE_WITH_HIGHLAND,true); }
    [Rva(0x6c3200)] public void OnBeforeExitUnbalancedState() { if(_IsActionValid(Event.ON_BEFORE_EXIT_UNBALANCED_STATE))_RunActions(Event.ON_BEFORE_EXIT_UNBALANCED_STATE,true); }
    [Rva(0x6c4640)] public void OnEnterUnbalancedState() { if(_IsActionValid(Event.ON_ENTER_UNBALANCED_STATE))_RunActions(Event.ON_ENTER_UNBALANCED_STATE,true); }
    [Rva(0x6c4590)] public void OnEnterMagicCircuit() { if(_IsActionValid(Event.ON_ENTER_MAGICCIRCUIT))_RunActions(Event.ON_ENTER_MAGICCIRCUIT,true); }
    [Rva(0x6c4f30)] public void OnLeaveMagicCircuit() { if(_IsActionValid(Event.ON_LEAVE_MAGICCIRCUIT))_RunActions(Event.ON_LEAVE_MAGICCIRCUIT,true); }
    [Rva(0x6c1d60)] public void OnAbilityInterrupted() { if(_IsActionValid(Event.ON_ABILITY_INTERRUPTED))_RunActions(Event.ON_ABILITY_INTERRUPTED,true); }
    [Rva(0x6c6640)] public void OnOwnerRootTileChanged()
    {
        if (_IsActionValid(Event.ON_OWNER_ROOT_TILE_CHANGED)) _RunActions(Event.ON_OWNER_ROOT_TILE_CHANGED, true);
    }
    [Rva(0x6c5560)] public void OnOtherResistableBuffStart() { if(_IsActionValid(Event.ON_OTHER_RESISTABLE_BUFF_START))_RunActions(Event.ON_OTHER_RESISTABLE_BUFF_START,true); }
    [Rva(0x6c47a0)] public void OnEsOverZero() { if(_IsActionValid(Event.ON_ES_OVER_ZERO))_RunActions(Event.ON_ES_OVER_ZERO,true); }
    [Rva(0x6c52a0)] public void OnMotionModeChanged() { if(_IsActionValid(Event.ON_MOTION_MODE_CHANGED))_RunActions(Event.ON_MOTION_MODE_CHANGED,true); }
    [Rva(0x6c3f50)] public void OnDirectionChanged() { if(_IsActionValid(Event.ON_DIRECTION_CHANGED))_RunActions(Event.ON_DIRECTION_CHANGED,true); }
    [Rva(0x6c5350)] public void OnNightmareWake() { if(_IsActionValid(Event.ON_NIGHTMARE_WAKE))_RunActions(Event.ON_NIGHTMARE_WAKE,true); }
    [Rva(0x6c2de0)] public void OnBeforeDirectionChange() { if(_IsActionValid(Event.ON_BEFORE_DIRECTION_CHANGE))_RunActions(Event.ON_BEFORE_DIRECTION_CHANGE,true); }
    [Rva(0x6c51f0)] public void OnMakeEnemyUnbalanced() { if (_IsActionValid(Event.ON_MAKE_ENEMY_UNBALANCED)) _RunActions(Event.ON_MAKE_ENEMY_UNBALANCED, false); }
    [Rva(0x6c44e0)] public void OnEnterLevitateState() { if(_IsActionValid(Event.ON_ENTER_LEVITATE_STATE))_RunActions(Event.ON_ENTER_LEVITATE_STATE,true); }
    [Rva(0x6c41c0)] public void OnEPBreakStart() { if(_IsActionValid(Event.ON_EP_BREAK_START))_RunActions(Event.ON_EP_BREAK_START,true); }
    [Rva(0x6c2ff0)] public void OnBeforeEPBreakStart() { if(_IsActionValid(Event.ON_BEFORE_EP_BREAK_START))_RunActions(Event.ON_BEFORE_EP_BREAK_START,true); }
    [Rva(0x6c4110)] public void OnEPBreakFinish() { if(_IsActionValid(Event.ON_EP_BREAK_FINISH))_RunActions(Event.ON_EP_BREAK_FINISH,true); }
    [Rva(0x6c2f40)] public void OnBeforeEPBreakFinish() { if(_IsActionValid(Event.ON_BEFORE_EP_BREAK_FINISH))_RunActions(Event.ON_BEFORE_EP_BREAK_FINISH,true); }
    [Rva(0x6c3150)] public void OnBeforeExitLevitateState() { if(_IsActionValid(Event.ON_BEFORE_EXIT_LEVITATE_STATE))_RunActions(Event.ON_BEFORE_EXIT_LEVITATE_STATE,true); }
    [Rva(0x6c4430)] public void OnEnterGroundBoundState() { if(_IsActionValid(Event.ON_ENTER_GROUND_BOUND_STATE))_RunActions(Event.ON_ENTER_GROUND_BOUND_STATE,true); }
    [Rva(0x6c30a0)] public void OnBeforeExitGroundBoundState() { if(_IsActionValid(Event.ON_BEFORE_EXIT_GROUND_BOUND_STATE))_RunActions(Event.ON_BEFORE_EXIT_GROUND_BOUND_STATE,true); }
    [Rva(0x6c4380)] public void OnEndPulling() { if (_IsActionValid(Event.ON_END_PULLING)) _RunActions(Event.ON_END_PULLING, false); }
    [Rva(0x6c32b0)] public void OnBeforeFallDown() { if(_IsActionValid(Event.ON_BEFORE_FALLDOWN))_RunActions(Event.ON_BEFORE_FALLDOWN,false); }
    [Rva(0x6c6430)] public void OnOwnerOverlapped() { if(_IsActionValid(Event.ON_OWNER_OVERLAPPED))_RunActions(Event.ON_OWNER_OVERLAPPED,false); }
    [Rva(0x6c3b30)] public void OnBossWaveWillStart() { if(_IsActionValid(Event.ON_BOSS_WAVE_WILL_START))_RunActions(Event.ON_BOSS_WAVE_WILL_START,false); }
    [Rva(0x6c6fe0)] public void OnStageEnd() { if(_IsActionValid(Event.ON_STAGE_END))_RunActions(Event.ON_STAGE_END,false); }
    [Rva(0x6c5090)] public void OnLegionModeDrawCard() { if(_IsActionValid(Event.ON_LEGION_MODE_DRAW_CARD))_RunActions(Event.ON_LEGION_MODE_DRAW_CARD,false); }
    [Rva(0x6c5140)] public void OnLegionModeRefreshCard() { if(_IsActionValid(Event.ON_LEGION_MODE_REFRESH_CARD))_RunActions(Event.ON_LEGION_MODE_REFRESH_CARD,false); }
    [Rva(0x6c6b10)] public void OnSandboxOwnerResChanged() { if(_IsActionValid(Event.ON_SANDBOX_OWNER_RES_CHANGED))_RunActions(Event.ON_SANDBOX_OWNER_RES_CHANGED,true); }
    [Rva(0x6c2970)] public void OnAutoChessModeChanged() { if(_IsActionValid(Event.ON_AUTO_CHESS_MODE_CHANGED))_RunActions(Event.ON_AUTO_CHESS_MODE_CHANGED,true); }
    [Rva(0x6c46f0)] public void OnEntityWillOverlap() { if(_IsActionValid(Event.ON_ENTITY_WILL_OVERLAP))_RunActions(Event.ON_ENTITY_WILL_OVERLAP,false); }
    [Rva(0x6c5b80)] public void OnOwnerBeforeDead() { if(_IsActionValid(Event.ON_OWNER_BEFORE_DEAD))_RunActions(Event.ON_OWNER_BEFORE_DEAD,true); }
    [Rva(0x6c62d0)] public void OnOwnerHpFull() { if(_IsActionValid(Event.ON_OWNER_HP_FULL))_RunActions(Event.ON_OWNER_HP_FULL,true); }
    [Rva(0x6c7b50)] public void OnUnitSwitchMode() { if(_IsActionValid(Event.ON_UNIT_SWITCH_MODE))_RunActions(Event.ON_UNIT_SWITCH_MODE,false); }
    [Rva(0x6c66f0)] public void OnPalsyOverflow() { if(_IsActionValid(Event.ON_PALSY_OVERFLOW))_RunActions(Event.ON_PALSY_OVERFLOW,false); }
    [Rva(0x6c79b0)] public void OnTriggerPalsy() { if(_IsActionValid(Event.ON_TRIGGER_PALSY))_RunActions(Event.ON_TRIGGER_PALSY,false); }
    [Rva(0x6c0990)] public void CooperatePlayerDying() { throw new NoImpl(0x6c0990); }
    [Rva(0x6c0a40)] public void CooperatePlayerRevive() { throw new NoImpl(0x6c0a40); }
    [Rva(0x6c4fe0)] public void OnLegionModeDangerLevelRefresh() { if(_IsActionValid(Event.ON_LEGION_MODE_DANGER_LEVEL_REFRESH))_RunActions(Event.ON_LEGION_MODE_DANGER_LEVEL_REFRESH,false); }
    [Rva(0x6c4d90)] public void OnHalfIdleTrapCheckUpgrade() { if(_IsActionValid(Event.ON_HALF_IDLE_TRAP_CHECK_UPGRADE))_RunActions(Event.ON_HALF_IDLE_TRAP_CHECK_UPGRADE,false); }
    [Rva(0x6c4ce0)] public void OnHalfIdleKawaPolluted() { if(_IsActionValid(Event.ON_HALF_IDLE_KAWA_POLLUTED))_RunActions(Event.ON_HALF_IDLE_KAWA_POLLUTED,false); }
    [Rva(0x6c4c30)] public void OnHalfIdleKawaCleaned() { if(_IsActionValid(Event.ON_HALF_IDLE_KAWA_CLEANED))_RunActions(Event.ON_HALF_IDLE_KAWA_CLEANED,false); }
    [Rva(0x6c1790)] public void HalfIdleGainEquip() { throw new NoImpl(0x6c1790); }
    [Rva(0x6c1840)] public void HalfIdleGainTrap() { throw new NoImpl(0x6c1840); }
    [Rva(0x6c69b0)] public void OnProjectileSelectTargets(int targetCount) { if(_IsActionValid(Event.ON_PROJECTILE_SELECT_TARGETS))_RunActions(Event.ON_PROJECTILE_SELECT_TARGETS,true); }
    [Rva(0x6c6850)] public void OnProjectileBorn() { if(_IsActionValid(Event.ON_PROJECTILE_BORN))_RunActions(Event.ON_PROJECTILE_BORN,false); }
    [Rva(0x6c6900)] public void OnProjectileHitTarget() { if(_IsActionValid(Event.ON_PROJECTILE_HIT_TARGET))_RunActions(Event.ON_PROJECTILE_HIT_TARGET,false); }
    [Rva(0x6c6c70)] public void OnSandboxV3ResourceCntChange() { if(_IsActionValid(Event.ON_SANDBOX_V3_RESOURCE_CNT_CHANGE))_RunActions(Event.ON_SANDBOX_V3_RESOURCE_CNT_CHANGE,true); }
    [Rva(0x6c38d0)] public void OnBlockCntChanged() { if(_IsActionValid(Event.ON_BLOCK_CNT_CHANGE))_RunActions(Event.ON_BLOCK_CNT_CHANGE,true); }
    [Rva(0x6c6bc0)] public void OnSandboxV3RecipeChanged() { if(_IsActionValid(Event.ON_SANDBOX_V3_RECIPE_CHANGE))_RunActions(Event.ON_SANDBOX_V3_RECIPE_CHANGE,true); }
    [Rva(0x6ce230)] public Context.Snapshot _RunActions(Event ev, bool setMeAsTarget)
    {
        int index = (int)ev;
        if (!s_enableEventReentryGuard || s_eventReentryLimits[index] == 0)
            return _RunActionsCore(ev, setMeAsTarget, index);
        byte limit = s_eventReentryLimits[index];
        if (m_eventReentryDepth[index] >= limit)
        {
            _LogEventReentryBlocked(ev, index, limit);
            return BattleController.instance.context.TakeSnapshot();
        }
        uint uid = instanceUid;
        ++m_eventReentryDepth[index];
        try { return _RunActionsCore(ev, setMeAsTarget, index); }
        finally
        {
            // 0x6b5840: the same pooled object can now belong to a new buff.
            if (instanceUid == uid && m_eventReentryDepth[index] > 0)
                --m_eventReentryDepth[index];
        }
    }
    [Rva(0x6cddb0)] public Context.Snapshot _RunActionsCore(Event ev, bool setMeAsTarget, int evIndex)
    {
        var context = this.context; var owner = this.owner; bool alive = owner.alive;
        context._Enter(this, source, owner, setMeAsTarget, alive ? owner.rootTile : null, alive, out var snapshot);
        var guard = new Context.ChangeGuard { m_context = context };
        try
        {
            var actions = m_actions[evIndex];
            Action.ActionUtil.RunActions(actions, Action.ActionNode.SourceType.FROM_BUFF, m_blackboard, ref snapshot);
            return snapshot;
        }
        finally { guard.Dispose(); }
    }
    [Rva(0x6cc7c0)] public void _LoadAttributesModifier(AttributeModifierData data, int stackCnt)
    {
        abnormalFlagMask = _CalcAbnormalMask(data.abnormalFlags);
        abnormalImmuneMask = _CalcAbnormalMask(data.abnormalImmunes);
        abnormalAntiMask = _CalcAbnormalMask(data.abnormalAntis);
        abnormalComboMask = _CalcAbnormalCombo(data.abnormalCombos);
        abnormalComboImmuneMask = _CalcAbnormalCombo(data.abnormalComboImmunes);
        attributeMask = 0;
        for (int i = 0; i < (int)AttributeType.E_NUM; ++i)
        {
            m_attributeAdditions[i] = (FP)0;
            m_attributeFinalAdditions[i] = (FP)0;
            m_attributeMultipliers[i] = (FP)0;
            m_attributeFinalScalers[i] = (FP)1f;
        }
        if (data.attributeModifiers != null)
        {
            for (int i = 0; i < data.attributeModifiers.Length; ++i)
            {
                var item = data.attributeModifiers[i];
                FP value = (FP)item.value;
                if (item.loadFromBlackboard && !blackboard.TryGetFP(HGString.Enum2Str(item.attributeType), out value))
                    value = (FP)item.value;
                value *= (FP)stackCnt;
                var formula = item.formulaItem;
                if (item.fetchBaseValueFromSourceEntity)
                {
                    var entity = m_source.Lock();
                    if (entity == null) continue;
                    FP basis = entity.attributes.GetValue(item.attributeType);
                    switch (formula)
                    {
                        case AttributeModifierData.AttributeModifier.FormulaItemType.ADDITION:
                        case AttributeModifierData.AttributeModifier.FormulaItemType.FINAL_ADDITION:
                            value = basis + value;
                            break;
                        case AttributeModifierData.AttributeModifier.FormulaItemType.MULTIPLIER:
                            value = basis * value;
                            formula = AttributeModifierData.AttributeModifier.FormulaItemType.ADDITION;
                            break;
                        case AttributeModifierData.AttributeModifier.FormulaItemType.FINAL_SCALER:
                            value = basis * SharedUtils.ProcessFinalScaler(value);
                            formula = AttributeModifierData.AttributeModifier.FormulaItemType.FINAL_ADDITION;
                            break;
                    }
                }
                int index = (int)item.attributeType;
                switch (formula)
                {
                    case AttributeModifierData.AttributeModifier.FormulaItemType.ADDITION:
                        m_attributeAdditions[index] += value;
                        break;
                    case AttributeModifierData.AttributeModifier.FormulaItemType.MULTIPLIER:
                        m_attributeMultipliers[index] += value;
                        break;
                    case AttributeModifierData.AttributeModifier.FormulaItemType.FINAL_ADDITION:
                        m_attributeFinalAdditions[index] += value;
                        break;
                    case AttributeModifierData.AttributeModifier.FormulaItemType.FINAL_SCALER:
                        m_attributeFinalScalers[index] *= SharedUtils.ProcessFinalScaler(value);
                        break;
                }
                attributeMask |= 1L << index;
            }
        }
        TakeSnapshotToBuffAttribute();
    }
    [Rva(0x6c0180)] public bool CheckAbnormalFlagAnti(long antiMask) { return abnormalFlagMask != (abnormalFlagMask & ~antiMask); }
    [Rva(0x6c91c0)] public void TakeSnapshotToBuffAttribute()
    {
        var entity = m_source.Lock();
        if (entity != null) m_runtimeAttributesSnapshot.TakeSnapshot(entity.attributes);
    }
    [Rva(0x6cd650)] public void _ModifyLifeTimeFinally()
    {
        if (owner == null) return;
        var enemy = owner as Enemy;
        if (enemy == null) return;
        var flags = m_data.attributes.abnormalFlags;
        if ((flags?.Contains(AbnormalFlag.LEVITATE) == true && enemy.massLevel > 3)
            || (flags?.Contains(AbnormalFlag.GROUND_BOUND) == true && enemy.massLevel >= 4))
            m_lifeTime /= (FP)2;
    }
    [Rva(0x6cc5a0)] public void _LoadActions(BuffTemplate.EventToActionMap eventToActions)
    {
        for (int i = 0; i < EVENT_NUM; ++i) m_actions[i] = null;
        for (int i = 0; i < eventToActions.Count; ++i)
            m_actions[(int)eventToActions[i].Key] = eventToActions[i].Value.Value;
    }
    [Rva(0x6cd540)] public void _MarkAttributeDirty(AttributeType attribute)
    {
        attributeMask |= 1L << (int)attribute;
        if (isEnabled) owner.attributes.AddModifierToSingleAttribute(this, attribute);
    }
    [Rva(0x6ca9a0)] public long _CalcAbnormalMask(IList<AbnormalFlag> flags)
    {
        long mask = 0;
        if (flags == null) return mask;
        for (int i = 0; i < flags.Count; ++i) mask |= 1L << (int)flags[i];
        return mask;
    }
    [Rva(0x6ca780)] public long _CalcAbnormalCombo(IList<AbnormalCombo> combos)
    {
        long mask = 0;
        if (combos == null) return mask;
        for (int i = 0; i < combos.Count; ++i) mask |= 1L << (int)combos[i];
        return mask;
    }
    [Rva(0x6cabc0)] public int _CalculatePriority(BuffConfig config) { throw new NoImpl(0x6cabc0); }
    [Rva(0x6cac60)] public int _CalculatePriority(BuffData data)
    {
        if (!data.isAutoPriority) return data.priority;
        FP total = (FP)0;
        if (data.priorityBBKeys != null && data.priorityBBKeys.Length != 0)
        {
            foreach (var k in data.priorityBBKeys)
                total += TSMath.Abs(m_blackboard.GetFpOrDefault(k, (FP)0, true));
        }
        else
        {
            for (int i = 0; i < (int)AttributeType.E_NUM; ++i)
                total += m_attributeAdditions[i] + m_attributeMultipliers[i] + m_attributeFinalAdditions[i];
        }
        return MathUtil.RoundToInt(total * (FP)1000f);
    }
    [Rva(0x6cb470)] public void _DoUpdateStack()
    {
        if (m_maxValidStackCnt < 0 || m_stackCnt <= m_maxValidStackCnt)
        {
            _LoadAttributesModifier(m_data.attributes, m_stackCnt);
            owner.attributes.MarkAttributesDirty(attributeMask);
        }
        if (m_abnormalResistanceMask != 0 && isEnabled)
            owner.attributes.MarkAbnormalResistanceDirty(m_abnormalResistanceMask);
    }
    [Rva(0x6ca4f0)] public void _AddStack(Buff buff)
    {
        ++m_stackCnt;
        m_remainingTime = TSMath.Max(m_remainingTime, buff.remainingTime);
        _DoUpdateStack();
    }
    [Rva(0x6cb7b0)] public void _FillRemainingTimeWhenStackMax(Buff buff) { m_remainingTime=TSMath.Max(m_remainingTime,buff.remainingTime); }
    [Rva(0x6cb890)] public void _FillRemainingTime(Buff buff)
    {
        m_remainingTime = buff.lifeTime >= (FP)0 ? TSMath.Max(buff.lifeTime, m_remainingTime) : buff.lifeTime;
        m_existingTime += buff.existingTime;
        if (owner != null) owner.OnBuffExtend(this, buff);
    }
    [Rva(0x6cb5b0)] public void _ExtendRemainingTime(Buff buff) { if(buff.lifeTime>=(FP)0){m_remainingTime=buff.lifeTime+m_remainingTime;m_lifeTime=m_lifeTime+buff.lifeTime;++_stir;}m_existingTime=m_existingTime+buff.existingTime;if(owner!=null)owner.OnBuffExtend(this,buff); }
    [Rva(0x6cec30)] public void _UpdateIsEnabledIfNotFinished()
    {
        bool enabled = m_isManuallyEnabled;
        var entity = owner;
        if ((m_isSilenceable && entity != null && entity.isSilenced)
            || (m_isStunnable && entity != null && entity.isStunned)
            || (m_isFreezable && entity != null && entity.isFrozen)
            || (m_isLevitatable && entity != null && entity.isActuallyLevitate)
            || (m_isGroundBoundable && entity != null && entity.isActuallyGroundBound))
            enabled = false;
        if (m_isActuallyEnabled == enabled) return;
        m_isActuallyEnabled = enabled;
        if (enabled)
        {
            m_isLateEnabled = true; ++_stir;
            owner.attributes.AddModifier(this);
            if (m_abnormalResistanceMask != 0) owner.attributes.AddAbnormalResistanceModifier(this);
        }
        else
        {
            owner.attributes.RemoveModifier(this);
            if (m_abnormalResistanceMask != 0) owner.attributes.RemoveAbnormalResistanceModifier(this);
        }
        _RunActions(enabled ? Event.ON_BUFF_ENABLE : Event.ON_BUFF_DISABLE, true);
    }
    [Rva(0x6cc0b0)] public bool _InitIsStatusResistable()
    {
        if (m_data.statusResistable == BuffData.StatusResistable.YES) return true;
        if (m_data.statusResistable == BuffData.StatusResistable.AUTOMATIC)
            foreach (var flag in ABFLAGS_IS_AUTO_STATUS_RESISTABLE)
                if ((abnormalFlagMask & (1L << (int)flag)) > 0) return true;
        return false;
    }
    [Rva(0x6cbc80)] public bool _InitCanSlowDown(bool isResistable) { throw new NoImpl(0x6cbc80); }
    [Rva(0x6cbd60)] public bool _InitIsEpBreakBuff()
    {
        foreach (var pair in EPBreakBuffDB.instance)
            if (pair.Value.elementBuffs.Contains(key)) return true;
        return false;
    }
    [Rva(0x6ca5e0)] public bool _AutoCalcIsStatusResistable() { throw new NoImpl(0x6ca5e0); }
    [Rva(0x6cd970)] public void _PreprocessDeltaTime(ref FP deltaTime)
    {
        if (m_isStatusResistable)
        {
            FP resistance = _GetAbnormalResistanceForThisBuff();
            FP divisor = TSMath.Max((FP)0.001f, owner.oneMinusStatusResistance * (FP.One - resistance));
            if (MathUtil.Equals(divisor, (FP)0)) divisor = MathUtil.FP_LARGE_EPS;
            deltaTime /= divisor;
        }
        if (m_isEpBreakBuff) deltaTime *= owner.epBreakRecoverSpeed;
        if (m_canSlowDown) deltaTime *= owner.slowDown;
    }
    [Rva(0x6cba70)] public FP _GetAbnormalResistanceForThisBuff()
    {
        if (abnormalFlagMask == 0 || owner == null) return FP.Zero;
        FP result = (FP)0;
        for (int i = 0; i < (int)AbnormalFlag.E_NUM; ++i)
        {
            if ((abnormalFlagMask & (1L << i)) <= 0) continue;
            FP resistance = owner.GetAbnormalResistance((AbnormalFlag)i);
            if (resistance > result) result = resistance;
        }
        return result;
    }
    [Rva(0x6c0fa0)] public void FinishDerivedBuff(string buffKey, bool decCntIfStack, bool updateOverrideMap)
    {
        if (m_derivedBuffs == null) return;
        for (int i = 0; i < m_derivedBuffs.Count; ++i)
        {
            if (!m_derivedBuffs[i].isValid) continue;
            var buff = m_derivedBuffs[i].Lock();
            if (buff.key != buffKey) continue;
            if (decCntIfStack) buff.DecStackCntOrMarkFinish(updateOverrideMap, false, 1);
            else buff.MarkFinish(updateOverrideMap);
        }
    }
    [Rva(0x6c0390)] public void ClearDerivedBuffsIfNot(bool updateOverrideMap)
    {
        if (m_derivedBuffs == null) return;
        for (int i = 0; i < m_derivedBuffs.Count; ++i)
            if (m_derivedBuffs[i].isValid) m_derivedBuffs[i].Lock().MarkFinish(updateOverrideMap);
        m_derivedBuffs.Clear();
    }
    [Rva(0x6cf040)] public void _UpdateOverrideMap() { throw new NoImpl(0x6cf040); }
    [Rva(0x6c0060)] public Entity.ShieldUIController.ShieldData CalculateShieldData() { throw new NoImpl(0x6c0060); }
    [Rva(0x6cc2d0)] public void _InitShieldSource()
    {
        hasShield = false;
        var actions = m_actions[(int)Event.ON_TAKE_DAMAGE];
        if (actions == null) return;
        foreach (var node in actions)
        {
            if (node is Action.Nodes.BlockDamage block && block.showShieldUI)
            {
                hasShield = true;
                m_shieldMask = block.damageMask;
                return;
            }
        }
    }
    [Rva(0x6c14e0)] public static byte GetEventReentryLimit(Event ev) { throw new NoImpl(0x6c14e0); }
    [Rva(0x6c8f20)] public static void SetEventReentryLimit(Event ev, byte limit) { throw new NoImpl(0x6c8f20); }
    [Rva(0x6cb000)] public static byte[] _CreateEventReentryLimits() { throw new NoImpl(0x6cb000); }
    [Rva(0x6caf70)] public void _ClearEventReentryDepth()
    {
        if (m_eventReentryDepth != null) Array.Clear(m_eventReentryDepth, 0, m_eventReentryDepth.Length);
    }
    [Rva(0x6cd8b0)] public void _OnEventReentryBlocked(Event ev, int evIndex, byte limit)
    {
        _LogEventReentryBlocked(ev, evIndex, limit);
    }
    [Rva(0x6cea60)] public bool _TryConsumeReentryBlockLogSlot()
    {
        int frame = Time.frameCount;
        if (s_reentryBlockLogFrame != frame)
        {
            s_reentryBlockLogFrame = frame;
            s_reentryBlockLogsThisFrame = 0;
        }
        if (s_reentryBlockLogsThisFrame < MAX_EVENT_REENTRY_BLOCK_LOGS_PER_FRAME)
        {
            ++s_reentryBlockLogsThisFrame;
            return true;
        }
        if (s_reentryBlockLogsThisFrame == MAX_EVENT_REENTRY_BLOCK_LOGS_PER_FRAME)
        {
            ++s_reentryBlockLogsThisFrame;
            DLog.LogError(LogChannel.BATTLE_BUFF, "[BuffReentry] Event reentry blocked: further logs suppressed this frame.");
        }
        return false;
    }
    [Rva(0x6cd0a0)] public void _LogEventReentryBlocked(Event ev, int evIndex, byte limit)
    {
        if (!_TryConsumeReentryBlockLogSlot()) return;
        string message = HGString.Format(
            "[BuffReentry] Event reentry blocked. buff={0} buffTemplateKey={1} ev={2} depth={3}",
            key ?? "null", templateKey ?? "null", HGString.Enum2Str(ev), HGString.Int2Str(m_eventReentryDepth[evIndex]));
        DLog.LogError(LogChannel.BATTLE_BUFF, message);
    }
    static Buff() { } // .cctor 0x6cf0f0: static data is imported from original memory

    public partial class DoubleBufferedBuffList : DoubleBufferedList<ObjectPtr<Buff>>
    {
        [Rva(0x6f9820)] public bool Remove(Buff buff)
        {
            if (buff == null) return false;
            for (int i = m_internalList.Count - 1; i >= 0; --i)
            {
                if (!m_internalList[i].isValid || m_internalList[i].Lock().instanceUid != buff.instanceUid) continue;
                m_internalList.RemoveAt(i);
                return true;
            }
            return false;
        }
        [Rva(0x6f9560)] public void ClearInvalidElementsIfNotLoop() { throw new NoImpl(0x6f9560); }
        [Rva(0x6f9690)] public void ClearWithWhiteList(List<string> whiteList) { for(int i=m_internalList.Count-1;i>0;--i){var buff=m_internalList[i].Lock();if(buff==null || whiteList.Contains(buff.key))continue;if(buff.isFinished)m_internalList.RemoveAt(i);else buff.needRemove=true;} }
        [Rva(0x6f99f0)] public DoubleBufferedBuffList()
        {
            // DoubleBufferedList<ObjectPtr<Buff>> initializes its own lists.
        }
    }

    public partial class SortedDoubleBufferedBuffList : DoubleBufferedBuffList
    {
        [Rva(0x6fa6e0)] public override void Add(ObjectPtr<Buff> element)
        {
            if (!element.isValid)
            {
                base.Add(element);
                return;
            }
            var buff = element.Lock();
            int i = m_internalList.Count - 1;
            for (; i >= 0; --i)
            {
                if (!m_internalList[i].isValid) continue;
                if (buff.onEventPriority <= m_internalList[i].Lock().onEventPriority) break;
            }
            m_internalList.Insert(i + 1, element);
        }
        [Rva(0x6fa940)] public SortedDoubleBufferedBuffList()
        {
            // The base constructor initializes the double buffer.
        }
    }

    public partial class OverrideGroup
    {
        public PriorityQueue<Buff> m_queue;
        public BuffData.OverrideType m_type;
        public int m_maxStackCnt;
        public int m_maxValidStackCnt;

        public int stackCnt
        {
            [Rva(0x6fa650)] get
            {
                if (m_type != BuffData.OverrideType.STACK || m_queue.count < 1) return 0;
                return m_queue[0].m_stackCnt;
            }
        }
        [Rva(0x6fa5b0)] public OverrideGroup(Buff initialBuff)
        {
            m_queue = new PriorityQueue<Buff>();
            _LoadFromInitialBuff(initialBuff);
        }
        [Rva(0x6f9d10)] public void ResetWithBuff(Buff initialBuff)
        {
            if (m_queue == null) m_queue = new PriorityQueue<Buff>();
            else m_queue.Clear();
            _LoadFromInitialBuff(initialBuff);
        }
        [Rva(0x6fa4a0)] public void _LoadFromInitialBuff(Buff initialBuff)
        {
            m_type = initialBuff.m_data.overrideType;
            if (m_type != BuffData.OverrideType.STACK)
            {
                m_maxStackCnt = 1;
                m_maxValidStackCnt = -1;
                return;
            }
            m_maxStackCnt = initialBuff.blackboard.GetIntOrDefault("max_stack_cnt", initialBuff.m_data.maxStackCnt, true);
            m_maxValidStackCnt = initialBuff.blackboard.GetIntOrDefault("max_valid_stack_cnt", initialBuff.m_data.maxValidStackCnt, true);
        }
        [Rva(0x6f9a60)] public bool Add(Buff buff) { throw new NoImpl(0x6f9a60); }
        [Rva(0x6f9ca0)] public void Remove(Buff buff)
        {
            if (m_queue.Remove(buff)) _DoUpdateInternal();
        }
        [Rva(0x6f9dd0)] public int SafeCount() { throw new NoImpl(0x6f9dd0); }
        [Rva(0x6f9f20)] public void UpdateMe()
        {
            _DoUpdateInternal();
        }
        [Rva(0x6f9c10)] public void RefreshPriority(Buff buff) { throw new NoImpl(0x6f9c10); }
        [Rva(0x6f9b40)] public void Clear() { for(int i=0;i<m_queue.count;i++)m_queue[i].MarkFinish(false); }
        [Rva(0x6f9c00)] public void ExtendStackCnt(int extend) { throw new NoImpl(0x6f9c00); }
        [Rva(0x6f9e20)] public void SetMaxStackCnt(int count, bool updateCurrentStack)
        {
            if (m_type != BuffData.OverrideType.STACK) return;
            m_maxStackCnt = count;
            if (m_queue.count > 0 && updateCurrentStack)
                m_queue[0].m_stackCnt = MathUtil.Min(m_queue[0].m_stackCnt, m_maxStackCnt);
        }
        [Rva(0x6f9f30)] public bool _DoAddInternal(Buff buff)
        {
            switch (m_type)
            {
                case BuffData.OverrideType.DEFAULT:
                    break;
                case BuffData.OverrideType.STACK:
                    if (m_queue.isEmpty)
                    {
                        m_queue.Add(buff);
                        m_queue[0].m_maxValidStackCnt = m_maxValidStackCnt;
                        return true;
                    }
                    if (m_maxStackCnt >= 0 && m_maxStackCnt < m_queue[0].m_stackCnt + 1)
                    {
                        if (m_queue[0].m_stackCnt != m_maxStackCnt || !m_queue[0].m_refreshRemainingTimeWhenStackMax) return false;
                        m_queue[0].m_maxValidStackCnt = m_maxValidStackCnt;
                        m_queue[0]._FillRemainingTimeWhenStackMax(buff);
                        return false;
                    }
                    m_queue[0].m_maxValidStackCnt = m_maxValidStackCnt;
                    m_queue[0]._AddStack(buff);
                    return false;
                case BuffData.OverrideType.UNIQUE:
                    if (!m_queue.isEmpty) return false;
                    break;
                case BuffData.OverrideType.EXTEND:
                    if (m_queue.isEmpty) break;
                    m_queue[0]._FillRemainingTime(buff);
                    if (!m_queue[0].m_data.takeSnapshotWhenExtend) return false;
                    m_queue[0].TakeSnapshotToBuffAttribute();
                    if (m_queue[0].m_blackboard != null) m_queue[0].m_blackboard.Assign(buff.m_blackboard);
                    return false;
                case BuffData.OverrideType.EXTEND_TIME:
                    if (m_queue.isEmpty) break;
                    m_queue[0]._ExtendRemainingTime(buff);
                    return false;
                default:
                    return false;
            }
            m_queue.Add(buff);
            return true;
        }
        [Rva(0x6fa390)] public void _DoUpdateInternal()
        {
            if (m_queue.count == 0) return;
            bool found = false;
            for (int i = 0; i < m_queue.count; ++i)
            {
                var buff = m_queue[i];
                bool enable = !found && !buff.isFinished;
                if (enable) found = true;
                buff.isEnabled = enable;
            }
        }
        protected OverrideGroup() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class BuffContainer
    {
        public SortedDoubleBufferedBuffList m_buffs;
        public Dictionary<string, OverrideGroup> m_buffOverrideMap;
        public Dictionary<uint, Buff> m_buffUidMap;

        public Entity owner { get; set; }
        public Attributes attributes
        {
            [Rva(0x6f2d50)] get
            {
                return owner.attributes;
            }
        }
        public Context context
        {
            [Rva(0x6f2e80)] get
            {
                return BattleController.instance.context;
            }
        }
        public int buffCnt
        {
            [Rva(0x6f2e00)] get { throw new NoImpl(0x6f2e00); }
        }
        public Torappu.ObjectPool.ObjectPool<Buff> pool
        {
            [Rva(0x6f2f60)] get
            {
                return BattleController.instance.buffPool;
            }
        }
        [Rva(0x6d87d0)] public static Buff CreateBuff() { return new Buff(); }
        [Rva(0x6f2ba0)] public BuffContainer(Entity owner) { m_buffs=new SortedDoubleBufferedBuffList();m_buffOverrideMap=new Dictionary<string,OverrideGroup>();m_buffUidMap=new Dictionary<uint,Buff>();this.owner=owner; }
        [Rva(0x6db390)] public Buff NewBuff(BuffConfig input, Entity source, Ability ability, Blackboard extraBlackboard, Blackboard extraBlackboard2, Projectile sourceProjectile, string customOverrideEffectKey)
        {
            _CheckFinishedBuffs();
            if (!_CheckThroughBuffAbnormalAnti(input.data)) return null;
            var flags = input.data.attributes.abnormalFlags;
            if (flags?.Contains(AbnormalFlag.LEVITATE) == true)
            {
                var entity = owner as Enemy;
                if (entity == null || (entity.rawChangeableMotionMode != MotionMode.WALK && !entity.isGroundBound)) return null;
                if (entity.isLevitate && !flags.Contains(AbnormalFlag.FORCE_LEVITATE)) return null;
            }
            if (flags?.Contains(AbnormalFlag.GROUND_BOUND) == true)
            {
                var entity = owner as Enemy;
                if (entity == null || (entity.rawChangeableMotionMode != MotionMode.FLY && !entity.isLevitate)) return null;
                if (entity.isGroundBound) return null;
            }
            if (source != null && source.attributes.GetAbnormalFlag(AbnormalFlag.BUFF_ADD_CAN_BE_CANCELED_IF_DEFENSE)
                && owner.attributes.GetAbnormalFlag(AbnormalFlag.DEFENSE_BUFF_ADD_IF_CANCELABLE_BUFF)) return null;
            var buff = pool.Allocate();
            buff.Reset(input, this, source, ability, extraBlackboard, extraBlackboard2, sourceProjectile);
            if (!string.IsNullOrEmpty(customOverrideEffectKey)) buff.OverrideEffectKey(customOverrideEffectKey);
            if (buff.isStatusResistable && attributes.GetAbnormalFlag(AbnormalFlag.ANTI_STATUS_RESISTABLE))
            {
                pool.Recycle(buff);
                return null;
            }
            m_buffs.Add(buff); ++_stir; _synced = false; if (_keyed) { _keys |= buff.key == null ? 0 : _Bit(buff.key); if (++_added > 48) _keyed = false; }
            m_buffUidMap.Add(buff.instanceUid, buff);
            if (owner.inited) buff.OnStart();
            _FilterBuffAbnormalAnti(buff.abnormalAntiMask);
            if (buff.isFinished)
            {
                if (!buff.m_started) return buff;
                _FinishAndRemoveBuff(buff);
                return null;
            }
            if (string.IsNullOrEmpty(buff.overrideKey))
            {
                buff.isEnabled = true;
                return buff;
            }
            var group = EnsureOverrideGroup(buff);
            for (int i = 0; i < (group.m_queue?.count ?? 0); ++i)
                if (group.m_queue[i] == buff) return buff;
            if (!group._DoAddInternal(buff))
            {
                _FinishAndRemoveBuff(buff);
                return null;
            }
            group._DoUpdateInternal();
            return buff;
        }
        [Rva(0x6d8b40)] public OverrideGroup EnsureOverrideGroup(Buff buff)
        {
            if (m_buffOverrideMap.TryGetValue(buff.overrideKey, out var group))
            {
                if (group.m_queue == null || group.m_queue.count == 0) group.ResetWithBuff(buff);
                return group;
            }
            group = new OverrideGroup(buff);
            m_buffOverrideMap.Add(buff.overrideKey, group);
            return group;
        }
        [Rva(0x6ed8a0)] public bool RemoveBuff(uint instanceUid)
        {
            if (!m_buffUidMap.TryGetValue(instanceUid, out var buff)) return false;
            buff.MarkFinish(true);
            return true;
        }
        [Rva(0x6edf40)] public void RemoveBuffs(IList<uint> instanceUids)
        {
            for (int i = 0; i < instanceUids.Count; ++i)
                if (m_buffUidMap.TryGetValue(instanceUids[i], out var buff)) buff.MarkFinish(true);
        }
        [Rva(0x6edca0)] public void RemoveBuffs(string buffKey, Buff excludedBuff)
        { if (_Lacks(buffKey)) return;
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff != null && buff != excludedBuff && buff.key == buffKey) buff.MarkFinish(true);
            }
        }
        [Rva(0x6ee1e0)] public void RemoveOneBuffByKey(string buffKey, bool checkBuffFinished) { if (_Lacks(buffKey)) return; foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey) || checkBuffFinished && buff.isFinished)continue;buff.MarkFinish(true);return;} }
        [Rva(0x6ed970)] public void RemoveBuffsByBuffSource(Entity entity, string buffKey, bool alsoClearNullSource)
        {
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff == null) continue;
                if (!(alsoClearNullSource && buff.source == null) && buff.source != entity) continue;
                if (string.IsNullOrEmpty(buffKey) || buff.key == buffKey) buff.MarkFinish(true);
            }
        }
        [Rva(0x6d6fc0)] public ReusableList<Entity> CollectBuffSourceByBuffKey_DISPOSE(string buffkey) { var list=BattleController.AllocateEntityList_DISPOSE();if(string.IsNullOrEmpty(buffkey))return list;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(string.Equals(buff.key,buffkey) && !list.Contains(buff.source))list.Add(buff.source);}return list; }
        [Rva(0x6ed650)] public void RemoveAllStatusResistableBuffs() { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(buff.m_isStatusResistable)buff.MarkFinish(true);} }
        [Rva(0x6ed3b0)] public void RemoveAllBuffsWithCertainAbnormalFlag(AbnormalFlag abnormalFlag) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(CollectionExtensions.ContainsItem(buff.m_data.attributes.abnormalFlags,abnormalFlag))buff.MarkFinish(true);} }
        [Rva(0x6ed120)] public void RemoveAllBuffsWithCertainAbnormalCombo(AbnormalCombo abnormalCombo) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if((1L<<((int)abnormalCombo&0x3f) & (long)buff.abnormalComboMask)>0)buff.MarkFinish(true);} }
        [Rva(0x6d8f50)] public void ForceRefreshFinishedBuffs() { _CheckFinishedBuffs(); }
        [Rva(0x6ee410)] public void ResetAllBuffsTriggerTimer() { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;buff._ResetTriggerTimer();} }
        [Rva(0x6d8860)] public void DecStackCntBuffsOrMarkFinish(string buffKey, bool updateOverrideMap, int decCnt, Buff excludedBuff) { if (_Lacks(buffKey)) return; foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && buff != excludedBuff && buff.key == buffKey) buff.DecStackCntOrMarkFinish(updateOverrideMap, false, decCnt); } }
        [Rva(0x6d9b90)] public Buff GetBuffByUid(uint instanceUid) { if(m_buffUidMap.TryGetValue(instanceUid,out var buff))return buff;DLog.LogError(string.Concat("[BuffContainer] there is no buff: ",instanceUid.ToString()));return null; }
        [Rva(0x6da860)] public Buff GetFirstBuffByKey(string buffKey)
        { if (_Lacks(buffKey)) return null;
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff != null && buff.key == buffKey && buff.isEnabled) return buff;
            }
            return null;
        }
        [Rva(0x6da640)] public Buff GetFirstBuffByKeyIgnoreEnabled(string buffKey) { if (_Lacks(buffKey)) return null; if (_Lacks(buffKey)) return null; foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(string.Equals(buff.key,buffKey))return buff;}return null; }
        [Rva(0x6d98c0)] public void GetAllUnfinishedBuffsByKey(string buffKey, List<Buff> outBuffs) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(!buff.isFinished && !buff.needRemove)outBuffs.Add(buff);} }
        [Rva(0x6d9590)] public void GetAllUnfinishedBuffsByKeyAndSource(string buffKey, Entity source, List<Buff> outBuffs) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(buff.source==source && !buff.isFinished && !buff.needRemove)outBuffs.Add(buff);} }
        [Rva(0x6d92d0)] public void GetAllBuffsByKey(string buffKey, List<Buff> outBuffs) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(buff.isEnabled)outBuffs.Add(buff);} }
        [Rva(0x6d8fb0)] public void GetAllBuffsByKeyAndSource(string buffKey, Entity source, List<Buff> outBuffs) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(buff.isEnabled && buff.source==source)outBuffs.Add(buff);} }
        [Rva(0x6f0560)] public bool TryGetFirstAbnormalFlagSource(AbnormalFlag abnormalFlag, out Entity source) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!buff.isEnabled || (1L<<((int)abnormalFlag&0x3f) & (long)buff.abnormalFlagMask)<1)continue;source=buff.source;return source!=null;}source=null;return false; }
        [Rva(0x6f02c0)] public bool TryGetFirstAbnormalComboSource(AbnormalCombo abnormalCombo, out Entity source) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!buff.isEnabled || (1L<<((int)abnormalCombo&0x3f) & (long)buff.abnormalComboMask)<1)continue;source=buff.source;return source!=null;}source=null;return false; }
        [Rva(0x6da3d0)] public Buff GetFirstBuffByKeyAndSource(string buffKey, Entity source)
        { if (_Lacks(buffKey)) return null;
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff != null && buff.key == buffKey && buff.isEnabled && buff.source == source) return buff;
            }
            return null;
        }
        [Rva(0x6d5ab0)] public bool CheckTriggerableBuffByKeys(string[] buffKeys, Buff excludedBuff)
        {
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff != null && buffKeys != null && Array.IndexOf(buffKeys, buff.key) >= 0
                    && buff != excludedBuff && !buff.isFinishedOrDisabled && buff.triggerable) return true;
            }
            return false;
        }
        [Rva(0x6eedd0)] public bool TriggerBuffByKeys(string[] buffKeys, Buff excludedBuff, bool force)
        {
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff != null && buffKeys != null && Array.IndexOf(buffKeys, buff.key) >= 0
                    && buff != excludedBuff && buff.Trigger(force)) return true;
            }
            return false;
        }
        [Rva(0x6eeaf0)] public bool TriggerAllBuffsByKeys(string[] buffKeys, Buff excludedBuff, bool force) { bool r=false;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(CollectionExtensions.ContainsItem(buffKeys,buff.key) && buff!=excludedBuff)r|=buff.Trigger(force);}return r; }
        [Rva(0x6f1230)] public bool TryGetOverrideGroup(string overrideKey, out OverrideGroup group)
        {
            return m_buffOverrideMap.TryGetValue(overrideKey, out group);
        }
        [Rva(0x6daba0)] public string GetOverrideKeyCandidate(string independentKey) { foreach(var k in m_buffOverrideMap.Keys)if(k.StartsWith(independentKey))return k;return independentKey; }
        [Rva(0x6d8e10)] public void EnsureOverrideIndependentKey(string independentKey, string overrideKey)
        {
            if (!m_buffOverrideMap.TryGetValue(independentKey, out var group)) return;
            if (m_buffOverrideMap.ContainsKey(overrideKey)) return;
            m_buffOverrideMap.Remove(independentKey);
            m_buffOverrideMap.Add(overrideKey, group);
        }
        [Rva(0x6f12f0)] public bool TryGetOverrideGroup(Buff buff, out OverrideGroup group)
        {
            return m_buffOverrideMap.TryGetValue(buff.overrideKey, out group);
        }
        [Rva(0x6d79d0)] public bool ContainsBuff(string buffKey)
        { if (_Lacks(buffKey)) return false;
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff != null && buff.key == buffKey && buff.isEnabled) return true;
            }
            return false;
        }
        [Rva(0x6d7570)] public bool ContainsBuffFromCertainSource(string buffKey, Entity source)
        { if (_Lacks(buffKey)) return false;
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff != null && buff.key == buffKey && buff.isEnabled && buff.source == source) return true;
            }
            return false;
        }
        [Rva(0x6d72f0)] public bool ContainsBuffFromCertainCardUid(string buffKey, uint cardUid) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;float f=buff.blackboard.GetFloatOrDefault("card_uid",0f,false);if((f>=0f?(uint)(long)f:unchecked((uint)(int)f))==cardUid)return true;}return false; }
        [Rva(0x6d77e0)] public bool ContainsBuffWithValidator(Func<Buff, bool> validator) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(validator(buff))return true;}return false; }
        [Rva(0x6d8130)] public bool ContainsStatusResistableBuff() { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(buff.m_isStatusResistable)return true;}return false; }
        [Rva(0x6d7ea0)] public bool ContainsResistableAbnormalFlagsBuff() { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;foreach(var f in Buff.ABFLAGS_ABLE_TO_BE_RESISTED)if(((long)buff.abnormalFlagMask & 1L<<((int)f&0x3f))>0)return true;}return false; }
        [Rva(0x6d7c00)] public bool ContainsIrresistibleAbnormalFlagsBuff() { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;foreach(var f in Buff.ABFLAGS_IS_AUTO_STATUS_RESISTABLE)if(!buff.isStatusResistable && ((long)buff.abnormalFlagMask & 1L<<((int)f&0x3f))>0)return true;}return false; }
        [Rva(0x6f0aa0)] public bool TryGetFirstBuffStackCount(string buffKey, out int stackCnt)
        { if (_Lacks(buffKey)) { stackCnt = 0; return false; }
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff == null || buff.key != buffKey || !buff.isEnabled) continue;
                stackCnt = buff.stackCnt;
                return true;
            }
            stackCnt = 0;
            return false;
        }
        [Rva(0x6f0800)] public bool TryGetFirstBuffStackCountFromCertainSource(string buffKey, Entity source, out int stackCnt) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(!buff.isEnabled || !(buff.source==source))continue;stackCnt=buff.stackCnt;return true;}stackCnt=0;return false; }
        [Rva(0x6f0fb0)] public bool TryGetFirstBuffValidStackCount(string buffKey, out int validStackCnt) { if (_Lacks(buffKey)) { validStackCnt = 0; return false; } foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(!buff.isEnabled)continue;validStackCnt=buff.validStackCnt;return true;}validStackCnt=0;return false; }
        [Rva(0x6f0ce0)] public bool TryGetFirstBuffValidStackCountFromCertainSource(string buffKey, Entity source, out int validStackCnt) { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(!buff.isEnabled || !(buff.source==source))continue;validStackCnt=buff.validStackCnt;return true;}validStackCnt=0;return false; }
        [Rva(0x6daa90)] public int GetOverridableBuffStackCount(string overrideKey) { return m_buffOverrideMap.TryGetValue(overrideKey,out var g) && g.m_queue!=null?g.m_queue.count:0; }
        [Rva(0x6f0010)] public bool TryGetBuffCountByKeyFromAllBuffs(string buffKey, out int count) { if (_Lacks(buffKey)) { count = 0; return false; } count=0;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(buff.isEnabled)count++;}return count>0; }
        [Rva(0x6d9ff0)] public FP GetBuffValueMultiplierByKeyFromAllBuffs(string buffKey, string blackboardKeys, out int cnt, Func<FP, FP> getResultFromBlackboardValue) { var r=FP.One;cnt=0;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(!buff.isEnabled)continue;var v=buff.blackboard.GetFpOrDefault(blackboardKeys,FP.One,false);if(!(v>FP.Zero))continue;if(getResultFromBlackboardValue!=null)v=getResultFromBlackboardValue(v);r=r*v;cnt++;}return r; }
        [Rva(0x6d9c90)] public FP GetBuffValueAccumulateByKeyFromAllBuffs(string buffKey, string blackboardKeys) { var r=FP.Zero;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(buff.isEnabled)r=r+buff.blackboard.GetFpOrDefault(blackboardKeys,FP.Zero,false);}return r; }
        [Rva(0x6efd10)] public bool TryGetBuffCountByKeyFromAllBuffsWithCertainSource(string buffKey, Entity source, out int count) { count=0;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(buff.isEnabled && buff.source==source)count++;}return count>0; }
        [Rva(0x6ef9d0)] public bool TryGetBuffCountByBlackboardFromAll(string buffKey, string blackboardKey, int blackboardValue, out int count) { count=0;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;int v=buff.blackboard.GetIntOrDefault(blackboardKey,-1,true);if(string.Equals(buff.key,buffKey) && buff.isEnabled && v==blackboardValue)count++;}return count>0; }
        [Rva(0x6ef2a0)] public bool TryGetBuffBlackboardValueByBlackboardFromAll(string buffKey, string blackboardKey, int blackboardValue, string resultBlackboardKey, out int result) { result=-1;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;int v=buff.blackboard.GetIntOrDefault(blackboardKey,-1,false);if(!string.Equals(buff.key,buffKey) || !buff.isEnabled || v!=blackboardValue)continue;result=buff.blackboard.GetIntOrDefault(resultBlackboardKey,-1,false);break;}return result>=0; }
        [Rva(0x6ef5c0)] public bool TryGetBuffBlackboardValueByBuffKey(string buffKey, string blackboardKey, bool getMax, out FP result) { result=FP.Zero;bool r=false;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null || !string.Equals(buff.key,buffKey) || !buff.isEnabled)continue;r=true;var v=buff.blackboard.GetFpOrDefault(blackboardKey,FP.Zero,false);if(getMax?MathUtil.GE(result,v):MathUtil.LE(result,v))continue;result=v;}return r; }
        [Rva(0x6ef010)] public bool TryGetBuffBlackboardBoolByBuffKey(string buffKey, string blackboardKey, out bool result) { result=false;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(!string.Equals(buff.key,buffKey))continue;if(buff.isEnabled)return buff.blackboard.TryGetBool(blackboardKey,out result);}return false; }
        /// <summary>Same as Lock. Buffs are not Unity objects, so there is no destroyed check; only the id is compared</summary>
        static Buff _Live(ObjectPtr<Buff> p) { var b = p.obj; return b is not null && b.instanceUid == p.cachedUid ? b : null; }
        [Rva(0x6ee650)] public void Tick(FP deltaTime)
        {
            int stir = _stir; bool more = m_buffs.m_eCounter != 0 || m_buffs.m_backwardEnumeratorPool.Count == 0; // The first reverse walk has to create an enumerator, so let that one run
            foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff == null) { more = true; continue; } if (buff.needRemove) _FinishAndRemoveBuff(buff); else { buff.OnTick(deltaTime); more |= buff.m_isLateEnabled || buff.isFinished; } }
            if (!more && stir == _stir) return; // None newly enabled, finished or invalid: the last two passes would do nothing
            foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null) buff.OnLateTick(); }
            _CheckFinishedBuffs();
        }
        // Names of the buffs on the list, hashed into 64 bits. A name that is certainly absent needs no list scan. False positives are possible, false negatives are not
        ulong _keys; bool _keyed, _synced; int _added; /// <summary>Something changed the contents without going through the methods (a tool loading memory), so cached values are invalid</summary>
        public void _Forget() { _keyed = _synced = false; }
        static ulong _Bit(string k) { int n = k.Length; return 1UL << ((n == 0 ? 0 : n * 7 + k[n - 1] * 5 + k[n >> 1] * 3 + k[n * 3 >> 2] + k[n >> 2]) & 63); }
        bool _Lacks(string k)
        {
            if (k == null || m_buffs.m_eCounter != 0 && !_keyed || m_buffs.m_forwardEnumeratorPool.Count == 0) return false; if (!_keyed) { _keys = 0; _added = 0; foreach (var p in m_buffs.m_internalList) if (p.obj?.key != null) _keys |= _Bit(p.obj.key); _keyed = true; }
            if ((_keys & _Bit(k)) != 0) return false;
            // A full pass in the original leaves two things behind: an up-to-date buffer list and an enumerator parked at the end. Leave the same
            if (m_buffs.m_eCounter == 0 && !_synced) { m_buffs._Copy(); _synced = true; }
            m_buffs.m_forwardEnumeratorPool.Peek().m_cursor = m_buffs.m_cachedBuffer.Count;
            return true;
        }
        [Rva(0x6d5cf0)] public void ClearOnRecycle() { if (m_buffs.isInLoop) m_buffs = new SortedDoubleBufferedBuffList(); else m_buffs.Clear(); ++_stir; _synced = false; _keyed = false; m_buffOverrideMap.Clear(); m_buffUidMap.Clear(); }
        [Rva(0x6d6a50)] public void Clear(bool immediatelyFinishEffect)
        {
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff != null) _FinishBuff(buff, false, true, immediatelyFinishEffect);
            }
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff == null || buff.m_isActuallyFinished) continue;
                owner.attributes.RemoveModifier(buff);
                pool.Recycle(buff);
            }
            m_buffs.Clear(); ++_stir; _synced = false; _keyed = false;
            m_buffOverrideMap.Clear();
            m_buffUidMap.Clear();
        }
        [Rva(0x6d5e30)] public void ClearWithWhiteList(List<string> inPutWhiteList, bool alsoRemoveDurableBuff) { var white=new List<string>(inPutWhiteList);var keepKeys=new List<string>();var keepUids=new List<uint>();
if(!alsoRemoveDurableBuff)foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !inPutWhiteList.Contains(buff.key) && buff.m_isDurableBuff)white.Add(buff.key);}
foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null)continue;if(white.Contains(buff.key)){keepKeys.Add(buff.overrideKey);keepUids.Add(buff.instanceUid);}else _FinishBuff(buff,false,true,false);}
foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff==null || buff.m_isActuallyFinished || keepUids.Contains(buff.instanceUid))continue;if(white.Contains(buff.key)){keepKeys.Add(buff.overrideKey);keepUids.Add(buff.instanceUid);}else{owner.attributes.RemoveModifier(buff);pool.Recycle(buff);}}
m_buffs.ClearWithWhiteList(white);++_stir; _synced = false;_ClearBuffOverrideMapWithWhiteList(keepKeys);_ClearBuffUidMapWithWhiteList(keepUids);keepKeys.Clear();keepUids.Clear();white.Clear(); }
        [Rva(0x6f2030)] public void _ClearBuffOverrideMapWithWhiteList(List<string> whiteList) { var list=new List<string>();foreach(var kv in m_buffOverrideMap)if(!whiteList.Contains(kv.Key))list.Add(kv.Key);foreach(var k in list)m_buffOverrideMap.Remove(k);list.Clear(); }
        [Rva(0x6f2390)] public void _ClearBuffUidMapWithWhiteList(List<uint> whiteList) { var list=new List<uint>();foreach(var kv in m_buffUidMap)if(!whiteList.Contains(kv.Key))list.Add(kv.Key);foreach(var k in list)m_buffUidMap.Remove(k);list.Clear(); }
        [Rva(0x6f1610)] public void _CheckFinishedBuffs() { bool invalid = false;
        using (var enumerator = m_buffs.GetInversedEnumerator())
        {
            while (enumerator.MoveNext())
            {
                var buff = _Live(enumerator.Current);
                if (buff == null) invalid = true;
                else if (buff.isFinished)
                {
                    _FinishAndRemoveBuff(buff);
                    if (!string.IsNullOrEmpty(buff.overrideKey) && m_buffOverrideMap.TryGetValue(buff.overrideKey, out var group)) group.Remove(buff);
                }
            }
        }
        if (invalid && !m_buffs.isInLoop)
            for (int i = m_buffs.m_internalList.Count - 1; i >= 0; --i)
                if (!m_buffs.m_internalList[i].isValid) { m_buffs.m_internalList.RemoveAt(i); ++_stir; _synced = false; } }
        [Rva(0x6f1400)] public bool _CheckBuffsActionValid(Event ev) { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled && buff._IsActionValid(ev)) return true; } return false; }
        [Rva(0x6f1a50)] public bool _CheckThroughBuffAbnormalAnti(BuffData data)
        {
            if (data.attributes.abnormalFlags != null)
                foreach (var flag in data.attributes.abnormalFlags)
                    if (attributes.GetAbnormalAnti(flag)) return false;
            return true;
        }
        [Rva(0x6f1c30)] public bool _CheckThroughBuffStatusResistableAnti(Buff buff) { return !buff.isStatusResistable || !attributes.GetAbnormalFlag(AbnormalFlag.ANTI_STATUS_RESISTABLE); }
        [Rva(0x6f1e80)] public bool _CheckThroughLevitateBuffCondition(BuffData data) { if(CollectionExtensions.IsNullOrEmpty(data.attributes.abnormalFlags) || !CollectionExtensions.ContainsItem(data.attributes.abnormalFlags,AbnormalFlag.LEVITATE))return true;var enemy=owner as Enemy;if(enemy==null || enemy.rawChangeableMotionMode!=0 && !enemy.isGroundBound)return false;return !enemy.isLevitate || CollectionExtensions.ContainsItem(data.attributes.abnormalFlags,AbnormalFlag.FORCE_LEVITATE); }
        [Rva(0x6f1cf0)] public bool _CheckThroughGroundBoundBuffCondition(BuffData data) { if(CollectionExtensions.IsNullOrEmpty(data.attributes.abnormalFlags) || !CollectionExtensions.ContainsItem(data.attributes.abnormalFlags,AbnormalFlag.GROUND_BOUND))return true;var enemy=owner as Enemy;if(enemy==null || (int)enemy.rawChangeableMotionMode!=1 && !enemy.isLevitate)return false;return !enemy.isGroundBound; }
        [Rva(0x6f26d0)] public void _FilterBuffAbnormalAnti(long antiMask)
        {
            if (antiMask <= 0) return;
            foreach (var ptr in m_buffs)
            {
                var buff = _Live(ptr);
                if (buff != null && buff.CheckAbnormalFlagAnti(antiMask)) buff.MarkFinish(true);
            }
        }
        [Rva(0x6f2940)] public void _FinishAndRemoveBuff(Buff buff)
        {
            m_buffs.Remove(buff); ++_stir; _synced = false;
            m_buffUidMap.Remove(buff.instanceUid);
            _FinishBuff(buff, true, true, false);
        }
        [Rva(0x6f2a30)] public void _FinishBuff(Buff buff, bool updateOverrideMap, bool delayToRecycle, bool immediatelyFinishEffect)
        {
            buff.MarkFinish(updateOverrideMap);
            if (buff.OnFinish(immediatelyFinishEffect))
            {
                if (delayToRecycle) BattleController.instance.RecycleBuffNextFrame(buff);
                else pool.Recycle(buff);
            }
        }
        [Rva(0x6e8290)] public void OnOwnerBorn() { if (_CheckBuffsActionValid(Event.ON_OWNER_BORN)) { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled) buff.OnOwnerBorn(); } } _CheckFinishedBuffs(); }
        [Rva(0x6e91c0)] public void OnOwnerPostBorn() { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null) buff.OnOwnerPostBorn(); } _CheckFinishedBuffs(); }
        [Rva(0x6e8c50)] public void OnOwnerLocate()
        {
            if (_CheckBuffsActionValid(Event.ON_OWNER_LOCATE))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnOwnerLocate();
                }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e8010)] public void OnOwnerBornExit()
        {
            if (_CheckBuffsActionValid(Event.ON_OWNER_BORN_EXIT))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnOwnerBornExit();
                }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e8760)] public void OnOwnerFinish(Entity.FinishReason reason, Entity source) { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null) buff.OnOwnerFinish(reason, source); } _CheckFinishedBuffs(); }
        [Rva(0x6e9410)] public void OnOwnerReborn() { foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null)buff.OnOwnerReborn();}_CheckFinishedBuffs(); }
        [Rva(0x6e8510)] public void OnOwnerDying() { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null) buff.OnOwnerDying(); } _CheckFinishedBuffs(); }
        [Rva(0x6e4550)] public void OnGameOver() { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null) buff.OnGameOver(); } _CheckFinishedBuffs(); }
        [Rva(0x6deed0)] public void OnBeforeApplyingModifier(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_BEFORE_APPLYING_MODIFIER))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnBeforeApplyingModifier(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6ddfb0)] public void OnApplyingModifier(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_APPLYING_MODIFIER))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnApplyingModifier(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6ddc00)] public void OnAppliedModifier(ref Modifier modifier) { if (_CheckBuffsActionValid(Event.ON_APPLIED_MODIFIER))
        {
            var guard = context.BeginChangeGard();
            try { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled) { guard.modifier = modifier; buff.OnAppliedModifier(ref modifier); } } }
            finally { guard.Dispose(); }
        }
        _CheckFinishedBuffs(); }
        [Rva(0x6de360)] public void OnApplyingSkippedModifier(ref Modifier modifier) { if (_CheckBuffsActionValid(Event.ON_APPLYING_SKIPPED_MODIFIER))
            {
                var guard = context.BeginChangeGard();
                try { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled) { guard.modifier = modifier; buff.OnApplyingSkippedModifier(ref modifier); } } }
                finally { guard.Dispose(); }
                _CheckFinishedBuffs();
            } }
        [Rva(0x6e7290)] public void OnOutputModifier(ref Modifier modifier) { if (_CheckBuffsActionValid(Event.ON_OUTPUT_MODIFIER))
        {
            var guard = context.BeginChangeGard();
            try { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled) { guard.modifier = modifier; buff.OnOutputModifier(ref modifier); } } }
            finally { guard.Dispose(); }
        }
        _CheckFinishedBuffs(); }
        [Rva(0x6e08a0)] public void OnBeforeTargetApplyModifier(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_BEFORE_TARGET_APPLY_MODIFIER))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnBeforeTargetApplyModifier(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6dd0f0)] public void OnAfterOutputDamage(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_AFTER_OUTPUT_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnAfterOutputDamage(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6dd850)] public void OnAfterOutputHeal(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_AFTER_OUTPUT_HEAL))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnAfterOutputHeal(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6dd4a0)] public void OnAfterOutputElementDamage(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_AFTER_OUTPUT_ELEMENT_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnAfterOutputElementDamage(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6e41a0)] public void OnEvadeDamage(ref Modifier modifier) { if(_CheckBuffsActionValid((Event)0xf)){var guard=context.BeginChangeGard();try{foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled){guard.modifier=modifier;buff.OnEvadeDamage(ref modifier);}}}finally{guard.Dispose();}}_CheckFinishedBuffs(); }
        [Rva(0x6e1870)] public void OnBlockDamage(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_BLOCK_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnBlockDamage(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6ebed0)] public void OnTakeDamage(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_TAKE_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnTakeDamage(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6ec280)] public void OnTakeEPDamage(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_TAKE_EP_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnTakeEPDamage(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6e2cb0)] public void OnEPBreakStart() { if(!_CheckBuffsActionValid((Event)0x45))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnEPBreakStart();}_CheckFinishedBuffs(); }
        [Rva(0x6dfc60)] public void OnBeforeEPBreakStart() { if(!_CheckBuffsActionValid((Event)0x51))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnBeforeEPBreakStart();}_CheckFinishedBuffs(); }
        [Rva(0x6e2a40)] public void OnEPBreakFinish() { if(!_CheckBuffsActionValid((Event)0x46))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnEPBreakFinish();}_CheckFinishedBuffs(); }
        [Rva(0x6df9f0)] public void OnBeforeEPBreakFinish() { if(!_CheckBuffsActionValid((Event)0x4f))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnBeforeEPBreakFinish();}_CheckFinishedBuffs(); }
        [Rva(0x6e6ee0)] public void OnOutputDamage(ref Modifier modifier)
        {
            if (_CheckBuffsActionValid(Event.ON_OUTPUT_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnOutputDamage(ref modifier);
                    }
                }
                finally { guard.Dispose(); }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e6be0)] public void OnOutputAtkOrHeal(Ability ability)
        {
            if (_CheckBuffsActionValid(Event.ON_OUTPUT_ATK_OR_HEAL))
            {
                context.m_ability.Push(ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnOutputAtkOrHeal();
                }
                context.m_ability.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e68e0)] public void OnOutputAtkOrHealEachSpell(Ability ability)
        {
            if (_CheckBuffsActionValid(Event.ON_OUTPUT_ATK_OR_HEAL_EACH_SPELL))
            {
                context.m_ability.Push(ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnOutputAtkOrHealEachSpell();
                }
                context.m_ability.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6ec630)] public void OnTargetKilled(Entity target)
        {
            if (_CheckBuffsActionValid(Event.ON_TARGET_KILLED))
            {
                context.m_target.Push(target);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnTargetKilled(target);
                }
                context.m_target.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e1e90)] public void OnCalculateCachedProjectileDamage(Entity target, ref BattleFormula.AttackInfo atkInfo)
        {
            if (_CheckBuffsActionValid(Event.ON_CALCULATE_CACHED_PROJECTILE_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    guard.target = target;
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.atkInfo = atkInfo;
                        buff.OnCalculateCachedProjectileDamage(ref atkInfo);
                    }
                }
                finally { guard.Dispose(); }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e21f0)] public void OnCalculateDamage(Entity target, ref BattleFormula.AttackInfo atkInfo)
        {
            if (_CheckBuffsActionValid(Event.ON_CALCULATE_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    guard.target = target;
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.atkInfo = atkInfo;
                        buff.OnCalculateDamage(ref atkInfo);
                    }
                }
                finally { guard.Dispose(); }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6dcde0)] public void OnAfterCalculateDamage(Entity target)
        {
            if (_CheckBuffsActionValid(Event.ON_AFTER_CALCULATE_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    guard.target = target;
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        buff.OnAfterCalculateDamage();
                    }
                }
                finally { guard.Dispose(); }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e12c0)] public void OnBeingCalculateDamage(ref BattleFormula.AttackInfo atkInfo)
        {
            if (_CheckBuffsActionValid(Event.ON_BEING_CALCULATE_DAMAGE))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.atkInfo = atkInfo;
                        buff.OnBeingCalculateDamage(ref atkInfo);
                    }
                }
                finally { guard.Dispose(); }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6dc7e0)] public void OnAbilityStart(Ability ability)
        {
            if (_CheckBuffsActionValid(Event.ON_ABILITY_START))
            {
                context.m_ability.Push(ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnAbilityStart();
                }
                context.m_ability.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e58c0)] public void OnMakeEnemyUnbalanced(Entity target) {
            if (_CheckBuffsActionValid(Event.ON_MAKE_ENEMY_UNBALANCED))
            {
                context.m_target.Push(target);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnMakeEnemyUnbalanced();
                }
                context.m_target.Pop();
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6e3480)] public void OnEnterLevitateState() { if(!_CheckBuffsActionValid((Event)0x3e))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnEnterLevitateState();}_CheckFinishedBuffs(); }
        [Rva(0x6e0140)] public void OnBeforeExitLevitateState() { if(!_CheckBuffsActionValid((Event)0x3f))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnBeforeExitLevitateState();}_CheckFinishedBuffs(); }
        [Rva(0x6e3210)] public void OnEnterGroundBoundState() { if(!_CheckBuffsActionValid((Event)0x68))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnEnterGroundBoundState();}_CheckFinishedBuffs(); }
        [Rva(0x6dfed0)] public void OnBeforeExitGroundBoundState() { if(!_CheckBuffsActionValid((Event)0x69))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnBeforeExitGroundBoundState();}_CheckFinishedBuffs(); }
        [Rva(0x6e2f20)] public void OnEndPulling(Entity target)
        {
            if (_CheckBuffsActionValid(Event.ON_END_PULLING))
            {
                context.m_target.Push(target);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnEndPulling();
                }
                context.m_target.Pop();
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6e0630)] public void OnBeforeFallDown() { if(!_CheckBuffsActionValid((Event)0x47))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnBeforeFallDown();}_CheckFinishedBuffs(); }
        [Rva(0x6e8ed0)] public void OnOwnerOverlapped(Entity source) { if(!_CheckBuffsActionValid((Event)0x37))return;context.m_target.Push(source);foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnOwnerOverlapped();}context.m_target.Pop();_CheckFinishedBuffs(); }
        [Rva(0x6e1c20)] public void OnBossWaveWillStart() { if(!_CheckBuffsActionValid((Event)0x38))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnBossWaveWillStart();}_CheckFinishedBuffs(); }
        [Rva(0x6ebc60)] public void OnStageEnd() { if(!_CheckBuffsActionValid((Event)0x4a))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnStageEnd();}_CheckFinishedBuffs(); }
        [Rva(0x6e6340)] public void OnOtherBuffStart(Buff otherBuff)
        {
            if (_CheckBuffsActionValid(Event.ON_OTHER_BUFF_START))
            {
                context.m_mainBuff.Push(otherBuff);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled || buff == otherBuff) continue;
                    if (otherBuff != null && otherBuff.m_isFinished) break;
                    buff.OnOtherBuffStart();
                }
                context.m_mainBuff.Pop();
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6e65f0)] public void OnOtherResistableBuffStart(Buff otherBuff)
        {
            if (_CheckBuffsActionValid(Event.ON_OTHER_BUFF_START) || _CheckBuffsActionValid(Event.ON_OTHER_RESISTABLE_BUFF_START))
            {
                context.m_mainBuff.Push(otherBuff);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled || buff == otherBuff) continue;
                    if (otherBuff != null && otherBuff.m_isFinished) break;
                    buff.OnOtherBuffStart();
                    if (otherBuff != null && otherBuff.m_isFinished) break;
                    buff.OnOtherResistableBuffStart();
                }
                context.m_mainBuff.Pop();
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6e6090)] public void OnOtherBuffLateEnable(Buff otherBuff)
        {
            if (_CheckBuffsActionValid(Event.ON_OTHER_BUFF_LATE_ENABLE))
            {
                context.m_mainBuff.Push(otherBuff);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled || buff == otherBuff) continue;
                    if (otherBuff != null && otherBuff.m_isFinished) break;
                    buff.OnOtherBuffLateEnable();
                }
                context.m_mainBuff.Pop();
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6dbef0)] public void OnAbilityFinish(Ability ability)
        {
            if (_CheckBuffsActionValid(Event.ON_ABILITY_FINISH))
            {
                context.m_ability.Push(ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnAbilityFinish();
                }
                context.m_ability.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6dc1f0)] public void OnAbilityInterrupted(Ability ability)
        {
            if (_CheckBuffsActionValid(Event.ON_ABILITY_INTERRUPTED))
            {
                context.m_ability.Push(ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnAbilityInterrupted();
                }
                context.m_ability.Pop();
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6de970)] public void OnBeforeAbilitySpellOn(Ability ability)
        {
            if (_CheckBuffsActionValid(Event.ON_BEFORE_ABILITY_SPELL_ON))
            {
                context.m_ability.Push(ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnBeforeAbilitySpellOn();
                }
                context.m_ability.Pop();
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6dc4e0)] public void OnAbilitySpellOn(Ability ability)
        {
            if (_CheckBuffsActionValid(Event.ON_ABILITY_SPELL_ON))
            {
                context.m_ability.Push(ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnAbilitySpellOn();
                }
                context.m_ability.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6dbb80)] public void OnAbilityCastOnTarget(Ability ability, Entity target)
        {
            if (_CheckBuffsActionValid(Event.ON_ABILITY_CAST_ON_TARGET))
            {
                context.m_ability.Push(ability);
                context.m_target.Push(target);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnAbilityCastOnTarget();
                }
                context.m_target.Pop();
                context.m_ability.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6eb950)] public void OnSkillStart(BasicSkill skill)
        {
            if (_CheckBuffsActionValid(Event.ON_SKILL_START))
            {
                context.m_ability.Push(skill.ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnSkillStart();
                }
                context.m_ability.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6ec930)] public void OnToggleSkillStart(BasicSkill skill) { if(_CheckBuffsActionValid((Event)0x50)){context.m_ability.Push(skill.ability);foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnToggleSkillStart();}context.m_ability.Pop();}_CheckFinishedBuffs(); }
        [Rva(0x6eb640)] public void OnSkillRetriggered(RetriggerableCastSkillWithCost skill) { if(_CheckBuffsActionValid((Event)0x5f)){context.m_ability.Push(skill.currentRetriggerAbility);foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnSkillRetriggered();}context.m_ability.Pop();}_CheckFinishedBuffs(); }
        [Rva(0x6eb030)] public void OnSkillCastSucceed(BasicSkill skill)
        {
            if (_CheckBuffsActionValid(Event.ON_SKILL_CAST_SUCCEED))
            {
                context.m_ability.Push(skill.ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnSkillCastSucceed();
                }
                context.m_ability.Pop();
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6eb330)] public void OnSkillFinish(BasicSkill skill)
        {
            if (_CheckBuffsActionValid(Event.ON_SKILL_FINISH))
            {
                context.m_ability.Push(skill.ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnSkillFinish();
                }
                context.m_ability.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6df280)] public void OnBeforeAttack()
        {
            if (_CheckBuffsActionValid(Event.ON_BEFORE_ATTACK))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnBeforeAttack();
                }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6dcae0)] public void OnAfterAttack(Ability ability)
        {
            if (_CheckBuffsActionValid(Event.ON_AFTER_ATTACK))
            {
                context.m_ability.Push(ability);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnAfterAttack();
                }
                context.m_ability.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e0eb0)] public void OnBeforeTrySetHpZero(ref Modifier modifier, out Buff consumer)
        {
            consumer = null;
            if (_CheckBuffsActionValid(Event.ON_BEFORE_TRY_SET_HP_ZERO))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        guard.modifier = modifier;
                        buff.OnBeforeTrySetHpZero(ref modifier);
                        if (modifier.isCancelled && consumer == null) consumer = buff;
                    }
                }
                finally { guard.Dispose(); }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e9bd0)] public void OnPostTrySetHpZero(Buff consumerBuff) { if(!_CheckBuffsActionValid((Event)0x52))return;context.m_mainBuff.Push(consumerBuff);foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnPostTrySetHpZero();}context.m_mainBuff.Pop();_CheckFinishedBuffs(); }
        [Rva(0x6e0c50)] public void OnBeforeTrySetEpZero() { if(_CheckBuffsActionValid((Event)0x2e))foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnBeforeTrySetEpZero();} }
        [Rva(0x6df770)] public void OnBeforeDisappear() { if(_CheckBuffsActionValid((Event)0x1c))foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnBeforeDisappear();}_CheckFinishedBuffs(); }
        [Rva(0x6dec60)] public void OnBeforeAppear() { if(!_CheckBuffsActionValid((Event)0x2b))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnBeforeAppear();}_CheckFinishedBuffs(); }
        [Rva(0x6e7640)] public void OnOwnerAbnormalFlagDirty()
        {
            if (_CheckBuffsActionValid(Event.ON_ABNORMAL_FLAG_DIRTY))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnOwnerAbnormalFlagDirty();
                }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e7d90)] public void OnOwnerBlockeeChanged()
        {
            if (_CheckBuffsActionValid(Event.ON_OWNER_BLOCKEE_CHANGED))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnOwnerBlockeeChanged();
                }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e7b10)] public void OnOwnerBlockModeChanged()
        {
            if (_CheckBuffsActionValid(Event.ON_OWNER_BLOCK_MODE_CHANGED))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnOwnerBlockModeChanged();
                }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e2550)] public void OnCollideWithHighLand()
        {
            if (_CheckBuffsActionValid(Event.ON_COLLIDE_WITH_HIGHLAND))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnCollideWithHighLand();
                }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e03b0)] public void OnBeforeExitUnbalancedState()
        {
            if (_CheckBuffsActionValid(Event.ON_BEFORE_EXIT_UNBALANCED_STATE))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnBeforeExitUnbalancedState();
                }
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e3970)] public void OnEnterUnbalancedState()
        {
            if (_CheckBuffsActionValid(Event.ON_ENTER_UNBALANCED_STATE))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnEnterUnbalancedState();
                }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6e36f0)] public void OnEnterMagicCircuit() { throw new NoImpl(0x6e36f0); }
        [Rva(0x6e4ef0)] public void OnLeaveMagicCircuit() { throw new NoImpl(0x6e4ef0); }
        [Rva(0x6e9660)] public void OnOwnerRootTileChanged(Tile newTile) { if (_CheckBuffsActionValid(Event.ON_OWNER_ROOT_TILE_CHANGED)) { context.tile.Push(newTile); foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled) buff.OnOwnerRootTileChanged(); } context.tile.Pop(); _CheckFinishedBuffs(); } }
        [Rva(0x6e5bb0)] public void OnMotionModeChanged() { if (_CheckBuffsActionValid(Event.ON_MOTION_MODE_CHANGED)) { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled) buff.OnMotionModeChanged(); } _CheckFinishedBuffs(); } }
        [Rva(0x6e27d0)] public void OnDirectionChanged() { if (_CheckBuffsActionValid(Event.ON_DIRECTION_CHANGED)) { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled) buff.OnDirectionChanged(); } _CheckFinishedBuffs(); } }
        [Rva(0x6e5e20)] public void OnNightmareWake() { throw new NoImpl(0x6e5e20); }
        [Rva(0x6df500)] public void OnBeforeDirectionChange() { if (_CheckBuffsActionValid(Event.ON_BEFORE_DIRECTION_CHANGE)) { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled) buff.OnBeforeDirectionChange(); } _CheckFinishedBuffs(); } }
        [Rva(0x6e3f40)] public void OnEsOverZero() { throw new NoImpl(0x6e3f40); }
        [Rva(0x6e53e0)] public void OnLegionModeDrawCard() { throw new NoImpl(0x6e53e0); }
        [Rva(0x6e5650)] public void OnLegionModeRefreshCard() { throw new NoImpl(0x6e5650); }
        [Rva(0x6ea8f0)] public void OnSandboxOwnerResChanged() { throw new NoImpl(0x6ea8f0); }
        [Rva(0x6de710)] public void OnAutoChessModeChanged() { throw new NoImpl(0x6de710); }
        [Rva(0x6e3be0)] public void OnEntityWillOverlap(Entity entity, SharedConsts.Direction direction) { if(!_CheckBuffsActionValid((Event)0x40))return;context.m_target.Push(entity);foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled){buff.blackboard.Assign("direction",(float)Convert.ToInt32(direction));buff.OnEntityWillOverlap();}}context.m_target.Pop();_CheckFinishedBuffs(); }
        [Rva(0x6e78c0)] public void OnOwnerBeforeDead()
        {
            if (_CheckBuffsActionValid(Event.ON_OWNER_BEFORE_DEAD))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null) continue;
                    buff.OnOwnerBeforeDead();
                }
            }
        }
        [Rva(0x6e89e0)] public void OnOwnerHpFull()
        {
            if (_CheckBuffsActionValid(Event.ON_OWNER_HP_FULL))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnOwnerHpFull();
                }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6eceb0)] public void OnUnitSwitchMode() { if (_CheckBuffsActionValid(Event.ON_UNIT_SWITCH_MODE)) { foreach (var ptr in m_buffs) { var buff = _Live(ptr); if (buff != null && !buff.isFinishedOrDisabled) buff.OnUnitSwitchMode(); } _CheckFinishedBuffs(); } }
        [Rva(0x6e9950)] public bool OnPalsyOverflow() { if(!_CheckBuffsActionValid((Event)0x5d))return false;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnPalsyOverflow();}_CheckFinishedBuffs();return true; }
        [Rva(0x6ecc40)] public void OnTriggerPalsy() { if(!_CheckBuffsActionValid((Event)0x5e))return;foreach(var ptr in m_buffs){var buff=_Live(ptr);if(buff!=null && !buff.isFinishedOrDisabled)buff.OnTriggerPalsy();}_CheckFinishedBuffs(); }
        [Rva(0x6d82f0)] public void CooperatePlayerDying() { throw new NoImpl(0x6d82f0); }
        [Rva(0x6d8560)] public void CooperatePlayerRevive() { throw new NoImpl(0x6d8560); }
        [Rva(0x6e5170)] public void OnLegionModeDangerLevelRefresh() { throw new NoImpl(0x6e5170); }
        [Rva(0x6e4c80)] public void OnHalfIdleTrapCheckUpgrade() { throw new NoImpl(0x6e4c80); }
        [Rva(0x6e4a10)] public void OnHalfIdleKawaPolluted() { throw new NoImpl(0x6e4a10); }
        [Rva(0x6e47a0)] public void OnHalfIdleKawaCleaned() { throw new NoImpl(0x6e47a0); }
        [Rva(0x6ea560)] public void OnProjectileSelectTargets(Projectile projectile, int targetCount)
        {
            if (projectile != null && projectile.blackboard != null)
                projectile.blackboard.Assign("projectile_targets_count", (float)targetCount);
            if (_CheckBuffsActionValid(Event.ON_PROJECTILE_SELECT_TARGETS))
            {
                context.m_projectile.Push(projectile);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff != null && !buff.isFinishedOrDisabled) buff.OnProjectileSelectTargets(targetCount);
                }
                context.m_projectile.Pop();
            }
            _CheckFinishedBuffs();
        }
        [Rva(0x6e9ec0)] public void OnProjectileBorn(Projectile projectile)
        {
            if (_CheckBuffsActionValid(Event.ON_PROJECTILE_BORN))
            {
                context.m_projectile.Push(projectile);
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnProjectileBorn();
                }
                context.m_projectile.Pop();
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6ea1b0)] public void OnProjectileHitTarget(Projectile projectile, Entity target)
        {
            if (_CheckBuffsActionValid(Event.ON_PROJECTILE_HIT_TARGET))
            {
                var guard = context.BeginChangeGard();
                try
                {
                    guard.target = target;
                    context.m_projectile.Push(projectile);
                    foreach (var ptr in m_buffs)
                    {
                        var buff = _Live(ptr);
                        if (buff == null || buff.isFinishedOrDisabled) continue;
                        buff.OnProjectileHitTarget();
                    }
                    context.m_projectile.Pop();
                }
                finally { guard.Dispose(); }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6dad70)] public void HalfIdleGainEquip(Entity gainEquipSource) { throw new NoImpl(0x6dad70); }
        [Rva(0x6db080)] public void HalfIdleGainTrap(Entity gainTrapSource) { throw new NoImpl(0x6db080); }
        [Rva(0x6eadc0)] public void OnSandboxV3ResourceCntChange() { throw new NoImpl(0x6eadc0); }
        [Rva(0x6e1600)] public void OnBlockCntChanged()
        {
            if (_CheckBuffsActionValid(Event.ON_BLOCK_CNT_CHANGE))
            {
                foreach (var ptr in m_buffs)
                {
                    var buff = _Live(ptr);
                    if (buff == null || buff.isFinishedOrDisabled) continue;
                    buff.OnBlockCntChanged();
                }
                _CheckFinishedBuffs();
            }
        }
        [Rva(0x6eab50)] public void OnSandboxV3RecipeChanged() { throw new NoImpl(0x6eab50); }
        [Rva(0x6d57a0)] public FP CalculateShieldValue() { throw new NoImpl(0x6d57a0); }
        [Rva(0x6d5440)] public FP CalculateShieldValueByTarget(Entity source) { throw new NoImpl(0x6d5440); }
        protected BuffContainer() { } // Placeholder: for subclasses and for loading snapshots
    }

    public enum Event
    {
        ON_BUFF_START = 0,
        ON_BUFF_FINISH = 1,
        ON_BUFF_TRIGGER = 2,
        ON_OWNER_KILLED = 3,
        ON_OWNER_FINISH = 4,
        ON_BEFORE_APPLYING_MODIFIER = 5,
        ON_APPLYING_MODIFIER = 6,
        ON_APPLIED_MODIFIER = 7,
        ON_OUTPUT_MODIFIER = 8,
        ON_TARGET_KILLED = 9,
        ON_TAKE_DAMAGE = 10,
        ON_OUTPUT_DAMAGE = 11,
        ON_OWNER_BORN = 12,
        ON_OWNER_LOCATE = 13,
        ON_CALCULATE_DAMAGE = 14,
        ON_EVADE_DAMAGE = 15,
        ON_ABILITY_START = 16,
        ON_ABILITY_FINISH = 17,
        ON_ABILITY_SPELL_ON = 18,
        ON_ABILITY_CAST_ON_TARGET = 19,
        ON_SKILL_FINISH = 20,
        ON_AFTER_OUTPUT_DAMAGE = 21,
        ON_OUTPUT_ATK_OR_HEAL = 22,
        ON_AFTER_ATTACK = 23,
        ON_BUFF_ENABLE = 24,
        ON_BUFF_DISABLE = 25,
        ON_BEFORE_ATTACK = 26,
        ON_BEFORE_TRY_SET_HP_ZERO = 27,
        ON_BEFORE_DISAPPEAR = 28,
        ON_OWNER_KILLED_BY_MAIN_TARGET = 29,
        ON_ABNORMAL_FLAG_DIRTY = 30,
        ON_AFTER_CALCULATE_DAMAGE = 31,
        ON_BUFF_LATE_ENABLE = 32,
        ON_SKILL_START = 33,
        ON_OWNER_REACH_EXIT = 34,
        ON_OWNER_POST_BORN = 35,
        ON_OTHER_BUFF_START = 36,
        ON_OWNER_BLOCKEE_CHANGED = 37,
        ON_COLLIDE_WITH_HIGHLAND = 38,
        ON_BEFORE_EXIT_UNBALANCED_STATE = 39,
        ON_CALCULATE_CACHED_PROJECTILE_DAMAGE = 40,
        ON_APPLYING_SKIPPED_MODIFIER = 41,
        ON_ABILITY_INTERRUPTED = 42,
        ON_BEFORE_APPEAR = 43,
        ON_OWNER_ROOT_TILE_CHANGED = 44,
        ON_OTHER_RESISTABLE_BUFF_START = 45,
        ON_BEFORE_TRY_SET_EP_ZERO = 46,
        ON_ES_OVER_ZERO = 47,
        ON_ENTER_MAGICCIRCUIT = 48,
        ON_LEAVE_MAGICCIRCUIT = 49,
        ON_OWNER_DYING = 50,
        ON_GAME_OVER = 51,
        ON_MAKE_ENEMY_UNBALANCED = 52,
        ON_END_PULLING = 53,
        ON_BLOCK_DAMAGE = 54,
        ON_OWNER_OVERLAPPED = 55,
        ON_BOSS_WAVE_WILL_START = 56,
        ON_LEGION_MODE_DRAW_CARD = 57,
        ON_LEGION_MODE_REFRESH_CARD = 58,
        ON_MOTION_MODE_CHANGED = 59,
        ON_SANDBOX_OWNER_RES_CHANGED = 60,
        ON_BEFORE_TARGET_APPLY_MODIFIER = 61,
        ON_ENTER_LEVITATE_STATE = 62,
        ON_BEFORE_EXIT_LEVITATE_STATE = 63,
        ON_ENTITY_WILL_OVERLAP = 64,
        ON_SKILL_CAST_SUCCEED = 65,
        ON_DIRECTION_CHANGED = 66,
        ON_BEFORE_DIRECTION_CHANGE = 67,
        ON_TAKE_EP_DAMAGE = 68,
        ON_EP_BREAK_START = 69,
        ON_EP_BREAK_FINISH = 70,
        ON_BEFORE_FALLDOWN = 71,
        ON_OWNER_BEFORE_DEAD = 72,
        ON_BEING_CALCULATE_DAMAGE = 73,
        ON_STAGE_END = 74,
        ON_UNIT_SWITCH_MODE = 75,
        COOPERATE_PLAYER_DYING = 76,
        COOPERATE_PLAYER_REVIVE = 77,
        ON_ENTER_UNBALANCED_STATE = 78,
        ON_BEFORE_EP_BREAK_FINISH = 79,
        ON_TOGGLE_SKILL_START = 80,
        ON_BEFORE_EP_BREAK_START = 81,
        ON_POST_TRY_SET_HP_ZERO = 82,
        ON_AFTER_OUTPUT_ELEMENT_DAMAGE = 83,
        ON_BEFORE_ABILITY_SPELL_ON = 84,
        ON_AFTER_OUTPUT_HEAL = 85,
        ON_LEGION_MODE_DANGER_LEVEL_REFRESH = 86,
        ON_HALF_IDLE_TRAP_CHECK_UPGRADE = 87,
        ON_HALF_IDLE_KAWA_CLEANED = 88,
        ON_HALF_IDLE_KAWA_POLLUTED = 89,
        HALF_IDLE_GAIN_EQUIP = 90,
        HALF_IDLE_GAIN_TRAP = 91,
        ON_OUTPUT_ATK_OR_HEAL_EACH_SPELL = 92,
        ON_PALSY_OVERFLOW = 93,
        ON_TRIGGER_PALSY = 94,
        ON_SKILL_RETRIGGERED = 95,
        ON_AUTO_CHESS_MODE_CHANGED = 96,
        ON_OWNER_BLOCK_MODE_CHANGED = 97,
        ON_OWNER_HP_FULL = 98,
        ON_PROJECTILE_SELECT_TARGETS = 99,
        ON_OWNER_REBORN = 100,
        ON_SANDBOX_V3_RESOURCE_CNT_CHANGE = 101,
        ON_BLOCK_CNT_CHANGE = 102,
        ON_SANDBOX_V3_RECIPE_CHANGE = 103,
        ON_ENTER_GROUND_BOUND_STATE = 104,
        ON_BEFORE_EXIT_GROUND_BOUND_STATE = 105,
        ON_OTHER_BUFF_LATE_ENABLE = 106,
        ON_PROJECTILE_BORN = 107,
        ON_PROJECTILE_HIT_TARGET = 108,
        ON_OWNER_BORN_EXIT = 109,
        ON_NIGHTMARE_WAKE = 110,
        ON_BUFF_BEFORE_FINISH = 111,
        E_NUM = 112,
    }
}
