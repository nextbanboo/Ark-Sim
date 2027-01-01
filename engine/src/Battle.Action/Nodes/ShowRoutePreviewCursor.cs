using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ShowRoutePreviewCursor : ActionNode, IEffectSource
    {
        public ShowType _showType;
        public string _branchId;
        public int _actionIndex;
        public ActionTargetType _targetType;
        public bool _fromCurrentPos;
        public string _overridePreviewEffect;

        public bool isFromBranch
        {
            [Rva(0x128ce00)] get { return _showType == Nodes.ShowRoutePreviewCursor.ShowType.FROM_BRANCH; }
        }
        public bool isFromTarget
        {
            [Rva(0x128ce60)] get { return _showType == Nodes.ShowRoutePreviewCursor.ShowType.FROM_TARGET; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x128cda0)] get { return SourceType.ALL; }
        }
        [Rva(0x128c740)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x128c740); }
        [Rva(0x128c4a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128c4a0); }
        [Rva(0x128c9c0)] public bool _ShowTargetPreviewCursor(Blackboard blackboard, SourceType sourceType, string overrideEffect, ref Context.Snapshot snapshot) { throw new NoImpl(0x128c9c0); }
        [Rva(0x128c7e0)] public bool _ShowBranchPreviewCursor(Blackboard blackboard, SourceType sourceType, string overrideEffect, ref Context.Snapshot snapshot) { throw new NoImpl(0x128c7e0); }
        [Rva(0x128cd10)] public ShowRoutePreviewCursor() { throw new NoImpl(0x128cd10); }

        public enum ShowType
        {
            FROM_BRANCH = 0,
            FROM_TARGET = 1,
        }
    }
}
