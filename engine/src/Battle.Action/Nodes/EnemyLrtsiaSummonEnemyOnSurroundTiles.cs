using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyLrtsiaSummonEnemyOnSurroundTiles : ActionNode
    {
        public ActionTargetType _source;
        public bool _useSpecialHost;
        public ActionTargetType _host;
        public string _enemyKey;
        public MotionMode _motionMode;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public float _waitTime;
        public bool _checkTileBBBeforeSummon;
        public string _blackboardKey;
        public float _valueToCompare;
        public CompareType _condType;
        public bool _assignTileBBAfterSummon;
        public float _valueToAssign;
        public bool _checkCharIdBeforeSummon;
        public string[] _forbiddenIds;

        public bool useSpecialHost
        {
            [Rva(0x11df870)] get { return _useSpecialHost; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11df810)] get { return SourceType.ALL; }
        }
        [Rva(0x11df0e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11df0e0); }
        [Rva(0x11df7b0)] public EnemyLrtsiaSummonEnemyOnSurroundTiles() { throw new NoImpl(0x11df7b0); }
    }
}
