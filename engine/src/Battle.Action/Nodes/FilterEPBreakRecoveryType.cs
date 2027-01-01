using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterEPBreakRecoveryType : ActionNode
    {
        public ActionTargetType _target;
        public ElementType _recoveryType;
        public bool _skipInEPBreakRecoveryCheck;
        public bool _readTypeFromBb;
        public string _bbKey;

        public override SourceType allowedSource
        {
            [Rva(0x1217b00)] get { return SourceType.ALL; }
        }
        [Rva(0x12179a0)] public bool _IsNotInBreakRecoveryCheck(Entity target, ElementType recoverType) { throw new NoImpl(0x12179a0); }
        [Rva(0x12177d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_target);var a=_recoveryType;if(_readTypeFromBb && blackboard!=null && blackboard.TryGetString(_bbKey,out var s) && Misc.TryParseEnum<ElementType>(s,true,out var b))a=b;bool skip=!_skipInEPBreakRecoveryCheck && !x.isInEpBreakRecovery;if(x==null||skip||(int)a==0||(int)a==6)return false;return x.epRecoveryType==a; }
        [Rva(0x1217aa0)] public FilterEPBreakRecoveryType() { throw new NoImpl(0x1217aa0); }
    }
}
