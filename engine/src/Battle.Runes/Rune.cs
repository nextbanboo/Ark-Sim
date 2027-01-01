using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes;

public abstract partial class Rune : IComparable<Rune>
{
    public static ListDict<string, ListDict<AttributeType, FP>> m_additiveModifierCache;
    public const string DEFAULT_GROUP_KEY = "@DEFAULT_GROUP";

    public RuneData rData { get; set; }
    public Blackboard blackboard
    {
        [Rva(0xdb2a70)] get { return rData.blackboard; }
    }
    public virtual bool switchable
    {
        [Rva(0xda5aa0)] get { return false; }
    }
    public bool valid { get; set; }
    public abstract RuneTarget targetMask { get; }
    public virtual int priorityQueue
    {
        [Rva(0xd9ea80)] get { return 500; }
    }
    [Rva(0xdb2a10)] public Rune() { }
    [Rva(0xdb0200)] public void Init(RuneData data) { throw new NoImpl(0xdb0200); }
    [Rva(0xdb0db0)] public static void Reset() { throw new NoImpl(0xdb0db0); }
    [Rva(0xdb0e70)] public void SetRuntimeEnabled(bool enabled) { throw new NoImpl(0xdb0e70); }
    public abstract void PreprocessLevelOptions(LevelData.Options options);
    public abstract void PreprocessLevelData(LevelData levelData, MapData mapData, ref RuneLevelExtraOutput extraData);
    public abstract void PreprocessCharacter(ref CharacterInOut inOut, Character character);
    public abstract void PreprocessEnemy(LevelData.EnemyData data, Enemy enemy);
    public abstract void PreprocessTile(ref TileData tileData, GridPosition pos, Tile tile);
    public abstract void PreprocessDeck(IList<Deck.Card> cards);
    [Rva(0xda3b30)] public virtual void PreprocessBattlePlayerData(BattlePlayerData playerData) { }
    [Rva(0xdb0780)] public virtual void PreprocessRuneData(IEnumerable<Rune> runes) { }
    [Rva(0xdb0720)] public virtual void PreprocessDeckData(Deck deckData) { }
    [Rva(0xda5a40)] public virtual void OnRuntimeEnabledChanged() { }
    [Rva(0xda59e0)] public virtual void OnPreprocessFinished() { }
    [Rva(0xdb18d0)] public bool VerifySelf() { throw new NoImpl(0xdb18d0); }
    [Rva(0xdb0120)] public int CompareTo(Rune other) { throw new NoImpl(0xdb0120); }
    [Rva(0xd9f570)] public virtual void OnInit() { }
    [Rva(0xdb1d70)] public bool Verify(Character character) { var s = rData.selector;
        var d = character.data;
        if ((s.professionMask & d.profession) != d.profession || s.professionMask == 0) return false;
        if ((s.buildableMask & d.deployPositionFromData) != d.deployPositionFromData) return false;
        if (s.charIdFilter != null && !CollectionExtensions.ContainsItem(s.charIdFilter, character.id, true)) return false;
        if (s.charIdExcludeFilter != null && CollectionExtensions.ContainsItem(s.charIdExcludeFilter, character.id, true)) return false;
        return VerifyGroupTag(d) && VerifySubProfession(character) && VerifyFilterTag(character) && VerifyUnitSide(character)
            && PlayerSideCategories.CheckBelongToMask(character.playerSide, s.playerSideMask) && VerifyCharacterCardUid(character) && VerifyHeightTypeMask(character); }
    [Rva(0xdb2220)] public bool Verify(Enemy enemy, LevelData.EnemyData enemyData) { var s = rData.selector;
        bool ok = (s.enemyIdFilter == null || CollectionExtensions.ContainsItem(s.enemyIdFilter, enemyData.keyInLevel, true))
            && (s.enemyIdExcludeFilter == null || !CollectionExtensions.ContainsItem(s.enemyIdExcludeFilter, enemyData.keyInLevel, true));
        if (ok && s.enemyLevelTypeFilter != null) ok = s.enemyLevelTypeFilter.Contains(HGString.Enum2Str(enemyData.levelType));
        if (ok && s.enemyActionHiddenGroupFilter != null)
        {
            var action = enemy.options.actionData;
            ok = action != null && !string.IsNullOrEmpty(action.hiddenGroup) && s.enemyActionHiddenGroupFilter.Contains(action.hiddenGroup);
        }
        return ok && VerifyFilterTag(enemy) && VerifyUnitSide(enemy); }
    [Rva(0xdb2510)] public bool Verify(Deck.Card card) { throw new NoImpl(0xdb2510); }
    [Rva(0xdb16a0)] public bool VerifyMapTag(MapData mapData) { throw new NoImpl(0xdb16a0); }
    [Rva(0xdb1800)] public bool VerifyPlayerDataSide(PlayerSide playerSide) { throw new NoImpl(0xdb1800); }
    [Rva(0xdb1380)] public bool VerifyGroupTag(BattleCharacterData characterData) { var tags = rData.selector.groupTagFilter; if (tags == null) return true; for (int i = 0; i < tags.Count; i++) if (characterData.CheckGroupTag(tags[i])) return true; return false; }
    [Rva(0xdb14d0)] public bool VerifyHeightTypeMask(Character character) { var mask = rData.selector.heightTypeMask; if (mask == 0 || character.isDummy) return true; var tile = character.rootTile; if (tile == null) return true; return ((int)mask & (1 << ((int)tile.heightType & 0x1f))) != 0; }
    [Rva(0xdb1070)] public bool VerifyFilterTag(Unit unit) { return _VerifyFilterTag(unit) && _VerifyFilterTagExclude(unit); }
    [Rva(0xdb1c90)] public bool VerifyUnitSide(Unit unit) { return (rData.selector.sideType & unit.side) == unit.side; }
    [Rva(0xdb0f90)] public bool VerifyCharacterCardUid(Character charUnit) { return !blackboard.TryGetInt("card_uid", out var uid) || charUnit.data.uniqueId == uid; }
    [Rva(0xdb28a0)] public bool _VerifyFilterTag(Unit unit) { var tags = rData.selector.filterTagFilter; if (tags == null) return true; for (int i = 0; i < tags.Count; i++) if (unit.CheckHasFilterTag(tags[i])) return true; return false; }
    [Rva(0xdb2730)] public bool _VerifyFilterTagExclude(Unit unit) { var tags = rData.selector.filterTagExcludeFilter; if (tags == null) return true; for (int i = 0; i < tags.Count; i++) if (unit.CheckHasFilterTag(tags[i])) return false; return true; }
    [Rva(0xdb1ab0)] public bool VerifySubProfession(Character character) { throw new NoImpl(0xdb1ab0); }
    [Rva(0xdaf4c0)] public void ApplyChangesToAttributes(AttributesData attributes, Func<FP, FP, FP> calcFunc) { throw new NoImpl(0xdaf4c0); }
    [Rva(0xdaeec0)] public void ApplyChangesToAbnormalImmune(AttributesData attributes) { throw new NoImpl(0xdaeec0); }
    [Rva(0xdaf1e0)] public void ApplyChangesToAttributesAdd(AttributesData attributes) { throw new NoImpl(0xdaf1e0); }
    [Rva(0xdaf350)] public void ApplyChangesToAttributesMul(AttributesData attributes) { throw new NoImpl(0xdaf350); }
    [Rva(0xdb0b20)] public void RegisterBlackboardInAdditiveByGroup() { throw new NoImpl(0xdb0b20); }
    [Rva(0xdb07e0)] public void RegisterAdditiveAttribute(string groupKey, AttributeType type, FP value) { throw new NoImpl(0xdb07e0); }
    [Rva(0xdae510)] public static void ApplyAdditiveMulAttribute(ref CharacterInOut inOut) { throw new NoImpl(0xdae510); }
    [Rva(0xdae9e0)] public static void ApplyAdditiveMulAttribute(ref LevelData.EnemyData inOut) { throw new NoImpl(0xdae9e0); }
    [Rva(0xdaff10)] public void ApplyChangesToBlackboard(List<Blackboard.DataPair> targetBlackboard, Func<float, float, float> calcFunc) { throw new NoImpl(0xdaff10); }
    [Rva(0xdaf7f0)] public void ApplyChangesToBlackboardAdd(List<Blackboard.DataPair> targetBlackboard) { throw new NoImpl(0xdaf7f0); }
    [Rva(0xdafda0)] public void ApplyChangesToBlackboardMul(List<Blackboard.DataPair> targetBlackboard) { throw new NoImpl(0xdafda0); }
    [Rva(0xdafc30)] public void ApplyChangesToBlackboardMax(List<Blackboard.DataPair> targetBlackboard) { throw new NoImpl(0xdafc30); }
    [Rva(0xdaf960)] public List<Blackboard.DataPair> ApplyChangesToBlackboardAssign(List<Blackboard.DataPair> targetBlackboard) { throw new NoImpl(0xdaf960); }
    [Rva(0xdb0340)] public static List<GridPosition> ParseGridPosList(Blackboard blackboard, string blackboardKey) { throw new NoImpl(0xdb0340); }

    public enum RuneTarget
    {
        NONE = 0,
        LEVEL_OPTIONS = 1,
        CHARACTER = 2,
        ENEMY = 4,
        LEVEL_DATA = 8,
        MAP = 16,
        CARD = 32,
        BATTLE_PLAYER_DATA = 64,
        RUNE_DATA_PRE = 128,
        DECK_DATA = 256,
    }

    public partial struct CharacterInOut
    {
        public AttributesData attributes;
        public bool excludedFromBattle;

    }

    public partial class RuneLevelExtraOutput
    {
        public List<LevelData.GlobalBuffData> globalBuffs;
        public List<GlobalEnvSystemData> globalEnvSystemDatas;
        public List<LevelScriptRuneData> levelScriptRuneDatas;
        public List<GridPosition> extraDisableLocations;
        public List<string> enabledHiddenGroups;
        public List<string> disabledHiddenGroups;

        [Rva(0xdaa8c0)] public RuneLevelExtraOutput(LevelData levelData) { throw new NoImpl(0xdaa8c0); }
        [Rva(0xdaab30)] public RuneLevelExtraOutput() { throw new NoImpl(0xdaab30); }
    }
}
