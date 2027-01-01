using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeLogExpUseSerializedTrapID : ActionNode
    {
        public string _expKey;
        public string _trapID;

        public override SourceType allowedSource
        {
            [Rva(0x11cec50)] get { return SourceType.ALL; }
        }
        [Rva(0x11cea50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cea50); }
        [Rva(0x11cebf0)] public RoguelikeLogExpUseSerializedTrapID() { throw new NoImpl(0x11cebf0); }
    }
}
