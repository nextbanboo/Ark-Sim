using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckInProjectileRange : ActionNode
    {
        public ActionTargetType _targetType;
        public string _tagKey;
        public string _rangeKey;
        public string _dirKey;

        public override SourceType allowedSource
        {
            [Rva(0x11b0320)] get { return SourceType.ALL; }
        }
        [Rva(0x11afec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11afec0); }
        [Rva(0x11b02b0)] public CheckInProjectileRange() { throw new NoImpl(0x11b02b0); }
    }
}
