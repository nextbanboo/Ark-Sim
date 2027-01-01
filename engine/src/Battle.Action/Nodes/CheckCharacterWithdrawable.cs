using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterWithdrawable : ActionNode
    {
        public ActionTargetType _target;
        public bool _isManually;
        public bool _checkClickCharInfo;

        public override SourceType allowedSource
        {
            [Rva(0x120aa50)] get { return SourceType.ALL; }
        }
        [Rva(0x120a860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120a860); }
        [Rva(0x120a9f0)] public CheckCharacterWithdrawable() { throw new NoImpl(0x120a9f0); }
    }
}
