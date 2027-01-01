using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.DataCenter;

public partial class AutoChessDataIndexer
{
    public CharBondIndexer charBondIndexer;
    public HashSet<string> m_bossEnemies;
    public Dictionary<int, string> m_id2BondIdDict;
    public Dictionary<string, int> m_bondId2IdDict;
    public Dictionary<int, string> m_id2ChessIdDict;
    public Dictionary<string, int> m_chessId2IdDict;
    public Dictionary<int, string> m_enemyIdentifierToId;
    public Dictionary<string, int> m_enemyIdToIdentifier;
    public ListDict<int, int> instId2SoldPrice;
    public ListDict<int, string> instId2ChessId;
    public HashSet<int> instIdsHasValidPosition;
    public HashSet<GridPosition> invalidGridPositions;
    public ListDict<int, KeyValuePair<int, Torappu.Battle.AutoChess.BattleEffectEnemyInfo>> effectEnemyInfos;
    public bool hasNoPositionEquipOrMagic;
    public bool hasNoPositionCharOrToken;
    public ListDict<int, List<int>> instId2Equips;
    public ListDict<int, int> equipId2Equiper;
    public ListDict<int, int> instId2PlayerIndex;
    public ListDict<string, int> selfChessCntDict;
    public ListDict<int, int> tokenInstId2MaxDeployCnt;
    public ListDict<int, Torappu.Battle.AutoChess.ChessInst> m_charInstId2Chess;
    public ListDict<int, Torappu.Battle.AutoChess.ChessInst> m_tokenInstId2Chess;
    public ListDict<int, int> instId2BondMaxAdd;
    public ListDict<uint, Torappu.Battle.AutoChess.ChessInst> runtimeCard2Chess;
    public Dictionary<int, MapLayer> playerMapLayer;

    [Rva(0xbb1580)] public bool IsBossEnemy(string enemyKey) { throw new NoImpl(0xbb1580); }
    [Rva(0xbb14a0)] public int GetSummonedEnemyIdentifierById(string enemyId) { throw new NoImpl(0xbb14a0); }
    [Rva(0xbb13a0)] public string GetSummonedEnemyIdByIdentifier(int identifier) { throw new NoImpl(0xbb13a0); }
    [Rva(0xbb2990)] public void _InitSummonEnemyIdentifierIndexer() { throw new NoImpl(0xbb2990); }
    [Rva(0xbb0e50)] public string GetBondIdByIdentifier(int identifier) { throw new NoImpl(0xbb0e50); }
    [Rva(0xbb1240)] public int GetIdentifierByBondId(string bondId) { throw new NoImpl(0xbb1240); }
    [Rva(0xbb0fc0)] public string GetChessIdByIdentifier(int identifier) { throw new NoImpl(0xbb0fc0); }
    [Rva(0xbb22f0)] public void _InitIdentifierIndexer() { throw new NoImpl(0xbb22f0); }
    [Rva(0xbb0be0)] public void ClearInstCache() { throw new NoImpl(0xbb0be0); }
    [Rva(0xbb0b20)] public void ClearBattleCache() { throw new NoImpl(0xbb0b20); }
    [Rva(0xbb1130)] public Torappu.Battle.AutoChess.ChessInst GetChessInst(int instId, bool isToken) { throw new NoImpl(0xbb1130); }
    [Rva(0xbb2b60)] public void _RefreshInstMapCache() { throw new NoImpl(0xbb2b60); }
    [Rva(0xbb1750)] public void UpdateInst(Torappu.Battle.AutoChess.AutoChessPlayerDataModel.ScenePlayerData scenePlayerData, int playerIndex, bool isSelf) { throw new NoImpl(0xbb1750); }
    [Rva(0xbb21e0)] public void _AssertDuplicatedInstId(int instId) { throw new NoImpl(0xbb21e0); }
    [Rva(0xbb2d90)] public AutoChessDataIndexer() { throw new NoImpl(0xbb2d90); }

    public partial class BondChessInfo
    {
        public string chessId;
        public bool isExtraChess;

        [Rva(0xbd6f70)] public BondChessInfo(string chessId, bool isExtraChess) { throw new NoImpl(0xbd6f70); }
        protected BondChessInfo() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class CharBondIndexer
    {
        public Dictionary<int, ListDict<string, List<string>>> m_basicChessIdsWithBond;
        public Dictionary<int, List<string>> m_charBondIdsDict;
        public Dictionary<int, List<string>> m_charExtraBondIdsDict;
        public Dictionary<int, Dictionary<string, List<BondChessInfo>>> m_chessIdsWithBond;
        public Dictionary<int, Dictionary<string, HashSet<string>>> m_extraChessIdsWithBond;

        [Rva(0xbd70e0)] public void ClearInstCache() { throw new NoImpl(0xbd70e0); }
        [Rva(0xbd7c70)] public void UpdateInsts(Torappu.Battle.AutoChess.PlayerBattleData playerBattleData, int playerIndex) { throw new NoImpl(0xbd7c70); }
        [Rva(0xbd81c0)] public void _AddExtraChessIdsWithBond(int playerIndex, string bondId, int instId) { throw new NoImpl(0xbd81c0); }
        [Rva(0xbd75b0)] public List<BondChessInfo> GetChessInfosWithBond(string bondId, int playerIndex) { throw new NoImpl(0xbd75b0); }
        [Rva(0xbd7230)] public List<string> GetCharBondIdsByInstId(int instId) { throw new NoImpl(0xbd7230); }
        [Rva(0xbd8550)] public ListDict<string, List<string>> _GenerateBasicChessIdsWithBond(int playerIndex) { throw new NoImpl(0xbd8550); }
        [Rva(0xbd71b0)] public List<string> GetCharBasicBondIds(int instId) { throw new NoImpl(0xbd71b0); }
        [Rva(0xbd8970)] public CharBondIndexer() { throw new NoImpl(0xbd8970); }
    }
}
