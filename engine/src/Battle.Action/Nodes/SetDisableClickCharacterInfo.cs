using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetDisableClickCharacterInfo : ActionNode
    {
        public ActionTargetType _target;
        public Character.DisableClickCharacterInfoReasonMask _reasonMask;
        public bool _enabled;

        public override SourceType allowedSource
        {
            [Rva(0x127b050)] get { return SourceType.ALL; }
        }
        [Rva(0x127ae80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;c.SetDisableClickCharacterInfo(!_enabled,_reasonMask);return true; }
        [Rva(0x127aff0)] public SetDisableClickCharacterInfo() { throw new NoImpl(0x127aff0); }
    }
}
