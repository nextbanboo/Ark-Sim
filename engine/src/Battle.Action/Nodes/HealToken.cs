using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HealToken : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _sourceTarget;
        public bool _ignoreHealFree;
        public bool _healByRatio;
        public bool _createEffect;
        public bool _filterTokenMode;
        public List<int> _tokenModes;

        public override SourceType allowedSource
        {
            [Rva(0x11a0b90)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11a0bf0)] get { throw new NoImpl(0x11a0bf0); }
        }
        [Rva(0x11a03b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a03b0); }
        [Rva(0x11a0a70)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x11a0ad0)] public HealToken() { throw new NoImpl(0x11a0ad0); }
    }
}
