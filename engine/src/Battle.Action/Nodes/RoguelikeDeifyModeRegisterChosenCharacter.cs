using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeDeifyModeRegisterChosenCharacter : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11cd770)] get { return SourceType.ALL; }
        }
        [Rva(0x11cd510)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cd510); }
        [Rva(0x11cd700)] public RoguelikeDeifyModeRegisterChosenCharacter() { throw new NoImpl(0x11cd700); }
    }
}
