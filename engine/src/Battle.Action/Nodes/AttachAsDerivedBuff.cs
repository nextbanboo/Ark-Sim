using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AttachAsDerivedBuff : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _sourceType;
        public string _buffKey;
        public bool _loadFromBlackboard;
        public bool _finishDerivedBuffIfParentFinish;
        public BuffData _buff;
        public bool _useSnapshotSource;
        public bool _filterBuffBySource;
        public bool _useParentBuffSource;
        public ActionTargetType _parentBuffSource;
        public bool _createBuffBySource;
        public ActionTargetType _createBuffSource;
        public ActionTargetType _buffSourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1106c60)] get { return SourceType.ALL; }
        }
        [Rva(0x1106800)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1106800); }
        [Rva(0x1106b10)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1106b10); }
        [Rva(0x1106ba0)] public AttachAsDerivedBuff() { throw new NoImpl(0x1106ba0); }
    }
}
