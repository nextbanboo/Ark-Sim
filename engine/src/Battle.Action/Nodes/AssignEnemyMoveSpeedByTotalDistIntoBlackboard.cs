using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEnemyMoveSpeedByTotalDistIntoBlackboard : ActionNode
    {
        public const string STATE_KEY_PREFIX = "enemy_move_speed_state@";
        public string _blackboardKey;
        public ActionTargetType _targetType;
        public string m_cachedBlackboardKey;
        public string m_lastMoveDistKey;
        public string m_lastSampleDurationKey;
        public string m_lastInvalidSampleCountKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e3cf0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e34c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e34c0); }
        [Rva(0x10e3b20)] public void _InitStateKeys() { throw new NoImpl(0x10e3b20); }
        [Rva(0x10e3c60)] public AssignEnemyMoveSpeedByTotalDistIntoBlackboard() { throw new NoImpl(0x10e3c60); }
    }
}
