using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffOnTileInRange : ActionNode, IBuffSource
    {
        public TargetOptions _targetOptions;
        public string _rangeId;
        public BuffData[] _buffs;
        public SideType _side;
        public bool _hasSource;
        public ActionTargetType _buffSourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1108f70)] get { return SourceType.ALL; }
        }
        [Rva(0x11087b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11087b0); }
        [Rva(0x1108e60)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1108e60); }
        [Rva(0x1108f00)] public CreateBuffOnTileInRange() { throw new NoImpl(0x1108f00); }
    }
}
