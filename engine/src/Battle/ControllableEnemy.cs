using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ControllableEnemy : Enemy
{
    public Act6FunEmptyCursor m_emptyCursor;
    public const string CONTROLLABLE_ENEMY_HP_SLIDER = "controllable_enemy_hp_slider";

    public override DirectionCursor cursor
    {
        [Rva(0xb1d3d0)] get { return m_emptyCursor; }
    }
    public override DirectionCursor moveCursor
    {
        [Rva(0xb1d430)] get { return m_emptyCursor; }
    }
    public override bool onlyCollideWhenUnbalance
    {
        [Rva(0xb1d490)] get { return false; }
    }
    [Rva(0xb1cde0)] public override void Init(LevelData.EnemyData data, EnemyHandBookData handbookData, Scheduler.SchedulerSnapshot snapshot, Route route) { throw new NoImpl(0xb1cde0); }
    [Rva(0xb1d2b0)] public override Vector2 _MoveByRoute(float deltaTime, out bool isHanging) { throw new NoImpl(0xb1d2b0); }
    [Rva(0xb1d010)] public Vector2 _MoveByController(float deltaTime, out bool isHanging) { throw new NoImpl(0xb1d010); }
    [Rva(0xb1cc80)] public override void GatherHudPluginTypes(List<string> pluginNames) { throw new NoImpl(0xb1cc80); }
    [Rva(0xb1d350)] public ControllableEnemy() { throw new NoImpl(0xb1d350); }
}
