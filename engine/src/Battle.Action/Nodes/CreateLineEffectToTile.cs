using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateLineEffectToTile : ActionNode, IEffectSource
    {
        public string _effectKey;
        public ActionTargetType _ownerType;
        public string _tileKeyCol;
        public string _tileKeyRow;
        public bool _verifyBeforeCreate;

        public override SourceType allowedSource
        {
            [Rva(0x11fa7f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11fa680)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x11fa680); }
        [Rva(0x11fa2d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fa2d0); }
        [Rva(0x11fa720)] public CreateLineEffectToTile() { throw new NoImpl(0x11fa720); }
    }
}
