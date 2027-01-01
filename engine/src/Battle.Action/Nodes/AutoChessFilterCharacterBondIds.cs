using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessFilterCharacterBondIds : ActionNode
    {
        public ActionTargetType _target;
        public string[] _bondIds;
        public string _bondIdsKey;
        public string _checkTargetInRangeId;
        public bool _considerManiShip;

        public override SourceType allowedSource
        {
            [Rva(0x10d1420)] get { return SourceType.ALL; }
        }
        [Rva(0x10d0e50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d0e50); }
        [Rva(0x10d1280)] public bool _FilterBondId(string[] bondIds, List<string> targetBondIds) { throw new NoImpl(0x10d1280); }
        [Rva(0x10d13c0)] public AutoChessFilterCharacterBondIds() { throw new NoImpl(0x10d13c0); }
    }
}
