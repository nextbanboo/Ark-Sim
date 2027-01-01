using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ManageTileEffectOneLine : ActionNode, IEffectSource
    {
        public ActionTargetType _source;
        public bool _positionUseBlackboard;
        public string _rowKey;
        public string _colKey;
        public LineType _lineType;
        public string _effectKey;
        public bool _isDelete;

        public override SourceType allowedSource
        {
            [Rva(0x1202730)] get { return SourceType.ALL; }
        }
        [Rva(0x1202100)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1202100); }
        [Rva(0x1202630)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1202630); }
        [Rva(0x12026d0)] public ManageTileEffectOneLine() { throw new NoImpl(0x12026d0); }

        public enum LineType
        {
            ROW = 0,
            COL = 1,
        }
    }
}
