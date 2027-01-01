using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesFollowMyRouteWithBuff : ActionNode, IBuffSource, ICreateBuffNode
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
        public bool _ignoreOffset;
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
        public bool _useRandomDelay;
        public float _randomDelayRange;
        public bool _stopSummonIfHostDead;
        public bool _useOffsetForEach;
        public bool _addNoSourceBuffImmediately;
        public BuffData _noSourceBuff;
        public MotionMask _checkMotionMode;
        public ActionTargetType _buffSource;
        public List<BuffData> _additionalBuff;
        public bool _skipCheckPoint;

        public bool notUseMapPosition
        {
            [Rva(0x11e7c50)] get { return _useMapPosition == false; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11e7bf0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e7150)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e7150); }
        [Rva(0x11e7a50)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11e7a50); }
        [Rva(0x11e7b10)] public SummonEnemiesFollowMyRouteWithBuff() { throw new NoImpl(0x11e7b10); }
    }
}
