using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetAdditonalBuildCondition : ActionNode
    {
        public ActionTargetType _target;
        public BuildableType _buildableType;
        public AdvancedBuildableMask _advancedBuildableMask;
        public bool _additional;

        public override SourceType allowedSource
        {
            [Rva(0x127a410)] get { return SourceType.ALL; }
        }
        [Rva(0x127a220)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;if(_additional)c.SetAdditionalBuildCondition(_buildableType|c.additionalBuildType,c.addtionalMask|_advancedBuildableMask);else c.SetAdditionalBuildCondition(_buildableType,_advancedBuildableMask);return true; }
        [Rva(0x127a3b0)] public SetAdditonalBuildCondition() { throw new NoImpl(0x127a3b0); }
    }
}
