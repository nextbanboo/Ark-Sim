using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RemoveTileBindingGlobalBuff : ActionNode
    {
        public bool _useSnapshotTile;
        public ActionTargetType _abilitySource;
        public ActionTargetType _selectorTarget;
        public string _abilityName;
        public string _globalBuffPrefabKey;
        public string _globalBuffKey;

        public bool useSnapshotTile
        {
            [Rva(0x11c3c30)] get { return _useSnapshotTile; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11c3bd0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c3790)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c3790); }
        [Rva(0x11c3b40)] public RemoveTileBindingGlobalBuff() { throw new NoImpl(0x11c3b40); }
    }
}
