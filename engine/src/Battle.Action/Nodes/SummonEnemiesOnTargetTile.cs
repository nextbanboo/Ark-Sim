using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesOnTargetTile : ActionNode, IBuffSource
    {
        public ActionTargetType _source;
        public string _enemyKey;
        public int _summonCount;
        public FP _randomOffsetBound;
        public bool _selectTileInSnapshot;
        public bool _useProjectileTraceTargetMapPos;
        public float _delayTime;
        public bool _addBuffToEnemy;
        public bool _unharmful;
        public BuffData _buffToEnemy;
        public MotionMask _checkMotionMode;
        public bool _managedByScheduler;
        public bool _excludeRootTile;

        public override SourceType allowedSource
        {
            [Rva(0x11ea800)] get { return SourceType.ALL; }
        }
        public bool addBuffToEnemy
        {
            [Rva(0x11ea7a0)] get { return _addBuffToEnemy; }
        }
        [Rva(0x11ea650)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11ea650); }
        [Rva(0x11e9e40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e9e40); }
        [Rva(0x11ea700)] public SummonEnemiesOnTargetTile() { throw new NoImpl(0x11ea700); }
    }
}
