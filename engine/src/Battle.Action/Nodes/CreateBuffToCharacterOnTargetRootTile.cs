using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToCharacterOnTargetRootTile : ActionNode, IBuffSource
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public BuffData[] _buffs;
        public bool _applyToAllCharactersOnRootTile;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x110a540)] get { return SourceType.ALL; }
        }
        [Rva(0x1109e70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1109e70); }
        [Rva(0x110a2b0)] public void _CreateBuffsToCharacter(Character target, Entity source, Blackboard blackboard, ref Context.Snapshot snapshot) { throw new NoImpl(0x110a2b0); }
        [Rva(0x110a210)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x110a210); }
        [Rva(0x110a4e0)] public CreateBuffToCharacterOnTargetRootTile() { throw new NoImpl(0x110a4e0); }
    }
}
