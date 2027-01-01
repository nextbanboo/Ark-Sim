using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateObjectScaleViaRemainingRatio : ActionNode
    {
        public ActionTargetType _ownerType;
        public float _minScale;
        public float _maxScale;
        public Entity.MountPointType _mountPointType;

        public override SourceType allowedSource
        {
            [Rva(0x1196af0)] get { return SourceType.ALL; }
        }
        [Rva(0x1196850)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1196850); }
        [Rva(0x1196a80)] public UpdateObjectScaleViaRemainingRatio() { throw new NoImpl(0x1196a80); }
    }
}
