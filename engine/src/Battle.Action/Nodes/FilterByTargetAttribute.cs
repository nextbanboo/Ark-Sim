using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByTargetAttribute : ActionNode
    {
        public ActionTargetType _target;
        public CompareType _condType;
        public AttributeType _attributeType;
        public int _value;
        public bool _useFloat;
        public float _valueFP;

        public override SourceType allowedSource
        {
            [Rva(0x11fd390)] get { return SourceType.ALL; }
        }
        [Rva(0x11fd140)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fd140); }
        [Rva(0x11fd320)] public FilterByTargetAttribute() { throw new NoImpl(0x11fd320); }
    }
}
