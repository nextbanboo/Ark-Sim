using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBuffValueAccumulateByKeyFromAllBuffs : ActionNode
    {
        public ActionTargetType _targetType;
        public string _buffKey;
        public string _buffBbKey;
        public string _writeKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f05d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10f0430)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f0430); }
        [Rva(0x10f0570)] public AssignBuffValueAccumulateByKeyFromAllBuffs() { throw new NoImpl(0x10f0570); }
    }
}
