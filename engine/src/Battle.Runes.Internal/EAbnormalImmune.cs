using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class EAbnormalImmune : BasicEnemyRune
{
    [Rva(0xda1430)] public override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda1430); }
    [Rva(0xda14d0)] public EAbnormalImmune() { }
}
