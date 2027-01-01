using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffFilterByTag : BaseCreateCardBuff
    {
        public string _tag;

        public override SourceType allowedSource
        {
            [Rva(0x110d380)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110d0a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110d0a0); }
        [Rva(0x110d2e0)] public CreateCardBuffFilterByTag() { throw new NoImpl(0x110d2e0); }
    }
}
