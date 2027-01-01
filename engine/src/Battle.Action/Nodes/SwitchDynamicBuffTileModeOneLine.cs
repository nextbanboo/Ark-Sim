using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchDynamicBuffTileModeOneLine : ActionNode
    {
        public ActionTargetType _sourceType;
        public SharedConsts.Direction _direction;
        public bool _useCurrentTileDirection;
        public bool _useLocationFromBBAsCurrentTile;
        public bool _updateDirectionBeforeApply;
        public string _buffKey;
        public int _modeIndex;
        public bool _exceptCurrentTile;
        public bool _switchOneTileEachTime;
        public string _tileIndexKey;
        public int _modeIndexDeltaWhenFinalTile;
        public bool _dontSwitchModeOnlyAssignTileCntToAbilityBb;
        public string _abilityName;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11efa50)] get { return SourceType.ALL; }
        }
        [Rva(0x11eee20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11eee20); }
        [Rva(0x11ef560)] public int _GetLineTileCnt(List<Tile> tileList, int index) { throw new NoImpl(0x11ef560); }
        [Rva(0x11ef6e0)] public DirectionTile _GetTile(Entity source, ref GridPosition startPos) { throw new NoImpl(0x11ef6e0); }
        [Rva(0x11ef970)] public SwitchDynamicBuffTileModeOneLine() { throw new NoImpl(0x11ef970); }
    }
}
