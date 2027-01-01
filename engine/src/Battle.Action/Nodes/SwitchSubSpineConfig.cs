using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchSubSpineConfig : ActionNode
    {
        public ActionTargetType _target;
        public bool _defaultToRandom;
        public string _indexKey;
        public int _index;

        public override SourceType allowedSource
        {
            [Rva(0x127faf0)] get { return SourceType.ALL; }
        }
        [Rva(0x127f6b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127f6b0); }
        [Rva(0x127fa60)] public SwitchSubSpineConfig() { throw new NoImpl(0x127fa60); }
    }
}
