using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelData
{
    public List<ActivityEnemyDuelMilestoneItemData> milestoneList;
    public Dictionary<string, ActivityEnemyDuelModeData> modeData;
    public Dictionary<string, ActivityEnemyDuelRoundData> roundData;
    public Dictionary<string, ActivityEnemyDuelPoolData> poolData;
    public Dictionary<string, ActivityEnemyDuelNpcData> npcData;
    public Dictionary<string, ActivityEnemyDuelNpcSelectorGroupData> npcSelectorData;
    public Dictionary<string, ActivityEnemyDuelEnemyData> enemyData;
    public Dictionary<string, ActivityEnemyDuelExtraScoreGroupData> extraScoreData;
    public List<int> basicScores;
    public List<ActivityEnemyDuelAnnounceData> announceData;
    public Dictionary<string, ListDict<string, ActivityEnemyDuelSingleCommentData>> commentData;
    public ActivityEnemyDuelConstData constData;
    public ActivityEnemyDuelConstToastData constToastData;
    public List<ActivityEnemyDuelTipsData> tipsData;
    public List<string> enabledEmoticonThemeIdList;

    [Rva(0x23700b0)] public ActivityEnemyDuelData() { throw new NoImpl(0x23700b0); }
}
