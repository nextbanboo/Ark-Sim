using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckIfSourceGridPosFaceTargetGridPos : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public FaceType _faceType;
        public float _targetColOffset;
        public FaceType _faceIfSameCol;

        public override SourceType allowedSource
        {
            [Rva(0x1213cc0)] get { return SourceType.ALL; }
        }
        [Rva(0x1213a50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1213a50); }
        [Rva(0x1213c60)] public CheckIfSourceGridPosFaceTargetGridPos() { throw new NoImpl(0x1213c60); }

        public enum FaceType
        {
            NONE = 0,
            FRONT = 1,
            BACK = 2,
        }
    }
}
