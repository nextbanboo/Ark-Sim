using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3ModifyBuffStat : ActionNode
    {
        public Torappu.Battle.SandboxV3.SandboxV3StatType _statType;
        public AttributeModifierData.AttributeModifier.FormulaItemType _formula;
        public float _value;
        public string _valueBbKey;

        public override SourceType allowedSource
        {
            [Rva(0x11d96c0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11d94c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d94c0); }
        [Rva(0x11d9660)] public SandboxV3ModifyBuffStat() { throw new NoImpl(0x11d9660); }
    }
}
