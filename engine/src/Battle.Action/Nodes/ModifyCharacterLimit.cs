using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyCharacterLimit : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _blackboardKey;
        public bool _isMins;
        public bool _getPlayerSideSource;

        public override SourceType allowedSource
        {
            [Rva(0x1117120)] get { return SourceType.ALL; }
        }
        [Rva(0x1116db0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1116db0); }
        [Rva(0x1117090)] public ModifyCharacterLimit() { throw new NoImpl(0x1117090); }
    }
}
