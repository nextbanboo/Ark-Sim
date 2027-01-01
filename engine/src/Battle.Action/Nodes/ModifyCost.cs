using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyCost : ActionNode
    {
        public ActionTargetType _sourceType;
        public bool _forceToDisplayNumber;
        public bool _forceToDisplayNegativeNumber;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x1117620)] get { return SourceType.ALL; }
        }
        [Rva(0x11173f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var source=GetActionTarget(ref snapshot,_sourceType);int value=blackboard.GetIntOrDefault(_blackboardKey,0,true);if(BattleController.instance.ModifyCost(value,source,source==null?0:source.playerSide,_forceToDisplayNumber,_forceToDisplayNegativeNumber,false,false,false))BattleController.instance.logger.OnCostUnnaturalRecovered(value);return true; }
        [Rva(0x1117590)] public ModifyCost() { throw new NoImpl(0x1117590); }
    }
}
