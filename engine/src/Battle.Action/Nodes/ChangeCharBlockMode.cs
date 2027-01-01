using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ChangeCharBlockMode : ActionNode
    {
        public ActionTargetType _target;
        public bool _resetToDefault;
        public MotionMode _blockMode;

        public override SourceType allowedSource
        {
            [Rva(0x1259770)] get { return SourceType.ALL; }
        }
        [Rva(0x1259570)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character; if(c==null)return false; if(_resetToDefault)c.ResetBlockMode();else c.ChangeBlockMode((MotionMode)blackboard.GetIntOrDefault("block_mode",(int)_blockMode,false));return true; }
        [Rva(0x1259710)] public ChangeCharBlockMode() { throw new NoImpl(0x1259710); }
    }
}
