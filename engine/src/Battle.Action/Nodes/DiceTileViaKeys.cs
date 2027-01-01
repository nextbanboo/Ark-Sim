using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DiceTileViaKeys : ActionNode
    {
        public ActionTargetType _targetType;
        public List<string> _tileKeys;
        public bool _exceptCurrentTile;
        public bool _exceptTileWithCharacter;
        public bool _assignTileBranchIdToBB;
        public string _tileBranchId;
        public bool _assignTileActionIndexToBB;

        public override SourceType allowedSource
        {
            [Rva(0x12848f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1283f00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1283f00); }
        [Rva(0x1284520)] public List<Tile> _GetTileListViaConditions(Entity target) { throw new NoImpl(0x1284520); }
        [Rva(0x1284130)] public int _DiceTileIndexViaProb(List<Tile> tileList) { throw new NoImpl(0x1284130); }
        [Rva(0x1284850)] public DiceTileViaKeys() { throw new NoImpl(0x1284850); }
    }
}
