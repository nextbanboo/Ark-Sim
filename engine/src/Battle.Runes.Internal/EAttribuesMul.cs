using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class EAttribuesMul : BasicEnemyRune
{
    public override int priorityQueue { [Rva(0xda1910)] get { throw new NoImpl(0xda1910); } }
    [Rva(0xda1810)] public override void DoPreprocessEnemy(LevelData.EnemyData data, Enemy enemy) { throw new NoImpl(0xda1810); }
    [Rva(0xda18b0)] public EAttribuesMul() { }
}
