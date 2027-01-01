using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RistarRecordDirection : ActionNode
    {
        public ActionTargetType _source;
        public bool _isAura;

        public override SourceType allowedSource
        {
            [Rva(0x11ad460)] get { return SourceType.ALL; }
        }
        [Rva(0x11acfa0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11acfa0); }
        [Rva(0x11ad400)] public RistarRecordDirection() { throw new NoImpl(0x11ad400); }
    }
}
