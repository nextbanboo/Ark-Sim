using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HpRatioToAttributeMul : BaseHpRatioToAttribute
    {
        public override SourceType allowedSource
        {
            [Rva(0x1160fb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1160de0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null||!CalculateFinalValue(blackboard,ref snapshot,out var v))return false;b.TryUpdateAttributeModifier(attributeType,FP.Zero,v);return true; }
        [Rva(0x1160f00)] public HpRatioToAttributeMul() { throw new NoImpl(0x1160f00); }
    }
}
