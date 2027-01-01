using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDirection : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public JudgeType _judgeType;

        public override SourceType allowedSource
        {
            [Rva(0x120d570)] get { return SourceType.ALL; }
        }
        [Rva(0x120d0c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120d0c0); }
        [Rva(0x120d330)] public Vector2 _GetDirectionVector(Entity entity) { throw new NoImpl(0x120d330); }
        [Rva(0x120d510)] public CheckDirection() { throw new NoImpl(0x120d510); }

        public enum JudgeType
        {
            OPPOSITE = 0,
            EQUAL = 1,
            VERTICAL = 2,
            FACE_TARGET = 3,
        }
    }
}
