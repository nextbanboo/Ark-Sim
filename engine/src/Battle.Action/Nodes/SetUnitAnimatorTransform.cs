using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetUnitAnimatorTransform : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _offsetKey;
        public bool _reset;
        public Vector3 _defaultTransformOffset;

        public override SourceType allowedSource
        {
            [Rva(0x127cd00)] get { return SourceType.ALL; }
        }
        [Rva(0x127c950)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127c950); }
        [Rva(0x127cc70)] public SetUnitAnimatorTransform() { throw new NoImpl(0x127cc70); }
    }
}
