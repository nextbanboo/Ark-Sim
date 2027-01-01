using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDistance : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public float _radius;
        public string _radiusBbKey;
        public bool _checkCertainPosition;
        public string _rowKey;
        public string _colKey;

        public override SourceType allowedSource
        {
            [Rva(0x120dba0)] get { return SourceType.ALL; }
        }
        [Rva(0x120d880)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120d880); }
        [Rva(0x120daf0)] public CheckDistance() { throw new NoImpl(0x120daf0); }
    }
}
