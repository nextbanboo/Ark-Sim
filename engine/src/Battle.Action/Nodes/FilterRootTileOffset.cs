using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterRootTileOffset : ActionNode
    {
        public ActionTargetType _targetType;
        public string _colKey;
        public string _rowKey;
        public int _valueToCompare;
        public string _anotherKeyToCompare;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x12877a0)] get { return SourceType.ALL; }
        }
        [Rva(0x12874a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);if(x==null||x.rootTile==null||!blackboard.TryGetInt(_colKey,out var col)||!blackboard.TryGetInt(_rowKey,out var row))return false;int dx=col-x.rootTile.col;int dy=row-x.rootTile.row;int distance=unchecked((dx<0?-dx:dx)+(dy<0?-dy:dy));var cmp=MathUtil.GetCompareFuncFP(_condType);return cmp((FP)distance,blackboard.GetFpOrDefault(_anotherKeyToCompare,(FP)_valueToCompare,false)); }
        [Rva(0x1287730)] public FilterRootTileOffset() { throw new NoImpl(0x1287730); }
    }
}
