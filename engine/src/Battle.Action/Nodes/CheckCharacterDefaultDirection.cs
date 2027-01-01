using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterDefaultDirection : ActionNode
    {
        public ActionTargetType _target;
        public SharedConsts.Direction _direction;
        public bool _useBB;
        public string _bbKey;

        public override SourceType allowedSource
        {
            [Rva(0x120a120)] get { return SourceType.ALL; }
        }
        [Rva(0x1209f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1209f10); }
        [Rva(0x120a090)] public CheckCharacterDefaultDirection() { throw new NoImpl(0x120a090); }
    }
}
