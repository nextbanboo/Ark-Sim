using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ELifeReduceAdd : BasicEnemyRune
{
    public override int priorityQueue { [Rva(0xda1d90)] get { throw new NoImpl(0xda1d90); } }
    [Rva(0xda1c60)] public override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda1c60); }
    [Rva(0xda1d30)] public ELifeReduceAdd() { }
}
