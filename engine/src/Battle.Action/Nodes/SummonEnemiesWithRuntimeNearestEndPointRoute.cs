using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesWithRuntimeNearestEndPointRoute : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _source;
        public bool _useSnapshotTile;
        public string _enemyKey;
        public int _summonCount;
        public MotionMode _motionMode;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public float _waitTime;
        public bool _summonOnNearestPassableTile;
        public bool _limitTilesInRange;
        public string _rangeId;
        public float _spawnOffset;
        public bool _managedByScheduler;
        public bool _ignoreMissEndPoint;
        public List<BuffData> _buffs;
        public bool _useSourceAsBuffSource;
        public bool _autoMotionMode;
        public bool _noCheckPoint;
        public bool _avoidObstacleLike;

        public override SourceType allowedSource
        {
            [Rva(0x11eb4f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ea860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ea860); }
        [Rva(0x11eb290)] public Tile _FindNearestPassableTile(Blackboard blackboard, Vector3 worldPos, GridPosition gridPosition) { throw new NoImpl(0x11eb290); }
        [Rva(0x11eb200)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11eb200); }
        [Rva(0x11eb410)] public SummonEnemiesWithRuntimeNearestEndPointRoute() { throw new NoImpl(0x11eb410); }
    }
}
