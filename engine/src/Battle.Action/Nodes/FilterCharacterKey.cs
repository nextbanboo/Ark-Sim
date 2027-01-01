using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterCharacterKey : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x119c000)] get { return SourceType.ALL; }
        }
        [Rva(0x119be10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119be10); }
        [Rva(0x119bf90)] public FilterCharacterKey() { throw new NoImpl(0x119bf90); }
    }
}
