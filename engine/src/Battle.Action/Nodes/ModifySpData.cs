using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifySpData : ActionNode
    {
        public ActionTargetType _targetType;
        public string _spCostString;
        public bool _onlyUpdateSpCost;
        public bool _updateSkillSpCostMin;
        public string _assignOldValueKey;
        public string _updateSpCostViaMaxRatioKey;

        public override SourceType allowedSource
        {
            [Rva(0x11182e0)] get { return SourceType.ALL; }
        }
        [Rva(0x1117e50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1117e50); }
        [Rva(0x1118280)] public ModifySpData() { throw new NoImpl(0x1118280); }
    }
}
