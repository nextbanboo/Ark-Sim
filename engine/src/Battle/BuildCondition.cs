using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct BuildCondition
{
    public static BuildCondition DEFAULT;
    public BuildableType buildableType;
    public bool isTryingOverlapCharacater;
    public bool needSpecifyDirection;
    public bool limitByHostAttackRange;
    public bool limitByHostAbilityRange;
    public bool canNotBuildInHostAttackRange;
    public string abilityName;
    public string tileKey;
    public TileTypesMask ignoreBuildableTypeTileTypes;
    public ExtraBuildConditionArray extraBuildConditionArray;
    public AdvancedBuildableMask advancedBuildableMask;
    public OverlapOptions overlapOptions;
    public bool excludeNoTargetTile;
    public string extraLocateRange;
    public bool checkManuallyBuildableType;
    public BuildableType manuallyBuildableType;
    public int dynamicBuildConditionMask;
    public bool _excludeOccupiedByWalkEnemy;
    public bool allowWalkEnemyInHostRange;
    public bool _checkUpdateBuildable;

    public bool isMelee
    {
        [Rva(0xb5d480)] get { throw new NoImpl(0xb5d480); }
    }
    public bool needAbilityName
    {
        [Rva(0xb5d530)] get { return limitByHostAbilityRange; }
    }
    public bool excludeOccupiedByWalkEnemy
    {
        [Rva(0xb5d3d0)] get { return _excludeOccupiedByWalkEnemy; }
        [Rva(0xb5d6b0)] set { _excludeOccupiedByWalkEnemy = value; }
    }
    public bool checkUpdateBuildable
    {
        [Rva(0xb5d310)] get { return _checkUpdateBuildable; }
        [Rva(0xb5d5e0)] set { _checkUpdateBuildable = value; }
    }
    [Rva(0xb5b220)] public bool CheckBuildable(Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, BuildConditionCheckParams checkParams, PlayerSide operationSide, bool ignoreAdvancedBuildableMask)
    {
        if (!string.IsNullOrEmpty(extraLocateRange))
        {
            using (var tiles = LitePhysicsUtil.FindTilesInBox_DISPOSE(extraLocateRange, tile.gridPosition, direction, null))
            {
                if (!RangeDB.instance.TryGetValue(extraLocateRange, out var range)) return false;
                if ((range.grids?.Count ?? 0) != (tiles?.Count ?? 0)) return false;
                foreach (var other in tiles)
                {
                    if (tile != other && !_CheckBuildable(other, direction, spawnManually, overflowOccupiedCnt,
                        sourceData, operationSide, checkParams, false)) return false;
                }
            }
        }
        return _CheckBuildable(tile, direction, spawnManually, overflowOccupiedCnt, sourceData, operationSide,
            checkParams, ignoreAdvancedBuildableMask);
    }
    [Rva(0xb5c280)] public bool _CheckBuildable(Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide, BuildConditionCheckParams checkParams, bool ignoreAdvancedBuildableMask)
    {
        var controller = BattleController.instanceOrNull;
        if (controller == null) return false;
        if (!tile.CheckExtraBuildable(sourceData)) return false;
        if (spawnManually && tile.blockManuallySpawn) return false;
        bool ignoreType = _CheckIgnoreBuildableType(tile, sourceData, checkParams)
            && tile.buildableType != BuildableType.NONE;
        if (sourceData != null && sourceData.shared != null && sourceData.shared.blackboard != null
            && sourceData.shared.blackboard.TryGetBool("allow_build_type_include_none_by_ability", out bool includeNone))
            ignoreType |= includeNone;
        if (!CheckIgnoreBuildableTypeByTileType(tile) && !ignoreType)
        {
            bool allowNone = controller.gameMode.AllowNoneBuildableType(sourceData);
            var allowed = checkManuallyBuildableType && spawnManually ? manuallyBuildableType : buildableType;
            if ((tile.buildableType & allowed) == 0 && (!allowNone || tile.buildableType != BuildableType.NONE))
                return false;
        }
        if (!ignoreAdvancedBuildableMask && (advancedBuildableMask & tile.advancedBuildableMask) != tile.advancedBuildableMask)
            return false;
        if (!PlayerSideCategories.CheckBelongToMask(operationSide, tile.playerSideMask)) return false;
        if (controller.gameMode.hasExtraBuildCondition)
        {
            if (!controller.gameMode.CheckBuildable(this, tile, direction, spawnManually, overflowOccupiedCnt,
                sourceData, operationSide)) return false;
        }
        else if (!CanBuildOrOverlap(tile, sourceData, spawnManually)) return false;
        if (_excludeOccupiedByWalkEnemy && tile.HasWalkEnemy())
        {
            if (!allowWalkEnemyInHostRange) return false;
            var host = controller.unitManager.GetFirstCharacterByUid(sourceData.tokenOrHostUniqueId);
            if (host == null || !host.hasRangeToShow || !host.rangeToShow.CheckTargetIn(tile)) return false;
        }
        if (!CheckTileKeyBuildableCondition(tile)) return false;
        if (extraBuildConditionArray != null)
        {
            var conditions = extraBuildConditionArray.Value;
            if (conditions != null)
            {
                foreach (var condition in conditions)
                    if (!condition.CheckBuildable(tile, direction, spawnManually, overflowOccupiedCnt, sourceData, operationSide))
                        return false;
            }
        }
        if (dynamicBuildConditionMask == 0) return true;
        int mask = 1;
        if ((dynamicBuildConditionMask & mask) == 0)
        {
            mask = 2;
            if ((dynamicBuildConditionMask & mask) == 0) return true;
        }
        if (ExtraBuildConditionUtil.s_dynamicConditionMap.TryGetValue(mask, out var dynamicConditions))
        {
            foreach (var condition in dynamicConditions)
                if (!condition.CheckBuildable(tile, direction, spawnManually, overflowOccupiedCnt, sourceData, operationSide))
                    return false;
        }
        var card = controller.GetDeck(operationSide).FindCard(sourceData.uniqueId);
        return card == null || card.CheckExtraBuildableCondiFromCardBuff(tile, mask);
    }
    [Rva(0xb5cd80)] public bool _CheckIgnoreBuildableType(Tile tile, BattleCharacterData sourceData, BuildConditionCheckParams checkParams)
    {
        bool matched = false;
        if (sourceData.shared.blackboard.GetBoolOrDefault("ignore_build_type_by_project", false, false))
        {
            var projectiles = sourceData.shared.managedProjectiles;
            for (int i = (projectiles?.Count ?? 0) - 1; i >= 0; --i)
            {
                var ptr = projectiles[i];
                if (!ptr.isValid || ObjectExtensions.IsDestroyedOrNull(ptr)) continue;
                if (!ptr.Lock().blackboard.GetBoolOrDefault("ignore_build_type_target", false, false)) continue;
                var pos = ptr.Lock().gridPosition;
                string range = ptr.Lock().blackboard.GetStringOrDefault("ignore_build_type_target_range", "0-1", false);
                var direction = (SharedConsts.Direction)ptr.Lock().blackboard.GetIntOrDefault("ignore_build_type_target_dir", 0, false);
                if (LitePhysicsUtil.CheckOverlapInBox(range, tile.gridPosition, pos, direction)) matched = true;
            }
        }
        return matched || checkParams.ignoreBuildableType;
    }
    [Rva(0xb5bd00)] public bool CheckIgnoreBuildableTypeByTileType(Tile tile) { return (ignoreBuildableTypeTileTypes & tile.TileTypesMask) != 0; }
    [Rva(0xb5bdf0)] public bool CheckTileKeyBuildableCondition(Tile tile) { return string.IsNullOrEmpty(tileKey) || tile.tileKey == tileKey; }
    [Rva(0xb5b070)] public bool CanBuildOrOverlap(Tile tile, BattleCharacterData sourceData, bool spawnManually) { var character = tile.GetCharacter(); if (character == null) return !excludeNoTargetTile; if (isTryingOverlapCharacater) return true; return character.buildCondition.overlapOptions.VerifyOverlap(character, sourceData) && tile.VerifyOverlap(spawnManually); }
    [Rva(0xb5ba30)] public bool CheckHostRangeRelatedBuildCondition(Tile tile, Character host) { if (tile == null) return false;
        bool valid = true;
        if (limitByHostAbilityRange)
        {
            if (host == null) return false;
            if (!host.TryFindFirstCommonAbility(abilityName, out Ability actual)) return false;
            valid = actual != null && actual.rangeToShow.CheckTargetIn(tile);
        }
        if (limitByHostAttackRange)
        {
            if (host == null) return false;
            bool inside = host.hasRangeToShow && host.rangeToShow.CheckTargetIn(tile);
            valid = valid & inside;
        }
        if (!canNotBuildInHostAttackRange) return valid;
        if (host == null || !host.hasRangeToShow) return false;
        return valid & !host.rangeToShow.CheckTargetIn(tile); }
    [Rva(0xb5b7a0)] public bool CheckBuildable(Tile tile, BattleCharacterData sourceData, bool checkHost, bool spawnManually, bool overflowOccupiedCnt, PlayerSide operationSide, bool ignoreAdvancedBuildableMask) { uint uniqueId = sourceData.tokenOrHostUniqueId;
        if (checkHost)
        {
            var controller = BattleController.instanceOrNull;
            var host = controller == null ? null : controller.unitManager.GetFirstCharacterByUid(uniqueId);
            if (!CheckHostRangeRelatedBuildCondition(tile, host)) return false;
        }
        for (int direction = 0; direction < 4; ++direction)
            if (CheckBuildable(tile, (SharedConsts.Direction)direction, spawnManually, overflowOccupiedCnt, sourceData, BuildConditionCheckParams.DEFAULT, operationSide, ignoreAdvancedBuildableMask)) return true;
        return false; }
    [Rva(0xb5bf10)] public bool CheckUpdateBuildable() { throw new NoImpl(0xb5bf10); }
    [Rva(0xb5c010)] public BuildCondition Combine(AdditionalBuildCondition additionalBuildCondition) { BuildCondition result = this;
        result.buildableType |= additionalBuildCondition.additionalBuildableType;
        result.advancedBuildableMask |= additionalBuildCondition.additionalAdvancedBuildableMask;
        result.excludeNoTargetTile |= additionalBuildCondition.excludeNoTargetTile;
        result.excludeOccupiedByWalkEnemy = result.excludeOccupiedByWalkEnemy || additionalBuildCondition.excludeOccupiedByWalkEnemy;
        result.allowWalkEnemyInHostRange |= additionalBuildCondition.allowWalkEnemyInHostRange;
        result.checkManuallyBuildableType |= additionalBuildCondition.checkManuallyBuildableType;
        result.manuallyBuildableType |= additionalBuildCondition.manuallyBuildableType;
        result.dynamicBuildConditionMask |= additionalBuildCondition.dynamicBuildConditionMask;
        result.ignoreBuildableTypeTileTypes |= additionalBuildCondition.ignoreBuildableTypeTileTypes;
        return result; }
    static BuildCondition() { } // .cctor 0xb5d1d0: static data is imported from original memory

    public partial struct BuildConditionCheckParams
    {
        public bool ignoreBuildableType;
        public static BuildConditionCheckParams DEFAULT;

        static BuildConditionCheckParams() { } // .cctor 0xb5b030: static data is imported from original memory
    }

    public partial class OverlapOptions
    {
        public bool _verifySourceId;
        public List<string> _verifySourceIds;
        public bool _verifySourceProfession;
        public ProfessionCategory _verifySourceProfessions;
        public bool _isAllConditionOR;
        public OnOverlapPriority _overlapPriority;
        public bool _changeTargetGraphicColor;
        public bool _excludeSourceId;
        public List<string> _excludeSourceIds;
        public bool _verifySourceTargetTokenRelationship;
        public Dictionary<string, int> m_additionalSourceIdRefCounts;
        public Dictionary<uint, int> m_additionalSourceUidRefCounts;
        public HashSet<string> m_additionalExcludeSourceIds;
        public bool m_isOverlapTakeEffect;

        public bool verifySourceID
        {
            [Rva(0xb65070)] get { return _verifySourceId || m_additionalSourceIdRefCounts.Count > 0 || m_additionalSourceUidRefCounts.Count > 0; }
        }
        public bool verifySourceProfession
        {
            [Rva(0xb65120)] get { return _verifySourceProfession; }
        }
        public bool excludeSourceId
        {
            [Rva(0xb64f90)] get { return _excludeSourceId || m_additionalExcludeSourceIds != null && m_additionalExcludeSourceIds.Count > 0; }
        }
        public int overlapPriority
        {
            [Rva(0xb65010)] get { throw new NoImpl(0xb65010); }
        }
        public bool changeTargetGraphicColor
        {
            [Rva(0xb64f30)] get { return _changeTargetGraphicColor; }
        }
        [Rva(0xb64a00)] public bool VerifyOverlap(Character target, BattleCharacterData source) { if (source == null || !m_isOverlapTakeEffect)
                return false;
            bool ok = false; // The original really starts AND-ing from false: without "any condition is enough" checked, this never holds
            if (_verifySourceTargetTokenRelationship)
            {
                bool c = target.tokenOrHostUid == source.uniqueId || target.cardUid == source.tokenOrHostUniqueId;
                ok = _isAllConditionOR && c;
            }
            if (verifySourceID)
            {
                bool c = _verifySourceIds.Contains(source.id) || m_additionalSourceIdRefCounts.ContainsKey(source.id) || m_additionalSourceUidRefCounts.ContainsKey(source.uniqueId);
                ok = _isAllConditionOR ? c | ok : c & ok;
            }
            if (verifySourceProfession)
            {
                bool c = BattleUtil.CheckProfessionMask(_verifySourceProfessions, source.profession, false);
                ok = _isAllConditionOR ? c | ok : c & ok;
            }
            if (excludeSourceId)
                ok &= !(_excludeSourceIds.Contains(source.id) || m_additionalExcludeSourceIds.Contains(source.id));
            return ok; }
        [Rva(0xb64500)] public void AddOverlapSourceId(string sourceId) { throw new NoImpl(0xb64500); }
        [Rva(0xb647a0)] public void RemoveOverlapSourceId(string sourceId) { throw new NoImpl(0xb647a0); }
        [Rva(0xb645a0)] public void AddOverlapSourceUid(uint sourceUid) { throw new NoImpl(0xb645a0); }
        [Rva(0xb64840)] public void RemoveOverlapSourceUid(uint sourceUid) { throw new NoImpl(0xb64840); }
        [Rva(0xb64390)] public void AddOverlapExcludeSourceId(List<string> sourceIds) { throw new NoImpl(0xb64390); }
        [Rva(0xb64630)] public void RemoveOverlapExcludeSourceId(List<string> sourceIds) { throw new NoImpl(0xb64630); }
        [Rva(0xb64990)] public void SetOverlapTakeEffect(bool flag) { m_isOverlapTakeEffect = flag; }
        [Rva(0xb648d0)] public void Reset() { m_additionalSourceIdRefCounts.Clear(); m_additionalSourceUidRefCounts.Clear(); m_additionalExcludeSourceIds.Clear(); m_isOverlapTakeEffect = true; }
        public static void _AddRefCount<TKey>(Dictionary<TKey, int> refCounts, TKey key) { throw new NoImpl(0x0); }
        public static void _RemoveRefCount<TKey>(Dictionary<TKey, int> refCounts, TKey key) { throw new NoImpl(0x0); }
        [Rva(0xb64d50)] public OverlapOptions() { throw new NoImpl(0xb64d50); }

        public enum OnOverlapPriority
        {
            HIGH_PRIORITY = -1000,
            DEFAULT = 0,
            LOW_PRIORITY = 1000,
            LOWER_PRIORITY = 2000,
        }
    }
}
