using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RO4DLC2TriggerBossSealTileSkill : ActionNode
    {
        public string _evnSysKey;
        public string _startColKey;
        public string _endColKey;
        public string _intervalKey;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x128b480)] get { return SourceType.ALL; }
        }
        [Rva(0x128b0f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128b0f0); }
        [Rva(0x128b380)] public RO4DLC2TriggerBossSealTileSkill() { throw new NoImpl(0x128b380); }
    }
}
