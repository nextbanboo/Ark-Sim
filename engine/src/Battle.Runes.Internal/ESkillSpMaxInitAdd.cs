using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ESkillSpMaxInitAdd : BasicEnemyRune
{
    public override int priorityQueue { [Rva(0xda29c0)] get { throw new NoImpl(0xda29c0); } }
    [Rva(0xda27e0)] public override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda27e0); }
    [Rva(0xda2960)] public ESkillSpMaxInitAdd() { }
}
