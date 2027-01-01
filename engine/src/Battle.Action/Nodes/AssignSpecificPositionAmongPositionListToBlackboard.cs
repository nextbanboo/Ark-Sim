using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignSpecificPositionAmongPositionListToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _positionListKey;
        public FilterType _filterType;
        public bool _checkReachable;
        public string _blackboardKey;
        public const string POSITION_FORMAT = "({0},{1})";

        public override SourceType allowedSource
        {
            [Rva(0x12579b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1256f50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1256f50); }
        [Rva(0x12577b0)] public bool _GetPositionList(string input, out List<GridPosition> positionList) { throw new NoImpl(0x12577b0); }
        [Rva(0x1257310)] public bool _FilterPositionList(Enemy target, bool checkReachable, FilterType filterType, List<GridPosition> positionList, out string result) { throw new NoImpl(0x1257310); }
        [Rva(0x1257950)] public AssignSpecificPositionAmongPositionListToBlackboard() { throw new NoImpl(0x1257950); }

        public enum FilterType
        {
            NEAREST_TO_TARGET = 0,
            FARTHEST_TO_TARGET = 1,
        }
    }
}
