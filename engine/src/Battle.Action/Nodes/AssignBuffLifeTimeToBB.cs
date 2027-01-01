using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBuffLifeTimeToBB : ActionNode
    {
        public string _blackboardKey;
        public BuffType _buffType;

        public override SourceType allowedSource
        {
            [Rva(0x10dfb90)] get { return SourceType.ALL; }
        }
        [Rva(0x10dfa50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10dfa50); }
        [Rva(0x10dfb30)] public AssignBuffLifeTimeToBB() { throw new NoImpl(0x10dfb30); }

        public enum BuffType
        {
            NONE = 0,
            BUFF = 1,
            MAIN_BUFF = 2,
        }
    }
}
