using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToAnchorUidCharacter : ActionNode, IBuffSource
    {
        public string _anchorUidKey;
        public BuffData _buff;
        public ActionTargetType _sourceType;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x125bed0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x125bae0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125bae0); }
        [Rva(0x125bdb0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x125bdb0); }
        [Rva(0x125be40)] public CreateBuffToAnchorUidCharacter() { throw new NoImpl(0x125be40); }
    }
}
