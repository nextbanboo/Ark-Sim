using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxHunterDropItem : ActionNode
    {
        public ActionTargetType _owner;
        public Torappu.Battle.Sandbox.ResDropSourceType _type;
        public Torappu.Battle.Sandbox.SandboxOutput.EnemyDeathDetailType _detailType;

        public override SourceType allowedSource
        {
            [Rva(0x11d1bc0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d1850)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d1850); }
        [Rva(0x11d1b50)] public SandboxHunterDropItem() { throw new NoImpl(0x11d1b50); }
    }
}
