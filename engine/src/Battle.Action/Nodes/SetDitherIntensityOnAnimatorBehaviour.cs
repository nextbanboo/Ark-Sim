using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetDitherIntensityOnAnimatorBehaviour : ActionNode
    {
        public ActionTargetType _target;
        public float _ditherIntensity;
        public string _ditherIntensityKey;

        public override SourceType allowedSource
        {
            [Rva(0x127b800)] get { return SourceType.ALL; }
        }
        [Rva(0x127b530)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _target) as Unit;
        if (unit == null || unit.animator == null || !unit.animator.TryGetBehaviour<DitherIntensitySpineAnimatorBehaviour>(out var behaviour)) return false;
        behaviour.SetDitherIntensity(blackboard.GetFloatOrDefault(_ditherIntensityKey, _ditherIntensity, false));
        return true;
    }
        [Rva(0x127b770)] public SetDitherIntensityOnAnimatorBehaviour() { throw new NoImpl(0x127b770); }
    }
}
