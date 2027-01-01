using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoForModifierRealDelta : ActionNode
    {
        public ActionTargetType _target;
        public string _key;
        public bool _cacheLogKey;
        public string m_cachedKey;

        public override SourceType allowedSource
        {
            [Rva(0x10ed0a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10eccf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10eccf0); }
        [Rva(0x10ed030)] public LogExtraBattleInfoForModifierRealDelta() { throw new NoImpl(0x10ed030); }
    }
}
