using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyDuelSummonEnemies : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public string _enemyKey;
        public float _delayTime;
        public bool _managedByScheduler;
        public bool _dontBlockWave;
        public float _randomOffsetBound;
        public bool _useLocalUnharmfulFlag;
        public bool _unharmful;
        public bool _stopSummonIfHostDead;
        public bool _addBuffToEnemy;
        public BuffData _buffToEnemy;
        public MotionMask _checkMotionMode;
        public bool _skipCheckPoint;

        public override SourceType allowedSource
        {
            [Rva(0x11761c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1175950)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1175950); }
        [Rva(0x11760b0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11760b0); }
        [Rva(0x1176150)] public EnemyDuelSummonEnemies() { throw new NoImpl(0x1176150); }
    }
}
