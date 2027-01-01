using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class BattleFormula
{
    public static FP MIN_ATK_FACTOR;
    public static FP MAX_ATTACK_SPEED;
    public static FP MIN_ATTACK_SPEED;
    public static FP ATTACK_SPEED_DIVIDER;

    [Rva(0x6b9ea0)] public static FP CalculateDamage(Entity target, Entity source, bool triggerTargetEvent, bool triggerSourceEvent, ref AttackInfo atkInfo) { if (triggerSourceEvent && source != null) source.OnCalculateDamage(target, ref atkInfo);
        if (triggerTargetEvent && target != null) target.OnBeingCalculateDamage(ref atkInfo);
        FP result = CalculateDamageNoEvent(target, source, atkInfo);
        if (triggerSourceEvent && source != null) source.OnAfterCalculateDamage(target, ref atkInfo);
        return result; }
    [Rva(0x6b9b30)] public static FP CalculateDamageNoEvent(Entity target, Entity source, AttackInfo atkInfo) { FP ratio = FP.Zero, fixedValue = FP.Zero;
        if (source != null)
        {
            if (atkInfo.damageType == DamageType.PHYSICAL) ratio = source.defPenetrateRatio;
            else if (atkInfo.damageType == DamageType.MAGICAL) ratio = source.magicResistPenetrate;
            else ratio = (FP)0;
            if (atkInfo.damageType == DamageType.PHYSICAL) fixedValue = source.defPenetrateFixed;
            else if (atkInfo.damageType == DamageType.MAGICAL) fixedValue = source.magicResistPenetrateFixed;
            else fixedValue = (FP)0;
        }
        return CalculateDamageInternal(atkInfo, ratio, fixedValue, target); }
    [Rva(0x6b9680)] public static FP CalculateDamageInternal(AttackInfo atkInfo, FP penetrateRatio, FP penetrateFixed, Entity target) { FP result = atkInfo.GetFinalAtk();
        FP minimum;
        if (atkInfo.damageType == DamageType.PHYSICAL)
        {
            minimum = result * MIN_ATK_FACTOR;
            FP defense = TSMath.Max((FP)0, target.def - penetrateFixed);
            defense *= (FP)1 - penetrateRatio;
            result -= defense;
        }
        else if (atkInfo.damageType == DamageType.MAGICAL)
        {
            minimum = result * MIN_ATK_FACTOR;
            FP resistance = TSMath.Max((FP)0, target.magicResistance - penetrateFixed);
            resistance *= (FP)1 - penetrateRatio;
            FP percent = TSMath.Max((FP)0, (FP)100 - resistance);
            result *= percent;
            result *= (FP)0.01f;
        }
        else
        {
            if (atkInfo.damageType == DamageType.PURE || atkInfo.damageType == DamageType.HEAL) return result;
            if (atkInfo.damageType != DamageType.ELEMENT) throw new NotImplementedException();
            minimum = result * MIN_ATK_FACTOR;
            FP resistance = TSMath.Max((FP)0, target.epDamageResistance);
            FP percent = TSMath.Max((FP)0, (FP)100 - resistance);
            result *= percent;
            result *= (FP)0.01f;
        }
        return TSMath.Max(minimum, result); }
    [Rva(0x6ba0c0)] public static FP CalculateDamage(FP atk, Entity target, DamageType damageType, FP atkScale, FP atkAddition)
    {
        // 0x6ba18d–0x6ba191 initializes the addition to FP.Zero.
        var info = new AttackInfo(atk, damageType, atkScale);
        if (target != null) target.OnBeingCalculateDamage(ref info);
        return CalculateDamageNoEvent(target, null, info);
    }
    [Rva(0x6ba5f0)] public static FP CalculateElementDamage(Entity source, Entity target, FP atkScale)
    {
        return CalculateElementDamage(source.atk * atkScale, target);
    }
    [Rva(0x6ba330)] public static FP CalculateElementDamage(FP atk, Entity target, FP atkScale) { throw new NoImpl(0x6ba330); }
    [Rva(0x6ba420)] public static FP CalculateElementDamage(FP atk, Entity target)
    {
        FP minimum = atk * MIN_ATK_FACTOR;
        FP factor = (FP)1 - TSMath.Max((FP)0, target.epResistance) * (FP)0.01f;
        FP result = atk * TSMath.Max((FP)0, factor);
        return minimum <= result ? result : minimum;
    }
    [Rva(0x6ba700)] public static FP CalculateHeal(Entity source, Entity target, FP healScale)
    {
        return CalculateDamageNoEvent(target, null, new AttackInfo(source.atk, DamageType.HEAL, healScale));
    }
    [Rva(0x6ba930)] public static FP CalculateHeal(FP atk, Entity target, FP healScale) { throw new NoImpl(0x6ba930); }
    [Rva(0x6b9530)] public static FP CalculateAttackInterval(FP baseAttackTime, FP attackSpeed) { FP speed = TSMath.Clamp(attackSpeed, MIN_ATTACK_SPEED, MAX_ATTACK_SPEED) / ATTACK_SPEED_DIVIDER; if (speed == FP.Zero) return FP.FromRaw(-0x100000000L); return baseAttackTime / speed; }
    [Rva(0x6bac60)] public static FP CalculatePenetrateRatio(Entity source, Entity target, DamageType damageType) { throw new NoImpl(0x6bac60); }
    [Rva(0x6bab40)] public static FP CalculatePenetrateFixed(Entity source, Entity target, DamageType damageType) { throw new NoImpl(0x6bab40); }
    [Rva(0x6bb0b0)] public static float CalculatePushForce(int pushForceLevel, int massLevel)
    {
        var data = GameDataConstsDB.data;
        int index = data.pushForceZeroIndex - massLevel + pushForceLevel;
        if (index < 0) index = 0;
        else if (index > data.pushForces.Length - 1) index = data.pushForces.Length - 1;
        return data.pushForces[index];
    }
    [Rva(0x6bafa0)] public static float CalculatePushForce(int pushForceLevel, int massLevel, out int pushForceIndex) { throw new NoImpl(0x6bafa0); }
    [Rva(0x6bae70)] public static float CalculatePushForce(int pushForceLevel, int massLevel, Vector2Int pushForceRange, out int pushForceIndex) { throw new NoImpl(0x6bae70); }
    [Rva(0x6bad80)] public static float CalculatePullForce(int pullForceLevel, int massLevel)
    {
        var data = GameDataConstsDB.data;
        int index = data.pullForceZeroIndex - massLevel + pullForceLevel;
        if (index < 0) index = 0;
        else if (index > data.pullForces.Length - 1) index = data.pullForces.Length - 1;
        return data.pullForces[index];
    }
    [Rva(0x6bb1a0)] public static int CalculateRuntimeCardCost(int costDelta, int rawCost, FP rawCostScale)
    { throw new NoImpl(0x6bb1a0); }
    static BattleFormula() { } // .cctor 0x6bb340: static data is imported from original memory

    public partial struct AttackInfo
    {
        public DamageType damageType;
        public FP originAtk;
        public FP atk;
        public FP atkScale;
        public FP atkAddition;

        [Rva(0x6b5d90)] public AttackInfo(FP atk, DamageType damageType) : this() { throw new NoImpl(0x6b5d90); }
        [Rva(0x6b5ce0)] public AttackInfo(FP atk, DamageType damageType, FP atkScale) : this() { this.atk = atk; this.damageType = damageType; this.atkScale = atkScale; originAtk = atk; atkAddition = FP.Zero; }
        [Rva(0x6b5d70)] public AttackInfo(FP atk, DamageType damageType, FP atkScale, FP atkAddition) : this() { throw new NoImpl(0x6b5d70); }
        [Rva(0x6b5bb0)] public FP GetFinalAtk() { FP add = MathUtil.GT(atkScale, (FP)0) ? atkAddition : (FP)0; FP result = atk * atkScale; result += add; return (FP)0 <= result ? result : (FP)0; }
    }
}
