using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxDisableClickCharacterInfo : ActionNode
    {
        public ActionTargetType _target;
        public bool _enabled;

        public override SourceType allowedSource
        {
            [Rva(0x11d1320)] get { return SourceType.ALL; }
        }
        [Rva(0x11d1150)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;c.SetDisableClickCharacterInfo(!_enabled,Character.DisableClickCharacterInfoReasonMask.SANDBOX);return true; }
        [Rva(0x11d12c0)] public SandboxDisableClickCharacterInfo() { throw new NoImpl(0x11d12c0); }
    }
}
