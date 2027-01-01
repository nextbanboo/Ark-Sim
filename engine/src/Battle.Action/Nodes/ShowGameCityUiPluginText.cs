using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ShowGameCityUiPluginText : ActionNode
    {
        public string _indexKey;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1194dd0)] get { return SourceType.ALL; }
        }
        [Rva(0x1194ab0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1194ab0); }
        [Rva(0x1194d40)] public ShowGameCityUiPluginText() { throw new NoImpl(0x1194d40); }
    }
}
