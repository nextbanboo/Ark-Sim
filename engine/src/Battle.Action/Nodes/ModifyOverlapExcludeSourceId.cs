using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyOverlapExcludeSourceId : ActionNode
    {
        public ActionTargetType _target;
        public List<string> _sourceIds;
        public bool _isRemove;

        public override SourceType allowedSource
        {
            [Rva(0x1276990)] get { return SourceType.ALL; }
        }
        [Rva(0x12767c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12767c0); }
        [Rva(0x1276930)] public ModifyOverlapExcludeSourceId() { throw new NoImpl(0x1276930); }
    }
}
