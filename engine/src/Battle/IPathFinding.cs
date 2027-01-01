using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IPathFinding
{
    void GenerateNextMap(PathRequest request, Route.Node[,] nextMap);
    void ClearCache(MotionMode motionMode);
    void ClearAllCaches();
    bool CheckReachable(PathRequest request, GridPosition targetPos, bool avoidObstacleLike);
    bool TryCalculatePathFindingDistance(PathRequest request, GridPosition startPos, out int distance);
}
