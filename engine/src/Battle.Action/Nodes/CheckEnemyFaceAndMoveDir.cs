using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyFaceAndMoveDir : ActionNode
    {
        public ActionTargetType _target;
        public CheckType _checkType;

        public override SourceType allowedSource
        {
            [Rva(0x120ea60)] get { return SourceType.ALL; }
        }
        [Rva(0x120e7d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120e7d0); }
        [Rva(0x120ea00)] public CheckEnemyFaceAndMoveDir() { throw new NoImpl(0x120ea00); }

        public enum CheckType
        {
            SAME = 0,
            OPPOSITE = 1,
        }
    }
}
