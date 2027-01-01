using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateProjectileFollowEffect : ActionNode
    {
        public string _projectileKey;
        public string _effectKey;
        public bool _setAsParent;
        public bool _clearOnProjectileStop;
        public bool _clearOnProjectileHit;
        public bool _replaceSameKey;

        public override SourceType allowedSource
        {
            [Rva(0x11b2200)] get { return SourceType.ALL; }
        }
        [Rva(0x11b1fc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b1fc0); }
        [Rva(0x11b2150)] public CreateProjectileFollowEffect() { throw new NoImpl(0x11b2150); }
    }
}
