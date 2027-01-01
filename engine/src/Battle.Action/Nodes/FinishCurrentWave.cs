using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishCurrentWave : ActionNode
    {
        public bool _finishAndSkip;
        public bool _trackSourceAtNextWave;
        public int _trackSourceAtWaveDelta;
        public bool _trackAllManagedEnemiesAtNextWave;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1271a80)] get { return SourceType.ALL; }
        }
        [Rva(0x1271630)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { {
            var mode = BattleController.instance.gameMode; var boss = mode as Torappu.Battle.GameMode.GameModeFactory.BossRushGameMode; var coop = mode as Torappu.Battle.GameMode.GameModeFactory.CooperateGameMode;
            if (boss != null && boss.NextWaveIsBonusWave()) return true;
            if (coop != null && (coop.IsNormalMode() && coop.CheckLastWave() || coop.IsDefenceMode())) return true;
            int delta = blackboard.GetIntOrDefault("after_wave_cnt", _trackSourceAtWaveDelta, true); var scheduler = BattleController.instance.scheduler;
            if (_trackAllManagedEnemiesAtNextWave || boss != null || coop != null) scheduler.TrackAllManagedEnemiesAtNextWave(delta + 1);
            else if (_trackSourceAtNextWave && GetActionTarget(ref snapshot, _sourceType) as Enemy is { } enemy && enemy != null) scheduler.TrackEnemyAtNextWave(enemy, delta + 1);
            scheduler.FinishCurrentWave(false);
            if (_finishAndSkip) scheduler.SkipCurrentWave();
            return true;
        } }
        [Rva(0x1271a10)] public FinishCurrentWave() { throw new NoImpl(0x1271a10); }
    }
}
