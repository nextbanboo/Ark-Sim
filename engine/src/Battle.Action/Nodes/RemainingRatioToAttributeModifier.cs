using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RemainingRatioToAttributeModifier : ActionNode
    {
        public AttributeType _attributeType;
        public AttributeModifierData.AttributeModifier.FormulaItemType _formulaType;
        public bool _isInversed;
        public float _endTime;

        public override SourceType allowedSource
        {
            [Rva(0x1102b50)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1102690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1102690); }
        [Rva(0x1102ae0)] public RemainingRatioToAttributeModifier() { throw new NoImpl(0x1102ae0); }
    }
}
