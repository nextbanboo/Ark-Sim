using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle;

public partial class RunActionsForTile : Tile.Behaviour, IActionNodeSource
{
    public ActionArray _actionsOnGameStart;
    public ActionArray _actionsOnGameOver;

    [Rva(0x912890)] public override void OnGameStart() { base.OnGameStart(); if (_actionsOnGameStart == null || CollectionExtensions.SafeCount(_actionsOnGameStart.Value) == 0) return; var guard = BattleController.instance.context.BeginChangeGard(); try { guard.tile = tile; ActionUtil.RunActions(_actionsOnGameStart.Value, (ActionNode.SourceType)0, blackboard); } finally { guard.Dispose(); } }
    [Rva(0x9126f0)] public override void OnGameOver(BattleController.GameResult result) { base.OnGameOver(result); if (_actionsOnGameOver == null || CollectionExtensions.SafeCount(_actionsOnGameOver.Value) == 0) return; var guard = BattleController.instance.context.BeginChangeGard(); try { guard.tile = tile; ActionUtil.RunActions(_actionsOnGameOver.Value, (ActionNode.SourceType)0, blackboard); } finally { guard.Dispose(); } }
    [Rva(0x912640)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x912640); }
    [Rva(0x912a40)] public RunActionsForTile() { throw new NoImpl(0x912a40); }
}
