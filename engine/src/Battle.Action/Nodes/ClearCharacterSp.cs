using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ClearCharacterSp : ActionNode
    {
        public bool _forceFlag;
        public ActionTargetType _charFrom;

        public override SourceType allowedSource
        {
            [Rva(0x125b1b0)] get { return SourceType.ALL; }
        }
        [Rva(0x125ac50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_charFrom) as Character;if(c==null)return false;var m=Modifier.NewSp(-c.sp,c,c);c.ApplyModifier(ref m,_forceFlag);c.spController.ResetSpTimer();return true; }
        [Rva(0x125af60)] public bool _ReduceSpToZero(Character character) { throw new NoImpl(0x125af60); }
        [Rva(0x125b140)] public ClearCharacterSp() { throw new NoImpl(0x125b140); }
    }
}
