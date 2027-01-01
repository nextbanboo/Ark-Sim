using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishTokenCardBuffByKey : ActionNode
    {
        public string _cardBuffKey;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1114670)] get { return SourceType.ALL; }
        }
        [Rva(0x1114440)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1114440); }
        [Rva(0x1114600)] public FinishTokenCardBuffByKey() { throw new NoImpl(0x1114600); }
    }
}
