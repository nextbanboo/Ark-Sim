using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act50SideSetRidingCumulatingValid : ActionNode
    {
        public ActionTargetType _targetType;
        public string _envSystemKey;
        public bool _isValid;

        public override SourceType allowedSource
        {
            [Rva(0x10bfbe0)] get { return SourceType.ALL; }
        }
        [Rva(0x10bf990)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bf990); }
        [Rva(0x10bfb50)] public Act50SideSetRidingCumulatingValid() { throw new NoImpl(0x10bfb50); }
    }
}
