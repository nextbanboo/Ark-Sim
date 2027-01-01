using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InterruptCharacterAbility : ActionNode
    {
        public ActionTargetType _charFrom;
        public string _abilityName;
        public bool _needStopAffect;

        public override SourceType allowedSource
        {
            [Rva(0x11164b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1116250)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1116250); }
        [Rva(0x1116440)] public InterruptCharacterAbility() { throw new NoImpl(0x1116440); }
    }
}
