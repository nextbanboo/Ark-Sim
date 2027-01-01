using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutochessFilterByBuffStackCountWithEffectInstId : ActionNode
    {
        public ActionTargetType _targetType;
        public string _buffKey;
        public int _stackCount;
        public string _stackCountKey;
        public int _stackCountPeeling;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x10d8f70)] get { return SourceType.ALL; }
        }
        [Rva(0x10d8cf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d8cf0); }
        [Rva(0x10d8f00)] public AutochessFilterByBuffStackCountWithEffectInstId() { throw new NoImpl(0x10d8f00); }
    }
}
