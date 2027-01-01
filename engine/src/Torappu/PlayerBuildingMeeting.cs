using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingMeeting
{
    public List<string> visitedUser;
    public PlayerBuildingMeetingBuff buff;
    public int state;
    public int processPoint;
    public float speed;
    public List<PlayerBuildingMeetingClue> ownStock;
    public List<PlayerBuildingMeetingClue> receiveStock;
    public Dictionary<string, string> board;
    public PlayerBuildingMeetingSocialReward socialReward;
    public int received;
    public PlayerBuildingMeetingInfoShareState infoShare;
    public DateTime lastUpdateTime;
    public PlayerBuildingMeetingClue dailyReward;
    public List<List<int>> presetQueue;
    public PlayerBuildingMessageLeave messageLeave;
    public PlayerBuildingDIYSolution diySolution;

    [Rva(0x2251890)] public PlayerBuildingMeeting() { throw new NoImpl(0x2251890); }
}
