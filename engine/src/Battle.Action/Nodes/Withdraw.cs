using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Withdraw : ActionNode
    {
        public bool _withdrawSource;
        public bool _switchToDeadState;
        public bool _force;
        public bool _needLog;

        public override SourceType allowedSource
        {
            [Rva(0x111bc60)] get { return SourceType.ALL; }
        }
        [Rva(0x111ba60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=(_withdrawSource?snapshot.source:snapshot.target) as Character;if(c==null)return false;c.Withdraw(_switchToDeadState,_force,false,_needLog);return true; }
        [Rva(0x111bc00)] public Withdraw() { throw new NoImpl(0x111bc00); }
    }
}
