using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBuildableTypeOfCharacterRootTile : ActionNode
    {
        public ActionTargetType _targetType;
        public BuildableType _buildableType;
        public bool _filterAllUnit;

        public override SourceType allowedSource
        {
            [Rva(0x1220090)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x121fe40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121fe40); }
        [Rva(0x1220020)] public CheckBuildableTypeOfCharacterRootTile() { throw new NoImpl(0x1220020); }
    }
}
