using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SchedulerWrapper
{
    public Scheduler scheduler;
    public SchedulerState state;
    public bool necessary;
    public MapLayer mapLayer;
    public PlayerSide playerSide;

    public uint startFrameCnt { get; set; }
    [Rva(0x9bbd50)] public static SchedulerWrapper Create(SchedulerPreInitInfo info) { throw new NoImpl(0x9bbd50); }
    [Rva(0x9bbde0)] public void FinishCurrentWave(bool alsoFinishFinalEnemies) { throw new NoImpl(0x9bbde0); }
    [Rva(0x52acc0)] public SchedulerWrapper() { }
}
