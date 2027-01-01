using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHostContainsBuff : ActionNode
    {
        public ActionTargetType _targetType;
        public string[] _buffKeys;
        public bool isAND;
        public bool m_result;

        public override SourceType allowedSource
        {
            [Rva(0x1213680)] get { return SourceType.ALL; }
        }
        [Rva(0x1213330)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1213330); }
        [Rva(0x1213610)] public CheckHostContainsBuff() { throw new NoImpl(0x1213610); }
    }
}
