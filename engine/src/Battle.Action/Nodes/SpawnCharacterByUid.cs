using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnCharacterByUid : ActionNode, IBuffSource
    {
        public ActionTargetType _target;
        public bool _freely;
        public bool _addBuffToTarget;
        public bool _getPosViaBB;
        public BuffData[] _buffs;
        public bool _spawnNextFrame;

        public override SourceType allowedSource
        {
            [Rva(0x127d5f0)] get { return SourceType.ALL; }
        }
        [Rva(0x127cfc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127cfc0); }
        [Rva(0x127d4c0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x127d4c0); }
        [Rva(0x127d580)] public SpawnCharacterByUid() { throw new NoImpl(0x127d580); }
    }
}
