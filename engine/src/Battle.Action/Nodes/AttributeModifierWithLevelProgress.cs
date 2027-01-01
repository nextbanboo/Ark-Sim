using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AttributeModifierWithLevelProgress : ActionNode
    {
        public ActionTargetType _targetType;
        public AttributeType _attributeType;
        public bool _isFinalScale;
        public string _guaranteedPercentageString;
        public string _maxPercentageString;
        public AttributeModifierData.AttributeModifier.FormulaItemType _formulaType;
        public float _levelProgressRatio;

        public override SourceType allowedSource
        {
            [Rva(0x1257df0)] get { return SourceType.ALL; }
        }
        [Rva(0x1257a10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1257a10); }
        [Rva(0x1257d70)] public AttributeModifierWithLevelProgress() { throw new NoImpl(0x1257d70); }
    }
}
