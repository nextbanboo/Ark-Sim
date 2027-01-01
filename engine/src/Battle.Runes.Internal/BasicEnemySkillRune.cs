using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public abstract partial class BasicEnemySkillRune : BasicEnemyRune
{
    [Rva(0xd9da70)] public sealed override void DoPreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xd9da70); }
    public abstract void DoPreprocessEnemySkill(Torappu.LevelData.EnemyData.ESkillData skill, Torappu.Battle.Enemy enemy);
    [Rva(0xd9dd60)] public BasicEnemySkillRune() { }
}
