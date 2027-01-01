using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class BattleUtil
{
    public const float BLOCK_RANGE_RADIUS_SHRINK = 0.0500000007f;

    [Rva(0xb6fa10)] public static SideType GetOppositeSideMask(SideType sideType) { switch((int)sideType){case 1:return SideTypes.OPPOSITE_SIDES[0];case 2:return SideTypes.OPPOSITE_SIDES[1];case 4:return SideTypes.OPPOSITE_SIDES[2];default:return 0;} }
    [Rva(0xb6faf0)] public static SideType GetSameSideMask(SideType sideType) { switch((int)sideType){case 1:return SideTypes.SAME_SIDES[0];case 2:return SideTypes.SAME_SIDES[1];case 4:return SideTypes.SAME_SIDES[2];default:return sideType;} }
    [Rva(0xb6e8d0)] public static SideType ConvertSideType(SideType originSide, SideType convertSide) { if(originSide==0)return convertSide;switch((int)convertSide){case 1:return GetSameSideMask(originSide);case 2:return GetOppositeSideMask(originSide);case 3:return GetSameSideMask(originSide)|GetOppositeSideMask(originSide);default:return SideTypes.ALL_SIDE_MASK;} }
    [Rva(0xb6d9b0)] public static bool CheckEntityUnitType(UnitTypeMask mask, Entity entity) {
        if (mask == UnitTypeMask.ALL) return true;
        bool character = (mask & UnitTypeMask.CHARACTER) != 0 && (entity as Character) != null;
        bool enemy = (mask & UnitTypeMask.ENEMY) != 0 && (entity as Enemy) != null;
        bool token = (mask & UnitTypeMask.TOKEN) != 0 && (entity as Token) != null;
        return token | character | enemy;
    }
    [Rva(0xb6f110)] public static FP GetConvertedAnimSlowDown(FP slowDown) { return MathUtil.Clamp((FP)1 - ((FP)1 - slowDown) * (FP)1f, (FP)0.03f, (FP)4f); }
    [Rva(0xb6f760)] public static int GetLayerMask(SideType sideMask) { int mask=0;if((sideMask&SideType.ENEMY)!=0)mask=Layers.ENEMY_MASK; if((sideMask&SideType.ALLY)!=0)mask|=Layers.ALLY_MASK; if((sideMask&SideType.NEUTRAL)!=0)mask|=Layers.NEUTRAL_MASK;return mask; }
    [Rva(0xb6dc20)] public static bool CheckProfessionMask(ProfessionCategory mask, ProfessionCategory category, bool passIfMaskIsNone) { return (passIfMaskIsNone && mask==0) || (mask & category)==category; }
    [Rva(0xb6ee80)] public static string GetBgmEvent(LevelData levelData) { throw new NoImpl(0xb6ee80); }
    public static bool ValidAndAlive<TEntity>(ObjectPtr<TEntity> ptr) where TEntity : Entity { return ptr.isValid && ptr.obj.alive; }
    public static bool ValidAndAliveOrDying<TEntity>(ObjectPtr<TEntity> ptr) where TEntity : Entity { return ptr.isValid && ptr.Lock().aliveOrDying; }
    public static bool ValidAndAliveOrDying<TEntity>(PtrObjRef<TEntity> ptrRef) where TEntity : Entity { var e = ptrRef.Get(); return e != null && e.aliveOrDying; }
    public static bool ValidAndAlive<TEntity>(ObjectPtr<TEntity> ptr, bool ignoreOwnerDead) where TEntity : Entity { return ptr.isValid && (ptr.Lock().alive | ignoreOwnerDead); }
    public static bool ValidAndAlive<TEntity>(PtrObjRef<TEntity> ptrRef, bool ignoreOwnerDead) where TEntity : Entity { throw new NoImpl(0x0); }
    public static bool InvalidOrNotAlive<TEntity>(ObjectPtr<TEntity> ptr) where TEntity : Entity { throw new NoImpl(0x0); }
    [Rva(0xb70de0)] public static bool VerifyTarget(Entity target, MotionMask motionMask, EntityCategory category, PlayerSideMask playerSideMask) { return ((int)motionMask & (1 << (int)target.changeableMotionMode)) > 0 && ((int)category & (int)target.category)>0; }
    [Rva(0xb70ce0)] public static bool VerifyTargetWithPlayerSide(Entity target, MotionMask motionMask, EntityCategory category, PlayerSideMask playerSideMask) { return PlayerSideCategories.CheckBelongToMask(target.playerSide, playerSideMask) && ((int)motionMask & (1 << (int)target.changeableMotionMode)) > 0 && ((int)category & (int)target.category) > 0; }
    [Rva(0xb70210)] public static FP MergeScale(FP a, FP b) { FP product = a * b; return FP.Zero <= product ? product : FP.Zero; }
    [Rva(0xb700a0)] public static FP MergeScaleMultipleTimes(FP origin, FP scale, int times) { throw new NoImpl(0xb700a0); }
    [Rva(0xb6fbd0)] public static bool IsAbilityHeal(Ability ability) { throw new NoImpl(0xb6fbd0); }
    [Rva(0xb6dfe0)] public static bool CheckTokenAndHostRelationship(Character lhs, Character rhs) { return lhs!=null && rhs!=null && lhs.tokenOrHostUid==rhs.cardUid; }
    [Rva(0xb6e0e0)] public static bool CheckTokenWithSameHostRelationship(Character lhs, Character rhs) { return lhs != null && rhs != null && lhs.tokenOrHostUid == rhs.tokenOrHostUid; }
    [Rva(0xb6def0)] public static bool CheckTokenAndHostRelationship(Character lhs, Enemy rhs) { throw new NoImpl(0xb6def0); }
    [Rva(0xb6de00)] public static bool CheckTokenAndHostRelationship(Enemy lhs, Unit rhs) { throw new NoImpl(0xb6de00); }
    [Rva(0xb6d5a0)] public static Modifier CalculateDamageBySource(Entity source, Entity target, DamageType damageType, SourceApplyWay applyWay, FP atkScale, Modifier.SourceAttackType attackType) {
        var info = new BattleFormula.AttackInfo(source.atk, damageType, atkScale);
        var rawInfo = new BattleFormula.AttackInfo(source.atk, damageType, FP.One);
        var value = BattleFormula.CalculateDamage(target, source, true, true, ref info);
        var rawValue = BattleFormula.CalculateDamage(target, null, true, false, ref rawInfo);
        return Modifier.NewDamageModifierAfterCalculate(value, rawValue, info.damageType, applyWay,
            source, target, attackType, info.GetFinalAtk());
    }
    [Rva(0xb6cf30)] public static Modifier CalculateDamageByAtkNoSource(FP atk, Entity target, DamageType damageType, SourceApplyWay applyWay, FP atkScale, Modifier.SourceAttackType attackType) {
        var info = new BattleFormula.AttackInfo(atk, damageType, atkScale);
        var value = BattleFormula.CalculateDamage(target, null, true, false, ref info);
        return Modifier.NewDamageModifierAfterCalculate(value, info.damageType, applyWay,
            null, target, attackType, info.GetFinalAtk());
    }
    [Rva(0xb6cc70)] public static Modifier CalculateCachedAtkDamageFromProjectile(FP cachedAtk, Entity source, Entity target, DamageType damageType, SourceApplyWay applyWay, FP atkScale, Modifier.SourceAttackType attackType, bool transferSource) {
        var info = new BattleFormula.AttackInfo(cachedAtk, damageType, atkScale);
        if (source != null)
            source.OnCalculateCachedProjectileDamage(target, ref info);
        if (!transferSource)
            source = null;
        var value = BattleFormula.CalculateDamage(target, source, true, false, ref info);
        return Modifier.NewDamageModifierAfterCalculate(value, info.originAtk, info.damageType, applyWay,
            source, target, attackType, info.GetFinalAtk());
    }
    [Rva(0xb6d140)] public static Modifier CalculateDamageByAtkWithSourceNoOnCalDmg(FP atk, Entity source, Entity target, DamageType damageType, SourceApplyWay applyWay, FP atkScale, Modifier.SourceAttackType attackType) {
        var info = new BattleFormula.AttackInfo(atk, damageType, atkScale);
        var value = BattleFormula.CalculateDamage(target, source, true, false, ref info);
        return Modifier.NewDamageModifierAfterCalculate(value, info.damageType, applyWay,
            source, target, attackType, info.GetFinalAtk());
    }
    [Rva(0xb6d370)] public static Modifier CalculateDamageByAtkWithSourceOnCalDmg(FP atk, Entity source, Entity target, DamageType damageType, SourceApplyWay applyWay, FP atkScale, Modifier.SourceAttackType attackType) {
        var info = new BattleFormula.AttackInfo(atk, damageType, atkScale);
        var value = BattleFormula.CalculateDamage(target, source, true, true, ref info);
        return Modifier.NewDamageModifierAfterCalculate(value, info.damageType, applyWay,
            source, target, attackType, info.GetFinalAtk());
    }
    [Rva(0xb6d940)] public static bool CheckElementModifierValid(Entity target) { return target.side!=SideType.NEUTRAL; }
    [Rva(0xb6cb60)] public static void AddCustomKeyFromBlackboard(ref Modifier modifier, Blackboard blackboard, string bbKeyOfCustomKey) { if(blackboard==null)return;if(string.IsNullOrEmpty(bbKeyOfCustomKey))bbKeyOfCustomKey="modifier_custom_key";if(blackboard.TryGetString(bbKeyOfCustomKey,out var k) && !string.IsNullOrEmpty(k))modifier.AddCustomKey(k); }
    [Rva(0xb6ffe0)] public static int LimitMaxNumToBlockCnt(int maxNum, int blockNum, bool allowZeroBlockCntLimit) { return allowZeroBlockCntLimit ? Math.Min(maxNum,blockNum) : Math.Min(maxNum,Math.Max(1,blockNum)); }
    [Rva(0xb6ec50)] public static DG.Tweening.Tween Deprecated_PlayTweenInBattle(DG.Tweening.Tween tween) { return DG.Tweening.TweenExtensions.Play(DG.Tweening.TweenSettingsExtensions.SetUpdate(tween,DG.Tweening.UpdateType.Fixed)); }
    [Rva(0xb6fcf0)] public static bool IsCharacter(Entity entity) { var c = entity as Character; if (c == null) return false; int p = (int)c.data.profession; return (p & 0x27f) == p; }
    [Rva(0xb6f850)] public static MapLayer GetMapLayerFromWorldPosition(Vector3 worldPosition) { var pos = GridPosition.FromVectorPosition(Map.instance.WorldToMapPosition(worldPosition)); if (Map.instance.TryGetTile(pos, out var tile) && tile != null) return tile.mapLayer; return (MapLayer)(-1); }
    [Rva(0xb70540)] public static bool TryParseGridPosition(string posStr, out GridPosition position) { throw new NoImpl(0xb70540); }
    [Rva(0xb707a0)] public static bool TryParseVector2Position(string posStr, out Vector2 position) { throw new NoImpl(0xb707a0); }
    [Rva(0xb70a10)] public static bool TryParseVector3(string inputStr, out Vector3 output) { throw new NoImpl(0xb70a10); }
    [Rva(0xb70400)] public static bool TryHookEffect(EffectReplacePair[] replaceEffectPairs, string originEffectKey, out string newEffectKey) { throw new NoImpl(0xb70400); }
    [Rva(0xb6f440)] public static List<LevelData.EnemyDataDbReference> GetEnemyDbRefListFromTalentData(TalentData talentData) { throw new NoImpl(0xb6f440); }
    [Rva(0xb6f250)] public static Vector2 GetDirectionByProgress(Vector2 startDir, Vector2 endDir, float progress) { throw new NoImpl(0xb6f250); }
    [Rva(0xb702f0)] public static Vector2 NormalizeSafe(Vector2 dir) { throw new NoImpl(0xb702f0); }
    [Rva(0xb6e9e0)] public static AdvancedCharacterInst CreateAdvCharInstFromBlackboard(Blackboard blackboard, bool isToken) { if(CollectionExtensions.IsNullOrEmpty(blackboard))return null;var key=blackboard.GetStringOrDefault(isToken?"token_key":"char_id",string.Empty,false);int level=blackboard.GetIntOrDefault("level",1,false),phase=blackboard.GetIntOrDefault("phase",0,false),index=blackboard.GetIntOrDefault("skill_index",-1,false),lvl=blackboard.GetIntOrDefault("skill_level",0,false);
        var r=new AdvancedCharacterInst();r.inst.characterKey=key;r.inst.level=level;r.inst.phase=(EvolvePhase)phase;r.skillIndex=index;r.mainSkillLvl=lvl;return r; }
    [Rva(0xb6ee30)] public static int GenRandomSeed() { throw new NoImpl(0xb6ee30); }
    public static string CompressToBase64<T>(T obj) { throw new NoImpl(0x0); }
    public static bool DecompressBase64<T>(string data, out T obj) { throw new NoImpl(0x0); }
    [Rva(0xb6dcd0)] public static bool CheckTargetWithinBlockRange(Entity target, Character sourceChr, bool isRangeShrink) { if(sourceChr==null)return false;return sourceChr.CheckInBlockRange(target,isRangeShrink?0.05f:0f); }
    [Rva(0xb6d880)] public static float CalculatePullAttenuationFactor(Vector2 offset, float totalDistance) { float length=offset.magnitude;if(totalDistance<length)return 1f;length=length/totalDistance;return length*length*length*length; }
    [Rva(0xb6ece0)] public static string EncryptFinishBattleSignature(string battleId) { throw new NoImpl(0xb6ece0); }
    [Rva(0xb6e1e0)] public static string ComposeBattleRoundFinishData(bool isGiveUp, PlayerBattleRank battleRank, CommonFinishBattleRequest.BattleData battleData) { throw new NoImpl(0xb6e1e0); }
    [Rva(0xb6fe80)] public static bool IsRoguelikeGameType() { throw new NoImpl(0xb6fe80); }
}
