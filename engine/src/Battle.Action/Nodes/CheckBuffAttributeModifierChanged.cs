using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBuffAttributeModifierChanged : ActionNode
    {
        public ActionTargetType _sourceType;
        public AttributeType _sourceAttributeType;
        public AttributeType _buffAttributeType;
        public AttributeModifierData.AttributeModifier.FormulaItemType _formulaType;
        public bool _useFirstDerivedBuff;

        public override SourceType allowedSource
        {
            [Rva(0x1157340)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1156f50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1156f50); }
        [Rva(0x11572d0)] public CheckBuffAttributeModifierChanged() { throw new NoImpl(0x11572d0); }
    }
}
