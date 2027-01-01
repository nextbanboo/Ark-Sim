using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesOnAttackRange : ActionNode, IBuffSource
    {
        public ActionTargetType _source;
        public bool _useTargetAbilitySelector;
        public ActionTargetType _target;
        public string _abilityName;
        public bool _selectTheNearestTileToSource;
        public bool _meanwhileNearestTileToTarget;
        public string _enemyKey;
        public int _summonCount;
        public MotionMode _motionMode;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public float _waitTime;
        public float _spawnOffset;
        public bool _useAttackRangeTilesDirectly;
        public bool _noEndPosition;
        public List<BuffData> _buffs;
        public List<BuffData> _buffsUseTargetAsSource;
        public const int MAX_DISTANCE = 100000;

        public override SourceType allowedSource
        {
            [Rva(0x11e9850)] get { return SourceType.ALL; }
        }
        [Rva(0x11e90f0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11e90f0); }
        [Rva(0x11e8870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e8870); }
        [Rva(0x11e91d0)] public Tile _GetTheNearestTileToSouece(List<Tile> tiles, Unit unit) { throw new NoImpl(0x11e91d0); }
        [Rva(0x11e9460)] public Tile _GetTheNearestTileToSourceThenTarget(List<Tile> tiles, Unit source, Unit target) { throw new NoImpl(0x11e9460); }
        [Rva(0x11e97f0)] public SummonEnemiesOnAttackRange() { throw new NoImpl(0x11e97f0); }
    }
}
