using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToCardUidCharacter : ActionNode, IBuffSource
    {
        public BuffData _buff;
        public ActionTargetType _buffSource;
        public string _cardUidKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f91d0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10f8c70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f8c70); }
        [Rva(0x10f90d0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10f90d0); }
        [Rva(0x10f9160)] public CreateBuffToCardUidCharacter() { throw new NoImpl(0x10f9160); }
    }
}
