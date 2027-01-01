using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ManageTileEffectAssociateWithTargetRoute : ActionNode, IEffectSource
    {
        public ActionTargetType _source;
        public bool _useRouteEndPosition;
        public string _effectKey;
        public bool _isDelete;

        public override SourceType allowedSource
        {
            [Rva(0x12020a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1201cb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1201cb0); }
        [Rva(0x1201fa0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1201fa0); }
        [Rva(0x1202040)] public ManageTileEffectAssociateWithTargetRoute() { throw new NoImpl(0x1202040); }
    }
}
