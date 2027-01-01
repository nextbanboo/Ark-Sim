using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CoopRecordDefenceBossStatus : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11595b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1159330)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1159330); }
        [Rva(0x1159540)] public CoopRecordDefenceBossStatus() { throw new NoImpl(0x1159540); }
    }
}
