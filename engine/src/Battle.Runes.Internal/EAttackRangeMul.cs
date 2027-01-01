using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class EAttackRangeMul : BasicEnemyRune
{
    public override int priorityQueue { [Rva(0xda16b0)] get { throw new NoImpl(0xda16b0); } }
    [Rva(0xda1530)] public override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda1530); }
    [Rva(0xda1650)] public EAttackRangeMul() { }
}
