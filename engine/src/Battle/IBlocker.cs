using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IBlocker
{
    Entity asEntity { get; }
    BlockManager blockManager { get; }
    MotionMode blockMode { get; }
    bool canBlockEnemies { get; }
    bool ignoreBlockMode { get; }
    float blockRadiusSquare { get; }
    float minBlockDistToTarget { get; }
    Vector2 mapPosition { get; }
    FP defaultBlockRadiusScale { get; }
    IList<Enemy> blockedEnemies { get; }
    Torappu.Battle.TPhysic2D.TCircle blockCircle { get; }
    SideType blockSideMask { get; }
    bool CheckInBlockRange(Entity target, float shrink);
    void OnBlockeeChanged();
    Vector2 BlockeeOffsetPosSet(Vector2 offset, Enemy enemy);
}
