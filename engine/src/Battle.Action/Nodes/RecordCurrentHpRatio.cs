using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RecordCurrentHpRatio : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _recordKey;
        public bool _needOffset;
        public RecordType _recordType;

        public override SourceType allowedSource
        {
            [Rva(0x12654e0)] get { return SourceType.ALL; }
        }
        [Rva(0x1265230)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1265230); }
        [Rva(0x1265470)] public RecordCurrentHpRatio() { throw new NoImpl(0x1265470); }

        public enum RecordType
        {
            hpRatio = 0,
            hp = 1,
            maxHp = 2,
        }
    }
}
