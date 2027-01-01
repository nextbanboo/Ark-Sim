using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyEnemyGraphicScale : ActionNode
    {
        public ActionTargetType _ownerType;
        public bool _isAdd;
        public float _scaleValue;
        public bool _needMax;
        public float _maxValue;

        public override SourceType allowedSource
        {
            [Rva(0x1276210)] get { return SourceType.ALL; }
        }
        [Rva(0x1275e60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1275e60); }
        [Rva(0x12761a0)] public ModifyEnemyGraphicScale() { throw new NoImpl(0x12761a0); }
    }
}
