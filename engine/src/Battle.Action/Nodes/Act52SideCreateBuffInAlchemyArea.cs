using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideCreateBuffInAlchemyArea : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public TargetOptions _targetOptions;
        public BuffData _buffData;
        public bool _excludeTarget;

        public override SourceType allowedSource
        {
            [Rva(0x10c4ef0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c4900)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c4900); }
        [Rva(0x10c4de0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10c4de0); }
        [Rva(0x10c4e80)] public Act52SideCreateBuffInAlchemyArea() { throw new NoImpl(0x10c4e80); }
    }
}
