using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetEnemyBossCountDown : ActionNode
    {
        public bool _loadFromBlackboard;
        public string _countDownKey;
        public float _countDownTime;
        public bool _disableCountDown;
        public bool _resetIfAlreadyActive;

        public override SourceType allowedSource
        {
            [Rva(0x127ba90)] get { return SourceType.ALL; }
        }
        [Rva(0x127b860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127b860); }
        [Rva(0x127ba00)] public SetEnemyBossCountDown() { throw new NoImpl(0x127ba00); }
    }
}
