using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAnimatorHookerReplacePair : ActionNode
    {
        public ActionTargetType _target;
        public SimpleUnitAnimatorHooker.ReplacePair[] _replaceAnimPairs;
        public bool _isOverwrite;
        public bool _modifyCurrentMode;
        public int _modeIndex;

        public override SourceType allowedSource
        {
            [Rva(0x1275b00)] get { return SourceType.ALL; }
        }
        [Rva(0x1275870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_target) as Unit;if(u==null||(_replaceAnimPairs==null||_replaceAnimPairs.Length==0)&&!_isOverwrite||!_modifyCurrentMode&&_modeIndex<0)return false;var hook=u.animatorHooker as SimpleUnitAnimatorHooker;if(!_modifyCurrentMode)hook=u.GetAnimatorHooker(_modeIndex) as SimpleUnitAnimatorHooker;if(hook==null)return false;hook.ChangeReplaceAnimPairs(_replaceAnimPairs,_isOverwrite);return true; }
        [Rva(0x1275a90)] public ModifyAnimatorHookerReplacePair() { throw new NoImpl(0x1275a90); }
    }
}
