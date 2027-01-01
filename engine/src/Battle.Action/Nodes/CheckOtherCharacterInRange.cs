using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckOtherCharacterInRange : ActionNode
    {
        public ActionTargetType _source;
        public string _rangeId;

        public override SourceType allowedSource
        {
            [Rva(0x1214c40)] get { return SourceType.ALL; }
        }
        [Rva(0x1214900)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1214900); }
        [Rva(0x1214be0)] public CheckOtherCharacterInRange() { throw new NoImpl(0x1214be0); }
    }
}
