using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesOnTileSurroundedByTrapsWithRuntimeNearestEndPointRoute : ActionNode, IBuffSource
    {
        public ActionTargetType _source;
        public MotionMode _motionMode;
        public TileSelector.Options _surroundTilesOptions;
        public string _trapKey;
        public string _enemyKey;
        public int _summonCount;
        public float _randomOffsetBound;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public float _waitTime;
        public bool _managedByScheduler;
        public List<BuffData> _buffs;
        public const string SURROUND_RANGE_ID = "x-5";

        public override SourceType allowedSource
        {
            [Rva(0x1294be0)] get { return SourceType.ALL; }
        }
        [Rva(0x1293f60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1293f60); }
        [Rva(0x1294ab0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1294ab0); }
        [Rva(0x1294b70)] public SummonEnemiesOnTileSurroundedByTrapsWithRuntimeNearestEndPointRoute() { throw new NoImpl(0x1294b70); }
    }
}
