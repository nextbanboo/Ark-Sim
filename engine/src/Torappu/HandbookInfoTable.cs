using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookInfoTable
{
    public Dictionary<string, HandbookInfoData> handbookDict;
    public Dictionary<string, NPCData> npcDict;
    public Dictionary<string, HandbookTeamMission> teamMissionList;
    public Dictionary<string, HandbookDisplayCondition> handbookDisplayConditionList;
    public Dictionary<string, HandbookStoryStageData> handbookStageData;
    public List<HandbookStageTimeData> handbookStageTime;

    [Rva(0x246e110)] public HandbookInfoTable() { throw new NoImpl(0x246e110); }
}
