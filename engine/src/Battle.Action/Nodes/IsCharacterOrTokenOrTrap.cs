using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsCharacterOrTokenOrTrap : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x121af50)] get { return SourceType.ALL; }
        }
        [Rva(0x121ada0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return (GetActionTarget(ref snapshot,_targetType) as Character)!=null; }
        [Rva(0x121aee0)] public IsCharacterOrTokenOrTrap() { throw new NoImpl(0x121aee0); }
    }
}
