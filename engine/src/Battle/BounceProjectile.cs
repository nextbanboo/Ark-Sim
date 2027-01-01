using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BounceProjectile : Projectile
{
    public LifeType _lifeTimeType;
    public float _lifeTime;

    public override bool stopAfterMaxHit
    {
        [Rva(0x94c310)] get { return false; }
    }
    public override bool stopAfterFirstHit
    {
        [Rva(0x94c2b0)] get { return false; }
    }
    public override bool stopWhenSourceInvalid
    {
        [Rva(0x94c370)] get { return false; }
    }
    public override bool alwaysHitTraceTargetInTheEnd
    {
        [Rva(0x94c190)] get { return false; }
    }
    public override bool alwaysHitTraceTargetWhenReached
    {
        [Rva(0x94c1f0)] get { return false; }
    }
    public override bool alwaysReachInTheEnd
    {
        [Rva(0x94c250)] get { return false; }
    }
    [Rva(0x94bfb0)] public override float GetLifeTime() { return Misc.GetLifeValue(_lifeTime,_lifeTimeType,(float)Consts.LARGE_TIME); }
    [Rva(0x94c0b0)] public override int GetMaxHitNum() { return 128; }
    [Rva(0x94bf40)] public override bool CheckTargetAlreadyHitAndUpdate(Entity target) { return false; }
    [Rva(0x94c120)] public BounceProjectile() { throw new NoImpl(0x94c120); }
}
