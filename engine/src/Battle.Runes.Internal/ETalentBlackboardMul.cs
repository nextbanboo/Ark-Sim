using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ETalentBlackboardMul : BasicEnemyRune
{
    public override int priorityQueue { [Rva(0xda3010)] get { throw new NoImpl(0xda3010); } }
    [Rva(0xda2f10)] public override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda2f10); }
    [Rva(0xda2fb0)] public ETalentBlackboardMul() { }
}
