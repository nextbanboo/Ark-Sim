using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddTileBlackboard : ActionNode
    {
        public bool _useTargetRootTile;
        public bool _useTargetOldTile;
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public float _addition;
        public string _additionKey;

        public override SourceType allowedSource
        {
            [Rva(0x11f1ba0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f18b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f18b0); }
        [Rva(0x11f1b30)] public AddTileBlackboard() { throw new NoImpl(0x11f1b30); }
    }
}
