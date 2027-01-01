using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckIfDamageHasSharedFlags : ActionNode
    {
        public Modifier.SharedFlagIndex _sharedFlags;
        public bool _isUnset;

        public override SourceType allowedSource
        {
            [Rva(0x1213810)] get { return SourceType.ALL; }
        }
        [Rva(0x12136e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { bool set=snapshot.modifier.CheckSharedFlag(_sharedFlags);return _isUnset?!set:set; }
        [Rva(0x12137b0)] public CheckIfDamageHasSharedFlags() { throw new NoImpl(0x12137b0); }
    }
}
