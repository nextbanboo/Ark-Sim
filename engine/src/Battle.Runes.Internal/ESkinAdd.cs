using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ESkinAdd : BasicEnemyRune
{
    [Rva(0xda2a20)] public override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda2a20); }
    [Rva(0xda2b20)] public ESkinAdd() { }
}
