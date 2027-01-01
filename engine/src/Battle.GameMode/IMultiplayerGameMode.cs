using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.GameMode;

public partial interface IMultiplayerGameMode : IGameMode
{
    bool isPrepared { get; }
    bool isRunning { get; }
    void SetPrepared();
    void SetReady();
    void SetPlaying();
    void SetUnstable();
    bool NextFrame(bool additional);
    void ApplyOprt(Torappu.Multiplayer.PlayerOprtData oprt);
}
