using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyMarkCardReturnToHand : ActionNode
    {
        public ActionTargetType _sourceType;
        public bool _needKeepStatus;

        public override SourceType allowedSource
        {
            [Rva(0x11a9200)] get { return SourceType.ALL; }
        }
        [Rva(0x11a8fa0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var source = GetActionTarget(ref snapshot, _sourceType) as Character;
        var mode = BattleController.instance.gameMode as GameMode.GameModeFactory.LegionGameMode;
        if (source == null || mode == null) return false;
        mode.MarkCardReturnToHand(source, _needKeepStatus);
        return true;
    }
        [Rva(0x11a9190)] public LegionModeOnlyMarkCardReturnToHand() { throw new NoImpl(0x11a9190); }
    }
}
