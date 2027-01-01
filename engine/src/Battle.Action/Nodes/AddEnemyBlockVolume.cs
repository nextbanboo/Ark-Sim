using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddEnemyBlockVolume : ActionNode
    {
        public ActionTargetType _targetType;
        public int _additionVolume;
        public bool _isMinus;

        public override SourceType allowedSource
        {
            [Rva(0x1151910)] get { return SourceType.ALL; }
        }
        [Rva(0x1151710)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1151710); }
        [Rva(0x11518b0)] public AddEnemyBlockVolume() { throw new NoImpl(0x11518b0); }
    }
}
