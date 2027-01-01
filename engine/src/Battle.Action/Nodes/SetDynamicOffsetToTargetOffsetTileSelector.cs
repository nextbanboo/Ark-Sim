using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetDynamicOffsetToTargetOffsetTileSelector : ActionNode
    {
        public ActionTargetType _ownerType;
        public SharedConsts.Direction _defaultDirection;
        public string _directionKey;
        public int _defaultDistance;
        public string _distanceKey;

        public override SourceType allowedSource
        {
            [Rva(0x128bcc0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x128b9c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128b9c0); }
        [Rva(0x128bc00)] public SetDynamicOffsetToTargetOffsetTileSelector() { throw new NoImpl(0x128bc00); }
    }
}
