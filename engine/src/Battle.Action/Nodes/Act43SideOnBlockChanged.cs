using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act43SideOnBlockChanged : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isActivate;

        public override SourceType allowedSource
        {
            [Rva(0x10b2c70)] get { return SourceType.ALL; }
        }
        [Rva(0x10b2a80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b2a80); }
        [Rva(0x10b2c00)] public Act43SideOnBlockChanged() { throw new NoImpl(0x10b2c00); }
    }
}
