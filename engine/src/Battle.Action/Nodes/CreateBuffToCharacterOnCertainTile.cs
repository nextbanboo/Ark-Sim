using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToCharacterOnCertainTile : ActionNode, IBuffSource
    {
        public BuffData[] _buffs;
        public bool _hasSource;
        public ActionTargetType _buffSourceType;
        public bool _useSnapshotTile;
        public bool _firstCharacterOnly;
        public ProfessionCategory _professionMask;

        public override SourceType allowedSource
        {
            [Rva(0x1109e10)] get { return SourceType.ALL; }
        }
        [Rva(0x1109690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1109690); }
        [Rva(0x1109d00)] public bool _VerifyTarget(Character character) { throw new NoImpl(0x1109d00); }
        [Rva(0x1109b50)] public void _AddBuffInternal(Character character, Blackboard blackboard, Entity source) { throw new NoImpl(0x1109b50); }
        [Rva(0x1109ab0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1109ab0); }
        [Rva(0x1109da0)] public CreateBuffToCharacterOnCertainTile() { throw new NoImpl(0x1109da0); }
    }
}
