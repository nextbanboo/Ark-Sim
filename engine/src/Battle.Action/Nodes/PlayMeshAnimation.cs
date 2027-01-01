using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class PlayMeshAnimation : ActionNode
    {
        public ActionTargetType _target;
        public string _animation;

        public override SourceType allowedSource
        {
            [Rva(0x1277850)] get { return SourceType.ALL; }
        }
        [Rva(0x12775b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12775b0); }
        [Rva(0x12777e0)] public PlayMeshAnimation() { throw new NoImpl(0x12777e0); }
    }
}
