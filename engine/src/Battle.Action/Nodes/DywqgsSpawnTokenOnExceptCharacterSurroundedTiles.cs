using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DywqgsSpawnTokenOnExceptCharacterSurroundedTiles : ActionNode
    {
        public ActionTargetType _sourceType;
        public AdvancedCharacterInst _tokenToSpawn;
        public TileSelector.Options _options;
        public string _rangeId;
        public bool _force;
        public bool _spawnOnRandomTiles;
        public int _spawnCnt;

        public override SourceType allowedSource
        {
            [Rva(0x12857f0)] get { return SourceType.ALL; }
        }
        public bool spawnOnRandomTiles
        {
            [Rva(0x1285850)] get { return _spawnOnRandomTiles; }
        }
        [Rva(0x1284bc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1284bc0); }
        [Rva(0x1285740)] public DywqgsSpawnTokenOnExceptCharacterSurroundedTiles() { throw new NoImpl(0x1285740); }
    }
}
