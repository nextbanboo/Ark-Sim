using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTileBuildableByCardUid : ActionNode
    {
        public string _rowKey;
        public string _colKey;
        public string _cardUidKey;
        public bool _readCardUidAsString;
        public bool _spawnManually;

        public override SourceType allowedSource
        {
            [Rva(0x11f97b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f8ff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f8ff0); }
        [Rva(0x11f9580)] public bool _TryGetCardUid(Blackboard blackboard, out uint uid) { throw new NoImpl(0x11f9580); }
        [Rva(0x11f96d0)] public CheckTileBuildableByCardUid() { throw new NoImpl(0x11f96d0); }
    }
}
