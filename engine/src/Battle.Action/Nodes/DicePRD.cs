using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DicePRD : ActionNode
    {
        public string _probKey;
        public string _prdKey;
        public string _prdKeyFromBb;
        public const string PRD_KEY_PREFIX = "prd#";

        public override SourceType allowedSource
        {
            [Rva(0x11b3290)] get { return SourceType.ALL; }
        }
        [Rva(0x11b3020)] public float _GetPrdBaseProb(FP prob) { throw new NoImpl(0x11b3020); }
        [Rva(0x11b2ad0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b2ad0); }
        [Rva(0x11b31c0)] public DicePRD() { throw new NoImpl(0x11b31c0); }
    }
}
