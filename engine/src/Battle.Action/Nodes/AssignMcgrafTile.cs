using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignMcgrafTile : ActionNode
    {
        public TileSelector.Options _options;

        public override SourceType allowedSource
        {
            [Rva(0x126b980)] get { return SourceType.ALL; }
        }
        [Rva(0x126b360)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126b360); }
        [Rva(0x126b600)] public bool _TryAssignTile(Blackboard blackboard, GridPosition candidatePos) { throw new NoImpl(0x126b600); }
        [Rva(0x126b8c0)] public AssignMcgrafTile() { throw new NoImpl(0x126b8c0); }
    }
}
