using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddFeverBySourceIfNotFull : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _feverKey;

        public override SourceType allowedSource
        {
            [Rva(0x116ab10)] get { return SourceType.ALL; }
        }
        [Rva(0x116a880)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x116a880); }
        [Rva(0x116aa80)] public AddFeverBySourceIfNotFull() { throw new NoImpl(0x116aa80); }
    }
}
