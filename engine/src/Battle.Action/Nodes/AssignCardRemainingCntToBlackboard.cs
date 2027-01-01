using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCardRemainingCntToBlackboard : ActionNode
    {
        public string _cardKey;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e0080)] get { return SourceType.ALL; }
        }
        [Rva(0x10dfde0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10dfde0); }
        [Rva(0x10dffd0)] public AssignCardRemainingCntToBlackboard() { throw new NoImpl(0x10dffd0); }
    }
}
