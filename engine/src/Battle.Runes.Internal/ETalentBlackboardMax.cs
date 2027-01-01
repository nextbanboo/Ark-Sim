using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ETalentBlackboardMax : BasicEnemyRune
{
    public override int priorityQueue { [Rva(0xda2eb0)] get { throw new NoImpl(0xda2eb0); } }
    [Rva(0xda2c80)] public override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda2c80); }
    [Rva(0xda2e50)] public ETalentBlackboardMax() { }
}
