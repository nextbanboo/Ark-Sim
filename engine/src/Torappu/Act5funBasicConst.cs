using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act5funBasicConst
{
    public string storyStageId;
    public string betStageId;
    public int storyRoundNumber;
    public int betRoundNumber;
    public int minFundDrop;
    public int maxFund;

    [Rva(0x52acc0)] public Act5funBasicConst() { }
}
