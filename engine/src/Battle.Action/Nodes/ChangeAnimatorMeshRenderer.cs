using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ChangeAnimatorMeshRenderer : ActionNode
    {
        public ActionTargetType _ownerType;
        public int _rendererIndex;
        public bool _enable;
        public bool _exclusive;
        public bool _rendererCurModeIndex;

        public override SourceType allowedSource
        {
            [Rva(0x126d160)] get { return SourceType.ALL; }
        }
        [Rva(0x126ce50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_ownerType) as Unit;if(u==null)return false;if(u.animator is MeshChangeableAnimator m&&m!=null){if(_rendererCurModeIndex&&u.currentModeIndex>=0){m.EnableAllRenderers(false);m.EnableRenderer(u.currentModeIndex,true);}else if(_rendererIndex<0)m.EnableAllRenderers(_enable);else{if(_exclusive)m.EnableAllRenderers(!_enable);m.EnableRenderer(_rendererIndex,_enable);}}return true; }
        [Rva(0x126d0f0)] public ChangeAnimatorMeshRenderer() { throw new NoImpl(0x126d0f0); }
    }
}
