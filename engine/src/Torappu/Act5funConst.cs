using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act5funConst
{
    public string storyStageId;
    public string betStageId;
    public int storyRoundnumber;
    public int betRoundnumber;
    public int initialFundStory;
    public int initialFundBet;
    public int minFundDrop;
    public long maxFund;
    public float selectTime;
    public int npcCountInRound;
    public string selectDescription;
    public string selectLeftDescription;
    public string selectRightDescription;
    public string fundDescription;
    public string confirmDescription;
    public string loadingDescription;

    [Rva(0x52acc0)] public Act5funConst() { }
}
