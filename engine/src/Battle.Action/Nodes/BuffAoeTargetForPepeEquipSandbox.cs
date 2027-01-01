using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BuffAoeTargetForPepeEquipSandbox : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public FilterUtil.FilterType _filterType;
        public string _intervalKey;
        public TargetOptions _targetOptions;
        public string _filterTag;
        public BuffData _buff;
        public TargetOptions m_targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x12587b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1257e50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1257e50); }
        [Rva(0x1258600)] public bool _ValidateTarget(Entity target) { throw new NoImpl(0x1258600); }
        [Rva(0x1258560)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1258560); }
        [Rva(0x1258710)] public BuffAoeTargetForPepeEquipSandbox() { throw new NoImpl(0x1258710); }
    }
}
