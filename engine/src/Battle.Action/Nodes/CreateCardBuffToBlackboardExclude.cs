using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffToBlackboardExclude : BaseCreateCardBuff
    {
        public override SourceType allowedSource
        {
            [Rva(0x11deb90)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11de820)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11de820); }
        [Rva(0x11deb30)] public CreateCardBuffToBlackboardExclude() { throw new NoImpl(0x11deb30); }
    }
}
