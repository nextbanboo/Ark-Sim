using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class EMassLevelAdd : BasicEnemyRune
{
    [Rva(0xda1df0)] public override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda1df0); }
    [Rva(0xda1f50)] public EMassLevelAdd() { }
}
