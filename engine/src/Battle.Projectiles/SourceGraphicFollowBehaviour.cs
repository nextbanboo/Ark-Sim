using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class SourceGraphicFollowBehaviour : Torappu.Battle.Projectile.Behaviour
{
    public Torappu.Battle.Projectiles.SourceGraphicFollowBehaviour.Follower _follower;
    public int _priority;
    public Torappu.Battle.GraphicFollowPolicy _policy;
    public bool _restoreOnEnd;
    public bool _faceToMoveDirection;
    public Torappu.Battle.Unit m_followerUnit;
    public Torappu.ObjectPtr<Torappu.Battle.BObject> m_token;

    [Rva(0xe25390)] public override void OnProjectileBorn() { { base.OnProjectileBorn(); m_followerUnit = (_follower == Follower.SOURCE ? (object)source : traceTarget) as Unit; if (m_followerUnit == null) return; m_token = ObjectPtr.Wrap<BObject>(source); if (!m_token.isValid) return; if (!m_followerUnit.graphicFollow.TryRequest(new GraphicFollowRequest { source = projectile, tokenSource = m_token, priority = _priority, policy = _policy, restoreOnEnd = _restoreOnEnd, faceToMoveDirection = _faceToMoveDirection })) m_token = default; } }
    [Rva(0xe25650)] public override void OnProjectileStop() { { base.OnProjectileStop(); _TryRelease(); } }
    [Rva(0xe25330)] public void OnDisable() { { _TryRelease(); } }
    [Rva(0xe256c0)] public void _TryRelease() { { if (m_token.cachedUid == 0 || m_followerUnit == null) return; m_followerUnit.graphicFollow.Release(m_token); m_token = default; } }
    [Rva(0xe257a0)] public SourceGraphicFollowBehaviour() { throw new NoImpl(0xe257a0); }

    public enum Follower
    {
        SOURCE = 0,
        TRACE_TARGET = 1,
    }
}
