using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ActiveElectricPlant : ActionNode
    {
        public ActionTargetType _target;
        public bool _active;

        public override SourceType allowedSource
        {
            [Rva(0x11dc330)] get { return SourceType.ALL; }
        }
        [Rva(0x11dc120)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dc120); }
        [Rva(0x11dc2d0)] public ActiveElectricPlant() { throw new NoImpl(0x11dc2d0); }
    }
}
