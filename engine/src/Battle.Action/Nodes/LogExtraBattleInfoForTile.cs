using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoForTile : ActionNode
    {
        public InfoType _infoType;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x10ed3b0)] get { return (SourceType)1; }
        }
        [Rva(0x10ed100)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var tile = snapshot.tile; if (tile == null || BattleController.instance.logger == null) return false; if (_infoType == InfoType.DYNAMIC_BUFF_TILE_MODE && !(tile is DynamicBuffTile)) return false; return true; } // The rest only writes one line to the battle log
        [Rva(0x10ed350)] public LogExtraBattleInfoForTile() { throw new NoImpl(0x10ed350); }

        public enum InfoType { DYNAMIC_BUFF_TILE_MODE = 0 }
    }
}
