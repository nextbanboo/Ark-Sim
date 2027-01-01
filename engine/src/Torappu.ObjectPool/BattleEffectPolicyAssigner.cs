using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public partial class BattleEffectPolicyAssigner : ReleasePolicyAssigner
{
    public const string BATTLE_EFFECT_PATTERN = "^battle/prefabs/effects";
    public BattleEffectReleasePolicy m_policy;

    [Rva(0x2ab3c00)] public override void Assign(ref GameObjectPool.Options option)
    {
        m_policy ??= new BattleEffectReleasePolicy();
        option.releasePolicy = m_policy;
    }
    [Rva(0x2ab3cb0)] public override bool TryMatch(string poolName) { return System.Text.RegularExpressions.Regex.IsMatch(poolName, BATTLE_EFFECT_PATTERN, System.Text.RegularExpressions.RegexOptions.IgnoreCase); }
    [Rva(0x52acc0)] public BattleEffectPolicyAssigner() { }
}
