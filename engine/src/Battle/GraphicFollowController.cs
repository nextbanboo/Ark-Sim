using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class GraphicFollowController
{
    public Unit m_owner;
    public IGraphicFollowSource m_source;
    public uint m_sourceInstanceUid;
    public ObjectPtr<BObject> m_token;
    public int m_priority;
    public Vector3 m_currentLocalOffset;
    public bool m_restoreOnEnd;
    public bool m_faceToMoveDirection;
    public Vector3 m_lastSourceWorld;
    public Vector3 m_originSourceWorld;
    public bool m_hasLastSourceWorld;
    public int m_lastFaceLRSign;
    public bool m_hasLastFaceLRSign;
    public bool m_isActive;
    public const float FACE_LR_MIN_MAP_DELTA = 0.00999999978f;

    public bool isActive
    {
        [Rva(0xb23e70)] get { return m_isActive; }
    }
    public uint activeToken
    {
        [Rva(0xb23d90)] get { throw new NoImpl(0xb23d90); }
    }
    public Vector3 currentLocalOffset
    {
        [Rva(0xb23df0)] get { { return m_currentLocalOffset; } }
    }
    [Rva(0xb23d10)] public GraphicFollowController(Unit owner) { m_owner=owner; }
    [Rva(0xb233d0)] public bool TryRequest(in GraphicFollowRequest req) { { var token = req.tokenSource; if (!token.isValid || req.source == null || !_IsSourceAlive(req.source)) return false; if (m_source != null && _IsSourceAlive() && !(m_token == token)) { switch ((int)req.policy) { case 1: if (!(req.priority > m_priority)) return false; break; case 2: if (!(req.priority >= m_priority)) return false; break; case 3: break; default: return false; } } m_source = req.source; m_sourceInstanceUid = _GetSourceInstanceUid(req.source); m_token = token; m_priority = req.priority; m_restoreOnEnd = req.restoreOnEnd; m_faceToMoveDirection = req.faceToMoveDirection; m_lastSourceWorld = m_originSourceWorld = req.source.worldPosition; m_hasLastSourceWorld = true; m_lastFaceLRSign = 0; m_hasLastFaceLRSign = false; m_isActive = true; return true; } }
    [Rva(0xb23060)] public bool Release(BObject tokenSource) { throw new NoImpl(0xb23060); }
    [Rva(0xb22f90)] public bool Release(ObjectPtr<BObject> token) { { if (token.cachedUid == 0 || m_token != token) return false; _Clear(); return true; } }
    [Rva(0xb22ef0)] public void ReleaseAll() { m_currentLocalOffset=Vector2.zero; _Clear(); }
    [Rva(0xb231a0)] public void Tick() { if(m_source==null) return; if(!_IsSourceAlive()){_Clear();return;} if(m_owner==null || m_owner.graphicHolderTransform==null) return; m_currentLocalOffset=m_source.worldPosition-m_originSourceWorld; m_owner.RefreshGraphicHolderPosForFollow(); if(m_faceToMoveDirection && m_hasLastSourceWorld) _UpdateOwnerFace(m_lastSourceWorld,m_source.worldPosition); m_lastSourceWorld=m_source.worldPosition; m_hasLastSourceWorld=true; }
    [Rva(0xb23a10)] public void _UpdateOwnerFace(Vector3 fromWorld, Vector3 toWorld) { { if (m_owner == null || !Map.hasInstance) return; var d = new Vector3((toWorld.x - fromWorld.x) * 0.5f, toWorld.y - fromWorld.y, toWorld.z - fromWorld.z).normalized; m_owner.FaceToTarget(Map.instance.WorldToMapPosition(m_owner.worldPosition + d), false, false); } }
    [Rva(0xb235a0)] public void _Clear() { bool restore=m_restoreOnEnd && m_owner!=null; m_source=null; m_sourceInstanceUid=0; m_token=default; m_priority=0; m_faceToMoveDirection=false; m_lastSourceWorld=Vector3.zero; m_hasLastSourceWorld=false; m_lastFaceLRSign=0; m_hasLastFaceLRSign=false; if(restore){m_currentLocalOffset=Vector3.zero; m_owner.RefreshGraphicHolderPosForFollow();} m_restoreOnEnd=false;m_isActive=false; }
    [Rva(0xb23990)] public bool _IsSourceAlive() { { return _IsSourceAlive(m_source) && _GetSourceInstanceUid(m_source) == m_sourceInstanceUid; } }
    [Rva(0xb23830)] public static bool _IsSourceAlive(IGraphicFollowSource source) { { if (source == null || !source.isAlive) return false; var b = source as BObject; return b == null || b.isValid; } }
    [Rva(0xb23710)] public static uint _GetSourceInstanceUid(IGraphicFollowSource source) { { var b = source as BObject; return b != null ? b.instanceUid : 0u; } }
    protected GraphicFollowController() { } // Placeholder: for subclasses and for loading snapshots
}
