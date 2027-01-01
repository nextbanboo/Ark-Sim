using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.GameMode;

public partial interface IEnemyDuelGameMode : IGameMode
{
    bool isPrepared { get; }
    bool isRunning { get; }
    void SetPaused(bool isPaused);
    void SetPrepared();
    void SetReady();
    void SetPlaying();
    void SetUnstable();
    bool NextFrame(bool additional);
    void ApplyAction(Torappu.UI.EnemyDuel.Service.EnemyDuelServiceAction action);
    void OnStateChanged(Torappu.UI.EnemyDuel.Service.EnemyDuelBattleStatus status);
}
