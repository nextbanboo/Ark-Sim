using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexModeData
{
    public string modeId;
    public int modeNumId;
    public bool isMultiplayer;
    public int numMax;
    public int battleNpcCount;
    public bool isMatching;
    public int maxRoundNumber;
    public int stageTimeMax;
    public int characterLimit;
    public ArkdexModeType modeType;
    public List<string> stageIds;
    public string modeName;
    public string modeHint;
    public string matchingIconId;

    [Rva(0x23731b0)] public ArkdexModeData() { throw new NoImpl(0x23731b0); }
}
