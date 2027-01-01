using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceCharacterAnimatorFaceFront : ActionNode
    {
        public bool _FroceFaceFront;

        public override SourceType allowedSource
        {
            [Rva(0x1186180)] get { return SourceType.ALL; }
        }
        [Rva(0x1185f20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=snapshot.target as Unit;if(u==null)return false;var a=u.animator as CharacterAnimator;if(a==null)return false;a.forceFaceFront=_FroceFaceFront;return true; }
        [Rva(0x1186120)] public ForceCharacterAnimatorFaceFront() { throw new NoImpl(0x1186120); }
    }
}
