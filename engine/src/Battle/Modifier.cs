using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct Modifier
{
    public const int IS_CONTINUOUS_FLAG = 1;
    public const int FORCE_TO_DISPLAY_NUMBER_FLAG = 2;
    public const int FORCE_NOT_TO_DISPLAY_SP_FLAG = 4;
    public const int DAMAGE_IS_UNDEADABLE_THIS_TIME = 8;
    public const int IS_ENVIRONMENT_DAMAGE = 32;
    public const int FORCE_TO_DISPLAY_NEGATIVE_NUMBER_FLAG = 64;
    public const int SKIP_MODIFIER_EVENT = 128;
    public const int DAMAGE_CAN_HURT_SLEEPING_ENTITY = 256;
    public const int LIFE_POINT_LOSS_BY_REACH_EXIT = 512;
    public const int HEAL_CAN_GENERAL_SHIELD_FLAG = 1024;
    public const int ALLOW_ADD_TEMP_LIFE_POINT_FLAG = 4096;
    public const int INSTANT_KILL_LIKE_DAMAGE_FLAG = 8192;
    public const int SKIP_MODIFIER_CONSIDER_UNHURTABLE = 32768;
    public const int IS_NOT_CHANGEABLE_VALUE_MODIFIER = 65536;
    public const int IS_RETRIGGER_SKILL_USING = 131072;
    public const int IS_CAST_SKILL_WITH_COST_USING = 262144;
    public const int APPLY_TO_HAMMER_SUBCLASS_MAIN_TARGET = 524288;
    public const int APPLY_TO_HAMMER_SUBCLASS_SPLASH_TARGET = 1048576;
    public const int IS_DEPLOY_COST_POST_DELTA_FLAG = 2097152;
    public static Modifier EMPTY;
    public ObjectPtr<Entity> m_source;
    public ObjectPtr<Entity> m_target;
    public ObjectPtr<Entity> m_originalSource;
    public FP m_value;
    public bool ignoreForSp;
    public int sharedFlagMask;
    public DamageTypeMask ignoreMissFlag;
    public CancelReasonMask ignoreCancelReasonMask;
    public FP realDelta;
    public FP extraData;
    public List<string> customKeys;

    public TargetType targetType { get; set; }
    public DeltaType deltaType { get; set; }
    public bool isCancelled
    {
        [Rva(0x954e20)] get { if (deltaType == DeltaType.CANCELLED) return true; return MathUtil.IsZero(value); }
    }
    public bool isCritical
    {
        [Rva(0x954f80)] get { throw new NoImpl(0x954f80); }
    }
    public bool isDamage
    {
        [Rva(0x9550f0)] get { return damageType != DamageType.NONE && damageType != DamageType.HEAL && targetType == TargetType.HP; }
    }
    public bool isHeal
    {
        [Rva(0x9554d0)] get { return damageType == DamageType.HEAL; }
    }
    public bool isElementDamage
    {
        [Rva(0x955250)] get { return targetType == TargetType.EP && deltaType == DeltaType.MINUS; }
    }
    public bool isElementHeal
    {
        [Rva(0x955390)] get { throw new NoImpl(0x955390); }
    }
    public Entity source
    {
        [Rva(0x9559c0)] get { return m_source.Lock(); }
    }
    public Entity target
    {
        [Rva(0x955bb0)] get { return m_target.Lock(); }
    }
    public Entity originalSource
    {
        [Rva(0x9557c0)] get { throw new NoImpl(0x9557c0); }
    }
    public DamageType damageType { get; set; }
    public SourceApplyWay applyWay { get; set; }
    public CancelReason cancelReason { get; set; }
    public SourceAttackType attackType { get; set; }
    public ElementType elementType { get; set; }
    public FP originAtk { get; set; }
    public FP originValue { get; set; }
    public FP finalDelta
    {
        [Rva(0x954c10)] get { if (deltaType == DeltaType.CANCELLED) return FP.Zero; FP delta = TSMath.Max((FP)0, value); int sign = deltaType == DeltaType.ADD ? 1 : -1; return (FP)sign * delta; }
    }
    public FP value
    {
        [Rva(0x955cc0)] get { return m_value; }
        [Rva(0x956850)] set { if (!CheckSharedFlag(IS_NOT_CHANGEABLE_VALUE_MODIFIER)) m_value = value; }
    }
    public PlayerSide playerSide { get; set; }
    [Rva(0x951610)] public bool Cancel(CancelReason reason)
    {
        if (isCancelled || CheckIgnoreCancel(reason)) return false;
        deltaType = DeltaType.CANCELLED;
        cancelReason = reason;
        return true;
    }
    [Rva(0x951900)] public bool CheckIgnoreCancel(CancelReason reason)
    {
        if (_CheckIgnoreMiss(reason)) return true;
        var mask = (CancelReasonMask)(1 << (int)reason);
        return (ignoreCancelReasonMask & mask) == mask;
    }
    [Rva(0x953f80)] public bool _CheckIgnoreMiss(CancelReason reason)
    {
        if (reason != CancelReason.MISS) return false;
        var mask = (DamageTypeMask)(1 << (int)damageType);
        return (mask & ignoreMissFlag) == mask;
    }
    [Rva(0x9513c0)] public void Assign(Modifier another) { throw new NoImpl(0x9513c0); }
    [Rva(0x9512a0)] public void AssignSource(ObjectPtr<Entity> source) { m_source=source; }
    [Rva(0x951180)] public void AssignOriginalSource(ObjectPtr<Entity> originalSource) { m_originalSource=originalSource; }
    [Rva(0x953d60)] public Modifier Split(int cnt) { var m=this;m.value=m.value/(FP)cnt;return m; }
    [Rva(0x953b20)] public void SetSharedFlag(int flag) { sharedFlagMask |= flag; }
    [Rva(0x953c30)] public void SetSharedFlag(SharedFlagIndex flagIndex)
    {
        sharedFlagMask |= 1 << (int)flagIndex;
    }
    [Rva(0x950fb0)] public void AddCustomKey(string key)
    {
        customKeys ??= new List<string>();
        if (!customKeys.Contains(key)) customKeys.Add(key);
    }
    [Rva(0x9536b0)] public void RemoveSharedFlag(int flag) { throw new NoImpl(0x9536b0); }
    [Rva(0x9537c0)] public void RemoveSharedFlag(SharedFlagIndex flagIndex) { throw new NoImpl(0x9537c0); }
    [Rva(0x951b70)] public bool CheckSharedFlag(int flag) { return (sharedFlagMask & flag) == flag; }
    [Rva(0x951a40)] public bool CheckSharedFlag(SharedFlagIndex flagIndex)
    {
        int bit = 1 << (int)flagIndex;
        return (sharedFlagMask & bit) == bit;
    }
    [Rva(0x9517a0)] public bool CheckCustomKey(string key)
    {
        return customKeys != null && customKeys.Count != 0 && customKeys.Contains(key);
    }
    [Rva(0x953a00)] public void SetIgnoreMissFlag(DamageTypeMask flag, bool isOr)
    {
        if (isOr) ignoreMissFlag |= flag;
        else ignoreMissFlag = flag;
    }
    [Rva(0x9538f0)] public void SetIgnoreCancelReasonMask(CancelReasonMask mask)
    {
        ignoreCancelReasonMask |= mask;
    }
    [Rva(0x954390)] public Modifier(TargetType targetType, DeltaType deltaType, FP value, FP rawValue, Entity source, Entity target, PlayerSide playerSide) : this() { this = default;
        this.targetType = targetType;
        this.deltaType = deltaType;
        this.value = value;
        this.playerSide = playerSide;
        originValue = rawValue;
        originAtk = rawValue;
        m_source = new ObjectPtr<Entity>(source);
        m_target = new ObjectPtr<Entity>(target);
        damageType = DamageType.NONE;
        applyWay = SourceApplyWay.NONE;
        cancelReason = CancelReason.NONE;
        attackType = SourceAttackType.NONE;
        ignoreForSp = false;
        sharedFlagMask = 0;
        realDelta = (FP)0;
        extraData = (FP)0;
        customKeys = null; }
    [Rva(0x954200)] public Modifier(TargetType targetType, DeltaType deltaType, FP value, Entity source, Entity target, PlayerSide playerSide) : this() { this = new Modifier(targetType, deltaType, value, value, source, target, playerSide); }
    [Rva(0x952050)] public static Modifier NewDamageModifierAfterCalculate(FP value, DamageType damageType, SourceApplyWay applyWay, Entity source, Entity target, SourceAttackType attackType, FP originAtk)
    {
        return new Modifier(TargetType.HP, DeltaType.MINUS, value, source, target, PlayerSide.DEFAULT)
        {
            damageType = damageType,
            applyWay = applyWay,
            attackType = attackType,
            originAtk = originAtk
        };
    }
    [Rva(0x9522a0)] public static Modifier NewDamageModifierAfterCalculate(FP value, FP rawValue, DamageType damageType, SourceApplyWay applyWay, Entity source, Entity target, SourceAttackType attackType, FP originAtk) { var modifier = new Modifier(TargetType.HP, DeltaType.MINUS, value, rawValue, source, target, PlayerSide.DEFAULT); modifier.damageType = damageType; modifier.applyWay = applyWay; modifier.attackType = attackType; modifier.originAtk = originAtk; return modifier; }
    [Rva(0x952500)] public static Modifier NewElementDamageModifierAfterCalculate(FP value, Entity source, Entity target, ElementType elementDamageType)
    {
        var modifier = new Modifier(TargetType.EP, DeltaType.MINUS, value, source, target, PlayerSide.DEFAULT);
        modifier.elementType = elementDamageType;
        if (!BattleUtil.CheckElementModifierValid(target)) modifier.Cancel(CancelReason.UNHURTABLE);
        return modifier;
    }
    [Rva(0x952940)] public static Modifier NewHeal(FP value, Entity source, Entity target, bool isCont)
    {
        var modifier = new Modifier(TargetType.HP, DeltaType.ADD, value, source, target, PlayerSide.DEFAULT);
        modifier.damageType = DamageType.HEAL;
        if (isCont) modifier.SetSharedFlag(IS_CONTINUOUS_FLAG);
        return modifier;
    }
    [Rva(0x952720)] public static Modifier NewElementHeal(FP value, Entity source, Entity target, bool isCont) { throw new NoImpl(0x952720); }
    [Rva(0x952b60)] public static Modifier NewHp(FP value, Entity source, Entity target) { bool add = value >= (FP)0; FP magnitude = TSMath.Abs(value); return new Modifier(TargetType.HP, add ? DeltaType.ADD : DeltaType.MINUS, magnitude, source, target, PlayerSide.DEFAULT); }
    [Rva(0x9532f0)] public static Modifier NewSp(FP value, Entity source, Entity target) { bool add = value >= (FP)0; FP magnitude = TSMath.Abs(value); return new Modifier(TargetType.SP, add ? DeltaType.ADD : DeltaType.MINUS, magnitude, source, target, PlayerSide.DEFAULT); }
    [Rva(0x951e70)] public static Modifier NewCost(FP value, Entity source, PlayerSide playerSide) { bool add = value >= (FP)0; FP magnitude = TSMath.Abs(value); return new Modifier(TargetType.COST, add ? DeltaType.ADD : DeltaType.MINUS, magnitude, source, null, playerSide); }
    [Rva(0x952f30)] public static Modifier NewMaxCost(FP value, Entity source, PlayerSide playerSide) { throw new NoImpl(0x952f30); }
    [Rva(0x953110)] public static Modifier NewMinCost(FP value, Entity source, PlayerSide playerSide) { throw new NoImpl(0x953110); }
    [Rva(0x951c80)] public static Modifier NewCharacterLimitDelta(int value, Entity source, PlayerSide playerSide) { throw new NoImpl(0x951c80); }
    [Rva(0x952d40)] public static Modifier NewLifePointDelta(int value, Entity source, PlayerSide playerSide) { int absValue = unchecked(-value); if (absValue < 0) absValue = value; return new Modifier(TargetType.LIFE_POINT, value < 0 ? DeltaType.MINUS : DeltaType.ADD, (FP)absValue, source, null, playerSide); }
    [Rva(0x9534d0)] public static Modifier NewTrySetHpZero(FP value, Entity source, PlayerSide playerSide) { bool add = value >= (FP)0; FP magnitude = TSMath.Abs(value); return new Modifier(TargetType.TRY_SET_HP_ZERO, add ? DeltaType.ADD : DeltaType.MINUS, magnitude, source, null, playerSide); }
    static Modifier() { } // .cctor 0x9540c0: static data is imported from original memory

    public enum SharedFlagIndex : short
    {
        IS_CONTINUOUS = 0,
        FORCE_TO_DISPLAY_NUMBER = 1,
        FORCE_NOT_TO_DISPLAY_SP = 2,
        DAMAGE_IS_UNDEADABLE_THIS_TIME = 3,
        DAMAGE_WITHOUT_MODIFY = 4,
        IS_ENVIRONMENT_DAMAGE = 5,
        FORCE_TO_DISPLAY_NEGATIVE_NUMER = 6,
        SKIP_MODIFIER_EVENT = 7,
        DAMAGE_CAN_HURT_SLEEPING_ENTITY = 8,
        LIFE_POINT_LOSS_BY_REACH_EXIT = 9,
        HEAL_CAN_GENERAL_SHIELD = 10,
        FORCE_TO_DISPLAY_CRITICAL_NUMBER = 11,
        ALLOW_ADD_TEMP_LIFE_POINT_FLAG = 12,
        INSTANT_KILL_LIKE_DAMAGE = 13,
        IS_ENVIRONMENT_ELEMENT_DAMAGE = 14,
        SKIP_MODIFIER_CONSIDER_UNHURTABLE = 15,
        IS_NOT_CHANGEABLE_VALUE_MODIFIER = 16,
        IS_RETRIGGER_SKILL_USING = 17,
        IS_CAST_SKILL_WITH_COST_USING = 18,
        APPLY_TO_HAMMER_SUBCLASS_MAIN_TARGET = 19,
        APPLY_TO_HAMMER_SUBCLASS_SPLASH_TARGET = 20,
        IS_DEPLOY_COST_POST_DELTA = 21,
    }

    public enum DeltaType
    {
        CANCELLED = 0,
        ADD = 1,
        MINUS = 2,
    }

    public enum SourceAttackType
    {
        NONE = 0,
        NORMAL = 1,
        SPLASH = 2,
        BUFF = 4,
        ADDITION = 8,
    }

    public enum TargetType
    {
        HP = 0,
        SP = 1,
        COST = 2,
        CHARCTER_LIMIT = 3,
        LIFE_POINT = 4,
        EP = 5,
        MAX_COST = 6,
        MIN_COST = 7,
        TRY_SET_HP_ZERO = 8,
    }

    public enum CancelReason
    {
        NONE = 0,
        UNHURTABLE = 1,
        MISS = 2,
        BLOCKED = 3,
        BLOCKED_WITH_DAMAGE_NUMBER = 4,
        INTERRUPT = 5,
        HIT_FAILED = 6,
        MINUS_HEALTH = 7,
    }

    public enum CancelReasonMask
    {
        NONE = 0,
        UNHURTABLE = 2,
        MISS = 4,
        BLOCKED = 8,
        BLOCKED_WITH_DAMAGE_NUMBER = 16,
        INTERRUPT = 32,
        HIT_FAILED = 64,
        MINUS_HEALTH = 128,
    }
}
