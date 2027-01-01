using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsPropLikeStaticBlockToken : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x122ce60)] get { return SourceType.ALL; }
        }
        [Rva(0x122ccb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122ccb0); }
        [Rva(0x122cdf0)] public IsPropLikeStaticBlockToken() { throw new NoImpl(0x122cdf0); }
    }
}
