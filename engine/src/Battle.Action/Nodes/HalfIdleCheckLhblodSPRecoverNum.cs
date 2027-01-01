using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleCheckLhblodSPRecoverNum : ActionNode
    {
        public string _damageKey;
        public string _strideKey;
        public float _stride;
        public string _resultKey;

        public override SourceType allowedSource
        {
            [Rva(0x1189d40)] get { return SourceType.ALL; }
        }
        [Rva(0x1189a80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1189a80); }
        [Rva(0x1189c60)] public HalfIdleCheckLhblodSPRecoverNum() { throw new NoImpl(0x1189c60); }
    }
}
