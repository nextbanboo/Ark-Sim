using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideAddAreaSP : ActionNode
    {
        public ActionTargetType _targetType;
        public string _valueKey;
        public int _value;

        public override SourceType allowedSource
        {
            [Rva(0x10b4e20)] get { return SourceType.ALL; }
        }
        [Rva(0x10b4be0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b4be0); }
        [Rva(0x10b4d80)] public Act46SideAddAreaSP() { throw new NoImpl(0x10b4d80); }
    }
}
