using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateCachedBuffToCastTargets : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x11ae9e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ae710)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ae710); }
        [Rva(0x11ae950)] public UpdateCachedBuffToCastTargets() { throw new NoImpl(0x11ae950); }
    }
}
