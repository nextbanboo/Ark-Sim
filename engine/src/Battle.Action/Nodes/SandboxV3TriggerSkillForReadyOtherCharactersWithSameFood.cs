using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3TriggerSkillForReadyOtherCharactersWithSameFood : ActionNode
    {
        public ActionTargetType _target;
        public string _runeKey;

        public override SourceType allowedSource
        {
            [Rva(0x11e40f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e3d90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e3d90); }
        [Rva(0x11e4060)] public SandboxV3TriggerSkillForReadyOtherCharactersWithSameFood() { throw new NoImpl(0x11e4060); }
    }
}
