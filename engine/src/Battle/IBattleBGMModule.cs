using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IBattleBGMModule : IDisposable
{
    BattleBGMLevel level
    {
        [Rva(0x691cf0)] get { return BattleBGMLevel.LEVEL_DEFAULT; }
    }
    [Rva(0x527f60)] void OnMute(BattleBGMManager.BattleBGMInfo bgmInfo) { }
    [Rva(0x527f60)] void OnResume(BattleBGMManager.BattleBGMInfo bgmInfo) { }
    [Rva(0x527f60)] void OnInterrupt(BattleBGMManager.BattleBGMInfo bgmInfo) { }
}
