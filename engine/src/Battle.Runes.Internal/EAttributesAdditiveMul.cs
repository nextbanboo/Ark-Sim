using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class EAttributesAdditiveMul : BasicEnemyRune
{
    [Rva(0xda1970)] public override void DoPreprocessEnemy(LevelData.EnemyData data, Enemy enemy) { throw new NoImpl(0xda1970); }
    [Rva(0xda1a00)] public EAttributesAdditiveMul() { }
}
