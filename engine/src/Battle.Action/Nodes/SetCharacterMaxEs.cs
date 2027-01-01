using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetCharacterMaxEs : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public float _maxEsRatio;

        public override SourceType allowedSource
        {
            [Rva(0x1165a20)] get { return SourceType.ALL; }
        }
        [Rva(0x11657e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11657e0); }
        [Rva(0x11659c0)] public SetCharacterMaxEs() { throw new NoImpl(0x11659c0); }
    }
}
