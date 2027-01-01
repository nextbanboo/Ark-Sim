using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxShowToast : ActionNode
    {
        public float _lastTime;
        public bool _useStringTableKey;
        public bool _useNameAsParmInMap;
        public ActionTargetType _target;
        public string _toastKey;

        public override SourceType allowedSource
        {
            [Rva(0x11d6fe0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d6c00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d6c00); }
        [Rva(0x11d6f40)] public SandboxShowToast() { throw new NoImpl(0x11d6f40); }
    }
}
