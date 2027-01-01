using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AttachAsDerivedBuffToMainBuff : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _finishDerivedBuffIfParentFinish;
        public BuffData _buff;

        public override SourceType allowedSource
        {
            [Rva(0x11067a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1106490)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1106490); }
        [Rva(0x1106660)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1106660); }
        [Rva(0x11066f0)] public AttachAsDerivedBuffToMainBuff() { throw new NoImpl(0x11066f0); }
    }
}
