using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class ESkillInitCdMul : BasicEnemySkillRune
{
    public override int priorityQueue { [Rva(0xda2310)] get { throw new NoImpl(0xda2310); } }
    [Rva(0xda2190)] public override void DoPreprocessEnemySkill(Torappu.LevelData.EnemyData.ESkillData skill, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xda2190); }
    [Rva(0xda2270)] public ESkillInitCdMul() { }
}
