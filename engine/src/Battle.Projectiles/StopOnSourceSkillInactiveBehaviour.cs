using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class StopOnSourceSkillInactiveBehaviour : Torappu.Battle.Projectile.Behaviour
{
    public Torappu.ObjectPtr<Torappu.Battle.Character> m_charSource;
    public uint m_sourceCardUid;

    [Rva(0xe27570)] public override void Init(Torappu.Battle.ILocatable start, Torappu.Battle.ILocatable target, Torappu.Battle.Projectile projectile) { { base.Init(start, target, projectile); var c = projectile != null ? projectile.source as Character : null; m_charSource = c != null ? ObjectPtr.Wrap(c) : default; m_sourceCardUid = c != null ? c.cardUid : 0u; } }
    [Rva(0xe27770)] public override void OnTick(Torappu.FP deltaTime) { { base.OnTick(deltaTime); if (isStopped || m_sourceCardUid == 0) return; var c = ProjectileSourceTracker.GetCurrentLive(ref m_charSource, m_sourceCardUid); if (c == null || c.skill == null || !c.skill.isAffecting) Stop(); } }
    [Rva(0xe278c0)] public StopOnSourceSkillInactiveBehaviour() { throw new NoImpl(0xe278c0); }
}
