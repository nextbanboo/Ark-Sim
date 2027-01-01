using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CoopApplyRecordDamageToMoveCtrl : ActionNode
    {
        public string _recordKey;
        public bool _useTargetDirect;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1158410)] get { return SourceType.ALL; }
        }
        [Rva(0x1158100)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1158100); }
        [Rva(0x1158380)] public CoopApplyRecordDamageToMoveCtrl() { throw new NoImpl(0x1158380); }
    }
}
