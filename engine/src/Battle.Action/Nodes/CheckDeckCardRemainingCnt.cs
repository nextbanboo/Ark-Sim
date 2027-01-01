using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDeckCardRemainingCnt : ActionNode
    {
        public string _cardId;
        public string _cardKeyBlackboard;
        public string _countKey;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x11702b0)] get { return SourceType.ALL; }
        }
        public bool isCardIdNull
        {
            [Rva(0x1170310)] get { throw new NoImpl(0x1170310); }
        }
        [Rva(0x116ffd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x116ffd0); }
        [Rva(0x11701f0)] public CheckDeckCardRemainingCnt() { throw new NoImpl(0x11701f0); }
    }
}
