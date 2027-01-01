using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffBySourceCard : BaseCreateCardBuff
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;

        [Rva(0x110bbc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110bbc0); }
        [Rva(0x110bf50)] public CreateCardBuffBySourceCard() { throw new NoImpl(0x110bf50); }
    }
}
