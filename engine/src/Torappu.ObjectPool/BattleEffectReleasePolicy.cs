using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public partial class BattleEffectReleasePolicy : IPoolReleasePolicy
{
    public float cooldownSeconds;
    public float idleSeconds;
    public int maxReleasePerCheck;
    public float checkIntervalSeconds;

    [Rva(0x76b790)] public float GetCheckIntervalSeconds() { return checkIntervalSeconds; }
    [Rva(0x2ab3d20)] public int EvaluateReleaseCount(GameObjectPoolStats stats, float now) { throw new NoImpl(0x2ab3d20); }
    [Rva(0x2ab3e30)] public BattleEffectReleasePolicy() { throw new NoImpl(0x2ab3e30); }
}
