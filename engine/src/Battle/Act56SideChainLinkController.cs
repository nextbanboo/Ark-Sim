using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class Act56SideChainLinkController
{
    public Act56SideChainStateMachine m_chain;
    public IReadOnlyDictionary<uint, Character> m_characters;
    public string m_chainLinkProjectileKey;
    public Ability m_chainLinkProjectileAbility;
    public string m_chainLinkEndEffectKey;
    public string m_chainLinkEndAnimatorState;
    public Dictionary<uint, ObjectPtr<Projectile>> m_chainLinkProjectiles;
    public List<Act56SideChainStateMachine.Edge> m_chainLinkEdgeBuffer;
    public List<uint> m_chainLinkSourceBuffer;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_chainLinkEndEffects;

    public IReadOnlyDictionary<uint, ObjectPtr<Projectile>> projectiles
    {
        [Rva(0x5307e0)] get { throw new NoImpl(0x5307e0); }
    }
    [Rva(0x866260)] public void Init(Act56SideChainStateMachine chain, IReadOnlyDictionary<uint, Character> characters, string projectileKey, Ability projectileAbility, string endEffectKey, string endAnimatorState) { throw new NoImpl(0x866260); }
    [Rva(0x866310)] public void Tick() { throw new NoImpl(0x866310); }
    [Rva(0x8660e0)] public void Finish(uint sourceUid, bool playEndEffect) { throw new NoImpl(0x8660e0); }
    [Rva(0x8660c0)] public void FinishAll() { throw new NoImpl(0x8660c0); }
    [Rva(0x8660f0)] public int GetAliveProjectileCount() { throw new NoImpl(0x8660f0); }
    [Rva(0x865e70)] public bool AreSynchronized() { throw new NoImpl(0x865e70); }
    [Rva(0x866320)] public bool TryCreate(uint sourceUid, uint targetUid) { throw new NoImpl(0x866320); }
    [Rva(0x866e60)] public void _OnChainLinkProjectileStopped(uint sourceUid, Projectile stoppedProjectile) { throw new NoImpl(0x866e60); }
    [Rva(0x866d20)] public void _FinishChainLinkProjectile(uint sourceUid, bool playEndEffect) { throw new NoImpl(0x866d20); }
    [Rva(0x867b80)] public void _StopChainLinkProjectile(Projectile projectile, bool playEndEffect) { throw new NoImpl(0x867b80); }
    [Rva(0x866fc0)] public void _PlayChainLinkEndEffect(Torappu.Battle.Effects.Effect linkEffect) { throw new NoImpl(0x866fc0); }
    [Rva(0x8668f0)] public void _FinishAllChainLinkEndVisuals() { throw new NoImpl(0x8668f0); }
    [Rva(0x866ae0)] public void _FinishAllChainLinkProjectiles() { throw new NoImpl(0x866ae0); }
    [Rva(0x866830)] public static bool _CanInterruptChainLinkProjectile() { throw new NoImpl(0x866830); }
    [Rva(0x8677e0)] public void _ReconcileChainLinkProjectiles() { throw new NoImpl(0x8677e0); }
    [Rva(0x867cb0)] public Act56SideChainLinkController() { throw new NoImpl(0x867cb0); }
}
