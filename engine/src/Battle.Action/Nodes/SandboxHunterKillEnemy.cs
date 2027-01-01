using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxHunterKillEnemy : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _owner;
        public string _huntBuffKey;

        public override SourceType allowedSource
        {
            [Rva(0x11d1e40)] get { return SourceType.ALL; }
        }
        [Rva(0x11d1c20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d1c20); }
        [Rva(0x11d1de0)] public SandboxHunterKillEnemy() { throw new NoImpl(0x11d1de0); }
    }
}
