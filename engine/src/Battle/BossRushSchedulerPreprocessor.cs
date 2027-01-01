using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BossRushSchedulerPreprocessor : Scheduler.SchedulerPreprocessor
{
    public List<LevelData.WaveData> m_waveDatas;

    public List<LevelData.WaveData> waveDatas
    {
        [Rva(0x6bfcb0)] get { return m_waveDatas; }
    }
    [Rva(0x6bf820)] public override void DoPreprocess(LevelData levelData, int? subIndex) { throw new NoImpl(0x6bf820); }
    [Rva(0x6bf7c0)] public override void Dispose() { }
    [Rva(0x6bfbf0)] public BossRushSchedulerPreprocessor() { throw new NoImpl(0x6bfbf0); }
}
