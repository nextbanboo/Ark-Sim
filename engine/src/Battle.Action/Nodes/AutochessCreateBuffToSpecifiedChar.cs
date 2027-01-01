using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutochessCreateBuffToSpecifiedChar : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _ownerType;
        public BuffData _buff;
        public bool _isDerivedBuff;
        public bool _filterByMinSp;
        public string[] _filterByBondIds;
        public bool _excludeFilter;
        public bool _excludeOwner;

        public override SourceType allowedSource
        {
            [Rva(0x10d8c90)] get { return SourceType.ALL; }
        }
        [Rva(0x10d82e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d82e0); }
        [Rva(0x10d8aa0)] public void _AddBuff(Character character, Entity source, Buff snapBuff, Blackboard blackboard) { throw new NoImpl(0x10d8aa0); }
        [Rva(0x10d8a10)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10d8a10); }
        [Rva(0x10d8be0)] public AutochessCreateBuffToSpecifiedChar() { throw new NoImpl(0x10d8be0); }
    }
}
