using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBuffRemainingTime : ActionNode
    {
        public ActionTargetType _ownerType;
        public bool _useSnapshotBuff;
        public string _buffKey;
        public CompareType _condType;
        public string _checkTimeKey;
        public float _checkTime;

        public override SourceType allowedSource
        {
            [Rva(0x1209470)] get { return SourceType.ALL; }
        }
        [Rva(0x1209360)] public bool NotUseSnapshotBuff() { return _useSnapshotBuff == false; }
        [Rva(0x1209110)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1209110); }
        [Rva(0x12093c0)] public CheckBuffRemainingTime() { throw new NoImpl(0x12093c0); }
    }
}
