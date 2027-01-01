using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RebuildCharacterOnTileInRange : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _target;
        public ActionTargetType _owner;
        public string _rangeId;
        public bool _createBuff;
        public BuffData _buff;
        public bool _rotateBuildDirection;
        public bool _randomDirection;
        public bool _useOldDirection;
        public static List<Tile> s_cachedTiles;

        public override SourceType allowedSource
        {
            [Rva(0x12651c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1264390)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1264390); }
        [Rva(0x1264ee0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1264ee0); }
        [Rva(0x1264f90)] public SharedConsts.Direction _GetLocateDirection(int dx, int dy) { throw new NoImpl(0x1264f90); }
        [Rva(0x1265120)] public RebuildCharacterOnTileInRange() { throw new NoImpl(0x1265120); }
        static RebuildCharacterOnTileInRange() { } // .cctor 0x1265090: static data is imported from original memory
    }
}
