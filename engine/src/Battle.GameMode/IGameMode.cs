using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.GameMode;

public partial interface IGameMode
{
    bool allowManualTick { get; }
    bool isOnline { get; }
    bool isLargeMap { get; }
    bool isMultiLayerMap { get; }
    bool hasExtraBuildCondition { get; }
    bool HookGetNextWave { get; }
    int HookMaxUnits { get; }
    bool isSupportSlowMotion { get; }
    bool doDefaultSchedule { get; }
    bool useLevelBgm { get; }
    bool allowPoolManagerUnload { get; }
    bool allowPoolManagerReleasePolicy { get; }
    bool isLowMemoryGameMode { get; }
    bool enableParticleEffectManager { get; }
    bool isInCommonGameStage { get; }
    bool enableHudSlowTicker { get; }
    bool enablePause { get; }
    bool enableSpineAnimatorBatchUpdater { get; }
    bool shouldExternallyDriveTileTriggers { get; }
    bool enableEnemyRuntimeSnapshot { get; }
    BattleOutlineConfig outlineConfig { get; }
    Character draggingDummy { get; set; }
    GameModeMeta.GameModeType gameModeType { get; }
    float GetCompleteProgress();
    void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData);
    void OnImportantRandomReset(int seed, ref IBattleRandom random);
    void OnMapRandomReset(int seed, ref IBattleRandom random);
    void OnPostInit();
    void StartGame(System.Action doDefaultStart);
    void OnGameOver(ref BattleController.GameResult result);
    void Tick(System.Action doDefaultTick);
    void OnModifyLifePoint(ref Modifier modifier);
    bool HookPlayerOp_Withdraw(Character character);
    bool HookPlayerOp_Spawn(uint uniqueId, SharedConsts.Direction direction, Tile tile);
    bool HookPlayerOp_TrigSkill(Character character);
    Tile Hook_MapGetTileFromScreenPos(Vector2 screenPos, out Vector2 mapPos);
    bool IsHook_MapGetTileFromScreenPos();
    LevelData.Options PostprocessLevelOptions(LevelData.Options options);
    void PreprocessLevelData(LevelData levelData);
    void PostprocessMap(Map map);
    void PreprocessPlayerData(List<BattlePlayerData> dataList);
    void PreprocessPlayerDeckList(ListDict<PlayerSide, Deck> deckList);
    void PreprocessCharacterCard(BattleCharacterData data, Character character);
    void PreProcessDeckCards(IList<Deck.Card> cards);
    void SortDeck(Deck.Card[] cards);
    void SortDeckRuntime(Deck.Card[] cards);
    void PreprocessEnemy(LevelData.EnemyData data);
    void PreprocessRuneData(Torappu.Battle.Runes.RuneManager manager);
    void PreprocessRuneInput(IRuneDataHolder runeInput);
    void PostprocessRuneExtraData(Torappu.Battle.Runes.Rune.RuneLevelExtraOutput extraData);
    Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor();
    Scheduler.SchedulerPreprocessor GetSubLevelSchedulerPreprocessor(int subIndex);
    Scheduler.DefaultWaveHandler CreateWaveHandler(Scheduler scheduler);
    void PreprocessLevelWithScheduler(LevelData levelData, int subIndex);
    List<LevelData.GlobalBuffData> GatherGlobalBuffs();
    List<GlobalEnvSystemData> GatherEnvSystems();
    bool NeedPreprocessPredefinedCharacter();
    SpeedLevel HookSpeedLevel(SpeedLevel originSpeedLevel);
    void OnApplyingGlobalModifier(ref Modifier modifier);
    void OnUnitRegistered(Unit unit);
    void OnUnitUnregistered(Unit unit);
    void OnCharacterFinished(Character character, Entity.FinishReason reason);
    void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason);
    void OnWaveWillStart(LevelData.WaveData waveData);
    void OnWaveWillFinish(LevelData.WaveData waveData);
    void ParseBattleEvents(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb);
    bool CheckTileValid(int row, int col);
    string HookTileEffect(string originEffectKey);
    string GetModeTileEffect(Tile tile);
    string HookTileAppendInfoKey(string originTileKey);
    bool GameNotFinishCondition();
    bool CheckCardReadyToSpawn(Deck.Card card);
    void OnCardRecycle(Deck.Card card);
    void OnCardSpawned(Deck.Card card, bool spawnManually);
    void OnCardListChanged(Deck.Card card);
    bool HookBattleFinishAudio(BattleController.GameResult result);
    bool HookPlayAudioSignal(string ev, Unit unit, bool ignorePredefined);
    bool HookEnemyReachedExitAudio(Enemy enemy);
    bool EnableGlobalBuffExtraData(GlobalBuff buff, LevelData.GlobalBuffData data);
    bool TryHookCheckWaveNotFinish(bool schedulerResult, out bool result);
    void OnSpawnSummonedEnemy();
    void OnSpawnSummonedEnemyFinished();
    void OnSummonedEnemySpawned(Entity host, Enemy spawned);
    bool CheckRenderInvisible(Entity entity, BattleRenderInvisibleMask mask);
    void FinishGame(Action<BattleController.GameResult, bool> gameFinishCallback, BattleController.GameResult result, bool silent);
    IEnumerator FinalSchedule(int subIndex);
    bool TryGetNextWaveIndexInGameMode(out int index);
    void OnDummyTouchedToTile(Character character, Tile tile, Vector3 dummyPos);
    bool Hook_OnDummyDragging();
    void OnDummySetBodyAndFaceDirection(Character character, SharedConsts.Direction direction);
    bool OnEntityApplyModifier(Entity entity, ref Modifier modifier);
    void OnFinalizeEntityDamage(Entity entity, ref Modifier modifier);
    void DestroyEntity(Entity entity, Entity.FinishReason reason);
    bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide);
    bool AllowNoneBuildableType(BattleCharacterData sourceData);
    bool IsSkillClickable();
    PlayerBattleRank GetBattleCompleteRank();
    object GetActMeta();
    void OnPlayerLifeToZero(PlayerSide side);
    bool IsMultiplayerLocal();
    void OnEnemyReachExit(Enemy enemy, Tile cacheTile);
    bool TryShowTileInfoToast(Tile tile, out int id);
    bool TrySetTileHighlightType(Tile tile, bool isBuildable, BattleCharacterData sourceData);
    bool TryGetCustomTileHighlightColor(out Color customColor, out Color emissionColor);
    bool CheckUnitValidHudPlugin(Unit unit);
    void OnCharacterRespawnFailed(Character character, Deck.Card card, PlayerSide playerSide);
    void OnDestroy();
    IEnumerable<SchedulerPreInitInfo> GetSubSchedulers();
    bool IgnoreFixedPlayTimeStatistics();
    bool CheckEnemyCanExit(Enemy enemy);
    void ShowSubLevelScene(int index);
    HashSet<GridPosition> FetchValidMapGrids(MapLayer mapLayer);
    object FetchEnvSystemMetaData(GlobalEnvSystem.EnvManager envManager);
    void OnPredefinedCharacterLocated(Character character);
    PlayerSide GetPlayerSideOnMap(Entity target, Tile locateTile);
}
