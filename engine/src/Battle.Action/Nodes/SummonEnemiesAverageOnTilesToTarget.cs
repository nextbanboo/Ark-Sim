using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesAverageOnTilesToTarget : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _spawnOnTarget;
        public string _abilityName;
        public int _summonCnt;
        public string _enemyKey;
        public float _randomOffsetBound;
        public MotionMode _motionMode;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public float _waitTime;
        public bool _managedByScheduler;
        public bool _randomStart;
        public bool _checkTileReachable;
        public bool _avoidObstacleLike;

        public override SourceType allowedSource
        {
            [Rva(0x11e6b00)] get { return SourceType.ALL; }
        }
        [Rva(0x11e6400)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e6400); }
        [Rva(0x11e6aa0)] public SummonEnemiesAverageOnTilesToTarget() { throw new NoImpl(0x11e6aa0); }
    }
}
