using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffUseCardUidAsSource : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public ActionTargetType _buffOwner;
        public bool _isDerivedBuff;
        public bool _useStringUid;

        public override SourceType allowedSource
        {
            [Rva(0x10fd180)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10fcab0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10fcab0); }
        [Rva(0x10fce80)] public Entity _GetSourceByCardUidInBlackboard(Blackboard blackboard) { throw new NoImpl(0x10fce80); }
        [Rva(0x10fcca0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fcca0); }
        [Rva(0x10fcd30)] public string TryHookEffect(ref Context.Snapshot snapshot, string originalEffect) { throw new NoImpl(0x10fcd30); }
        [Rva(0x10fd0d0)] public CreateBuffUseCardUidAsSource() { throw new NoImpl(0x10fd0d0); }
    }
}
