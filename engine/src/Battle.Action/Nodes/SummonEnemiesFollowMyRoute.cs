using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesFollowMyRoute : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _source;
        public string _enemyKey;
        public int _summonCount;
        public float _delayTime;
        public bool _managedByScheduler;
        public bool _managedBySchedulerIfHarmful;
        public bool _dontBlockWave;
        public bool _trySummonOutsideWhenInObstacle;
        public float _randomOffsetBound;
        public MotionMask _passableMask;
        public bool _onlySummonOneInTheSamePlace;
        public bool _useOffsetInBB;
        public string _offsetXKey;
        public string _offsetYKey;
        public Vector2 _offset;
        public bool _useLocalUnharmfulFlag;
        public bool _unharmful;
        public bool _useMapPosition;
        public bool _spawnOnHostRootTile;
        public bool _useTargetPosition;
        public ActionTargetType _targetType;
        public bool _spawnOnMyRouteWithDistance;
        public bool _useRandomDelay;
        public float _randomDelayRange;
        public bool _stopSummonIfHostDead;
        public bool _useOffsetForEach;
        public bool _addBuffToEnemy;
        public BuffData _buffToEnemy;
        public MotionMask _checkMotionMode;
        public bool _skipCheckPoint;

        public bool addBuffToEnemy
        {
            [Rva(0x11e8750)] get { return _addBuffToEnemy; }
        }
        public bool notUseMapPosition
        {
            [Rva(0x11e8810)] get { return _useMapPosition == false; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11e87b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e7cb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e7cb0); }
        [Rva(0x11e8630)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11e8630); }
        [Rva(0x11e86e0)] public SummonEnemiesFollowMyRoute() { throw new NoImpl(0x11e86e0); }
    }
}
