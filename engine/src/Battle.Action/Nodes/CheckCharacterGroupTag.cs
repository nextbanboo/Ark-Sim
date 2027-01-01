using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterGroupTag : ActionNode
    {
        public ActionTargetType _targetType;
        public string _groupTag;

        public override SourceType allowedSource
        {
            [Rva(0x120a3a0)] get { return SourceType.ALL; }
        }
        [Rva(0x120a180)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character; if(c==null)return false;var tag=blackboard.GetStringOrDefault("tag",_groupTag,false);return !string.IsNullOrEmpty(tag) && c.data!=null && c.data.CheckGroupTag(_groupTag); }
        [Rva(0x120a340)] public CheckCharacterGroupTag() { throw new NoImpl(0x120a340); }
    }
}
