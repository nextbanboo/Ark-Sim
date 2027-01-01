using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckAxisRelativeDirection : ActionNode
    {
        public ActionTargetType _origin;
        public ActionTargetType _dest1;
        public ActionTargetType _dest2;
        public PositionType _posType;
        public AxisType _axisType;
        public JudgeType _judgeType;

        public override SourceType allowedSource
        {
            [Rva(0x12089c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1207f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1207f10); }
        [Rva(0x1208490)] public float _GetPositionValue(PositionType posType, AxisType axisType, Entity entity) { throw new NoImpl(0x1208490); }
        [Rva(0x1208150)] public float _GetAxisValue(GridPosition gridPosition, AxisType axisType) { throw new NoImpl(0x1208150); }
        [Rva(0x12082f0)] public float _GetAxisValue(Vector2 mapPosition, AxisType axisType) { throw new NoImpl(0x12082f0); }
        [Rva(0x1208960)] public CheckAxisRelativeDirection() { throw new NoImpl(0x1208960); }

        public enum AxisType
        {
            Horizontal = 0,
            Vertical = 1,
        }

        public enum JudgeType
        {
            OPPOSITE = 0,
            EQUAL = 1,
            OPPOSITE_ALLOW_ZERO = 2,
            EQUAL_ALLOW_ZERO = 3,
        }

        public enum PositionType
        {
            GRID_POSITION = 0,
            MAP_POSITION = 1,
        }
    }
}
