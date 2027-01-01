using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ESkillRangeMul : BasicEnemySkillRune
{
    public override int priorityQueue { [Rva(0xda25b0)] get { throw new NoImpl(0xda25b0); } }
    [Rva(0xda2370)] public override void DoPreprocessEnemySkill(Torappu.LevelData.EnemyData.ESkillData skill, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda2370); }
    [Rva(0xda2510)] public ESkillRangeMul() { }
}
