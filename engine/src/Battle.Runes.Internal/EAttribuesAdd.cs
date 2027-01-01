using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class EAttribuesAdd : BasicEnemyRune
{
    [Rva(0xda1710)] public override void DoPreprocessEnemy(LevelData.EnemyData data, Enemy enemy) { throw new NoImpl(0xda1710); }
    [Rva(0xda17b0)] public EAttribuesAdd() { }
}
