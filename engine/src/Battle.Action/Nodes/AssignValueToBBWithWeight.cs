using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignValueToBBWithWeight : ActionNode
    {
        public string _blackboardKey;
        public int _weightNum;
        public int _maxWeight;
        public bool _useNum2;
        public int _weightNum2;
        public string _weightNum2Key;

        public override SourceType allowedSource
        {
            [Rva(0x11af950)] get { return SourceType.ALL; }
        }
        [Rva(0x11af660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11af660); }
        [Rva(0x11af8f0)] public AssignValueToBBWithWeight() { throw new NoImpl(0x11af8f0); }
    }
}
