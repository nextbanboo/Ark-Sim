using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffToAllCard : BaseCreateCardBuff
    {
        public bool _exceptOwner;
        public bool _exceptTokenAndTrap;
        public bool _buffAsSource;

        public override SourceType allowedSource
        {
            [Rva(0x110e240)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110de90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110de90); }
        [Rva(0x110e1a0)] public CreateCardBuffToAllCard() { throw new NoImpl(0x110e1a0); }
    }
}
