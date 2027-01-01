using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDirectionWithBB : ActionNode
    {
        public ActionTargetType _target;
        public SharedConsts.Direction _direction;
        public JudgeType _judgeType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x120d060)] get { return SourceType.ALL; }
        }
        [Rva(0x120cbc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120cbc0); }
        [Rva(0x120cdf0)] public Vector2 _GetDirectionVector(Entity entity) { throw new NoImpl(0x120cdf0); }
        [Rva(0x120cfd0)] public CheckDirectionWithBB() { throw new NoImpl(0x120cfd0); }

        public enum JudgeType
        {
            OPPOSITE = 0,
            EQUAL = 1,
            VERTICAL = 2,
        }
    }
}
