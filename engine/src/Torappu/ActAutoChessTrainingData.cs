using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActAutoChessTrainingData
{
    public AutoChessTrainingData overrideAutoChessData;
    public ListDict<string, ActAutoChessData.ActAutoChessBandData> bandDataListDict;
    public ListDict<string, ActAutoChessData.ActAutoChessBondInfo> bondInfoDict;
    public Dictionary<string, ActAutoChessData.ActAutoChessGarrisonData> garrisonDataDict;
    public Dictionary<string, ActAutoChessData.ActAutoChessEffectInfoData> effectInfoDataDict;
    public Dictionary<string, ActAutoChessData.ActAutoChessEffectDescParamData> effectDescParamDataDict;
    public Dictionary<string, ActAutoChessData.ActAutoChessSkillInfoData> skillInfoDataDict;
    public Dictionary<string, List<ActAutoChessData.ActAutoChessBuffInfoData>> effectBuffInfoDataDict;
    public Dictionary<string, Dictionary<int, ActAutoChessData.ActAutoChessShopLevelData>> shopLevelDataDict;
    public ListDict<string, ActAutoChessData.ActAutoChessCharChessData> charChessDataDict;
    public ListDict<string, ActAutoChessData.ActAutoChessCharShopChessData> charShopChessDatas;
    public ListDict<string, ActAutoChessData.ActAutoChessTrapChessData> trapChessDataDict;
    public ListDict<string, ActAutoChessData.ActAutoChessTrapShopChessData> trapShopChessDatas;
    public Dictionary<string, string> chessNormalIdLookupDict;
    public Dictionary<string, ActAutoChessData.ActAutoChessEffectChoiceInfoData> effectChoiceInfoDict;
    public Dictionary<string, Dictionary<int, List<ActAutoChessData.ActAutoChessBattleData>>> battleDataDict;
    public Dictionary<string, ActAutoChessData.ActAutochessBossEntry> bossInfoDict;
    public ListDict<string, ActAutoChessData.ActAutochessSpecialEnemyEntry> specialEnemyInfoDict;
    public List<ActAutoChessData.ActAutoChessTrainingNpcData> trainingNpcList;
    public ActAutoChessData.ActAutoChessConstData constData;
    public TrainingConstData trainingConstData;
    public Dictionary<int, List<TrainingShopSlotData>> trainingShopDict;
    public Dictionary<int, TrainingRoundInfoData> trainingRoundInfoDict;
    public Dictionary<string, List<TrainingSpecialChoiceData>> trainingSpecialChoiceDict;
    public Dictionary<int, List<TrainingNpcDeployData>> trainingNpcDeployDict;
    public Dictionary<string, TrainingDiyChessData> trainingDiyChessDict;
    public Dictionary<string, ActAutoChessData.ActAutochessSpecialEnemyTypeEntry> specialEnemyRandomTypeDict;

    [Rva(0x236cc50)] public ActAutoChessTrainingData() { throw new NoImpl(0x236cc50); }

    public partial class AutoChessTrainingData
    {
        public Dictionary<string, AutoChessData.AutoChessBandData> bandDataDict;
        public Dictionary<string, AutoChessData.AutoChessBondInfoData> bondDataDict;
        public Dictionary<string, AutoChessData.AutoChessBossInfoData> bossInfoDict;
        public ListDict<string, AutoChessData.AutoChessRandomEnemyAttributeData> randomEnemyAttributeDict;

        [Rva(0x23774a0)] public AutoChessTrainingData() { throw new NoImpl(0x23774a0); }
    }

    public partial class TrainingConstData
    {
        public string trstageBandId;
        public string trstageBossId;
        public string trStageId;
        public string trainingModeId;
        public List<string> trSpecialEnemyTypes;
        public List<string> trBondIds;
        public List<string> trBannedBondIds;
        public int trStageBossHP;
        public string trInGameDiyChessId;
        public string trInGameBanDiyChessId;

        [Rva(0x52acc0)] public TrainingConstData() { }
    }

    public partial class TrainingShopSlotData
    {
        public int slot;
        public List<string> chessIds;

        [Rva(0x52acc0)] public TrainingShopSlotData() { }
    }

    public partial class TrainingRoundInfoData
    {
        public int round;
        public bool isBossTurn;
        public int baseGoldCnt;

        [Rva(0x52acc0)] public TrainingRoundInfoData() { }
    }

    public partial class TrainingSpecialChoiceData
    {
        public string choiceEventId;
        public int round;
        public int slot;
        public string equipId;
        public string trainingNpcId;

        [Rva(0x52acc0)] public TrainingSpecialChoiceData() { }
    }

    public partial class TrainingNpcDeployData
    {
        public int round;
        public string trainingNpcId;
        public string chessId;
        public Vector2 position;
        public int direction;
        public List<string> equipChessIds;
        public int garrisonLayer;

        [Rva(0x52acc0)] public TrainingNpcDeployData() { }
    }

    public partial class TrainingDiyChessData
    {
        public string chessId;
        public string charId;
        public string tmplId;
        public string skinId;
        public int skillIndex;
        public string uniEquipId;
        public int potentialRank;

        [Rva(0x52acc0)] public TrainingDiyChessData() { }
    }
}
