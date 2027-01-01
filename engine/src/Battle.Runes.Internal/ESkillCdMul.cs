using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ESkillCdMul : BasicEnemySkillRune
{
    public override int priorityQueue { [Rva(0xda2130)] get { throw new NoImpl(0xda2130); } }
    [Rva(0xda1fb0)] public override void DoPreprocessEnemySkill(Torappu.LevelData.EnemyData.ESkillData skill, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda1fb0); }
    [Rva(0xda2090)] public ESkillCdMul() { }
}
