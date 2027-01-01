using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class NightmareShowBuff : ActionNode
    {
        public ActionTargetType _targetType;
        public string _nightmareBuffKey;
        public bool _isSelf;

        public override SourceType allowedSource
        {
            [Rva(0x1102130)] get { return SourceType.ALL; }
        }
        [Rva(0x1101f00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1101f00); }
        [Rva(0x11020d0)] public NightmareShowBuff() { throw new NoImpl(0x11020d0); }
    }
}
