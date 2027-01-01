using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterCharacterSubPrefession : ActionNode
    {
        public ActionTargetType _sourceType;
        public string[] _keys;

        public override SourceType allowedSource
        {
            [Rva(0x119c510)] get { return SourceType.ALL; }
        }
        [Rva(0x119c2d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119c2d0); }
        [Rva(0x119c4a0)] public FilterCharacterSubPrefession() { throw new NoImpl(0x119c4a0); }
    }
}
