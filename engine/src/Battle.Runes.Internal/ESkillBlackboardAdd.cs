using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ESkillBlackboardAdd : BasicEnemySkillRune
{
    [Rva(0xdb8030)] public override void DoPreprocessEnemySkill(Torappu.LevelData.EnemyData.ESkillData skill, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xdb8030); }
    [Rva(0xdb80d0)] public ESkillBlackboardAdd() { }
}
