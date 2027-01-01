using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateEffectForUnitsFunLiveModeOnly : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _sourceType;
        public bool _onlyCreateDangerousEffect;
        public BuffData _normalEffectBuff;
        public BuffData _rareEffectBuff;
        public BuffData _dangerousEffectBuff;

        public override SourceType allowedSource
        {
            [Rva(0x1181b20)] get { return SourceType.ALL; }
        }
        [Rva(0x1181440)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1181440); }
        [Rva(0x11819f0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11819f0); }
        [Rva(0x1181ab0)] public CreateEffectForUnitsFunLiveModeOnly() { throw new NoImpl(0x1181ab0); }
    }
}
