using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ShowOrHideTokenByKey : ActionNode
    {
        public string _tokenKey;
        public bool _isShow;

        public override SourceType allowedSource
        {
            [Rva(0x1205ef0)] get { return SourceType.ALL; }
        }
        [Rva(0x1205d30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1205d30); }
        [Rva(0x1205e90)] public ShowOrHideTokenByKey() { throw new NoImpl(0x1205e90); }
    }
}
