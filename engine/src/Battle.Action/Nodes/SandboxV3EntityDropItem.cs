using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3EntityDropItem : ActionNode
    {
        public ActionTargetType _target;
        public Torappu.Battle.SandboxV3.ResDropSourceType _sourceType;
        public string _itemIdKey;
        public string _amountKey;
        public int _amount;

        public override SourceType allowedSource
        {
            [Rva(0x11e2b50)] get { return SourceType.ALL; }
        }
        [Rva(0x11e2940)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e2940); }
        [Rva(0x11e2af0)] public SandboxV3EntityDropItem() { throw new NoImpl(0x11e2af0); }
    }
}
