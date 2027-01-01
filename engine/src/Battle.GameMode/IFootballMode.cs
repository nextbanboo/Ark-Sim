using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.GameMode;

public partial interface IFootballMode
{
    bool isInPenaltyShootout { get; }
    bool isAllyRoundInPenalty { get; }
    void InitFootball(Vector2 position, FootballEnemy enemy);
    void OnScoreAGoal(SideTypeIndex sideTypeIndex, int value);
    void LandFootball(Vector2 position, bool force);
    void OnAllyHoldFootball(FP holdingFootballRemainTime, Tile tile, PlayerSide playerSide);
    void OnHoldFootball(Tile tile, PlayerSide playerSide);
    int GetGoal(SideTypeIndex side);
    bool CheckInWaitingForWaveStart();
}
