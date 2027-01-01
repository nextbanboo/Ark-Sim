using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckConatinsMapTags : ActionNode
    {
        public string[] _mapTags;

        public override SourceType allowedSource
        {
            [Rva(0x1221a60)] get { return SourceType.ALL; }
        }
        [Rva(0x1221940)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1221940); }
        [Rva(0x1221a00)] public CheckConatinsMapTags() { throw new NoImpl(0x1221a00); }
    }
}
