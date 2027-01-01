using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemyWithRuntimeRoute : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _useSpecialHost;
        public ActionTargetType _host;
        public bool _useRandomEnemy;
        public string _enemyKey;
        public MotionMode _motionMode;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public float _waitTime;
        public float _spawnOffset;
        public bool _selectTileInSnapshot;
        public bool _sourceTileViaBb;
        public string _sourceRowKey;
        public string _sourceColKey;
        public bool _summonOnNearestPassableTile;
        public List<BuffData> _buffs;
        public bool _useSourceEndPosition;
        public bool _targetTileViaBb;
        public string _targetRowKey;
        public string _targetColKey;
        public bool _avoidHighland;
        public bool _noEndPosition;
        public bool _force;
        public ActionTargetType _addBuffsSource;
        public bool _changeSpawnCertainPos;
        public int _spawnCertainOffsetX;
        public int _spawnCertainOffsetY;

        public bool useSpecialHost
        {
            [Rva(0x11edbe0)] get { return _useSpecialHost; }
        }
        public bool changeSpawnCertainPos
        {
            [Rva(0x11edb80)] get { return _changeSpawnCertainPos; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11edb20)] get { return SourceType.ALL; }
        }
        [Rva(0x11ecf00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ecf00); }
        [Rva(0x11ed940)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11ed940); }
        [Rva(0x11ed9d0)] public SummonEnemyWithRuntimeRoute() { throw new NoImpl(0x11ed9d0); }
    }
}
