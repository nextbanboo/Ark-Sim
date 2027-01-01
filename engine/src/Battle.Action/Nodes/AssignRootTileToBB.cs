using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignRootTileToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _assignTargetTokenOrHost;
        public bool _assignGridPosition;
        public string _colKey;
        public string _rowKey;
        public string _xKey;
        public string _yKey;
        public bool _assignAsString;
        public string _bbKey;
        public const string ASSIGN_FORMAT = "({0},{1})";

        public override SourceType allowedSource
        {
            [Rva(0x10e8090)] get { return SourceType.ALL; }
        }
        [Rva(0x10e7c00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);if(x==null)return false;if(_assignTargetTokenOrHost){var c=x as Character;if(c==null)return false;using var l=BattleController.AllocateEntityList_DISPOSE();c.FetchTokenOrHost(1,l,null);if(l.Count==0)return false;x=l[0];}var t=x.rootTile;if(t==null)return false;if(!_assignGridPosition){blackboard.Assign(_xKey,t.x);blackboard.Assign(_yKey,t.y);}else if(_assignAsString)blackboard.Assign(_bbKey,string.Format("({0},{1})",t.row,t.col));else{blackboard.Assign(_colKey,t.col);blackboard.Assign(_rowKey,t.row);}return true; }
        [Rva(0x10e8030)] public AssignRootTileToBB() { throw new NoImpl(0x10e8030); }
    }
}
