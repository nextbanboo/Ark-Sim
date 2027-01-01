using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesAverageOnTilesToNearestEndPoint : ActionNode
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
        public bool _clampInTilesCnt;
        public List<BuffData> _buffs;
        public List<BuffData> _buffsUseTargetAsSource;

        public override SourceType allowedSource
        {
            [Rva(0x11e63a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e5be0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e5be0); }
        [Rva(0x11e6340)] public SummonEnemiesAverageOnTilesToNearestEndPoint() { throw new NoImpl(0x11e6340); }
    }
}
