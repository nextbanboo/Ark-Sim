using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterCharacterEvolvePhase : ActionNode
    {
        public ActionTargetType _sourceType;
        public int _phaseLevel;

        public override SourceType allowedSource
        {
            [Rva(0x119bdb0)] get { return SourceType.ALL; }
        }
        [Rva(0x119bbd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_sourceType) as Character;return c!=null && (int)c.data.evolvePhase==_phaseLevel; }
        [Rva(0x119bd40)] public FilterCharacterEvolvePhase() { throw new NoImpl(0x119bd40); }
    }
}
