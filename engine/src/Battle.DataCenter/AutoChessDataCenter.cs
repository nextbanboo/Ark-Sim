using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.DataCenter;

public partial class AutoChessDataCenter
{
    public AutoChessData gameData;
    public bool m_isDirty;
    public DataChecker m_lockChecker;
    public Torappu.Battle.AutoChess.AutoChessGameStatus.GameStateChecker m_gameStateChecker;
    public Torappu.Battle.AutoChess.AutoChessSquadModel m_chessSquadModel;
    public List<int> m_battlePlayerIndex;
    public AutoChessDataLockModel lockModel;
    public Torappu.Battle.AutoChess.AutoChessBattleDataModel battleData;
    public Torappu.Battle.AutoChess.AutoChessBattleStatusDataModel battleStatus;
    public Torappu.Battle.AutoChess.AutoChessPlayerDataModel playerDataModel;
    public Torappu.Battle.AutoChess.AutoChessShopDataModel shopDataModel;
    public Torappu.Battle.AutoChess.AutoChessEffectChooseDataModel effectChooseDataModel;
    public Torappu.Battle.AutoChess.AutoChessSettleDataModel settleDataModel;
    public Torappu.Battle.AutoChess.AutoChessObModel obModel;
    public Torappu.Battle.AutoChess.AutoChessQuickViewDataModel quickViewDataModel;
    public AutoChessDataIndexer indexer;

    public static AutoChessDataCenter instanceOrNull
    {
        [Rva(0xbaf370)] get { throw new NoImpl(0xbaf370); }
    }
    public string actId { get; set; }
    public ActAutoChessData actData { get; set; }
    public AutoChessBattleMiscConfig miscConfig { get; set; }
    public ActAutoChessData.ActAutoChessModeData currentModeData { get; set; }
    public List<int> battlePlayerIndex
    {
        [Rva(0xbae9b0)] get { return m_battlePlayerIndex; }
    }
    public bool isMultiPlayerHelp
    {
        [Rva(0xbaf8b0)] get { throw new NoImpl(0xbaf8b0); }
    }
    public int selfPlayerIndex { get; set; }
    public bool inObMode
    {
        [Rva(0xbaf300)] get { throw new NoImpl(0xbaf300); }
    }
    public int realPlayerIndex
    {
        [Rva(0xbafc10)] get { throw new NoImpl(0xbafc10); }
    }
    public bool hasDeadObIndex
    {
        [Rva(0xbaf100)] get { throw new NoImpl(0xbaf100); }
    }
    public int playerViewIndex
    {
        [Rva(0xbafba0)] get { throw new NoImpl(0xbafba0); }
    }
    public int currentRound { get; set; }
    public bool inBossRound
    {
        [Rva(0xbaf230)] get { throw new NoImpl(0xbaf230); }
    }
    public Dictionary<int, int> lastBattleResult { get; set; }
    public List<Torappu.Battle.AutoChess.BattleSpecialEffect> globalBattleEffects { get; set; }
    public LevelData currentLevelData
    {
        [Rva(0xbaed80)] get { throw new NoImpl(0xbaed80); }
    }
    public int currentCoin
    {
        [Rva(0xbaed10)] get { throw new NoImpl(0xbaed10); }
    }
    public int shopLevel
    {
        [Rva(0xbaff20)] get { throw new NoImpl(0xbaff20); }
    }
    public string modeId { get; set; }
    public List<string> bannedBonds { get; set; }
    public string bossId { get; set; }
    public string hiddenBossId { get; set; }
    public long forceEndTime { get; set; }
    public long battleStartTime
    {
        [Rva(0xbaea10)] get { throw new NoImpl(0xbaea10); }
    }
    public long battleNormalEndTime
    {
        [Rva(0xbae910)] get { throw new NoImpl(0xbae910); }
    }
    public bool isSelfReady
    {
        [Rva(0xbaf990)] get { throw new NoImpl(0xbaf990); }
    }
    public bool isHandOverflow
    {
        [Rva(0xbaf6c0)] get { throw new NoImpl(0xbaf6c0); }
    }
    public Torappu.Battle.AutoChess.ChessMapInfo chessMapInfo
    {
        [Rva(0xbaebd0)] get { throw new NoImpl(0xbaebd0); }
    }
    public bool isHandCharFull
    {
        [Rva(0xbaf400)] get { throw new NoImpl(0xbaf400); }
    }
    public bool isHandEquipFull
    {
        [Rva(0xbaf560)] get { throw new NoImpl(0xbaf560); }
    }
    public bool isHandCharOverflow
    {
        [Rva(0xbaf480)] get { throw new NoImpl(0xbaf480); }
    }
    public bool isHandEquipOverflow
    {
        [Rva(0xbaf5e0)] get { throw new NoImpl(0xbaf5e0); }
    }
    public List<Torappu.ObjectPool.PoolManager.ObjectConfig> chessPoolConfigs
    {
        [Rva(0xbaec40)] get { throw new NoImpl(0xbaec40); }
    }
    public Torappu.Battle.AutoChess.AutoChessSquadModel chessSquadModel
    {
        [Rva(0xbaecb0)] get { return m_chessSquadModel; }
    }
    public Torappu.Battle.AutoChess.AutoChessPlayerDataModel.ScenePlayerData selfPlayerData
    {
        [Rva(0xbafe00)] get { throw new NoImpl(0xbafe00); }
    }
    public Torappu.Battle.AutoChess.AutoChessPlayerDataModel.ScenePlayerData viewPlayerData
    {
        [Rva(0xbb0050)] get { throw new NoImpl(0xbb0050); }
    }
    public Torappu.Battle.AutoChess.PlayerBattleData selfPlayerBattleData
    {
        [Rva(0xbafd40)] get { throw new NoImpl(0xbafd40); }
    }
    public Torappu.Battle.AutoChess.SelfBattleData selfBattleData { get; set; }
    public Torappu.Battle.AutoChess.HelpBattleData helpBattleData { get; set; }
    public Torappu.Battle.AutoChess.BossBattleData bossBattleData { get; set; }
    public Torappu.Battle.AutoChess.BossRoundInfo bossRoundInfo { get; set; }
    public int stageRandomSeed { get; set; }
    public bool lockedOnPlayerDead
    {
        [Rva(0xbafa70)] get { throw new NoImpl(0xbafa70); }
    }
    public bool dataLocked
    {
        [Rva(0xbaef10)] get { throw new NoImpl(0xbaef10); }
    }
    public bool dataDirty
    {
        [Rva(0xbaeeb0)] get { return m_isDirty; }
    }
    public string stageId { get; set; }
    public List<string> enemyTypes { get; set; }
    public List<Torappu.UI.AutoChess.Server.BannedUnit> selfBannedUnits { get; set; }
    public bool dirtySlowDownWhenNotMainState
    {
        [Rva(0xbaef80)] get { return true; }
    }
    [Rva(0xbacfb0)] public void Start(string activityId) { throw new NoImpl(0xbacfb0); }
    [Rva(0xbac0a0)] public void MarkDirty() { throw new NoImpl(0xbac0a0); }
    [Rva(0xbaafe0)] public ListDict<string, Torappu.Battle.AutoChess.ChessSquad> GetChessSquadDB(int playerIndex) { throw new NoImpl(0xbaafe0); }
    [Rva(0xbab070)] public Torappu.Battle.AutoChess.ChessSquad GetChessSquad(string chessId, int playerIndex) { throw new NoImpl(0xbab070); }
    [Rva(0xbab280)] public void InitData(Torappu.Battle.AutoChess.SceneGameData data, Torappu.Battle.AutoChess.ScenePlayerStaticData playerStaticData) { throw new NoImpl(0xbab280); }
    [Rva(0xbacf10)] public bool SetCurrentPlayerView(int index) { throw new NoImpl(0xbacf10); }
    [Rva(0xbad240)] public void UpdateData(Torappu.Battle.AutoChess.SceneStateData data) { throw new NoImpl(0xbad240); }
    [Rva(0xbad650)] public void UpdateData(Torappu.Battle.AutoChess.SelfBattleData data) { selfBattleData = data; }
    [Rva(0xbad930)] public void UpdateData(Torappu.Battle.AutoChess.HelpBattleData data) { helpBattleData = data; }
    [Rva(0xbad590)] public void UpdateData(Torappu.Battle.AutoChess.BossBattleData data) { bossBattleData = data; }
    [Rva(0xbadde0)] public void UpdateStatus(Torappu.Battle.AutoChess.ScenePlayerRunTimeData data) { throw new NoImpl(0xbadde0); }
    [Rva(0xbadaa0)] public void UpdateData(Torappu.Battle.AutoChess.ScenePlayerRunTimeData data) { throw new NoImpl(0xbadaa0); }
    [Rva(0xbadbb0)] public void UpdatePlayerBattleData(int playerIndex) { throw new NoImpl(0xbadbb0); }
    [Rva(0xbadf30)] public void _SetPlayerMaxDeploymentCnt(int realCharLimit, PlayerSide side) { throw new NoImpl(0xbadf30); }
    [Rva(0xbad9f0)] public void UpdateData(Torappu.Battle.AutoChess.PrepareStateData data) { throw new NoImpl(0xbad9f0); }
    [Rva(0xbad500)] public void UpdateData(Torappu.Battle.AutoChess.SpPrepareStateData data) { throw new NoImpl(0xbad500); }
    [Rva(0xbad850)] public void UpdateData(Torappu.Battle.AutoChess.SettleData data) { throw new NoImpl(0xbad850); }
    [Rva(0xbad700)] public void UpdateData(Torappu.Battle.AutoChess.BossRoundInfo data) { throw new NoImpl(0xbad700); }
    [Rva(0xbadd50)] public void UpdateQuickViewData(List<Torappu.UI.AutoChess.Server.AutoChessBattleQuickViewContent> data) { throw new NoImpl(0xbadd50); }
    [Rva(0xbace80)] public void ResetPlayerView() { throw new NoImpl(0xbace80); }
    [Rva(0xbac7a0)] public void PrepareForBattleWaiting() { throw new NoImpl(0xbac7a0); }
    [Rva(0xbac250)] public void OnPrepareGameLoaded() { throw new NoImpl(0xbac250); }
    [Rva(0xbae020)] public void _UpdateAllInstIndexer() { throw new NoImpl(0xbae020); }
    [Rva(0xbacd90)] public void ProcessPrepareData() { throw new NoImpl(0xbacd90); }
    [Rva(0xbaca30)] public void ProcessBattleData() { throw new NoImpl(0xbaca30); }
    [Rva(0xbabde0)] public void LoadSelfBattlePlayer(bool enableViewMultiBattle) { throw new NoImpl(0xbabde0); }
    [Rva(0xbabc40)] public void LoadHelpBattlePlayer() { throw new NoImpl(0xbabc40); }
    [Rva(0xbab7c0)] public void LoadBossBattlePlayer(bool enableViewMultiBattle) { throw new NoImpl(0xbab7c0); }
    [Rva(0xbadec0)] public void _ClearTmpData() { throw new NoImpl(0xbadec0); }
    [Rva(0xbac180)] public void OnBattlePreStart() { throw new NoImpl(0xbac180); }
    [Rva(0xbac100)] public void OnBattleFinish() { throw new NoImpl(0xbac100); }
    [Rva(0xbac960)] public void PrepareLevelForSelfBattle() { throw new NoImpl(0xbac960); }
    [Rva(0xbac8e0)] public void PrepareLevelForHelpBattle() { throw new NoImpl(0xbac8e0); }
    [Rva(0xbac810)] public void PrepareLevelForBossBattle() { throw new NoImpl(0xbac810); }
    [Rva(0xbaaf00)] public int GetBondStackCount(string bondId, Character character) { throw new NoImpl(0xbaaf00); }
    [Rva(0xbaae20)] public int GetActiveBondCount(Character character) { throw new NoImpl(0xbaae20); }
    [Rva(0xbab140)] public Torappu.Battle.AutoChess.AutoChessPlayerDataModel.ScenePlayerData GetScenePlayerData(Character character) { throw new NoImpl(0xbab140); }
    [Rva(0xbadb40)] public void UpdateLockState() { throw new NoImpl(0xbadb40); }
    [Rva(0xbac5c0)] public void OnTick() { throw new NoImpl(0xbac5c0); }
    [Rva(0xbac400)] public void OnRevChat(object arg) { throw new NoImpl(0xbac400); }
    [Rva(0xbac320)] public void OnRevBroadcast(object arg) { throw new NoImpl(0xbac320); }
    [Rva(0xbac4e0)] public void OnServerLost(object arg) { throw new NoImpl(0xbac4e0); }
    [Rva(0xbae270)] public AutoChessDataCenter() { throw new NoImpl(0xbae270); }

    public abstract partial class AutoChessDataModelBase
    {
        public int m_seqNum;

        public virtual bool ignoreDataLock
        {
            [Rva(0xbb3470)] get { return false; }
        }
        [Rva(0xbb3bb0)] public bool CheckDirty(ref int checkSeq) { throw new NoImpl(0xbb3bb0); }
        [Rva(0xbb3c30)] public virtual void MarkDirty() { throw new NoImpl(0xbb3c30); }
        [Rva(0xbb3d00)] public AutoChessDataModelBase() { }
    }

    public partial class DataChecker
    {
        public int m_seqNum;

        [Rva(0xbb7300)] public bool IsDirty(AutoChessDataModelBase model) { throw new NoImpl(0xbb7300); }
        [Rva(0xbb7430)] public DataChecker() { }
    }
}
