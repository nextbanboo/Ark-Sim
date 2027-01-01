using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class InternalEnemyHBData
{
    public SourceApplyWay applyWay;
    public MotionMode motion;
    public string[] enemyTags;
    public int lifePointReduce;
    public EnemyLevelType levelType;
    public int maxHp;
    public int atk;
    public int def;
    public int massLevel;
    public float magicResistance;
    public float moveSpeed;
    public float baseAttackTime;
    public float epDamageResistance;
    public float epResistance;
    public float damageHitratePhysical;
    public float damageHitrateMagical;
    public bool stunImmune;
    public bool sleepImmune;
    public bool frozenImmune;
    public bool levitateImmune;
    public bool disarmedCombatImmune;
    public bool fearedImmune;
    public bool palsyImmune;
    public bool attractImmune;
    public bool teleportImmune;
    public bool groundBoundImmune;

    [Rva(0x52acc0)] public InternalEnemyHBData() { }
}
