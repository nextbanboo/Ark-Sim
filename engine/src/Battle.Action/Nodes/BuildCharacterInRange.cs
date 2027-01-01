using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BuildCharacterInRange : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public List<GridPosition> _grids;
        public BuildableType _buildableType;
        public ProfessionCategory _professionMask;
        public string _ignoreDeckBuffKey;
        public List<BuffData> _buffs;

        public override SourceType allowedSource
        {
            [Rva(0x12592a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1258810)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1258810); }
        [Rva(0x1259180)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1259180); }
        [Rva(0x1259230)] public BuildCharacterInRange() { throw new NoImpl(0x1259230); }
    }
}
