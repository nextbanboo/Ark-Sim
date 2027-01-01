using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateGlobalBuffByKey : ActionNode
    {
        public string _globalBuffPrefabKey;
        public string _globalBuffKey;
        public bool _tryAddBuffImmediately;

        public override SourceType allowedSource
        {
            [Rva(0x1111160)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1110e60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1110e60); }
        [Rva(0x1111100)] public CreateGlobalBuffByKey() { throw new NoImpl(0x1111100); }
    }
}
