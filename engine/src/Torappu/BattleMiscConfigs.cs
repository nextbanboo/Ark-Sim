using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BattleMiscConfigs
{
    public int palsyLimitedStackCnt;
    public string palsyOverflowEffect;
    public float defaultDozeAnimPlaybackSpeed;
    public string defaultDozeAnim;
    public string slowDownTemplateKey;
    public AutoChessBattleMiscConfig autoChessMiscConfig;
    public List<float> prdBaseProbs;

    [Rva(0x1acafd0)] public BattleMiscConfigs() { throw new NoImpl(0x1acafd0); }
}
