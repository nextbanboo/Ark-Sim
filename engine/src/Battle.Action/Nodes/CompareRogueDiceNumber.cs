using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CompareRogueDiceNumber : ActionNode
    {
        public int _threshold;
        public CompareType _condType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11b1670)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11b1390)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b1390); }
        [Rva(0x11b15e0)] public CompareRogueDiceNumber() { throw new NoImpl(0x11b15e0); }
    }
}
