using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToUnitInCurrentMapLayer : ActionNode, IBuffSource
    {
        public ActionTargetType _source;
        public TargetOptions _targetOptions;
        public BuffData _buff;

        public override SourceType allowedSource
        {
            [Rva(0x10fbea0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10fb850)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10fb850); }
        [Rva(0x10fbca0)] public void _AddBuff(Entity source, Unit target, ref Context.Snapshot snapshot, Blackboard blackboard) { throw new NoImpl(0x10fbca0); }
        [Rva(0x10fbc00)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fbc00); }
        [Rva(0x10fbe40)] public CreateBuffToUnitInCurrentMapLayer() { throw new NoImpl(0x10fbe40); }
    }
}
