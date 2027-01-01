using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchSourceDirection : ActionNode, IActionNodeSource
    {
        public ActionTargetType _targetType;
        public ActionNode[] _rightNodes;
        public ActionNode[] _leftNodes;
        public ActionNode[] _upNodes;
        public ActionNode[] _downNodes;

        public override SourceType allowedSource
        {
            [Rva(0x127f650)] get { return SourceType.ALL; }
        }
        [Rva(0x127f300)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType);if(e==null)return false;var d=GetActionSourcePos(ref snapshot)-e.mapPosition;if(d.x==0f&&d.y==0f)return false;ActionNode[] a;switch((int)MapUtil.ParseDirection(d,0f)){case 0:a=_upNodes;break;case 1:a=_rightNodes;break;case 2:a=_downNodes;break;case 3:a=_leftNodes;break;default:return false;}return ActionUtil.RunActions(a,sourceType,blackboard,ref snapshot); }
        [Rva(0x127f530)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x127f530); }
        [Rva(0x127f5e0)] public SwitchSourceDirection() { throw new NoImpl(0x127f5e0); }
    }
}
