using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FindNearestPassableTileForLastCharacter : ActionNode
    {
        public ActionTargetType _target;
        public bool _getPlayerIndexFormBB;
        public string _playerIndexBBKey;
        public bool _filterBondId;
        public string[] _bondIds;
        public string _bondIdsKey;
        public bool _considerManiShip;
        public string _rangeId;
        public string _rangeIdKey;
        public MotionMask _passableMask;
        public string _tileRowKey;
        public string _tileColKey;

        public override SourceType allowedSource
        {
            [Rva(0x10da190)] get { return SourceType.ALL; }
        }
        [Rva(0x10d9510)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d9510); }
        [Rva(0x10d9c10)] public bool _FilterBondId(Torappu.Battle.AutoChess.ChessInst chessInst, string[] bondIds) { throw new NoImpl(0x10d9c10); }
        [Rva(0x10d9da0)] public bool _TryFindTileWithCharacter(Character target, string rangeId, out Tile tile) { throw new NoImpl(0x10d9da0); }
        [Rva(0x10da080)] public FindNearestPassableTileForLastCharacter() { throw new NoImpl(0x10da080); }
    }
}
