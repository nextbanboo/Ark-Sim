using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RandomSetter : ActionNode
    {
        public string _targetKey;
        public bool _convertToInt;
        public string m_minKey;
        public string m_maxKey;

        public string minKey
        {
            [Rva(0x11c2b40)] get { throw new NoImpl(0x11c2b40); }
        }
        public string maxKey
        {
            [Rva(0x11c2aa0)] get { throw new NoImpl(0x11c2aa0); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11c2a40)] get { return SourceType.ALL; }
        }
        [Rva(0x11c2650)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c2650); }
        [Rva(0x11c29e0)] public RandomSetter() { throw new NoImpl(0x11c29e0); }
    }
}
