using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceCharacterFaceDefaultDirection : ActionNode
    {
        public ActionTargetType _target;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x11863a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11861e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;c.FaceToDirection(_force,false);return true; }
        [Rva(0x1186340)] public ForceCharacterFaceDefaultDirection() { throw new NoImpl(0x1186340); }
    }
}
