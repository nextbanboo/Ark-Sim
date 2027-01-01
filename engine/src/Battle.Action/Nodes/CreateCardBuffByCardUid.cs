using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffByCardUid : BaseCreateCardBuff
    {
        public string _uidKey;
        public ActionTargetType _targetType;

        [Rva(0x110af20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110af20); }
        [Rva(0x110b0b0)] public CreateCardBuffByCardUid() { throw new NoImpl(0x110b0b0); }
    }
}
