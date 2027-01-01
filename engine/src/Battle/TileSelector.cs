using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TileSelector : RangeSelector
{
    public const float MAX_SURROUND_DISTANCE = 1.5f;
    public Options _options;
    public FilterType _filterType;
    public bool _limitTargetNum;
    public int _maxNum;
    public string[] _tileOrTokenIdListPreferred;
    public TileSortType _tileSortType;
    public SideType _targetSide;
    public MotionMask _targetMotion;
    public EntityCategory _targetCategory;
    public bool _needProfessionMask;
    public ProfessionCategory _professionMask;
    public bool _checkUnitType;
    public UnitTypeMask _unitTypeMask;
    public bool _excludeAllCharacter;
    public bool _randomBeforeShrink;
    public int _fixedDistance;
    public string _blackboardKey;
    public string _chrBuffKey;
    public string _enemyBuffKey;
    public int _distValue;
    public CompareType _distCompareType;
    public string[] _enemyKeys;
    public string _filterBlackboardKey;
    public string[] _blackboardKeys;
    public bool _excludeCamouflagCharacter;
    public bool _alwaysSort;
    public bool _alwaysRandomInTheEnd;
    public bool _ignoreBlackList;
    public FilterType[] _extraFilterTypeList;
    public bool _ignoreHitRange;
    public bool _checkTileHitRange;
    public bool _excludeOwnerRootTile;
    public BuildCondition.BuildConditionCheckParams _ownerRespawnSelfBuildCheckParams;
    public bool _ownerRespawnSelfIgnoreAdvancedBuildableMask;
    public int m_maxTileNum;
    public SideType m_sideType;
    public List<Tile> m_reusableTileList;
    public FilterUtil.FilterFuncWithTile m_cachedCheckHatredEnemyOnTile;
    public FilterUtil.FilterFuncWithTile m_cachedCheckHatredEntityOnTile;
    public FilterUtil.FilterFuncWithTile m_cachedFilterCharOnTileHatredDes;
    public FilterUtil.FilterFuncWithTileWithPriorWeight m_cachedCheckMostCrowedThenHatredCharacterOnTile;
    public FilterUtil.FilterFuncWithTileWithPriorWeight m_cachedCheckLeastCrowedThenHatredCharacterOnTile;

    public bool limitTargetNum
    {
        [Rva(0xaae800)] get { return _limitTargetNum; }
    }
    public bool needProfessionMask
    {
        [Rva(0xaae920)] get { return _needProfessionMask; }
    }
    public bool needCheckUnitType
    {
        [Rva(0xaae8c0)] get { return _checkUnitType; }
    }
    public bool isCertainTileKeyListPreferred
    {
        [Rva(0xaae4b0)] get { throw new NoImpl(0xaae4b0); }
    }
    public bool isFixedDistInFrontLineFallbackFarthest
    {
        [Rva(0xaae6b0)] get { throw new NoImpl(0xaae6b0); }
    }
    public bool isAct37SideEquip
    {
        [Rva(0xaae450)] get { throw new NoImpl(0xaae450); }
    }
    public bool isEnemyWithBuff
    {
        [Rva(0xaae530)] get { throw new NoImpl(0xaae530); }
    }
    public bool isFilterDistRandom
    {
        [Rva(0xaae5f0)] get { throw new NoImpl(0xaae5f0); }
    }
    public bool isEnemyWithCertainKey
    {
        [Rva(0xaae590)] get { throw new NoImpl(0xaae590); }
    }
    public bool isFilterTileBlackboardKey
    {
        [Rva(0xaae650)] get { throw new NoImpl(0xaae650); }
    }
    public bool isOwnerRespawnSelfBuildable
    {
        [Rva(0xaae710)] get { throw new NoImpl(0xaae710); }
    }
    public virtual FilterType filterType
    {
        [Rva(0xaae390)] get { return _filterType; }
    }
    public int maxTileNum
    {
        [Rva(0xaae860)] get { return m_maxTileNum; }
        [Rva(0xaaeb70)] set { m_maxTileNum = value; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xaae9f0)] get { return _targetCategory; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xaaea50)] get { return _targetMotion; }
    }
    public override SideType targetSide
    {
        [Rva(0xaaeab0)] get { return _targetSide; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xaae3f0)] get { return false; }
    }
    public override ProfessionCategory professionMask
    {
        [Rva(0xaae980)] get { return _needProfessionMask?_professionMask:0; }
    }
    public override bool checkUnitType
    {
        [Rva(0xaae330)] get { return _checkUnitType; }
    }
    public override UnitTypeMask unitTypeMask
    {
        [Rva(0xaaeb10)] get { return _unitTypeMask; }
    }
    [Rva(0xaa1fd0)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator);m_maxTileNum=_limitTargetNum?_maxNum:256;if(ability.blackboard!=null)m_maxTileNum=ability.blackboard.GetIntOrDefault("max_cnt",m_maxTileNum,false); }
    [Rva(0xaa20f0)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);if(blackboard!=null)m_maxTileNum=blackboard.GetIntOrDefault("max_cnt",m_maxTileNum,false); }
    [Rva(0xaa1f10)] public override void OnPostFilter(List<Entity> candidates) { FilterUtil.Filter(candidates,owner,128,(FilterUtil.FilterType)4); }
    [Rva(0xaa1a90)] public override void OnPostFilter(List<Tile> candidates) { if(_ignoreBlackList)for(int i=candidates.Count-1;i>=0;i--)if(Array.IndexOf(SharedConsts.SPAWN_ON_TILE_BLACKLIST,candidates[i].tileKey)>=0)candidates.RemoveAt(i);if(_excludeOwnerRootTile)_ExcludeOwnerRootTile(ref candidates);_DoFilter(candidates,filterType);if(_extraFilterTypeList!=null)foreach(var mode in _extraFilterTypeList)_DoFilter(candidates,mode);if(_alwaysSort)_SortTiles(candidates);if(m_maxTileNum<candidates.Count){if(!_alwaysSort && _alwaysRandomInTheEnd)_StableRandomShuffle(candidates);candidates.RemoveRange(m_maxTileNum,candidates.Count-m_maxTileNum);} }
    [Rva(0xaa2db0)] public override bool ValidateTile(Tile tile) { if(owner!=null && !_ignoreHitRange && !owner.IsTargetInHitRange(new Entity.HitRangeOption{pos=owner.gridPosition,sourceEntity=owner,targetTile=tile}))return false;return _options.Verify(tile); }
    [Rva(0xaa4560)] public virtual void _DoFilter(List<Tile> candidates, FilterType tileFilterType) {
        switch (tileFilterType)
        {
            case FilterType.ONLY_CHARACTER:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (!_CheckCharacter(candidates[i].GetCharacter())) candidates.RemoveAt(i);
                return;
            }
            case FilterType.EXCEPT_CHARACTER:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (_CheckCharacter(candidates[i].GetCharacter())) candidates.RemoveAt(i);
                return;
            }
            case FilterType.BETTER_CHARACTER:
            {
                BattleController.randomImp.Shuffle(candidates);
                int count = 0;
                for (int i = 0; i < candidates.Count; ++i)
                    if (_CheckCharacter(candidates[i].GetCharacter())) Misc.Swap(candidates, count++, i);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.ONLY_ENEMY:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (!CheckEnemies(candidates[i].GetEnemies())) candidates.RemoveAt(i);
                return;
            }
            case FilterType.EXCEPT_ENEMY:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (CheckEnemies(candidates[i].GetEnemies())) candidates.RemoveAt(i);
                return;
            }
            case FilterType.BETTER_ENEMY:
            {
                BattleController.randomImp.Shuffle(candidates);
                int count = 0;
                for (int i = 0; i < candidates.Count; ++i)
                    if (CheckEnemies(candidates[i].GetEnemies())) Misc.Swap(candidates, count++, i);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.BETTER_ENEMY_WITH_COLLIDER:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i] != null && candidates[i].GetCharacter() != null) candidates.RemoveAt(i);
                int limit = MathUtil.Min(candidates.Count, m_maxTileNum);
                int count = 0;
                for (int i = 0; i < CollectionExtensions.SafeCount(candidates); ++i)
                {
                    if (CheckEnemies(candidates[i].GetEnemies())) Misc.Swap(candidates, count++, i);
                }
                m_cachedCheckHatredEnemyOnTile ??= new FilterUtil.FilterFuncWithTile(_CheckHatredEnemyOnTile);
                count = FilterUtil.FilterTileWithinSliceInplace(ref candidates, 0, count, m_cachedCheckHatredEnemyOnTile);
                if (count < limit)
                {
                    using var targets = DoFindTargets_DISPOSE(owner.mapPosition);
                    for (int i = 0; i < CollectionExtensions.SafeCount(targets) && count < limit; ++i)
                    {
                        var nearest = _GetNearestTile(targets[i], candidates);
                        if (nearest == null) continue;
                        int index = candidates.IndexOf(nearest);
                        if (index >= count) Misc.Swap(candidates, count++, index);
                    }
                }
                if (count < limit) BattleController.randomImp.AdvancedShuffle(candidates, limit - count, candidates.Count, count);
                CollectionExtensions.Shrink(candidates, limit);
                return;
            }
            case FilterType.ONLY_CERTAIN_TILE_KEY:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (_excludeAllCharacter ? candidates[i].GetCharacter() != null : _CheckCharacter(candidates[i].GetCharacter())) candidates.RemoveAt(i);
                BattleController.randomImp.Shuffle(candidates);
                int limit = MathUtil.Min(candidates.Count, m_maxTileNum);
                int count = 0;
                if (_randomBeforeShrink)
                {
                    for (int i = candidates.Count - 1; i >= 0; --i)
                        if (CollectionExtensions.ContainsItem(_tileOrTokenIdListPreferred, candidates[i].tileKey)) ++count;
                        else candidates.RemoveAt(i);
                    BattleController.randomImp.Shuffle(candidates);
                    count = MathUtil.Min(limit, count);
                }
                else
                {
                    foreach (string key in _tileOrTokenIdListPreferred)
                    {
                        for (int i = 0; i < candidates.Count; ++i)
                        {
                            var tile = candidates[i];
                            if (string.Equals(tile.tileKey, key) || (tile.GetCharacter() && string.Equals(tile.GetCharacter().id, key)))
                            {
                                Misc.Swap(candidates, count++, i);
                                if (count >= limit) break;
                            }
                        }
                        if (count >= limit) break;
                    }
                    _SortTiles(candidates);
                }
                CollectionExtensions.Shrink(candidates, count);
                return;
            }
            case FilterType.SURROUND_OWNER_RALLY_POINT:
            {
                var centers = new List<Tile>();
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var rally = candidates[i].GetCharacter() as RallyPoint;
                    if (rally != null && _CheckCharacter(rally) && rally.FetchHost().Equals(owner)) centers.Add(candidates[i]);
                }
                var around = new List<Tile>();
                foreach (var tile in centers) _CollectSurroundTile(tile, candidates, around, MAX_SURROUND_DISTANCE);
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (!around.Contains(candidates[i])) candidates.RemoveAt(i);
                BattleController.randomImp.Shuffle(candidates);
                int limit = MathUtil.Min(candidates.Count, m_maxTileNum);
                CollectionExtensions.Shrink(candidates, limit);
                return;
            }
            case FilterType.HATRED_ENTITY_WITH_COLLIDER_FALLBACK_OWNER:
            {
                int limit = MathUtil.Min(candidates.Count, m_maxTileNum);
                int count = 0;
                for (int i = 0; i < CollectionExtensions.SafeCount(candidates); ++i)
                {
                    using var entities = candidates[i].GetEntities_DISPOSE();
                    if (_CheckEntities(entities)) Misc.Swap(candidates, count++, i);
                }
                m_cachedCheckHatredEntityOnTile ??= new FilterUtil.FilterFuncWithTile(_CheckHatredEntityOnTile);
                count = FilterUtil.FilterTileWithinSliceInplace(ref candidates, 0, count, m_cachedCheckHatredEntityOnTile);
                if (count < limit)
                {
                    using var targets = DoFindTargets_DISPOSE(owner.mapPosition);
                    if (CollectionExtensions.SafeCount(targets) == 0)
                {
                    candidates.Clear();
                    candidates.Add(owner.rootTile);
                }
                else
                    for (int i = 0; i < CollectionExtensions.SafeCount(targets) && count < limit; ++i)
                    {
                        var nearest = _GetNearestTile(targets[i], candidates);
                        if (nearest == null) continue;
                        int index = candidates.IndexOf(nearest);
                        if (index >= count) Misc.Swap(candidates, count++, index);
                    }
                }
                CollectionExtensions.Shrink(candidates, limit);
                return;
            }
            case FilterType.NEARL2_SKILL_3:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i].GetCharacter() != null) candidates.RemoveAt(i);
                int limit = MathUtil.Min(candidates.Count, m_maxTileNum);
                int count = 0;
                for (int i = 0; i < CollectionExtensions.SafeCount(candidates); ++i)
                {
                    using var entities = candidates[i].GetEntities_DISPOSE();
                    if (_CheckEntities(entities)) Misc.Swap(candidates, count++, i);
                }
                m_cachedCheckHatredEntityOnTile ??= new FilterUtil.FilterFuncWithTile(_CheckHatredEntityOnTile);
                count = FilterUtil.FilterTileWithinSliceInplace(ref candidates, 0, count, m_cachedCheckHatredEntityOnTile);
                if (count < limit)
                {
                    var adjacent = new Tile[4];
                    int direction = (int)owner.direction;
                    if ((uint)direction < 4)
                    {
                        foreach (var tile in candidates)
                        {
                            var delta = tile.gridPosition - owner.gridPosition;
                            int axis = (delta.row, delta.col) switch
                            {
                                (1, 0) => 0, (0, 1) => 1, (-1, 0) => 2, (0, -1) => 3, _ => -1
                            };
                            if (axis >= 0)
                            {
                                int index = ((axis - direction + 4) % 4) switch { 0 => 0, 1 => 3, 2 => 1, _ => 2 };
                                adjacent[index] = tile;
                            }
                        }
                    }
                    CollectionExtensions.Shrink(candidates, count);
                    foreach (var tile in adjacent)
                        if (tile != null && !candidates.Contains(tile)) candidates.Add(tile);
                }
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.DIST_DES_IN_FRONT_LINE:
            {
                var comparison = new __c__DisplayClass92_0();
                var character = owner as Character;
                if (character == null || (int)character.direction == 4) return;
                comparison.characterPos = character.mapPosition;
                var direction = character.direction;
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    if (!MathUtil.IsZero(candidates[i].mapPosition - comparison.characterPos) &&
                        MapUtil.ParseDirectionStrict(candidates[i].mapPosition - comparison.characterPos) != direction)
                        candidates.RemoveAt(i);
                }
                CollectionExtensions.StableBubbleSort(candidates, new Comparison<Tile>(comparison.__DoFilter_b__0), -1);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.TILE_PROJECTILE_TRAP_VALID_AND_NO_CHARACTER:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i].ContainsInfoMask(TileInfoMask.PROJECTILE_TRAP_VALID) || candidates[i].GetCharacter() != null) candidates.RemoveAt(i);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.ENEMY_MINIMA_S2:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var character = candidates[i].GetCharacter();
                    if (!_CheckCharacter(character) || (character != null && character.isCamouflage &&
                        (character.side & BattleUtil.ConvertSideType(owner.side, SideType.ENEMY)) == character.side))
                        candidates.RemoveAt(i);
                }
                m_cachedCheckMostCrowedThenHatredCharacterOnTile ??= new FilterUtil.FilterFuncWithTileWithPriorWeight(_CheckMostCrowedThenHatredCharacterOnTile);
                if (FilterUtil.FilterTileWithinSliceInplace(ref candidates, 0, candidates.Count, m_cachedCheckMostCrowedThenHatredCharacterOnTile) == 0)
                    candidates.Add(owner.rootTile);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.ENEMY_MINIMA_S3:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var character = candidates[i].GetCharacter();
                    if (!_CheckCharacter(character) || (character != null && character.isCamouflage &&
                        (character.side & BattleUtil.ConvertSideType(owner.side, SideType.ENEMY)) == character.side))
                        candidates.RemoveAt(i);
                }
                m_cachedCheckLeastCrowedThenHatredCharacterOnTile ??= new FilterUtil.FilterFuncWithTileWithPriorWeight(_CheckLeastCrowedThenHatredCharacterOnTile);
                if (FilterUtil.FilterTileWithinSliceInplace(ref candidates, 0, candidates.Count, m_cachedCheckLeastCrowedThenHatredCharacterOnTile) == 0)
                    candidates.Add(owner.rootTile);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.NO_CHARACTER_AND_ENEMY:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i].GetCharacter() != null || CheckEnemies(candidates[i].GetEnemies())) candidates.RemoveAt(i);
                return;
            }
            case FilterType.DUSK_EQUIP_003:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i].GetCharacter() != null) candidates.RemoveAt(i);
                int limit = MathUtil.Min(candidates.Count, m_maxTileNum);
                var source = ability as AbilityStandard;
                if (source == null)
                {
                    DLog.LogError("DUSK_EQUIP_003 need a Ability");
                    return;
                }
                var center = GridPosition.FromVectorPosition(source.inputTarget.Key);
                Tile preferred = null;
                int count = 0;
                for (int i = 0; i < CollectionExtensions.SafeCount(candidates); ++i)
                {
                    if (candidates[i].gridPosition.Equals(center)) preferred = candidates[i];
                    using var entities = candidates[i].GetEntities_DISPOSE();
                    if (_CheckEntities(entities)) Misc.Swap(candidates, count++, i);
                }
                m_cachedCheckHatredEntityOnTile ??= new FilterUtil.FilterFuncWithTile(_CheckHatredEntityOnTile);
                count = FilterUtil.FilterTileWithinSliceInplace(ref candidates, 0, count, m_cachedCheckHatredEntityOnTile);
                if (count < limit)
                {
                    var adjacent = new Tile[4];
                    int direction = (int)owner.direction;
                    if ((uint)direction < 4)
                    {
                        foreach (var tile in candidates)
                        {
                            var delta = tile.gridPosition - center;
                            int axis = (delta.row, delta.col) switch
                            {
                                (1, 0) => 0, (0, 1) => 1, (-1, 0) => 2, (0, -1) => 3, _ => -1
                            };
                            if (axis >= 0)
                            {
                                int index = ((axis - direction + 4) % 4) switch { 0 => 0, 1 => 3, 2 => 1, _ => 2 };
                                adjacent[index] = tile;
                            }
                        }
                    }
                    CollectionExtensions.Shrink(candidates, count);
                    foreach (var tile in adjacent)
                        if (tile != null && !candidates.Contains(tile)) candidates.Add(tile);
                }
                if (preferred != null)
                {
                    if (!candidates.Contains(preferred)) candidates.Insert(0, preferred);
                    else
                        for (int i = 0; i < CollectionExtensions.SafeCount(candidates); ++i)
                            if (candidates[i].Equals(preferred)) { Misc.Swap(candidates, 0, i); break; }
                }
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.FIXED_DIST_IN_FRONT_LINE_FALLBACK_FARTHEST:
            {
                var comparison = new __c__DisplayClass92_1();
                var character = owner as Character;
                if (character == null || (int)character.direction == 4) return;
                comparison.characterPos = character.mapPosition;
                var direction = character.direction;
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    if (!MathUtil.IsZero(candidates[i].mapPosition - comparison.characterPos) &&
                        MapUtil.ParseDirectionStrict(candidates[i].mapPosition - comparison.characterPos) != direction)
                        candidates.RemoveAt(i);
                }
                CollectionExtensions.StableBubbleSort(candidates, new Comparison<Tile>(comparison.__DoFilter_b__1), -1);
                if (_fixedDistance + 1 < candidates.Count) candidates.RemoveRange(0, candidates.Count - _fixedDistance - 1);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.NEAREST_TO_TRACETARGET:
            {
                var comparison = new __c__DisplayClass92_2 { enemy = owner as Enemy };
                if (comparison.enemy == null || candidates.Count == 0) return;
                comparison.target = comparison.enemy.traceTarget;
                if (comparison.target == null || candidates.Count == 0) return;
                LegacySortUtil.LegacySort(candidates, new Comparison<Tile>(comparison.__DoFilter_b__2));
                var group = new List<Tile> { candidates[0] };
                int start = 0;
                for (int i = 1; i < candidates.Count; ++i)
                {
                    if (!MathUtil.Equals((group[0].mapPosition - comparison.target.mapPosition).sqrMagnitude,
                                         (candidates[i].mapPosition - comparison.target.mapPosition).sqrMagnitude))
                    {
                        comparison.__9__3 ??= new Comparison<Tile>(comparison.__DoFilter_b__3);
                        LegacySortUtil.LegacySort(group, comparison.__9__3);
                        for (int j = group.Count - 1; j >= 0; --j) candidates.RemoveAt(start);
                        for (int j = group.Count - 1; j >= 0; --j) candidates.Insert(start, group[j]);
                        start += group.Count;
                        group.Clear();
                    }
                    group.Add(candidates[i]);
                }
                return;
            }
            case FilterType.BETTER_ENEMY_REACHABLE:
            {
                var enemy = owner as Enemy;
                if (enemy == null || candidates.Count == 0) return;
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var tile = candidates[i];
                    if (tile.isStartPosTile || tile.isEndPosTile || tile == enemy.rootTile || !tile.IsPassable(enemy.changeableMotionMode))
                        candidates.Remove(tile);
                }
                return;
            }
            case FilterType.EXCEPT_BUILD_RANDOM:
            {
                if (candidates.Count == 0) return;
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i].GetCharacter() != null) candidates.Remove(candidates[i]);
                BattleController.randomImp.Shuffle(candidates, candidates.Count);
                return;
            }
            case FilterType.MLYSS_WTRMAN_SUMMON:
            {
                var adjacent = new Tile[4];
                int direction = (int)owner.direction;
                if ((uint)direction < 4)
                {
                    foreach (var tile in candidates)
                    {
                        var delta = tile.gridPosition - owner.gridPosition;
                        int axis = (delta.row, delta.col) switch
                        {
                            (1, 0) => 0, (0, 1) => 1, (-1, 0) => 2, (0, -1) => 3, _ => -1
                        };
                        if (axis >= 0)
                        {
                            int index = ((axis - direction + 4) % 4) switch { 0 => 0, 1 => 3, 2 => 1, _ => 2 };
                            adjacent[index] = tile;
                        }
                    }
                }
                candidates.Clear();
                foreach (var tile in adjacent)
                {
                    if (tile == null) continue;
                    var character = tile.GetCharacter();
                    if (character == null || string.Equals(character.id, owner.id)) candidates.Add(tile);
                }
                __c.__9__92_4 ??= new Comparison<Tile>(__c.__9.__DoFilter_b__92_4);
                CollectionExtensions.StableBubbleSort(candidates, __c.__9__92_4, -1);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.RANDOM:
            {
                if (candidates.Count == 0) return;
                BattleController.randomImp.Shuffle(candidates, candidates.Count);
                return;
            }
            case FilterType.HATRED_CHARACTER:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (!_CheckCharacter(candidates[i].GetCharacter())) candidates.RemoveAt(i);
                if (candidates.Count == 0) return;
                m_cachedFilterCharOnTileHatredDes ??= new FilterUtil.FilterFuncWithTile(_FilterCharOnTileHatredDes);
                FilterUtil.FilterTileWithinSliceInplace(ref candidates, 0, candidates.Count, m_cachedFilterCharOnTileHatredDes);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.SANDBOX_ANIMAL_REACHABLE:
            {
                var manager = BattleController.instance.GetEnvSystemManager<Sandbox.SandboxCatchedAnimalManager>();
                if (manager == null) return;
                int room = manager.GetCatchedAnimalRoomId(owner.rootTile);
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var tile = candidates[i];
                    int id = manager.GetCatchedAnimalRoomId(tile);
                    if (id < 0 || (id != room && room > 0) || !manager.CheckAnimalRelatedTileReachable(owner.rootTile, tile))
                        candidates.RemoveAt(i);
                }
                BattleController.randomImp.Shuffle(candidates, candidates.Count);
                return;
            }
            case FilterType.HATRED_CHARACTER_BLOCKED_FIRST:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (!_CheckCharacter(candidates[i].GetCharacter())) candidates.RemoveAt(i);
                if (candidates.Count == 0) return;
                m_cachedFilterCharOnTileHatredDes ??= new FilterUtil.FilterFuncWithTile(_FilterCharOnTileHatredDes);
                FilterUtil.FilterTileWithinSliceInplace(ref candidates, 0, candidates.Count, m_cachedFilterCharOnTileHatredDes);
                var enemy = owner as Enemy;
                if (enemy != null && enemy.blocker != null && candidates.Contains(enemy.blocker.rootTile))
                    Misc.Swap(candidates, 0, candidates.IndexOf(enemy.blocker.rootTile));
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.NO_CHARACTER_AND_NEAREST:
            {
                if ((owner as Character) == null) return;
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i].GetCharacter() != null) candidates.RemoveAt(i);
                _SortTiles(candidates);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.ULPIA_SKILL_3:
            {
                var character = owner as Character;
                if (character == null || candidates.Count == 0) { candidates.Clear(); return; }
                if (character.isInCombat) candidates[0] = character.rootTile;
                else
                {
                    _SortTiles_DistToOwnerDesStable(candidates);
                    for (int i = candidates.Count - 1; i >= 0; --i)
                    {
                        using var entities = candidates[i].GetEntities_DISPOSE();
                        if (!_CheckEntities(entities)) continue;
                        Misc.Swap(candidates, i, 0);
                        break;
                    }
                }
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.DIST_DES_FRONT_FIRST:
            {
                var character = owner as Character;
                if (character == null || (int)character.direction == 4) return;
                CollectionExtensions.StableBubbleSort(candidates, new Comparison<Tile>(__SortTiles_DistDesFrontFirst_b__118_0), -1);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.SANDBOX_ANIMAL_REACHABLE_SPECIAL:
            {
                var manager = BattleController.instance.GetEnvSystemManager<Sandbox.SandboxCatchedAnimalManager>();
                if (manager == null) return;
                var trap = owner.rootTile.GetCharacter();
                if (trap == null)
                {
                    DLog.LogError("[SandboxCatchedAnimalManager] trap is null");
                    return;
                }
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (trap.rootTile != candidates[i]) candidates.RemoveAt(i);
                BattleController.randomImp.Shuffle(candidates, candidates.Count);
                return;
            }
            case FilterType.SANDBOX_EXCEPT_HIDE_AREA:
            {
                var mode = BattleController.instance.sandboxGameMode;
                if (mode == null) return;
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var tile = candidates[i];
                    if (!mode.CheckTileValid(tile.row, tile.col) || tile.isEndPosTile || tile.isStartPosTile) candidates.RemoveAt(i);
                }
                BattleController.randomImp.Shuffle(candidates, candidates.Count);
                return;
            }
            case FilterType.ACT37SIDE_EQUIP:
            {
                if (string.IsNullOrEmpty(_blackboardKey)) return;
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var tile = candidates[i];
                    if ((tile.isLowland && !tile.IsPassable(MotionMode.WALK)) ||
                        (tile.isHighland && tile.buildableType == 0) ||
                        (tile.blackboard.TryGetInt(_blackboardKey, out int value) && value > 0))
                    {
                        candidates.RemoveAt(i);
                        continue;
                    }
                    var character = tile.GetCharacter();
                    if (character != null && (!BattleUtil.CheckProfessionMask((ProfessionCategory)0x27f, character.data.profession, false) ||
                                              character.ContainsBuff(_chrBuffKey))) candidates.RemoveAt(i);
                }
                return;
            }
            case FilterType.ENEMY_WITH_BUFF:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    bool found = false;
                    foreach (var ptr in candidates[i].GetEnemies())
                        if (ptr.isValid && ptr.Lock().ContainsBuff(_enemyBuffKey)) found = true;
                    if (!found) candidates.RemoveAt(i);
                }
                return;
            }
            case FilterType.EXCLUDE_OWNER_ROOTTILE:
            {
                _ExcludeOwnerRootTile(ref candidates);
                return;
            }
            case FilterType.FILTER_DIST_RANDOM:
            {
                _FilterDistRandom(candidates);
                return;
            }
            case FilterType.ANGEL2_S3:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i].GetCharacter() != null) candidates.RemoveAt(i);
                if ((owner as Character)?.sharedData.extraDatas is not Vector2 position) return;
                var world = Map.instance.MapToWorldPosition(position);
                if (!Map.instance.TryGetGridPosByWorldPosition(world, out var center)) return;
                var adjacent = new Tile[5];
                int direction = (int)owner.direction;
                if ((uint)direction < 4)
                {
                    foreach (var tile in candidates)
                    {
                        var delta = tile.gridPosition - center;
                        int axis = (delta.row, delta.col) switch
                        {
                            (1, 0) => 0, (0, 1) => 1, (-1, 0) => 2, (0, -1) => 3, _ => -1
                        };
                        if (axis >= 0)
                        {
                            int index = ((axis - direction + 4) % 4) switch { 0 => 4, 1 => 3, 2 => 1, _ => 2 };
                            adjacent[index] = tile;
                        }
                        else if (delta.row == 0 && delta.col == 0) adjacent[0] = tile;
                    }
                }
                candidates.Clear();
                foreach (var tile in adjacent)
                {
                    if (tile == null) continue;
                    var character = tile.GetCharacter();
                    if (character == null || string.Equals(character.id, owner.id)) candidates.Add(tile);
                }
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.ANGEL2_S3_Linear:
            {
                if ((owner as Character) == null || candidates.Count == 0) { candidates.Clear(); return; }
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i].GetCharacter() != null) candidates.RemoveAt(i);
                _SortTiles_DistToOwnerDesStable(candidates);
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    using var entities = candidates[i].GetEntities_DISPOSE();
                    if (!_CheckEntities(entities)) continue;
                    Misc.Swap(candidates, i, 0);
                    break;
                }
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.EXCEPT_ENEMY_WITH_CERTAIN_KEY:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (CheckEnemiesWithCertainKey(candidates[i].GetEnemies())) candidates.RemoveAt(i);
                return;
            }
            case FilterType.SURROUND_CHARACTER_FOUR_TILES:
            {
                var centers = new List<Tile>();
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var character = candidates[i].GetCharacter();
                    if (character != null && _CheckCharacter(character)) centers.Add(candidates[i]);
                }
                var around = new List<Tile>();
                foreach (var tile in centers) _CollectSurroundTile(tile, candidates, around, MAX_SURROUND_DISTANCE);
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (!around.Contains(candidates[i]) || candidates[i].GetCharacter() != null) candidates.RemoveAt(i);
                BattleController.randomImp.Shuffle(candidates);
                int limit = MathUtil.Min(candidates.Count, m_maxTileNum);
                CollectionExtensions.Shrink(candidates, limit);
                return;
            }
            case FilterType.SURROUND_FOUR_TILES_EXCEPT_CHARACTER:
            {
                var valid = new List<Tile>();
                for (int i = 0; i < candidates.Count; ++i)
                {
                    var neighbors = new List<Tile>();
                    _CollectSurroundTile(candidates[i], candidates, neighbors, MAX_SURROUND_DISTANCE);
                    bool occupied = false;
                    foreach (var tile in neighbors)
                        if (tile.GetCharacter() != null) { occupied = true; break; }
                    if (!occupied) valid.Add(candidates[i]);
                }
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (!valid.Contains(candidates[i]) || candidates[i].GetCharacter() != null) candidates.RemoveAt(i);
                BattleController.randomImp.Shuffle(candidates);
                int limit = MathUtil.Min(candidates.Count, m_maxTileNum);
                CollectionExtensions.Shrink(candidates, limit);
                return;
            }
            case FilterType.TILE_PROJECTILE_TRAP_VALID_AND_CERTAIN_KEY:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (candidates[i].ContainsInfoMask(TileInfoMask.PROJECTILE_TRAP_VALID) || !CollectionExtensions.ContainsItem(_tileOrTokenIdListPreferred, candidates[i].tileKey)) candidates.RemoveAt(i);
                if (_randomBeforeShrink) BattleController.randomImp.Shuffle(candidates);
                CollectionExtensions.Shrink(candidates, m_maxTileNum);
                return;
            }
            case FilterType.TILE_KEY_IN_TILE_KEY_PERFERED_LIST:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (!CollectionExtensions.ContainsItem(_tileOrTokenIdListPreferred, candidates[i].tileKey)) candidates.RemoveAt(i);
                if (_randomBeforeShrink) BattleController.randomImp.Shuffle(candidates);
                return;
            }
            case FilterType.KALTS2_SKILL_3:
            {
                var character = owner as Character;
                if (character == null) { candidates.Clear(); return; }
                using var related = BattleController.AllocateEntityList_DISPOSE();
                character.FetchTokenOrHost(128, related, null);
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var target = candidates[i].GetCharacter();
                    if (!_CheckCharacter(target) || !related.Contains(target)) candidates.RemoveAt(i);
                }
                related.Clear();
                return;
            }
            case FilterType.SANDBOX_V3_PLANTING_SKILL:
            {
                var rejected = UnityEngine.Pool.CollectionPool<List<Tile>, Tile>.Get();
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    if (candidates[i].GetCharacter() == null)
                    {
                        float probability = ability.blackboard == null ? 1f : ability.blackboard.GetFloatOrDefault("prob", 1f, false);
                        if (BattleController.randomImp.Dice(probability)) continue;
                        rejected.Add(candidates[i]);
                    }
                    candidates.RemoveAt(i);
                }
                if (candidates.Count == 0 && rejected.Count > 0)
                {
                    BattleController.randomImp.Shuffle(rejected);
                    candidates.Add(rejected[0]);
                }
                UnityEngine.Pool.CollectionPool<List<Tile>, Tile>.Release(rejected);
                return;
            }
            case FilterType.FILTER_TILE_BLACKBOARD_KEY:
            {
                for (int i = candidates.Count - 1; i >= 0; --i)
                    if (!candidates[i].blackboard.ContainsKey(_filterBlackboardKey)) candidates.RemoveAt(i);
                return;
            }
            case FilterType.MCGRAF_SKILL_3:
            {
                var character = owner as Character;
                if (character == null || candidates.Count == 0) { candidates.Clear(); return; }
                var step = SharedConsts.FOUR_WAYS[(int)character.direction];
                _SortTiles_DistToOwnerDesStable(candidates);
                var selected = candidates[0];
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var tile = candidates[i];
                    int row = (int)step.y + tile.row, col = (int)step.x + tile.col;
                    if ((Map.instance.CheckTileValid(row, col, MapLayer.DEFAULT) && (int)Map.instance.GetTile(row, col).heightType == 1) ||
                        CheckEnemies(tile.GetEnemies()))
                    {
                        selected = tile;
                        break;
                    }
                }
                candidates.Clear();
                if (selected != null) candidates.Add(selected);
                return;
            }
            case FilterType.OWNER_RESPAWN_SELF_BUILDABLE:
            {
                var character = owner as Character;
                if (character == null) { candidates.Clear(); return; }
                var direction = character.direction;
                for (int i = candidates.Count - 1; i >= 0; --i)
                {
                    var tile = candidates[i];
                    if (tile == null || !character.CheckRespawnSelfBuildable(tile, direction, false,
                        _ownerRespawnSelfBuildCheckParams, _ownerRespawnSelfIgnoreAdvancedBuildableMask)) candidates.RemoveAt(i);
                }
                return;
            }
            default: return;
        }
    }
    [Rva(0xaacc20)] public void _FilterDistRandom(List<Tile> candidates) { for(int i=candidates.Count-1;i>=0;i--){var a=owner.rootTile.mapPosition;var b=candidates[i].mapPosition;float x=a.x-b.x,y=a.y-b.y;if(!MathUtil.CompareFP((FP)(float)Math.Sqrt((double)(y*y+x*x)),(FP)_distValue,_distCompareType))candidates.RemoveAt(i);}BattleController.randomImp.Shuffle(candidates); }
    [Rva(0xaac900)] public void _ExcludeOwnerRootTile(ref List<Tile> candidates) { for(int i=candidates.Count-1;i>=0;i--)if(candidates[i]==owner.rootTile)candidates.RemoveAt(i); }
    [Rva(0xaacef0)] public Tile _GetNearestTile(Entity candidate, List<Tile> tiles) { Tile best=null;Undefinable<float> nearest=default;for(int i=0;i<(tiles?.Count??0);i++){var tile=tiles[i];if(tile.GetCharacter()!=null)continue;float distance=(tile.worldPosition-candidate.worldPosition).sqrMagnitude;if(!nearest.m_defined||distance<nearest.m_value){nearest.m_value=distance;nearest.m_defined=true;best=tile;}}return best; }
    [Rva(0xaa3f10)] public void _CollectSurroundTile(Tile keyPoint, List<Tile> tiles, List<Tile> result, float maxDistance) { for(int i=CollectionExtensions.SafeCount(tiles)-1;i>=0;i--){var t=tiles[i];var a=t.worldPosition;var b=keyPoint.worldPosition;float x=a.x-b.x,y=a.y-b.y,z=a.z-b.z;if(MathUtil.LT(y*y+x*x+z*z,maxDistance) && t!=keyPoint && !result.Contains(t))result.Add(t);} }
    [Rva(0xaa4190)] public void _CollectSurroundingTilesWithin3x3(Tile center, List<Tile> results) { var map=Map.instance;var at=center.gridPosition;for(int r=-1;r<2;r++)for(int c=-1;c<2;c++)if((r!=0 || c!=0) && map.TryGetTile(at+new GridPosition(r,c),out var tile))results.Add(tile); }
    [Rva(0xaa3210)] public bool _CheckHatredEnemyOnTile(Tile tile, out FP weight) { var list=tile.GetEnemies();if(list.count==0){weight=(FP)0;return false;}bool any=false;weight=(FP)0;foreach(var ptr in list){var e=ptr.Lock();if(e==null)continue;var w=-e.hatred;if(any && !(w>weight))continue;weight=w;any=true;}return any; }
    [Rva(0xaa35c0)] public bool _CheckHatredEntityOnTile(Tile tile, out FP weight) { using(var list=tile.GetEntities_DISPOSE()){bool found=false;weight=(FP)0;for(int i=0;i<(list?.Count??0);i++){var e=list[i];if(e==null)continue;var w=-e.hatred;if(!found||w>weight){weight=w;found=true;}}return found;} }
    [Rva(0xaaca80)] public bool _FilterCharOnTileHatredDes(Tile tile, out FP weight) { var ch=tile.GetCharacter();if(ch!=null && ch.alive){weight=-ch.hatred;return true;}weight=(FP)0;return false; }
    [Rva(0xaa3be0)] public bool _CheckMostCrowedThenHatredCharacterOnTile(Tile tile, out FP weight, out FP priorWeight) { var ch=tile.GetCharacter();if(ch==null){weight=(FP)0;priorWeight=(FP)0;return false;}weight=-ch.hatred;priorWeight=(FP)(-1);m_reusableTileList.Clear();_CollectSurroundingTilesWithin3x3(ch.rootTile,m_reusableTileList);foreach(var t in m_reusableTileList)if(_CheckCharacter(t.GetCharacter()))priorWeight=priorWeight-(FP)1;return true; }
    [Rva(0xaa38b0)] public bool _CheckLeastCrowedThenHatredCharacterOnTile(Tile tile, out FP weight, out FP priorWeight) { var ch=tile.GetCharacter();if(ch==null){weight=(FP)0;priorWeight=(FP)0;return false;}weight=-ch.hatred;priorWeight=(FP)1;m_reusableTileList.Clear();_CollectSurroundingTilesWithin3x3(ch.rootTile,m_reusableTileList);foreach(var t in m_reusableTileList)if(_CheckCharacter(t.GetCharacter()))priorWeight=priorWeight+(FP)1;return true; }
    [Rva(0xaa3020)] public bool _CheckCharacter(Character character) { if(character==null||!m_targetOptions.VerifyTarget(character,false))return false;return !_excludeCamouflagCharacter||!character.isCamouflage; }
    [Rva(0xaa2d30)] public override bool ValidateTarget(Entity target) { return base.ValidateTarget(target); }
    [Rva(0xaa1830)] public bool CheckEnemies(DoubleBufferedList<ObjectPtr<Enemy>> enemies) { foreach(var ptr in enemies)if(ptr.isValid && m_targetOptions.VerifyTarget(ptr.Lock(),false) && (!ptr.isValid || !_DoCheckTileHitRange(ptr.Lock())))return true;return false; }
    [Rva(0xaa3110)] public bool _CheckEntities(ReusableList<Entity> entities) { for(int i=0;i<entities.Count;i++){var e=entities[i];if(m_targetOptions.VerifyTarget(e,false) && !_DoCheckTileHitRange(e))return true;}return false; }
    [Rva(0xaa4320)] public bool _DoCheckTileHitRange(Entity target) { if(!_checkTileHitRange)return false;if(owner==null)return true;return !target.IsInTileHitRange(new Entity.HitRangeOption{pos=owner.gridPosition,sourceEntity=owner,sourceSide=owner.side,purposeMask=ability!=null?ability.purposeMask:default},false); }
    [Rva(0xaa1590)] public bool CheckEnemiesWithCertainKey(DoubleBufferedList<ObjectPtr<Enemy>> enemies) { if(_enemyKeys==null || _enemyKeys.Length==0)return false;foreach(var ptr in enemies)if(ptr.isValid && m_targetOptions.VerifyTarget(ptr.Lock(),false) && CollectionExtensions.ContainsItem(_enemyKeys,ptr.Lock().id))return true;return false; }
    [Rva(0xaada80)] public void _SortTiles(List<Tile> candidates) { switch((int)_tileSortType){case 1:_SortTiles_DistToOwnerAsc(candidates);break;case 2:_SortTiles_DistToOwnerAscFixed(candidates);break;case 3:_SortTiles_ClockwisePartRandom(candidates);break;case 4:_SortTiles_DistToMapCenterDes(candidates);break;case 5:_SortTiles_ManhattanOwnerDirCenterPerfered(candidates);break;} }
    [Rva(0xaadf00)] public static void _StableRandomShuffle(List<Tile> list) { for(int i=0;i<list.Count;i++){int j=BattleController.randomImp.Range(i,list.Count);var v=list[j];var w=list[i];list[i]=v;list[j]=w;} }
    [Rva(0xaad990)] public void _SortTiles_ManhattanOwnerDirCenterPerfered(List<Tile> candidates) { _StableRandomShuffle(candidates);CollectionExtensions.StableBubbleSort(candidates,__SortTiles_ManhattanOwnerDirCenterPerfered_b__111_0,-1); }
    [Rva(0xaad7d0)] public void _SortTiles_DistToOwnerAsc(List<Tile> candidates) { LegacySortUtil.LegacySort(candidates,new Comparison<Tile>(__SortTiles_DistToOwnerAsc_b__112_0)); }
    [Rva(0xaad6f0)] public void _SortTiles_DistToOwnerAscFixed(List<Tile> candidates) { CollectionExtensions.StableBubbleSort(candidates,__SortTiles_DistToOwnerAscFixed_b__113_0,-1); }
    [Rva(0xaad580)] public void _SortTiles_DistToMapCenterDes(List<Tile> candidates) { var p=Map.instance.transform.localPosition;var center=new Vector2(p.x,p.y);CollectionExtensions.StableBubbleSort(candidates,(tileX,tileY)=>{var pa=tileX.mapPosition;var pb=tileY.mapPosition;float a=(pa.y-center.y)*(pa.y-center.y)+(pa.x-center.x)*(pa.x-center.x),b=(pb.y-center.y)*(pb.y-center.y)+(pb.x-center.x)*(pb.x-center.x);return MathUtil.GT(a,b)?-1:MathUtil.Equals(a,b)?0:1;},-1); }
    [Rva(0xaad140)] public int _GetTileClockWiseWeight(Tile tile) { throw new NoImpl(0xaad140); }
    [Rva(0xaad370)] public void _SortTiles_ClockwisePartRandom(List<Tile> candidates) { BattleController.randomImp.Shuffle(candidates);CollectionExtensions.StableBubbleSort(candidates,__SortTiles_ClockwisePartRandom_b__116_0,-1); }
    [Rva(0xaad8b0)] public void _SortTiles_DistToOwnerDesStable(List<Tile> candidates) { CollectionExtensions.StableBubbleSort(candidates,__SortTiles_DistToOwnerDesStable_b__117_0,-1); }
    [Rva(0xaad4a0)] public void _SortTiles_DistDesFrontFirst(List<Tile> candidate) { CollectionExtensions.StableBubbleSort(candidate,__SortTiles_DistDesFrontFirst_b__118_0,-1); }
    [Rva(0xaae150)] public TileSelector() { throw new NoImpl(0xaae150); }
    [Rva(0xaa29a0)] public int __SortTiles_ManhattanOwnerDirCenterPerfered_b__111_0(Tile tileL, Tile tileR) {
        // Compare the distance in tiles from the owner first; on a tie the facing side wins, then the one nearer the centre
        if(tileL==null||tileR==null)return 0;
        var a=tileL.gridPosition-owner.gridPosition;var b=tileR.gridPosition-owner.gridPosition;int x=a.manhattan,y=b.manhattan;
        if(x<y)return -1;if(y<x)return 1;
        var face=owner.faceDirection;if((int)face==4)return 0;
        int cols(){return System.Math.Abs(a.col).CompareTo(System.Math.Abs(b.col));}int rows(){return System.Math.Abs(a.row).CompareTo(System.Math.Abs(b.row));}
        switch((int)face)
        {
            case 0: if((-1<b.row)!=(-1<a.row))return b.row<a.row?-1:1;return cols();
            case 1: if((-1<b.col)!=(-1<a.col))return b.col<a.col?-1:1;return rows();
            case 3: if((a.col<1)!=(b.col<1))return a.col<b.col?-1:1;return rows();
            default: if((a.row<1)!=(b.row<1))return a.row<b.row?-1:1;return cols();
        }
    }
    [Rva(0xaa26d0)] public int __SortTiles_DistToOwnerAsc_b__112_0(Tile tileX, Tile tileY) { var pa=tileX.mapPosition;var oa=owner.mapPosition;float a=(pa.y-oa.y)*(pa.y-oa.y)+(pa.x-oa.x)*(pa.x-oa.x);var pb=tileY.mapPosition;var ob=owner.mapPosition;float b=(pb.y-ob.y)*(pb.y-ob.y)+(pb.x-ob.x)*(pb.x-ob.x);return MathUtil.GE(a,b)?1:-1; }
    [Rva(0xaa2550)] public int __SortTiles_DistToOwnerAscFixed_b__113_0(Tile tileX, Tile tileY) { var pa=tileX.mapPosition;var oa=owner.mapPosition;float a=(pa.y-oa.y)*(pa.y-oa.y)+(pa.x-oa.x)*(pa.x-oa.x);var pb=tileY.mapPosition;var ob=owner.mapPosition;float b=(pb.y-ob.y)*(pb.y-ob.y)+(pb.x-ob.x)*(pb.x-ob.x);return MathUtil.GT(a,b)?1:MathUtil.Equals(a,b)?0:-1; }
    [Rva(0xaa21c0)] public int __SortTiles_ClockwisePartRandom_b__116_0(Tile tileX, Tile tileY) { return _GetTileClockWiseWeight(tileX).CompareTo(_GetTileClockWiseWeight(tileY)); }
    [Rva(0xaa2820)] public int __SortTiles_DistToOwnerDesStable_b__117_0(Tile tileX, Tile tileY) { var pa=tileX.mapPosition;var oa=owner.mapPosition;float a=(pa.y-oa.y)*(pa.y-oa.y)+(pa.x-oa.x)*(pa.x-oa.x);var pb=tileY.mapPosition;var ob=owner.mapPosition;float b=(pb.y-ob.y)*(pb.y-ob.y)+(pb.x-ob.x)*(pb.x-ob.x);return MathUtil.LT(a,b)?1:MathUtil.Equals(a,b)?0:-1; }
    [Rva(0xaa2210)] public int __SortTiles_DistDesFrontFirst_b__118_0(Tile tileX, Tile tileY) { var way=SharedConsts.FOUR_WAYS[(int)owner.direction];float ax=MathUtil.OldVertionVector2DotAngle(way,tileX.mapPosition-owner.mapPosition),ay=MathUtil.OldVertionVector2DotAngle(way,tileY.mapPosition-owner.mapPosition);if(MathUtil.LT(ax,ay))return -1;if(MathUtil.GT(ax,ay))return 1;var pa=tileX.mapPosition;var oa=owner.mapPosition;float a=(pa.y-oa.y)*(pa.y-oa.y)+(pa.x-oa.x)*(pa.x-oa.x);var pb=tileY.mapPosition;var ob=owner.mapPosition;float b=(pb.y-ob.y)*(pb.y-ob.y)+(pb.x-ob.x)*(pb.x-ob.x);return MathUtil.LT(a,b)?1:MathUtil.GT(a,b)?-1:0; }

    public enum FilterType
    {
        ALL = 0,
        ONLY_CHARACTER = 1,
        EXCEPT_CHARACTER = 2,
        BETTER_CHARACTER = 3,
        ONLY_ENEMY = 4,
        EXCEPT_ENEMY = 5,
        BETTER_ENEMY = 6,
        BETTER_ENEMY_WITH_COLLIDER = 7,
        ONLY_CERTAIN_TILE_KEY = 8,
        SURROUND_OWNER_RALLY_POINT = 9,
        HATRED_ENTITY_WITH_COLLIDER_FALLBACK_OWNER = 10,
        NEARL2_SKILL_3 = 11,
        DIST_DES_IN_FRONT_LINE = 12,
        TILE_PROJECTILE_TRAP_VALID_AND_NO_CHARACTER = 13,
        ENEMY_MINIMA_S2 = 14,
        ENEMY_MINIMA_S3 = 15,
        NO_CHARACTER_AND_ENEMY = 16,
        DUSK_EQUIP_003 = 17,
        FIXED_DIST_IN_FRONT_LINE_FALLBACK_FARTHEST = 18,
        NEAREST_TO_TRACETARGET = 19,
        BETTER_ENEMY_REACHABLE = 20,
        EXCEPT_BUILD_RANDOM = 21,
        MLYSS_WTRMAN_SUMMON = 22,
        RANDOM = 23,
        HATRED_CHARACTER = 24,
        SANDBOX_ANIMAL_REACHABLE = 25,
        HATRED_CHARACTER_BLOCKED_FIRST = 26,
        NO_CHARACTER_AND_NEAREST = 27,
        ULPIA_SKILL_3 = 28,
        DIST_DES_FRONT_FIRST = 29,
        SANDBOX_ANIMAL_REACHABLE_SPECIAL = 30,
        SANDBOX_EXCEPT_HIDE_AREA = 31,
        ACT37SIDE_EQUIP = 32,
        ENEMY_WITH_BUFF = 33,
        EXCLUDE_OWNER_ROOTTILE = 34,
        FILTER_DIST_RANDOM = 35,
        ANGEL2_S3 = 36,
        ANGEL2_S3_Linear = 37,
        EXCEPT_ENEMY_WITH_CERTAIN_KEY = 38,
        SURROUND_CHARACTER_FOUR_TILES = 39,
        SURROUND_FOUR_TILES_EXCEPT_CHARACTER = 40,
        TILE_PROJECTILE_TRAP_VALID_AND_CERTAIN_KEY = 41,
        TILE_KEY_IN_TILE_KEY_PERFERED_LIST = 42,
        KALTS2_SKILL_3 = 43,
        SANDBOX_V3_PLANTING_SKILL = 44,
        FILTER_TILE_BLACKBOARD_KEY = 45,
        MCGRAF_SKILL_3 = 46,
        OWNER_RESPAWN_SELF_BUILDABLE = 47,
    }

    public partial struct Options
    {
        public static Options DEFAULT;
        public BuildableType buildableType;
        public bool allowNoneBuildableType;
        public MotionMask passableMask;
        public bool allowNonePassableMask;
        public bool checkBuildableOrPassable;
        public bool checkExtraBuildableCheckers;
        public AdvancedBuildableMask advancedBuildableMask;
        public bool advancedBuildableMaskExcept;
        public bool allowAllAdvancedBuildableMask;
        public TileData.HeightType heightType;
        public bool checkHeightType;
        public bool checkTileMode;
        public int modeIndex;
        public bool checkTileMoveCost;
        public CompareType moveCostCompareType;
        public int moveCostThreshold;
        public string allowedTileBlackboardKey;
        public string excludeTileBlackboardKey;
        public bool checkTileTypes;
        public bool exceptTileTypes;
        public TileTypesMask tileTypesMask;
        public bool checkTileHidden;

        [Rva(0xa9f0b0)] public bool Verify(Tile tile) { var build=buildableType & tile.buildableType;var pass=passableMask & tile.passableMask;var adv=advancedBuildableMask & tile.advancedBuildableMask;bool b=(allowNoneBuildableType && (int)tile.buildableType==0)||build==buildableType||(int)build>0;bool p=(allowNonePassableMask&&(int)tile.passableMask==0)||pass==passableMask||(int)pass>0;bool bp=checkBuildableOrPassable?(b|p):(b&p);bool advanced=allowAllAdvancedBuildableMask || (advancedBuildableMaskExcept ^ (adv==advancedBuildableMask || (int)adv>0));bool height=!checkHeightType || heightType==tile.heightType;bool mode=!checkTileMode || _CheckTileMode(tile);bool cost=!checkTileMoveCost || MathUtil.CompareFP((FP)tile.moveCost,(FP)moveCostThreshold,moveCostCompareType);bool allow=string.IsNullOrEmpty(allowedTileBlackboardKey) || (tile.blackboard!=null && tile.blackboard.Count>0 && tile.blackboard.ContainsKey(allowedTileBlackboardKey));bool exclude=string.IsNullOrEmpty(excludeTileBlackboardKey) || tile.blackboard==null || tile.blackboard.Count==0 || !tile.blackboard.ContainsKey(excludeTileBlackboardKey);bool type=!checkTileTypes || (exceptTileTypes ^ ((long)(tile.TileTypesMask & tileTypesMask)>0));bool extra=true;if(checkExtraBuildableCheckers)foreach(var c in tile.extraBuildableCheckers)extra &= c.IsTileBuildable(tile);bool hidden=!checkTileHidden || !tile.isHidden;return hidden & advanced & bp & height & type & extra & exclude & allow & cost & mode; }
        [Rva(0xa9f720)] public bool _CheckTileMode(Tile tile) { return tile is DynamicBuffTile t&&t!=null&&t.modeIndex==modeIndex; }
        static Options() { } // .cctor 0xa9f840: static data is imported from original memory
    }

    public enum TileSortType
    {
        DONT_SORT = 0,
        DIST_TO_OWNER_ASC = 1,
        DIST_TO_OWNER_ASC_FIXED = 2,
        CLOCKWISE_PART_RANDOM = 3,
        DIST_TO_MAP_CENTER_DES = 4,
        MANHATTAN_OWNER_DIR_CENTER_PERFERED = 5,
    }
}
