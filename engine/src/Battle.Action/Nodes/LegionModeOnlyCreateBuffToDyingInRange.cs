using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyCreateBuffToDyingInRange : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public TargetOptions _targetOptions;
        public int _maxNum;
        public BuffData _buffData;

        public override SourceType allowedSource
        {
            [Rva(0x11a5130)] get { return SourceType.ALL; }
        }
        [Rva(0x11a4940)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a4940); }
        [Rva(0x11a5020)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11a5020); }
        [Rva(0x11a50c0)] public LegionModeOnlyCreateBuffToDyingInRange() { throw new NoImpl(0x11a50c0); }
    }
}
