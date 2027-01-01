using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleUpgradeTrap : ActionNode
    {
        public ActionTargetType _sourcePosType;
        public ActionTargetType _targetPosType;
        public string _upgradeTrapId;
        public string _upgradeTrapKey;
        public bool _forceSpawn;

        public override SourceType allowedSource
        {
            [Rva(0x11923d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1192030)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1192030); }
        [Rva(0x1192360)] public HalfIdleUpgradeTrap() { throw new NoImpl(0x1192360); }
    }
}
