using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEPBreakRecoveryToBB : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x1254b00)] get { return SourceType.ALL; }
        }
        [Rva(0x12549e0)] public bool _IsNotInBreakRecoveryCheck(Entity target) { throw new NoImpl(0x12549e0); }
        [Rva(0x1254870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1254870); }
        [Rva(0x1254aa0)] public AssignEPBreakRecoveryToBB() { throw new NoImpl(0x1254aa0); }
    }
}
