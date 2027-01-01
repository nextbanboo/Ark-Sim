using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IBattleModule
{
    void OnGameReset(BattleController controller);
    void OnGameInit(LevelData.Options levelOptions);
    void OnGameReady();
    void OnGameStart();
    void OnGameOver(BattleController.GameResult result);
}
