using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ESkillSpCostAdd : BasicEnemySkillRune
{
    public override int priorityQueue { [Rva(0xda2780)] get { throw new NoImpl(0xda2780); } }
    [Rva(0xda2610)] public override void DoPreprocessEnemySkill(Torappu.LevelData.EnemyData.ESkillData skill, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda2610); }
    [Rva(0xda26e0)] public ESkillSpCostAdd() { }
}
