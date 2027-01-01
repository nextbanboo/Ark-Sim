using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class HoleTile : Tile
{
    public override int moveCost
    {
        [Rva(0x909ff0)] get { return 1000000; }
    }
    public override bool isHoleLike
    {
        [Rva(0x909f30)] get { return true; }
    }
    public override bool isObstacleLike
    {
        [Rva(0x909f90)] get { return true; }
    }
    [Rva(0x909b90)] public override void OnEnemyEnter(Enemy enemy) { base.OnEnemyEnter(enemy);if(enemy!=null)enemy.FallDown(this,MotionMode.WALK); }
    [Rva(0x909c70)] public override void OnEnemyMotionModeChanged(Enemy enemy, MotionMode oldMode, MotionMode newMode) { throw new NoImpl(0x909c70); }
    [Rva(0x909ed0)] public HoleTile() { throw new NoImpl(0x909ed0); }
}
