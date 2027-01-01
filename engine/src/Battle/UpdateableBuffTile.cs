using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class UpdateableBuffTile : BuffTile, IUpdateable
{
    public ListSet<ObjectPtr<Enemy>> m_invalidEnemy;
    public ListSet<ObjectPtr<Enemy>> m_validEnemy;
    public const int TRIGGER_TICK = 10;
    public PeriodicTicker m_triggerTicker;

    [Rva(0x961080)] public override void Init(TileData tileData, GridPosition pos) { throw new NoImpl(0x961080); }
    [Rva(0x961420)] public void OnFixedUpdate(FP fixedDeltaTime) { if(!m_triggerTicker.Tick())return;m_triggerTicker.Next();_UpdateEnemy(); }
    [Rva(0x9615e0)] public void _UpdateEnemy() { foreach(var e in m_enemies){var t=e.Lock();if(t!=null&&t.alive&&_targetOptions.VerifyTarget(t,false)){if(!m_validEnemy.Contains(t))OnEnemyValid(t);}else if(!m_invalidEnemy.Contains(t)){m_invalidEnemy.Add(t);OnEnemyInvalid(t);}} }
    [Rva(0x9614c0)] public override void OnInvalidEnemyEnter(Enemy enemy) { base.OnInvalidEnemyEnter(enemy);m_invalidEnemy.Add(enemy); }
    [Rva(0x961210)] public override void OnEnemyLeave(Enemy enemy) { base.OnEnemyLeave(enemy);m_invalidEnemy.Remove(enemy); }
    [Rva(0x9612f0)] public override void OnEnemyValid(Enemy enemy) { base.OnEnemyValid(enemy);m_validEnemy.Add(enemy);m_invalidEnemy.Remove(enemy); }
    [Rva(0x961130)] public override void OnEnemyInvalid(Enemy enemy) { base.OnEnemyInvalid(enemy);m_validEnemy.Remove(enemy); }
    [Rva(0x9619d0)] public UpdateableBuffTile() { throw new NoImpl(0x9619d0); }
}
