using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EqualizeTargetHpRatio : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _useSourceHpRatio;
        public float _hpRatio;
        public bool _skipModifierEvent;

        public override SourceType allowedSource
        {
            [Rva(0x125d660)] get { return SourceType.ALL; }
        }
        public bool useSourceHpRatio
        {
            [Rva(0x125d6c0)] get { return _useSourceHpRatio; }
        }
        [Rva(0x125d260)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125d260); }
        [Rva(0x125d5f0)] public EqualizeTargetHpRatio() { throw new NoImpl(0x125d5f0); }
    }
}
