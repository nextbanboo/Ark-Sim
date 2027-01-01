using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHeightTypeInRange : ActionNode
    {
        public ActionTargetType m_sourceType;
        public TileData.HeightType _targetTileType;
        public string _rangeId;
        public int _checkCnt;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x12132d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1212ee0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,m_sourceType);if(x==null||blackboard==null)return false;var rid=blackboard.GetStringOrDefault("range_id",_rangeId,true);using var tiles=LitePhysicsUtil.FindTilesInBox_DISPOSE(rid,x.gridPosition,x.direction,new Func<Tile,bool>(_Execute_b__7_0));var n=blackboard.GetIntOrDefault("cnt",_checkCnt,false);return MathUtil.GetCompareFuncFP(_condType)((FP)tiles.Count,(FP)n); }
        [Rva(0x1213220)] public CheckHeightTypeInRange() { throw new NoImpl(0x1213220); }
        [Rva(0x12131f0)] public bool _Execute_b__7_0(Tile tile) { return tile.heightType==_targetTileType; }
    }
}
