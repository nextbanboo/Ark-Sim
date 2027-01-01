using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetRootTile : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _hasCharacter;
        public List<string> _characterKeys;
        public bool _checkAllCharactersOnTile;
        public bool _hasCertainEnemy;
        public List<string> _enemyKeys;
        public bool _checkTileKey;
        public List<string> _tileKeys;
        public bool _checkTargetTopBuiltInTile;

        public bool hasCertainEnemy
        {
            [Rva(0x12269f0)] get { return _hasCertainEnemy; }
        }
        public bool checkTileKey
        {
            [Rva(0x1226990)] get { return _checkTileKey; }
        }
        public bool hasCharacter
        {
            [Rva(0x1226a50)] get { return _hasCharacter; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1226930)] get { return SourceType.ALL; }
        }
        [Rva(0x12260b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12260b0); }
        [Rva(0x12268d0)] public CheckTargetRootTile() { throw new NoImpl(0x12268d0); }
    }
}
