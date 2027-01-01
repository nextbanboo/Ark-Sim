using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHasSp : ActionNode
    {
        public ActionTargetType _ownerType;
        public int _checkHasSp;
        public string _checkKey;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x11f7810)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11f75d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f75d0); }
        [Rva(0x11f7770)] public CheckHasSp() { throw new NoImpl(0x11f7770); }
    }
}
