using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyGlobalBuffBlackboard : ActionNode
    {
        public string _globalBuffKey;
        public string _blackboardKey;
        public float _addition;
        public string _maxValKey;
        public bool _tryAddBuffIfModified;

        public override SourceType allowedSource
        {
            [Rva(0x11c0520)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11c00f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c00f0); }
        [Rva(0x11c04c0)] public ModifyGlobalBuffBlackboard() { throw new NoImpl(0x11c04c0); }
    }
}
