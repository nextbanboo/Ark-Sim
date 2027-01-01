using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RegisterMagicCircuitSpAffect : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isTwoEntriesOnly;

        public override SourceType allowedSource
        {
            [Rva(0x11ac5b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ac320)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ac320); }
        [Rva(0x11ac540)] public RegisterMagicCircuitSpAffect() { throw new NoImpl(0x11ac540); }
    }
}
