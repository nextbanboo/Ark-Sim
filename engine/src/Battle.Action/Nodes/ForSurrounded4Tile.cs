using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForSurrounded4Tile : ActionNode, IActionNodeSource
    {
        public ActionTargetType _anchorType;
        public SideType _filterSide;
        public ActionNode[] _perCharacterNodes;

        public override SourceType allowedSource
        {
            [Rva(0x11ff970)] get { return SourceType.ALL; }
        }
        [Rva(0x11ff220)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ff220); }
        [Rva(0x11ff880)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11ff880); }
        [Rva(0x11ff900)] public ForSurrounded4Tile() { throw new NoImpl(0x11ff900); }
    }
}
