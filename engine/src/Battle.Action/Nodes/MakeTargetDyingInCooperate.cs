using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MakeTargetDyingInCooperate : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11619a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11617d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11617d0); }
        [Rva(0x1161930)] public MakeTargetDyingInCooperate() { throw new NoImpl(0x1161930); }
    }
}
