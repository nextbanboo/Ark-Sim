using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAttackMaxTarget : ActionNode
    {
        public ActionTargetType _targetType;
        public int _maxTarget;
        public int _modeIndex;

        public override SourceType allowedSource
        {
            [Rva(0x1262080)] get { return SourceType.ALL; }
        }
        [Rva(0x1261e30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1261e30); }
        [Rva(0x1262010)] public ModifyAttackMaxTarget() { throw new NoImpl(0x1262010); }
    }
}
