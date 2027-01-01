using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckContainsDeckBuff : ActionNode
    {
        public ActionTargetType _target;
        public string _key;
        public bool _useSpecifiedCardUid;
        public string _cardUidBBKey;

        public override SourceType allowedSource
        {
            [Rva(0x1107ae0)] get { return SourceType.ALL; }
        }
        [Rva(0x1107840)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1107840); }
        [Rva(0x1107a80)] public CheckContainsDeckBuff() { throw new NoImpl(0x1107a80); }
    }
}
