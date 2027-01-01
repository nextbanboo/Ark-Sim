using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class BattleDataConverter
{
    public const uint MASK_PLAYER_CHARACTER = 2147483648;
    public const uint MASK_PLAYER_TRAP_OR_TOKEN = 1073741824;
    public const uint MASK_PLAYER_ASSIST_CHAR = 536870912;
    public const uint PLAYER_SIDE_SHIFT = 1048576;
    public static uint s_uniqueId;

    [Rva(0xb37e50)] public static BattleCharacterData TouchCharacterData(AdvancedCharacterInst slot, bool isToken, bool isAssistChar, PlayerSide playerSide) { throw new NoImpl(0xb37e50); }
    [Rva(0xb36d40)] public static BattleCharacterData ConvertToCharacterData(AdvancedCharacterInst slot, bool isToken, bool isAssistChar, PlayerSide playerSide, LevelData levelData) { throw new NoImpl(0xb36d40); }
    [Rva(0xb37a20)] public static void OverrideMainSkillBlackboardIfExist(AdvancedCharacterInst slot, bool isToken, ref BattleCharacterData battleCharacterData) { throw new NoImpl(0xb37a20); }
    [Rva(0xb37b00)] public static void OverrideTalentBlackboardIfExist(AdvancedCharacterInst slot, ref BattleCharacterData battleCharacterData) { throw new NoImpl(0xb37b00); }
    [Rva(0xb36ef0)] public static List<BattleCharacterData> ConvertToRuntimeCharacterData(List<AdvancedCharacterInst> slots, bool isToken, bool isAssistChar, PlayerSide playerSide) { throw new NoImpl(0xb36ef0); }
    [Rva(0xb36e20)] public static BattleCharacterData ConvertToRuntimeCharacterData(AdvancedCharacterInst slot, bool isToken, bool isAssistChar, PlayerSide playerSide) { throw new NoImpl(0xb36e20); }
    [Rva(0xb37110)] public static BattleCharacterData ConvertToRuntimeTokenData(BattleCharacterData host, AdvancedCharacterInst slot, PlayerSide playerSide) { throw new NoImpl(0xb37110); }
    [Rva(0xb378e0)] public static List<string> LoadEnemyList(string stageId) { throw new NoImpl(0xb378e0); }
    [Rva(0xb37740)] public static List<string> LoadEnemyListByLevelId(string levelId) { throw new NoImpl(0xb37740); }
    [Rva(0xb37620)] public static List<LevelData.EnemyDataDbReference> LoadEnemyDataList(string stageId) { throw new NoImpl(0xb37620); }
    [Rva(0xb374a0)] public static List<LevelData.EnemyDataDbReference> LoadEnemyDataListByLevelId(string levelId) { throw new NoImpl(0xb374a0); }
    [Rva(0xb36310)] public static BattlePlayerData ConvertToBattlePlayerData(IList<AdvancedCharacterInst> slots, LevelData levelData, LevelData.Difficulty difficulty, AdvancedCharacterInst assistChar, bool isMemory, PlayerSide playerSide, bool resetIdCounterFlag, bool isSkillSelectablePredefined) { throw new NoImpl(0xb36310); }
    [Rva(0xb372b0)] public static BattleCharacterData CreateTokenData(Blackboard blackboard) { throw new NoImpl(0xb372b0); }
    [Rva(0xb371e0)] public static BattleCharacterData ConvertToTokenDataOrNull(BattleCharacterData host, AdvancedCharacterInst slot, PlayerSide playerSide, LevelData levelData) { throw new NoImpl(0xb371e0); }
    [Rva(0xb37f20)] public static bool TryGetPlayerIdByUniqueId(uint uniqueId, bool excludeTokenAndTrap, PlayerSide playerSide, out int playerInstId) { throw new NoImpl(0xb37f20); }
    [Rva(0xb37d10)] public static void Reset(uint uniqueId) { throw new NoImpl(0xb37d10); }
    [Rva(0xb373b0)] public static uint GetCurUniqueId() { throw new NoImpl(0xb373b0); }
    [Rva(0xb39bb0)] public static BattleCharacterData _ConvertToTokenData(BattleCharacterData host, AdvancedCharacterInst slot, PlayerSide playerSide, LevelData levelData, bool generateUniqueId) { throw new NoImpl(0xb39bb0); }
    [Rva(0xb39eb0)] public static BattleCharacterData _ConvertToTokenData(LevelData.PredefinedData.PredefinedCharacter pChar, PlayerSide playerSide, LevelData levelData) { throw new NoImpl(0xb39eb0); }
    [Rva(0xb39de0)] public static BattleCharacterData _ConvertToTokenData(AdvancedCharacterInst slot, int initialCnt, PlayerSide playerSide, LevelData levelData) { throw new NoImpl(0xb39de0); }
    [Rva(0xb37ff0)] public static BattleCharacterData _ConvertInternal(string characterKey, AdvancedCharacterInst slot, bool isToken, bool isAssistChar, string skinId, bool generateUniqueId, PlayerSide playerSide, LevelData levelData) { throw new NoImpl(0xb37ff0); }
    [Rva(0xb37400)] public static uint GetUniqueIdByPlayerId(int playerInstId, bool isCharacter, bool isAssistChar, PlayerSide playerSide) { throw new NoImpl(0xb37400); }
    [Rva(0xb3a130)] public static uint _GetUniqueIdByPlayerId(int playerInstId, bool isCharacter, bool isAssistChar, PlayerSide playerSide) { throw new NoImpl(0xb3a130); }
    [Rva(0xb37de0)] public static uint ShiftByPlayerSide(uint playerInstId, PlayerSide playerSide) { throw new NoImpl(0xb37de0); }
    [Rva(0xb37d70)] public static uint ShiftBackPlayerSide(uint playerInstId, PlayerSide playerSide) { throw new NoImpl(0xb37d70); }
}
