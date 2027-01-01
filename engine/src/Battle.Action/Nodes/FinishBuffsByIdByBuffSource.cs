using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishBuffsByIdByBuffSource : ActionNode
    {
        public string _buffKey;
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public bool _alsoClearNullSource;
        public bool _alsoClearWhenSourceIsNull;
        public bool _useSourceHost;

        public override SourceType allowedSource
        {
            [Rva(0x10ff080)] get { return SourceType.ALL; }
        }
        [Rva(0x10fee50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10fee50); }
        [Rva(0x10ff010)] public FinishBuffsByIdByBuffSource() { throw new NoImpl(0x10ff010); }
    }
}
