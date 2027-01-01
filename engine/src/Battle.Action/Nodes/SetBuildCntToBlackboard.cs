using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetBuildCntToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x127aa60)] get { return SourceType.ALL; }
        }
        [Rva(0x127a840)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127a840); }
        [Rva(0x127a9f0)] public SetBuildCntToBlackboard() { throw new NoImpl(0x127a9f0); }
    }
}
