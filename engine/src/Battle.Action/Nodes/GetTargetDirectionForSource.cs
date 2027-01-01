using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GetTargetDirectionForSource : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _soureceType;
        public string _targetDirKey;

        public override SourceType allowedSource
        {
            [Rva(0x1272220)] get { return SourceType.ALL; }
        }
        [Rva(0x1271fb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1271fb0); }
        [Rva(0x1272190)] public GetTargetDirectionForSource() { throw new NoImpl(0x1272190); }
    }
}
