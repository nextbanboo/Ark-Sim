using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToUid : ActionNode, IBuffSource
    {
        public BuffData _buff;
        public ActionTargetType _buffSource;
        public string _uidKey;
        public bool _getStrInsteadOfInt;
        public bool _getFromEnemy;

        public override SourceType allowedSource
        {
            [Rva(0x10fb7f0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10fb480)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10fb480); }
        [Rva(0x10fb6f0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fb6f0); }
        [Rva(0x10fb780)] public CreateBuffToUid() { throw new NoImpl(0x10fb780); }
    }
}
