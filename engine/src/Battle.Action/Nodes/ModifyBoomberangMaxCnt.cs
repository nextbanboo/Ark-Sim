using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyBoomberangMaxCnt : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _reset;

        public override SourceType allowedSource
        {
            [Rva(0x1275e00)] get { return SourceType.ALL; }
        }
        [Rva(0x1275b60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1275b60); }
        [Rva(0x1275d90)] public ModifyBoomberangMaxCnt() { throw new NoImpl(0x1275d90); }
    }
}
