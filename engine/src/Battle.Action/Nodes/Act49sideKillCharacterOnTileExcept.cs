using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideKillCharacterOnTileExcept : ActionNode, IBuffSource
    {
        public ActionTargetType _targetType;
        public string _exceptCharId;
        public BuffData _buffToKillCharacter;

        public override SourceType allowedSource
        {
            [Rva(0x10bdae0)] get { return SourceType.ALL; }
        }
        [Rva(0x10bd5f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bd5f0); }
        [Rva(0x10bd9b0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10bd9b0); }
        [Rva(0x10bda50)] public Act49sideKillCharacterOnTileExcept() { throw new NoImpl(0x10bda50); }
    }
}
