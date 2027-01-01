using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes;

public partial class RuneManager
{
    public static string[] RUNE_EXCLUDED_FROM_BATTLE;
    public static string RUNE_SQUAD_NUM_LIMIT;
    public static string RUNE_SQUAD_NUM_MODIFY;
    public static string RUNE_LEVEL_HIDDEN_GROUP_ENABLE;
    public static string RUNE_LEVEL_HIDDEN_GROUP_DISABLE;
    public static string CHAR_GROUP_TAG_ADD;
    public static string CHAR_SHARED_BLACKBOARD_ASSIGN;
    public static string GLOBAL_PLACEABLE_CHAR_NUM_ADD;
    public Rune.RuneTarget m_targetMask;
    public Dictionary<string, Type> m_runeClasses;
    public PriorityQueue<Rune> m_runes;

    public IEnumerable<Rune> runes
    {
        [Rva(0xdae4a0)] get { return m_runes; }
    }
    [Rva(0xdae370)] public RuneManager() { throw new NoImpl(0xdae370); }
    [Rva(0xdab1d0)] public bool IsRuneKeyValid(string runeKey) { throw new NoImpl(0xdab1d0); }
    [Rva(0xdaaca0)] public void Clear() { throw new NoImpl(0xdaaca0); }
    [Rva(0xdab070)] public Rune CreateRune(RuneData data) { throw new NoImpl(0xdab070); }
    [Rva(0xdaae90)] public Rune CreateLegacyRune(LegacyInLevelRuneData legacyData) { throw new NoImpl(0xdaae90); }
    [Rva(0xdaad40)] public bool ContainsAnyRune(Rune.RuneTarget target) { throw new NoImpl(0xdaad40); }
    [Rva(0xdac0c0)] public void PreprocessRuneData() { throw new NoImpl(0xdac0c0); }
    [Rva(0xdac770)] public void RemoveInvalidRunes() { throw new NoImpl(0xdac770); }
    [Rva(0xdac8e0)] public void RuneDataPreprocessFinished() { throw new NoImpl(0xdac8e0); }
    [Rva(0xdab280)] public void PreprocessBattlePlayerData(List<BattlePlayerData> playerDataList) { throw new NoImpl(0xdab280); }
    [Rva(0xdabeb0)] public LevelData.Options PreprocessLevelOptions(LevelData.Options options) { throw new NoImpl(0xdabeb0); }
    [Rva(0xdabc80)] public Rune.RuneLevelExtraOutput PreprocessLevelData(LevelData levelData, MapData mapData) { throw new NoImpl(0xdabc80); }
    [Rva(0xdab6d0)] public Rune.CharacterInOut PreprocessCharacter(Rune.CharacterInOut inOut, Character character) { throw new NoImpl(0xdab6d0); }
    [Rva(0xdabac0)] public LevelData.EnemyData PreprocessEnemy(LevelData.EnemyData enemyData, Enemy enemy) { throw new NoImpl(0xdabac0); }
    [Rva(0xdac580)] public TileData PreprocessTile(TileData tileData, GridPosition pos, Tile tile) { throw new NoImpl(0xdac580); }
    [Rva(0xdab510)] public void PreprocessCardBuff(IList<Deck.Card> cards) { throw new NoImpl(0xdab510); }
    [Rva(0xdab8e0)] public void PreprocessDeckData(Deck deck) { throw new NoImpl(0xdab8e0); }
    [Rva(0xdaca00)] public void SetRuneRuntimeEnabled(bool enabled, Func<Rune, bool> predicate) { throw new NoImpl(0xdaca00); }
    [Rva(0xdace90)] public void _RegisterRuneClasses() { throw new NoImpl(0xdace90); }
    public void _Register<T>(string key) where T : Rune { throw new NoImpl(0x0); }
    public void Register<T>(string key) where T : Rune { throw new NoImpl(0x0); }
    [Rva(0xdacb90)] public Rune _CreateInternal(RuneData data) { throw new NoImpl(0xdacb90); }
    static RuneManager() { } // .cctor 0xdae0c0: static data is imported from original memory
}
