using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct BattleRoguelikeMeta
{
    public string topicId;
    public int gold;
    public int remainPopulation;
    public int chestCnt;
    public int goldTrapCnt;
    public int san;
    public RoguelikeTopicMode mode;
    public List<AdvancedCharacterInst> tmpCharList;
    public BattlePlayerData exBattlePlayerData;
    public List<RoguelikeGameCharBuffBattleData> charBuffs;
    public List<int> diceRoll;
    public Dictionary<string, int> boxInfo;
    public List<uint> fragmentCarryCharUniqueList;
    public PlayerNodeForesightType foresightType;
    public RoguelikeEventType nodeType;
    public bool isSpecialExpStyle;
    public bool isFailProtect;
    public bool isFragmentWeightLimit;
    public int fragmentCount;
    public bool hasInspiration;
    public int seed;
    public Dictionary<string, float> enemyHpInfo;
    public string battleSnapshot;
    public PlayerRoguelikeZoneType zoneType;
    public RoguelikeSpZoneNodeType spZoneNodeType;
    public string nodeTypeString;
    public Dictionary<string, int> hasCandleHolderBuffCharDict;
    public Dictionary<string, int> employCharDict;
    public int scrapInventoryCount;
    public int scrapInventoryLimit;
    public int scrapInventoryValue;
    public RoguelikeBattleFailDisplay battleFailDisplay;

}
