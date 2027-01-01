using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49SideExtractCharacter : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b7f20)] get { return SourceType.ALL; }
        }
        [Rva(0x10b79b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b79b0); }
        [Rva(0x10b7d80)] public bool _GainTrap(string trapKey, int cnt, PlayerSide side) { throw new NoImpl(0x10b7d80); }
        [Rva(0x10b7eb0)] public Act49SideExtractCharacter() { throw new NoImpl(0x10b7eb0); }
    }
}
