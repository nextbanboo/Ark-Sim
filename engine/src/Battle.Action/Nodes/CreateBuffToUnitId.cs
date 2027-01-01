using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToUnitId : ActionNode, IBuffSource
    {
        public ActionTargetType _source;
        public bool _useTargetOptions;
        public TargetOptions _targetOptions;
        public string _unitId;
        public BuffData _buff;
        public string _recordCountKey;
        public int m_recordCount;

        public override SourceType allowedSource
        {
            [Rva(0x110ab20)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110a5a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110a5a0); }
        [Rva(0x110a8d0)] public void _AddBuff(Entity source, Unit target, ref Context.Snapshot snapshot, Blackboard blackboard) { throw new NoImpl(0x110a8d0); }
        [Rva(0x110a830)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x110a830); }
        [Rva(0x110aac0)] public CreateBuffToUnitId() { throw new NoImpl(0x110aac0); }
    }
}
