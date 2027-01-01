using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchDirection : ActionNode, IActionNodeSource
    {
        public ActionTargetType _source;
        public SharedConsts.Direction _direction;
        public bool _useCustomDirection;
        public ActionNode[] _rightNodes;
        public ActionNode[] _leftNodes;
        public ActionNode[] _upNodes;
        public ActionNode[] _downNodes;

        public override SourceType allowedSource
        {
            [Rva(0x121c450)] get { return SourceType.ALL; }
        }
        [Rva(0x121c1c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var d=_direction;if(!_useCustomDirection){var x=GetActionTarget(ref snapshot,_source);if(x==null)return false;d=x.direction;}var nodes=(int)d switch{0=>_upNodes,1=>_rightNodes,2=>_downNodes,3=>_leftNodes,_=>null};if((uint)d>3)return false;return ActionUtil.RunActions(nodes,sourceType,blackboard,ref snapshot); }
        [Rva(0x121c340)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x121c340); }
        [Rva(0x121c3f0)] public SwitchDirection() { throw new NoImpl(0x121c3f0); }
    }
}
