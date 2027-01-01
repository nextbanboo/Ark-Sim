using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FaceLOrRToTarget : ActionNode
    {
        public ActionTargetType _ownerType;
        public ActionTargetType _targetType;
        public CheckType _checkType;

        public override SourceType allowedSource
        {
            [Rva(0x1270510)] get { return SourceType.ALL; }
        }
        [Rva(0x1270130)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1270130); }
        [Rva(0x12704a0)] public FaceLOrRToTarget() { throw new NoImpl(0x12704a0); }

        public enum CheckType
        {
            MAP_POSITION = 0,
            GRID_POS = 1,
        }
    }
}
