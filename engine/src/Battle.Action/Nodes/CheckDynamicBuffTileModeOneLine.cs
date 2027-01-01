using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDynamicBuffTileModeOneLine : ActionNode
    {
        public ActionTargetType _sourceType;
        public SharedConsts.Direction _direction;
        public bool _useCurrentTileDirection;
        public int _modeIndex;
        public bool _exceptCurrentTile;
        public bool _dontCheckButRecordDirectionToBb;
        public string _blackBoardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11de080)] get { return SourceType.ALL; }
        }
        [Rva(0x11ddc20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ddc20); }
        [Rva(0x11ddfe0)] public CheckDynamicBuffTileModeOneLine() { throw new NoImpl(0x11ddfe0); }
    }
}
