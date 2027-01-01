using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ESkillBlackboardMul : BasicEnemySkillRune
{
    public override int priorityQueue { [Rva(0xdb8240)] get { throw new NoImpl(0xdb8240); } }
    [Rva(0xdb8130)] public override void DoPreprocessEnemySkill(Torappu.LevelData.EnemyData.ESkillData skill, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xdb8130); }
    [Rva(0xdb81e0)] public ESkillBlackboardMul() { }
}
