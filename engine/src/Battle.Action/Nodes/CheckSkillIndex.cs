using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckSkillIndex : ActionNode
    {
        public ActionTargetType _ownerType;
        public int _skillIndex;
        public bool _checkTargetHost;

        public override SourceType allowedSource
        {
            [Rva(0x1224690)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x12243c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_ownerType) as Unit;if(u==null)return false;var c=_checkTargetHost?u.FetchHost() as Character:u as Character;return c!=null && c.data.mainSkillIndex>=0 && c.data.mainSkillIndex==_skillIndex; }
        [Rva(0x1224620)] public CheckSkillIndex() { throw new NoImpl(0x1224620); }
    }
}
