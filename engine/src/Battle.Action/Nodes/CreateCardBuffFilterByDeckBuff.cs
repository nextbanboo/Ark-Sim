using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffFilterByDeckBuff : BaseCreateCardBuff
    {
        public string _buffKey;

        public override SourceType allowedSource
        {
            [Rva(0x110cc10)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110c920)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110c920); }
        [Rva(0x110cb70)] public CreateCardBuffFilterByDeckBuff() { throw new NoImpl(0x110cb70); }
    }
}
