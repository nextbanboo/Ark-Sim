using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnTokenOnTileByBlackboard : ActionNode
    {
        public AdvancedCharacterInst _tokenToSpawn;
        public string _rangeId;
        public string _validTileBlackboard;
        public string _dirBlackboard;
        public bool _excludeTileInBlackboard;
        public bool _onlySpawnOnNoCharacterTile;
        public bool _checkBuildableType;

        public override SourceType allowedSource
        {
            [Rva(0x12928c0)] get { return SourceType.ALL; }
        }
        [Rva(0x12921b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12921b0); }
        [Rva(0x12926e0)] public bool _ValidateTile(Tile tile) { throw new NoImpl(0x12926e0); }
        [Rva(0x12927f0)] public SpawnTokenOnTileByBlackboard() { throw new NoImpl(0x12927f0); }
    }
}
