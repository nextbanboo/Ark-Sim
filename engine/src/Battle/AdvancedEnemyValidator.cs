using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedEnemyValidator : TargetValidator
{
    public EnemyLevelMask _enemyLevelMask;
    public MotionMask _motionMask;
    public bool _allowNoneApplyWay;
    public SourceApplyWay _applyWay;
    public bool _checkIsBlockedByOwner;

    [Rva(0xab26e0)] public override bool Validate(Entity target) { if(!base.Validate(target))return false;var e=target as Enemy;if(e==null)return false;int l=(1<<(int)e.data.levelType)&(int)_enemyLevelMask;int m=(1<<(int)e.changeableMotionMode)&(int)_motionMask;bool way=_allowNoneApplyWay&&e.allApplyWay==0||(int)(_applyWay&e.allApplyWay)>0;bool blocked=!_checkIsBlockedByOwner||(e.blocker!=null&&e.blocker.Equals(owner));return blocked&&(m>0&&l>0&&way); }
    [Rva(0xab2950)] public AdvancedEnemyValidator() { throw new NoImpl(0xab2950); }
}
