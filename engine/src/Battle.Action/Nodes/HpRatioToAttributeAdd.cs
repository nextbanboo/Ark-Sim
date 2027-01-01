using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HpRatioToAttributeAdd : BaseHpRatioToAttribute
    {
        public override SourceType allowedSource
        {
            [Rva(0x1160d80)] get { return SourceType.ALL; }
        }
        [Rva(0x1160c00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null||!CalculateFinalValue(blackboard,ref snapshot,out var v))return false;b.TryUpdateAttributeModifier(attributeType,v);return true; }
        [Rva(0x1160cd0)] public HpRatioToAttributeAdd() { throw new NoImpl(0x1160cd0); }
    }
}
