using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class FilterUtil
{
    public static FP DISTANCE_WEIGHT_SMALL_ENOUGH_GAP;
    public static FP HATRED_WEIGHT_SMALL_ENOUGH_GAP;
    public static FP DEFAULT_SMALL_ENOUGH_GAP;
    public static FP DEFAULT_MAX_WEIGHT;
    public static EnumIntDictionary<FilterType, FilterFunc> s_filterFuncs;
    public static EnumIntDictionary<FilterType, FilterFuncWithPriorWeight> s_filterFuncsWithPriorWeight;
    public static int WEIGHT_FOR_COL;
    public static int WEIGHT_FOR_SLEEPING;

    public static int Filter<TEntity>(List<TEntity> candidates, Entity source, int maxNum, FilterFunc filter, FP weightSmallEnoughGap) where TEntity : Entity { using(var pool=BattleController.AllocateEntityWeightQueue_DISPOSE(out var q)){for(int i=0;i<candidates.Count;i++){if(candidates[i].alive && filter(candidates[i],source,out var w)){_SecondFilterInExtraMode(candidates[i],source,ref w);WeightedTarget<Entity>.s_curSmallEnoughGap=weightSmallEnoughGap;q.Add(new WeightedTarget<Entity>(w,candidates[i]));if(q.count>maxNum)q.RemoveLast();}}candidates.Clear();int n=Math.Min(q.count,maxNum);for(int i=0;i<n;i++)candidates.Add((TEntity)q[i].target);return candidates.Count;} }
    public static int Filter<TEntity>(List<TEntity> candidates, Entity source, int maxNum, FilterFuncWithPriorWeight filter, FP weightSmallEnoughGap) where TEntity : Entity { using(var pool=BattleController.AllocateEntityWeightQueue_DISPOSE(out var q)){for(int i=0;i<candidates.Count;i++){if(candidates[i].alive && filter(candidates[i],source,out var w,out var p)){_SecondFilterInExtraMode(candidates[i],source,ref p);WeightedTarget<Entity>.s_curSmallEnoughGap=weightSmallEnoughGap;q.Add(new WeightedTarget<Entity>(w,p,candidates[i]));if(q.count>maxNum)q.RemoveLast();}}candidates.Clear();int n=Math.Min(q.count,maxNum);for(int i=0;i<n;i++)candidates.Add((TEntity)q[i].target);return candidates.Count;} }
    [Rva(0xa7cff0)] public static void _SecondFilterInExtraMode(Entity candidate, Entity source, ref FP weight) {
        if (BattleController.instance.isSandBox) _SecondFilterInSandBox(candidate, source, ref weight);
    }
    [Rva(0xa7d0e0)] public static void _SecondFilterInSandBox(Entity candidate, Entity source, ref FP weight) {
        if (source != null && candidate is SandboxResTrap)
            weight = DEFAULT_MAX_WEIGHT + (FP)(source.gridPosition - candidate.gridPosition).manhattan;
    }
    public static int Filter<TEntity>(List<TEntity> candidates, Entity source, int maxNum, FilterFunc filter) where TEntity : Entity { return Filter(candidates,source,maxNum,filter,DEFAULT_SMALL_ENOUGH_GAP); }
    public static int Filter<TEntity>(List<TEntity> candidates, Entity source, int maxNum, FilterFuncWithPriorWeight filter) where TEntity : Entity { return Filter(candidates,source,maxNum,filter,DEFAULT_SMALL_ENOUGH_GAP); }
    public static ReusableList<Entity> FilterWithVolumne_DISPOSE<TEntity>(UnorderedArray<TEntity> candidates, Entity source, int maxVolume, FilterFuncWithVolumne filter, FP weightSmallEnoughGap) where TEntity : Entity { using(var pool=BattleController.AllocateEntityWeightQueue_DISPOSE(out var q)){for(int i=0;i<candidates.count;i++){var x=candidates[i];if(filter(x,source,out var w,out var v)){WeightedTarget<Entity>.s_curSmallEnoughGap=weightSmallEnoughGap;q.Add(new WeightedTarget<Entity>(w,x,v));}}var r=BattleController.AllocateEntityList_DISPOSE();int used=0;for(int i=0,n=q.count;i<n&&used<maxVolume;i++){var e=q[i];if(used+e.volume<=maxVolume){r.Add((TEntity)e.target);used+=e.volume;}}return r;} }
    public static ReusableList<Entity> FilterWithVolumne_DISPOSE<TEntity>(UnorderedArray<TEntity> candidates, Entity source, int maxVolume, FilterFuncWithVolumne filter) where TEntity : Entity { return FilterWithVolumne_DISPOSE(candidates,source,maxVolume,filter,DEFAULT_SMALL_ENOUGH_GAP); }
    [Rva(0xa72c30)] public static ReusableList<Entity> FilterWithVolume_DISPOSE(List<Entity> candidates, Entity source, int maxVolume, FilterFuncWithVolumne filter) { using(var lease=BattleController.AllocateEntityWeightQueue_DISPOSE(out var queue)){for(int i=0;i<candidates.Count;i++)if(filter(candidates[i],source,out var w,out var volume)){WeightedTarget<Entity>.s_curSmallEnoughGap=DEFAULT_SMALL_ENOUGH_GAP;queue.Add(new WeightedTarget<Entity>(w,candidates[i],volume));}var r=BattleController.AllocateEntityList_DISPOSE();int used=0;for(int i=0;i<queue.count && used<maxVolume;i++){var q=queue[i];if(q.volume+used<=maxVolume){r.Add(q.target);used+=q.volume;}}return r;} }
    [Rva(0xa72570)] public static int FilterTileWithinSliceInplace(ref List<Tile> candidates, int left, int right, FilterFuncWithTile filter, FP weightSmallEnoughGap) { using(var lease=BattleController.AllocateTileWeightQueue_DISPOSE(out var queue)){for(int i=left;i<right;i++){var t=candidates[i];if(t!=null&&filter(t,out var w)){WeightedTarget<Tile>.s_curSmallEnoughGap=weightSmallEnoughGap;queue.Add(new WeightedTarget<Tile>(w,t));}}for(int i=0;i<queue.count;i++){int at=candidates.IndexOf(queue[i].target);if(at>=0){Misc.Swap(candidates,left,at);left++;}}return left;} }
    [Rva(0xa72180)] public static int FilterTileWithinSliceInplace(ref List<Tile> candidates, int left, int right, FilterFuncWithTileWithPriorWeight filter, FP weightSmallEnoughGap) { using(var lease=BattleController.AllocateTileWeightQueue_DISPOSE(out var queue)){for(int i=left;i<right;i++){var t=candidates[i];if(t!=null&&filter(t,out var w,out var pw)){WeightedTarget<Tile>.s_curSmallEnoughGap=weightSmallEnoughGap;queue.Add(new WeightedTarget<Tile>(w,pw,t));}}for(int i=0;i<queue.count;i++){int at=candidates.IndexOf(queue[i].target);if(at>=0){Misc.Swap(candidates,left,at);left++;}}return left;} }
    [Rva(0xa72a10)] public static int FilterTileWithinSliceInplace(ref List<Tile> candidates, int left, int right, FilterFuncWithTile filter) { return FilterTileWithinSliceInplace(ref candidates,left,right,filter,DEFAULT_SMALL_ENOUGH_GAP); }
    [Rva(0xa72930)] public static int FilterTileWithinSliceInplace(ref List<Tile> candidates, int left, int right, FilterFuncWithTileWithPriorWeight filter) { return FilterTileWithinSliceInplace(ref candidates,left,right,filter,DEFAULT_SMALL_ENOUGH_GAP); }
    [Rva(0xa71e20)] public static int FilterRandomTileWithOneGridOffset(List<Tile> tiles, List<Tile> result, int maxNum) { BattleController.randomImp.Shuffle(tiles);for(int i=0;i<tiles.Count && result.Count<maxNum;i++){var t=tiles[i];bool near=false;foreach(var r in result){var d=r.gridPosition-t.gridPosition;if(MathUtil.Max(Math.Abs(d.row),Math.Abs(d.col))<=1){near=true;break;}}if(!near)result.Add(t);}return result.Count; }
    [Rva(0xa73030)] public static int Filter(List<Entity> candidates, Entity source, int maxNum, FilterType filterType) { FP gap; switch((int)filterType){case 1:case 10:case 11:case 70:case 76:case 77:gap=DISTANCE_WEIGHT_SMALL_ENOUGH_GAP;break;case 4:case 6:case 7:case 21:case 57:case 69:case 75:case 82:gap=HATRED_WEIGHT_SMALL_ENOUGH_GAP;break;default:gap=DEFAULT_SMALL_ENOUGH_GAP;break;}if(filterType==FilterType.ALL)maxNum=candidates.Count;if(s_filterFuncs.TryGetValue(filterType,out var normal))return Filter(candidates,source,maxNum,normal,gap);if(!s_filterFuncsWithPriorWeight.TryGetValue(filterType,out var prior))throw new NotImplementedException();return Filter(candidates,source,maxNum,prior,gap); }
    [Rva(0xa72af0)] public static int FilterWithFilterByPriorCompFunc(List<Entity> candidates, Entity source, int maxNum, FilterType filterType, Comparison<Entity> priorComparison) { Filter(candidates,source,0x80,filterType);CollectionExtensions.StableBubbleSort(candidates,priorComparison,-1);CollectionExtensions.Shrink(candidates,maxNum);return candidates.Count; }
    [Rva(0xa71830)] public static void ClearStaticVariables() { }
    [Rva(0xa74780)] public static EnumIntDictionary<FilterType, FilterFunc> _CreateFilterFuncs() { var d=new EnumIntDictionary<FilterType,FilterFunc>();d.Add((FilterType)0,_Filter_All);d.Add((FilterType)2,_Filter_HpRatioAsc);d.Add((FilterType)5,_Filter_HpRatioNotFull);d.Add((FilterType)3,_Filter_HpRatioNotFullAsc);d.Add((FilterType)1,_Filter_DistToExitAsc);d.Add((FilterType)4,_Filter_HatredDes);d.Add((FilterType)0xb,_Filter_DistToSourceAsc);d.Add((FilterType)10,_Filter_DistToSourceDes);d.Add((FilterType)0xc,_Filter_NotStunnedHatredDes);d.Add((FilterType)0xd,_Filter_DirectionalDistToSourceAsc);d.Add((FilterType)0xe,_Filter_Random);d.Add((FilterType)0x17,_Filter_HpNotFullRandom);d.Add((FilterType)0x1f,_Filter_HatredDesExcludeImmuneSleeping);d.Add((FilterType)0x22,_Filter_CreatedTimeDes);d.Add((FilterType)0x23,_Filter_CreatedTimeAsc);d.Add((FilterType)0x29,_Filter_GridposBySmallColBigRow);d.Add((FilterType)0x2b,_Filter_HpRatioAscContainsStatusResistableBuff);d.Add((FilterType)0x2e,_Filter_HatredAsc);d.Add((FilterType)0x31,_Filter_OnlyLevitatedHatredDes);d.Add((FilterType)0x36,_Filter_CrossOnlyWithHatredDes);d.Add((FilterType)0x3a,_Filter_StayStillRandom);d.Add((FilterType)0x46,_Filter_DistToExitDes);d.Add((FilterType)0x4c,_Filter_PathDistToSourceAsc);return d; }
    [Rva(0xa73420)] public static EnumIntDictionary<FilterType, FilterFuncWithPriorWeight> _CreateFilterFuncsWithPriorWeight() { var d=new EnumIntDictionary<FilterType,FilterFuncWithPriorWeight>();d.Add((FilterType)0x4a,_Filter_HpRatioAscHatredDes);d.Add((FilterType)0x4f,_Filter_MagicResistAscDistToSourceAscFirst);d.Add((FilterType)0x4e,_Filter_HpRatioAscDistToSourceAsc);d.Add((FilterType)0x4b,_Filter_HpRatioNotFullAscFlyFirst);d.Add((FilterType)8,_Filter_DefDes);d.Add((FilterType)9,_Filter_DefAsc);d.Add((FilterType)6,_Filter_HatredDesFlyFirst);d.Add((FilterType)7,_Filter_HatredDesRangedFirst);d.Add((FilterType)0xf,_Filter_HpDes);d.Add((FilterType)0x10,_Filter_HpAsc);d.Add((FilterType)0x11,_Filter_AtkDes);d.Add((FilterType)0x12,_Filter_AtkAsc);d.Add((FilterType)0x13,_Filter_MaxHpDes);d.Add((FilterType)0x14,_Filter_MaxHpAsc);d.Add((FilterType)0x15,_Filter_Haak_Only_ForwardFirstManhattanAsc);d.Add((FilterType)0x16,_Filter_HatredDesUnblockedFirst);d.Add((FilterType)0x18,_Filter_HatredDesInvisibleFirst);d.Add((FilterType)0x19,_Filter_HatredDesDistFartherFirst);d.Add((FilterType)0x1a,_Filter_HatredDesDistNearerFirst);d.Add((FilterType)0x1b,_Filter_MassDes);d.Add((FilterType)0x1c,_Filter_MassAsc);d.Add((FilterType)0x1d,_Filter_HatredDesSleepingFirst);d.Add((FilterType)0x52,_Filter_HatredDesNightmareFirstThenSleeping);d.Add((FilterType)0x48,_Filter_HatredDesSleepingLast);d.Add((FilterType)0x49,_Filter_HatredDesSleepingLastExcludeImmuneSleeping);d.Add((FilterType)0x1e,_Filter_HpRatioAscContainsStatusResistableBuffFirst);d.Add((FilterType)0x20,_Filter_EpSanityDes);d.Add((FilterType)0x21,_Filter_HatredDesBlockedFirst);d.Add((FilterType)0x24,_Filter_HpRatioNotFullAscMyTokenOrMeFirst);d.Add((FilterType)0x25,_Filter_EpMinAscHpRatioAscFirstNotAllFull);d.Add((FilterType)0x26,_Filter_HpRatioAscEpMinAscFirstNotAllFull);d.Add((FilterType)0x27,_Filter_HpRatioAscCreatedTimeDesFirst);d.Add((FilterType)0x28,_Filter_HatredDesColdFirstThenNotFrozen);d.Add((FilterType)0x2a,_Filter_BlockCountDes);d.Add((FilterType)0x2c,_Filter_MassDesSleepingFirst);d.Add((FilterType)0x2d,_Filter_HpRatioDes);d.Add((FilterType)0x2f,_Filter_LowlandFirstCreatedTimeDes);d.Add((FilterType)0x47,_Filter_CharBuildableTypeMeleeFirstHatredDes);d.Add((FilterType)0x30,_Filter_TileHeightDes);d.Add((FilterType)0x32,_Filter_EnemyFirstHatredDes);d.Add((FilterType)0x33,_Filter_HatredDesLowLandFirst);d.Add((FilterType)0x34,_Filter_HatredDesHighLandFirst);d.Add((FilterType)0x35,_Filter_HatredDesEliteBossFirst);d.Add((FilterType)0x50,_Filter_AtkDesEliteBossFirst);d.Add((FilterType)0x37,_Filter_FootballSearchTeammate);d.Add((FilterType)0x38,_Filter_BlockCntNoZeroDistToSourceAsc);d.Add((FilterType)0x39,_Filter_PreferNotInEpBreakAndHatredDes);d.Add((FilterType)0x45,_Filter_PreferInEpBreakAndMinEpThenHatredDes);d.Add((FilterType)0x3b,_Filter_HatredDesBlockedByOwnerFirst);d.Add((FilterType)0x3c,_Filter_EpWaterDes);d.Add((FilterType)0x3d,_Filter_BlockCntAscCreatedTimeDes);d.Add((FilterType)0x3e,_Filter_HatredDesCharacterFirst);d.Add((FilterType)0x43,_Filter_MagicResistAsc);d.Add((FilterType)0x44,_Filter_MagicResistDes);d.Add((FilterType)0x3f,_Filter_HpRatioAscContainsStatusResistableBuffFirstEvenHpFull);d.Add((FilterType)0x40,_Filter_KALSIT_M3_SELECTOR);d.Add((FilterType)0x41,_Filter_HpRatioAscButSpLossDesFirst);d.Add((FilterType)0x42,_Filter_AmmoNotFullCreatedTimeDesFirst);d.Add((FilterType)0x4d,_Filter_DistToSourceAscLowLandFirst);d.Add((FilterType)0x51,_Filter_SpRatioDesCreatedTimeDesMaxSpNonZeroFirst);return d; }
    [Rva(0xa7ce60)] public static FP _GetWeightSmallEnoughGap(FilterType filterType) { switch((int)filterType){case 1:case 10:case 11:case 0x46:case 0x4c:case 0x4d:return DISTANCE_WEIGHT_SMALL_ENOUGH_GAP;case 4:case 6:case 7:case 0x15:case 0x39:case 0x45:case 0x4b:case 0x52:return HATRED_WEIGHT_SMALL_ENOUGH_GAP;default:return DEFAULT_SMALL_ENOUGH_GAP;} }
    [Rva(0xa74f70)] public static bool _Filter_All(Entity candidate, Entity source, out FP weight) { weight=candidate.createdTime;return true; }
    [Rva(0xa7b140)] public static bool _Filter_HpRatioNotFullAsc(Entity candidate, Entity source, out FP weight) { weight=candidate.hpRatio;return weight<((FP)1f-MathUtil.FP_LARGE_EPS); }
    [Rva(0xa7ac60)] public static bool _Filter_HpRatioNotFullAscFlyFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)1;if(candidate is Character ch && (int)ch.blockMode==1)priorWeight=(FP)0;weight=candidate.hpRatio;return MathUtil.LT(weight,(FP)1f); }
    [Rva(0xa7aa70)] public static bool _Filter_HpRatioAsc(Entity candidate, Entity source, out FP weight) { weight=candidate.hpRatio;return true; }
    [Rva(0xa7a950)] public static bool _Filter_HpRatioAscHatredDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight = candidate.hpRatio; weight = -candidate.hatred; return true; }
    [Rva(0xa7a610)] public static bool _Filter_HpRatioAscDistToSourceAsc(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.hpRatio;var s=source.mapPosition;var c=candidate.mapPosition;weight=(FP)((s.y-c.y)*(s.y-c.y)+(s.x-c.x)*(s.x-c.x));return true; }
    [Rva(0xa7b890)] public static bool _Filter_MagicResistAscDistToSourceAscFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.magicResistance;var s=source.mapPosition;var c=candidate.mapPosition;weight=(FP)((s.y-c.y)*(s.y-c.y)+(s.x-c.x)*(s.x-c.x));return true; }
    [Rva(0xa7ab30)] public static bool _Filter_HpRatioDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=-candidate.hpRatio;weight=-candidate.hatred;return true; }
    [Rva(0xa7b260)] public static bool _Filter_HpRatioNotFull(Entity candidate, Entity source, out FP weight) { weight=(FP)0;return MathUtil.LT(candidate.hpRatio,(FP)1f-MathUtil.FP_LARGE_EPS); }
    [Rva(0xa765f0)] public static bool _Filter_DistToExitAsc(Entity candidate, Entity source, out FP weight) { if(candidate is Enemy enemy){weight=(FP)enemy.distToExit;return true;}weight=(FP)0;return false; }
    [Rva(0xa79b00)] public static bool _Filter_HatredDes(Entity candidate, Entity source, out FP weight) { weight=-candidate.hatred;return true; }
    [Rva(0xa77b10)] public static bool _Filter_HatredAsc(Entity candidate, Entity source, out FP weight) { weight=candidate.hatred;return true; }
    [Rva(0xa7c2f0)] public static bool _Filter_NotStunnedHatredDes(Entity candidate, Entity source, out FP weight) { weight=-candidate.hatred;return !candidate.isStunned; }
    [Rva(0xa7c400)] public static bool _Filter_OnlyLevitatedHatredDes(Entity candidate, Entity source, out FP weight) { weight=-candidate.hatred;return candidate.isLevitate; }
    [Rva(0xa762a0)] public static bool _Filter_DefDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight = -candidate.def; weight = -candidate.hatred; return true; }
    [Rva(0xa76180)] public static bool _Filter_DefAsc(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.def;weight=-candidate.hatred;return true; }
    [Rva(0xa78aa0)] public static bool _Filter_HatredDesFlyFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)((int)candidate.changeableMotionMode==1?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa79290)] public static bool _Filter_HatredDesRangedFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(((int)candidate.allApplyWay&2)==0?1:0);weight=-candidate.hatred;return true; }
    [Rva(0xa7b700)] public static bool _Filter_LowlandFirstCreatedTimeDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)((int)candidate.rootTile.heightType==0?0:1);weight=-candidate.createdTime;return true; }
    [Rva(0xa75c00)] public static bool _Filter_CharBuildableTypeMeleeFirstHatredDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var ch=candidate as Character;priorWeight=(FP)(ch!=null && ((int)ch.buildCondition.buildableType&1)!=0?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa76c10)] public static bool _Filter_DistToSourceAsc(Entity candidate, Entity source, out FP weight) { var s = source.mapPosition; var c = candidate.mapPosition; weight = (FP)((s.y - c.y) * (s.y - c.y) + (s.x - c.x) * (s.x - c.x)); return true; }
    [Rva(0xa76d50)] public static bool _Filter_DistToSourceDes(Entity candidate, Entity source, out FP weight) { var src=source.mapPosition;var dst=candidate.mapPosition;float dy=src.y-dst.y,dx=src.x-dst.x;weight=(FP)(-(dy*dy+dx*dx));return true; }
    [Rva(0xa77790)] public static bool _Filter_Haak_Only_ForwardFirstManhattanAsc(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var way=SharedConsts.FOUR_WAYS[(int)source.direction];var dir=GridPosition.FromVectorPosition(new Vector2(way.x,way.y));var d=source.gridPosition-candidate.gridPosition;var k=(FP)1000f;
if(GridPosition.Cross(dir,d)==0){k=(FP)(-10-candidate.tauntLevel)*k;k=k+(FP)(source.gridPosition-candidate.gridPosition).manhattan;}else k=(FP)(source.gridPosition-candidate.gridPosition).manhattan;
priorWeight=k;weight=-candidate.hatred;return true; }
    [Rva(0xa763d0)] public static bool _Filter_DirectionalDistToSourceAsc(Entity candidate, Entity source, out FP weight) { var way=SharedConsts.FOUR_WAYS[(int)source.direction];var c=candidate.mapPosition;var s=source.mapPosition;float v=(c.y-s.y)*way.y+(c.x-s.x)*way.x;if(MathUtil.LT(v,0f)){weight=(FP)0;return false;}weight=(FP)v;return true; }
    [Rva(0xa7c910)] public static bool _Filter_Random(Entity candidate, Entity source, out FP weight) { weight=(FP)BattleController.randomImp.Value();return true; }
    [Rva(0xa79d30)] public static bool _Filter_HpDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=-candidate.hp;weight=-candidate.hatred;return true; }
    [Rva(0xa771d0)] public static bool _Filter_EpSanityDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=-candidate.epArray[1];weight=-candidate.hatred;return true; }
    [Rva(0xa77320)] public static bool _Filter_EpWaterDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=-candidate.epArray[2];weight=-candidate.hatred;return true; }
    [Rva(0xa79c10)] public static bool _Filter_HpAsc(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.hp;weight=-candidate.hatred;return true; }
    [Rva(0xa75620)] public static bool _Filter_AtkDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=-candidate.atk;weight=-candidate.hatred;return true; }
    [Rva(0xa75300)] public static bool _Filter_AtkAsc(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.atk;weight=-candidate.hatred;return true; }
    [Rva(0xa7c1c0)] public static bool _Filter_MaxHpDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=-candidate.maxHp;weight=-candidate.hatred;return true; }
    [Rva(0xa7c0a0)] public static bool _Filter_MaxHpAsc(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.maxHp;weight=-candidate.hatred;return true; }
    [Rva(0xa75ab0)] public static bool _Filter_BlockCountDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(-candidate.blockCnt);weight=-candidate.hatred;return true; }
    [Rva(0xa798b0)] public static bool _Filter_HatredDesUnblockedFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var u=candidate as Unit;if(u==null){priorWeight=(FP)0;weight=(FP)0;return false;}priorWeight=(FP)(u.isInCombat?1:0);weight=-u.hatred;return true; }
    [Rva(0xa77e50)] public static bool _Filter_HatredDesBlockedFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var u=candidate as Unit;if(u==null){priorWeight=(FP)0;weight=(FP)0;return false;}priorWeight=(FP)(u.isInCombat?0:1);weight=-u.hatred;return true; }
    [Rva(0xa79e60)] public static bool _Filter_HpNotFullRandom(Entity candidate, Entity source, out FP weight) { weight=(FP)BattleController.randomImp.Value();return MathUtil.LT(candidate.hpRatio,(FP)1f-MathUtil.FP_LARGE_EPS); }
    [Rva(0xa78d90)] public static bool _Filter_HatredDesInvisibleFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { if(candidate.IsStillTargetFreeWithImmuneFlag(AbnormalFlag.INVISIBLE,AbnormalCombo.E_NUM)){priorWeight=(FP)0;weight=(FP)0;return false;}priorWeight=(FP)(candidate.attributes.GetAbnormalFlag(AbnormalFlag.INVISIBLE)?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa79400)] public static bool _Filter_HatredDesSleepingFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(candidate.attributes.GetAbnormalCombo(AbnormalCombo.SLEEPING)?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa790e0)] public static bool _Filter_HatredDesNightmareFirstThenSleeping(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(candidate.attributes.GetAbnormalCombo(AbnormalCombo.NIGHTMARE)?0:candidate.attributes.GetAbnormalCombo(AbnormalCombo.SLEEPING)?1:2);weight=-candidate.hatred;return true; }
    [Rva(0xa79740)] public static bool _Filter_HatredDesSleepingLast(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(candidate.attributes.GetAbnormalCombo(AbnormalCombo.SLEEPING)?1:0);weight=-candidate.hatred;return true; }
    [Rva(0xa79570)] public static bool _Filter_HatredDesSleepingLastExcludeImmuneSleeping(Entity candidate, Entity source, out FP weight, out FP priorWeight) { if(candidate.attributes.CheckAbnormalComboImmune(0)){weight=(FP)0;priorWeight=(FP)0;return false;}priorWeight=(FP)(candidate.attributes.GetAbnormalCombo(0)?1:0);weight=-candidate.hatred;return true; }
    [Rva(0xa78940)] public static bool _Filter_HatredDesExcludeImmuneSleeping(Entity candidate, Entity source, out FP weight) { if(candidate.attributes.CheckAbnormalComboImmune(AbnormalCombo.SLEEPING)){weight=(FP)0;return false;}weight=-candidate.hatred;return true; }
    [Rva(0xa7a210)] public static bool _Filter_HpRatioAscContainsStatusResistableBuffFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { weight=candidate.hpRatio;if(candidate.ContainsStatusResistableBuff()){priorWeight=(FP)0;return true;}priorWeight=(FP)1;return MathUtil.LT(candidate.hpRatio,(FP)1f); }
    [Rva(0xa7a380)] public static bool _Filter_HpRatioAscContainsStatusResistableBuff(Entity candidate, Entity source, out FP weight) { if(!candidate.ContainsStatusResistableBuff()){weight=(FP)0;return false;}weight=candidate.hpRatio;return MathUtil.LT(weight,(FP)1f-MathUtil.FP_LARGE_EPS); }
    [Rva(0xa78430)] public static bool _Filter_HatredDesDistFartherFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var s=source.mapPosition;var c=candidate.mapPosition;priorWeight=(FP)(-((s.y-c.y)*(s.y-c.y)+(s.x-c.x)*(s.x-c.x)));weight=-candidate.hatred;return true; }
    [Rva(0xa785b0)] public static bool _Filter_HatredDesDistNearerFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var s=source.mapPosition;var c=candidate.mapPosition;priorWeight=(FP)((s.y-c.y)*(s.y-c.y)+(s.x-c.x)*(s.x-c.x));weight=-candidate.hatred;return true; }
    [Rva(0xa7bf60)] public static bool _Filter_MassDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(-candidate.attributes.GetValueRoundToInt(AttributeType.MASS_LEVEL));weight=-candidate.hatred;return true; }
    [Rva(0xa7bc30)] public static bool _Filter_MassAsc(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)candidate.attributes.GetValueRoundToInt(AttributeType.MASS_LEVEL);weight=-candidate.hatred;return true; }
    [Rva(0xa75f10)] public static bool _Filter_CreatedTimeDes(Entity candidate, Entity source, out FP weight) { weight=-candidate.createdTime;return true; }
    [Rva(0xa75e30)] public static bool _Filter_CreatedTimeAsc(Entity candidate, Entity source, out FP weight) { weight=candidate.createdTime;return true; }
    [Rva(0xa77660)] public static bool _Filter_GridposBySmallColBigRow(Entity candidate, Entity source, out FP weight) { weight=(FP)(candidate.gridPosition.col*WEIGHT_FOR_COL-candidate.gridPosition.row);return true; }
    [Rva(0xa7ae40)] public static bool _Filter_HpRatioNotFullAscMyTokenOrMeFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var c=candidate as Character;var s=source as Character;priorWeight=(FP)(c!=null && s!=null && (c.tokenOrHostUid==s.cardUid || c.cardUid==s.cardUid)?0:1);weight=candidate.hpRatio;return MathUtil.LT(weight,(FP)1f-MathUtil.FP_LARGE_EPS); }
    [Rva(0xa76fe0)] public static bool _Filter_EpMinAscHpRatioAscFirstNotAllFull(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.hpRatio;weight=candidate.isInEpBreakRecovery?candidate.maxEp:candidate.epArray[(int)candidate.minEpType];return MathUtil.LT(priorWeight,(FP)1f) || MathUtil.LT(weight,candidate.maxEp); }
    [Rva(0xa7a760)] public static bool _Filter_HpRatioAscEpMinAscFirstNotAllFull(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.isInEpBreakRecovery?candidate.maxEp:candidate.epArray[(int)candidate.minEpType];weight=candidate.hpRatio;return MathUtil.LT(weight,(FP)1f) || MathUtil.LT(priorWeight,candidate.maxEp); }
    [Rva(0xa7a4f0)] public static bool _Filter_HpRatioAscCreatedTimeDesFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.hpRatio;weight=-candidate.createdTime;return true; }
    [Rva(0xa78280)] public static bool _Filter_HatredDesColdFirstThenNotFrozen(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(candidate.attributes.GetAbnormalFlag(AbnormalFlag.FROZEN)?2:candidate.attributes.GetAbnormalFlag(AbnormalFlag.COLD)?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa7bd70)] public static bool _Filter_MassDesSleepingFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(-candidate.attributes.GetValueRoundToInt(AttributeType.MASS_LEVEL));if(candidate.attributes.GetAbnormalCombo(AbnormalCombo.SLEEPING))priorWeight=priorWeight-(FP)WEIGHT_FOR_SLEEPING;weight=-candidate.hatred;return true; }
    [Rva(0xa7ccf0)] public static bool _Filter_TileHeightDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(-candidate.rootTile.height);weight=-candidate.hatred;return true; }
    [Rva(0xa76e90)] public static bool _Filter_EnemyFirstHatredDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)((int)candidate.side==2?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa78f50)] public static bool _Filter_HatredDesLowLandFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)((int)candidate.rootTile.heightType==0?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa78c00)] public static bool _Filter_HatredDesHighLandFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)((int)candidate.rootTile.heightType==1?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa78720)] public static bool _Filter_HatredDesEliteBossFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var enemy = candidate as Enemy; priorWeight = (FP)(enemy != null && (1 << (int)enemy.data.levelType & 6) != 0 ? 0 : 1); weight = -candidate.hatred; return true; }
    [Rva(0xa75420)] public static bool _Filter_AtkDesEliteBossFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var enemy=candidate as Enemy;priorWeight=(FP)(enemy!=null && (1<<((int)enemy.data.levelType&0x1f)&6)!=0?0:1);weight=-candidate.atk;return true; }
    [Rva(0xa76020)] public static bool _Filter_CrossOnlyWithHatredDes(Entity candidate, Entity source, out FP weight) { weight=-candidate.hatred;var c=candidate.gridPosition;var s=source.gridPosition;return c.col==s.col || c.row==s.row; }
    [Rva(0xa77470)] public static bool _Filter_FootballSearchTeammate(Entity candidate, Entity source, out FP weight, out FP priorWeight) { throw new NoImpl(0xa77470); }
    [Rva(0xa758a0)] public static bool _Filter_BlockCntNoZeroDistToSourceAsc(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)0;var s=source.mapPosition;var c=candidate.mapPosition;weight=(FP)((s.y-c.y)*(s.y-c.y)+(s.x-c.x)*(s.x-c.x));var ch=candidate as Character;return ch!=null && ch.blockCnt>0; }
    [Rva(0xa7c7b0)] public static bool _Filter_PreferNotInEpBreakAndHatredDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(candidate.isInEpBreakRecovery?1:0);weight=-candidate.hatred;return true; }
    [Rva(0xa7c660)] public static bool _Filter_PreferInEpBreakAndMinEpThenHatredDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.isInEpBreakRecovery?(FP)0:candidate.minEpRatio;weight=-candidate.hatred;return true; }
    [Rva(0xa7cba0)] public static bool _Filter_StayStillRandom(Entity candidate, Entity source, out FP weight) { weight=(FP)BattleController.randomImp.Value();return candidate.IsStayStill(); }
    [Rva(0xa77bf0)] public static bool _Filter_HatredDesBlockedByOwnerFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var enemy=candidate as Enemy;priorWeight=(FP)(enemy!=null && enemy.isInCombat && enemy.blocker==source?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa75750)] public static bool _Filter_BlockCntAscCreatedTimeDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)candidate.blockCnt;weight=-candidate.createdTime;return true; }
    [Rva(0xa780a0)] public static bool _Filter_HatredDesCharacterFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)(candidate as Character!=null?0:1);weight=-candidate.hatred;return true; }
    [Rva(0xa7b390)] public static bool _Filter_KALSIT_M3_SELECTOR(Entity candidate, Entity source, out FP weight, out FP priorWeight) { var c=candidate as Character;var s=source as Character;priorWeight=(FP)1;if(c!=null && s!=null){var bb=s.traitBlackboard;if(c.tokenOrHostUid==s.cardUid || c.cardUid==s.cardUid || bb!=null && string.Equals(bb.GetStringOrDefault("char_id",string.Empty,false),c.id))priorWeight=(FP)0;}weight=candidate.hpRatio;return MathUtil.LT(weight,(FP)1f-MathUtil.FP_LARGE_EPS); }
    [Rva(0xa7b9e0)] public static bool _Filter_MagicResistAsc(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.magicResistance;weight=-candidate.hatred;return true; }
    [Rva(0xa7bb00)] public static bool _Filter_MagicResistDes(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=-candidate.magicResistance;weight=-candidate.hatred;return true; }
    [Rva(0xa7a0f0)] public static bool _Filter_HpRatioAscContainsStatusResistableBuffFirstEvenHpFull(Entity candidate, Entity source, out FP weight, out FP priorWeight) { weight=candidate.hpRatio;priorWeight=(FP)(candidate.ContainsStatusResistableBuff()?0:1);return true; }
    [Rva(0xa79fd0)] public static bool _Filter_HpRatioAscButSpLossDesFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=-((FP)candidate.maxSp-candidate.sp);weight=candidate.hpRatio;return true; }
    [Rva(0xa75050)] public static bool _Filter_AmmoNotFullCreatedTimeDesFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { weight=-candidate.createdTime;priorWeight=(FP)1;if(candidate is Character ch && ch.skill is CastSkillWithLimitTimes sk && sk.isAffecting && sk.currentProgressSource!=null && sk.currentProgressSource.canRecoverCnt)priorWeight=(FP)0;return true; }
    [Rva(0xa76820)] public static bool _Filter_DistToExitDes(Entity candidate, Entity source, out FP weight) { if(candidate is Enemy enemy){weight=(FP)(-enemy.distToExit);return true;}weight=(FP)0;return false; }
    [Rva(0xa7c510)] public static bool _Filter_PathDistToSourceAsc(Entity candidate, Entity source, out FP weight) { int d=0;Map.instance.TryCalculatePathFindingDistance(MotionMode.WALK,source.gridPosition,candidate.gridPosition,out d,PathCostProfile.None);weight=(FP)d;return true; }
    [Rva(0xa76a60)] public static bool _Filter_DistToSourceAscLowLandFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=(FP)((int)candidate.rootTile.heightType==0?0:1);var s=source.mapPosition;var c=candidate.mapPosition;weight=(FP)((s.y-c.y)*(s.y-c.y)+(s.x-c.x)*(s.x-c.x));return true; }
    [Rva(0xa7ca30)] public static bool _Filter_SpRatioDesCreatedTimeDesMaxSpNonZeroFirst(Entity candidate, Entity source, out FP weight, out FP priorWeight) { priorWeight=candidate.maxSp<1?(FP)1:-candidate.spRatio;weight=-candidate.createdTime;return true; }
    [Rva(0xa718a0)] public static ReusableList<Entity> CollectLocatedCharacterLinkedWithTarget_DISPOSE(Entity mainTarget, Entity source, Func<Entity, bool> validator, int maxNum, FilterType type) { var result=BattleController.AllocateEntityList_DISPOSE();if(mainTarget==null || !validator(mainTarget))return result;
using(var open=BattleController.AllocateEntityList_DISPOSE())using(var seen=BattleController.AllocateEntityList_DISPOSE()){open.Add(mainTarget);
while(CollectionExtensions.SafeCount(open)>0){var at=DotNetExtensionMethods.Pop(open).gridPosition;foreach(var way in GridPosition.GRID_EIGHT_WAYS){var p=at+way;if(!Map.instance.CheckTileValid(p.row,p.col,MapLayer.DEFAULT))continue;var tile=Map.instance.GetTile(p.row,p.col);if(tile==null)continue;var c=tile.GetCharacter();if(c==null || seen.Contains(c) || !validator(c))continue;open.Add(c);result.Add(c);seen.Add(c);}}
Filter(result,source,maxNum,type);}return result; }
    static FilterUtil() { } // .cctor 0xa7d310: static data is imported from original memory

    public delegate bool FilterFunc(Entity candidate, Entity source, out FP weight);

    public delegate bool FilterFuncWithPriorWeight(Entity candidate, Entity source, out FP weight, out FP priorWeight);

    public delegate bool FilterFuncWithVolumne(Entity candidate, Entity source, out FP weight, out int volume);

    public delegate bool FilterFuncWithTile(Tile tile, out FP weight);

    public delegate bool FilterFuncWithTileWithPriorWeight(Tile tile, out FP weight, out FP priorWeight);

    public enum FilterType
    {
        ALL = 0,
        DIST_TO_EXIT_ASC = 1,
        HP_RATIO_ASC = 2,
        HP_RATIO_NOT_FULL_ASC = 3,
        HATRED_DES = 4,
        HP_RATIO_NOT_FULL = 5,
        HATRED_DES_FLY_FIRST = 6,
        HATRED_DES_RANGED_FIRST = 7,
        DEF_DES = 8,
        DEF_ASC = 9,
        DIST_TO_SOURCE_DES = 10,
        DIST_TO_SOURCE_ASC = 11,
        NOT_STUNNED_HATRED_DES = 12,
        DIRECTIONAL_DIST_TO_SOURCE_ASC = 13,
        RANDOM = 14,
        HP_DES = 15,
        HP_ASC = 16,
        ATK_DES = 17,
        ATK_ASC = 18,
        MAX_HP_DES = 19,
        MAX_HP_ASC = 20,
        HAAK_ONLY_FORWARD_FIRST_MANHATTAN_ASC = 21,
        HATRED_DES_UNBLOCKED_FIRST = 22,
        HP_NOT_FULL_RANDOM = 23,
        HATRED_DES_INVISIBLE_FIRST = 24,
        HATRED_DES_DIST_FARTHER_FIRST = 25,
        HATRED_DES_DIST_NEARER_FIRST = 26,
        MASS_DES = 27,
        MASS_ASC = 28,
        HATRED_DES_SLEEPING_FIRST = 29,
        HP_RATIO_ASC_CONTAINS_STATUS_RESISTABLE_BUFF_FIRST = 30,
        HATRED_DES_IMMUNE_SLEEPING_EXCLUDE = 31,
        EP_DES = 32,
        HATRED_DES_BLOCKED_FIRST = 33,
        CREATED_TIME_DES = 34,
        CREATED_TIME_ASC = 35,
        HP_RATIO_NOT_FULL_ASC_MY_TOKEN_OR_ME_FIRST = 36,
        EP_MIN_ASC_HP_RATIO_ASC_FIRST_NOT_ALL_FULL = 37,
        HP_RATIO_ASC_EP_MIN_ASC_FIRST_NOT_ALL_FULL = 38,
        HP_RATIO_ASC_CREATED_TIME_DES_FIRST = 39,
        HATRED_DES_COLD_FIRST_THEN_NOT_FROZEN = 40,
        GRIDPOS_BY_SMALL_COL_BIG_ROW = 41,
        BLOCK_COUNT_DES = 42,
        HP_RATIO_ASC_CONTAINS_STATUS_RESISTABLE_BUFF = 43,
        MASS_DES_SLEEPING_FIRST = 44,
        HP_RATIO_DES = 45,
        HATRED_ASC = 46,
        LOWLAND_FIRST_CREATED_TIME_DES = 47,
        TILE_HEIGHT_DES = 48,
        ONLY_LEVITATED_HATRED_DES = 49,
        ENEMY_FIRST_HATRED_DES = 50,
        HATRED_DES_LOWLAND_FIRST = 51,
        HATRED_DES_HIGHLAND_FIRST = 52,
        HATRED_DES_ELITE_BOSS_FIRST = 53,
        CROSS_ONLY_WITH_HATRED_DES = 54,
        FOOTBALL_SEARCH_TEAMMATE = 55,
        BLOCK_CNT_NO_ZERO_DIST_TO_SOURCE_ASC = 56,
        PREFER_NOT_IN_EP_BREAK_AND_HATRED_DES = 57,
        STAY_STILL_RANDOM = 58,
        HATRED_DES_BLOCKED_BY_OWNER_FIRST = 59,
        EP_WATER_DES = 60,
        BLOCK_COUNT_ASC_CREATED_TIME_DES_FIRST = 61,
        HATRED_DES_CHARACTER_FIRST = 62,
        HP_RATIO_ASC_CONTAINS_STATUS_RESISTABLE_BUFF_FIRST_EVEN_HP_FULL = 63,
        KALSIT_M3_SELECTOR = 64,
        HP_RATIO_ASC_BUT_SP_LOSS_DES_FIRST = 65,
        AMMO_NOT_FULL_ASC_CREATED_TIME_DES_FIRST = 66,
        MAGIC_RESIST_ASC = 67,
        MAGIC_RESIST_DES = 68,
        PREFER_IN_EP_BREAK_AND_MIN_EP_THEN_HATRED_DES = 69,
        DIST_TO_EXIT_DES = 70,
        FILTER_CHAR_BUILDABLE_TYPE_MELEE_FIRST_HATRED_DES = 71,
        HATRED_DES_SLEEPING_LAST = 72,
        HATRED_DES_SLEEPING_LAST_EXCLUDE_SLEEP_IMMUNE = 73,
        HP_RATIO_ASC_HATRED_DES = 74,
        HP_RATIO_NOT_FULL_ASC_FLY_FIRST = 75,
        PATH_DIST_TO_SOURCE_ASC = 76,
        DIST_TO_SOURCE_ASC_LOWLAND_FIRST = 77,
        HP_RATIO_ASC_DIST_TO_SOURCE_ASC_FIRST = 78,
        MAGIC_RESIST_ASC_DIST_TO_SOURCE_ASC_FIRST = 79,
        ATK_DES_ELITE_BOSS_FIRST = 80,
        SP_RATIO_DES_CREATED_TIME_DES_MAX_SP_NON_ZERO_FIRST = 81,
        HATRED_DES_NIGHTMARE_FIRST_THEN_SLEEPING = 82,
    }

    public partial struct WeightedTarget<T> : IComparable<WeightedTarget<T>> where T : class, IComparable<T>
    {
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(WeightedTarget<T>));
        public static FP s_curSmallEnoughGap;
        public static int s_bigEnoughGap;
        public FP weight;
        public FP priorWeight;
        public T target;
        public int volume;

        public WeightedTarget(FP weight, T target) : this() { this=new WeightedTarget<T>(weight,target,0); }
        public WeightedTarget(FP weight, FP priorWeight, T target) : this() { this=new WeightedTarget<T>(weight,priorWeight,target,0); }
        public WeightedTarget(FP weight, T target, int volume) : this() { this.weight=weight;this.target=target;this.volume=volume;this.priorWeight=FP.Zero; }
        public WeightedTarget(FP weight, FP priorWeight, T target, int volume) : this() { this.weight=weight;this.target=target;this.volume=volume;this.priorWeight=priorWeight; }
        public int CompareTo(WeightedTarget<T> another) { int first=priorWeight.CompareTo(another.priorWeight);if(first!=0)return first;FP a=weight,b=another.weight,absA=TSMath.Abs(a),absB=TSMath.Abs(b),big=(FP)s_bigEnoughGap;if(absA>big&&absB>big){var fa=TSMath.Floor(a);var fb=TSMath.Floor(b);if(MathUtil.Equals(fa,fb)){a=TSMath.Floor((a-fa)/s_curSmallEnoughGap);b=TSMath.Floor((b-fb)/s_curSmallEnoughGap);}else{a=fa;b=fb;}}else if(absA<big&&absB<big){a=TSMath.Floor(a/s_curSmallEnoughGap);b=TSMath.Floor(b/s_curSmallEnoughGap);}return MathUtil.Equals(a,b)?target.CompareTo(another.target):a.CompareTo(b); }
        static WeightedTarget() { } // .cctor 0x0: static data is imported from original memory
    }
}
