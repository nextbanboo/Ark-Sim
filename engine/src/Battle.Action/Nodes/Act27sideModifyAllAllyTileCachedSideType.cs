using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act27sideModifyAllAllyTileCachedSideType : ActionNode, IEffectSource
    {
        public string _effectKey;

        public override SourceType allowedSource
        {
            [Rva(0x10abd30)] get { return SourceType.ALL; }
        }
        [Rva(0x10ab900)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ab900); }
        [Rva(0x10abc30)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x10abc30); }
        [Rva(0x10abcd0)] public Act27sideModifyAllAllyTileCachedSideType() { throw new NoImpl(0x10abcd0); }
    }
}
