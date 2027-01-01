using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RespawnCharacterByCardUid : ActionNode
    {
        public bool _ignoreAdvancedBuildableMask;
        public string _uidKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1278c30)] get { return SourceType.ALL; }
        }
        [Rva(0x1278840)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1278840); }
        [Rva(0x1278bd0)] public RespawnCharacterByCardUid() { throw new NoImpl(0x1278bd0); }
    }
}
