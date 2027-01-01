using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HideGiantBossUI : ActionNode
    {
        public bool _hide;
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x1272e40)] get { return SourceType.ALL; }
        }
        [Rva(0x1272c50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1272c50); }
        [Rva(0x1272dd0)] public HideGiantBossUI() { throw new NoImpl(0x1272dd0); }
    }
}
