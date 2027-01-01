using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BlockElementDamage : ActionNode
    {
        public bool _shieldByAnotherSource;
        public string _sourceBuffKey;
        public ActionTargetType _shieldSource;
        public string _shieldBlackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x116ed70)] get { return SourceType.ALL; }
        }
        public bool shieldByAnotherSource
        {
            [Rva(0x116edd0)] get { return _shieldByAnotherSource; }
        }
        [Rva(0x116e880)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x116e880); }
        [Rva(0x116ecc0)] public BlockElementDamage() { throw new NoImpl(0x116ecc0); }
    }
}
