using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class StackByBuffStart : ActionNode
    {
        public string _maxStackKey;
        public string _curStackKey;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11038d0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11035d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_target);var b=snapshot.buff;if(x==null||b==null||b.source==null)return false;var f=x.buffContainer.GetFirstBuffByKeyAndSource(b.key,b.source);if(f==null)return false;int a=f.blackboard.GetIntOrDefault(_curStackKey,0,false);int m=b.blackboard.GetIntOrDefault(_maxStackKey,0,false);f.blackboard.Assign(_curStackKey,MathUtil.Min(a+1,m));f.Trigger(true);return true; }
        [Rva(0x1103810)] public StackByBuffStart() { throw new NoImpl(0x1103810); }
    }
}
