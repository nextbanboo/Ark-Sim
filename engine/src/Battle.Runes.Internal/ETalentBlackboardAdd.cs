using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ETalentBlackboardAdd : BasicEnemyRune
{
    [Rva(0xda2b80)] public override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda2b80); }
    [Rva(0xda2c20)] public ETalentBlackboardAdd() { }
}
