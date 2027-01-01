using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class ReboundMovement : FarthestPointMovement
{
    public bool _reboundWithCharSourceRoot;
    public bool _reboundWithCharSourceClone;
    public GridPosition m_lastPos;

    [Rva(0xe53320)] public override void OnProjectileBorn() { base.OnProjectileBorn();m_lastPos=projectile.gridPosition; }
    [Rva(0xe533b0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(projectile.gridPosition==m_lastPos)return;if(!Map.instance.CheckGridValid(projectile.gridPosition)){_ChangeDirection();return;}var tile=Map.instance.GetTile(projectile.gridPosition);
        if((int)tile.heightType==1){_ChangeDirection();return;}
        if(_reboundWithCharSourceRoot && source is Character own && tile.gridPosition==own.gridPosition && (int)own.blockMode==0){_ChangeDirection();return;}
        if(_reboundWithCharSourceClone && source is Character clone){var id=clone.id;var ch=tile.GetCharacter();if(ch!=null && string.Equals(ch.id,id) && (int)ch.blockMode==0){_ChangeDirection();return;}}
        m_lastPos=projectile.gridPosition; }
    [Rva(0xe53730)] public void _ChangeDirection() { direction=-direction; }
    [Rva(0xe537d0)] public ReboundMovement() { throw new NoImpl(0xe537d0); }
}
