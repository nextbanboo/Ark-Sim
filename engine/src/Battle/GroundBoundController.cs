using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class GroundBoundController
{
    public static float HEIGHT_OFFSET;
    public Enemy m_owner;
    public bool m_isActive;
    public bool m_subscribed;

    public bool isActive
    {
        [Rva(0xb24e70)] get { return m_isActive; }
    }
    [Rva(0xb241b0)] public float GetHeightOffset() { throw new NoImpl(0xb241b0); }
    [Rva(0xb24510)] public void Reset(Enemy owner) { _Detach(); m_owner = owner; m_isActive = false; }
    [Rva(0xb242d0)] public void OnInit() { if (m_owner == null || m_subscribed) return; m_owner.attributes.onAbnormalFlagDirty += _OnAbnormalFlagDirty; m_subscribed = true; }
    [Rva(0xb24490)] public void OnRecycle() { _Detach(); m_isActive = false; }
    [Rva(0xb23ed0)] public float GetBaseHeight(float defaultBaseline) { if (!m_isActive) return defaultBaseline; var tile = m_owner != null ? m_owner.rootTile : null; float tileHeight = tile != null ? tile.height : 0f; float offset = 0f; if (m_owner.rawChangeableMotionMode != 0) offset = m_owner != null ? m_owner.groundBoundHeightZOffset : HEIGHT_OFFSET; return -(offset + tileHeight); }
    [Rva(0xb23f70)] public float GetGroundedHeight() { throw new NoImpl(0xb23f70); }
    [Rva(0xb24790)] public void _OnAbnormalFlagDirty(AbnormalFlag flag) { if(((int)flag!=45 && (int)flag!=25) || m_owner==null)return;bool active=m_owner.isActuallyGroundBound;if(active==m_isActive)return;m_isActive=active;m_owner.ReleaseFromBlocker();if(active)m_owner.buffContainer.OnEnterGroundBoundState();else m_owner.buffContainer.OnBeforeExitGroundBoundState();var tile=m_owner.rootTile;if(tile!=null)tile.OnEnemyMotionModeChanged(m_owner,active?(MotionMode)1:(MotionMode)0,active?(MotionMode)0:(MotionMode)1); }
    [Rva(0xb24b10)] public void _OnEnter() { throw new NoImpl(0xb24b10); }
    [Rva(0xb24c60)] public void _OnExit() { throw new NoImpl(0xb24c60); }
    [Rva(0xb245b0)] public void _Detach() { if (m_subscribed && m_owner != null && m_owner.attributes != null) m_owner.attributes.onAbnormalFlagDirty -= _OnAbnormalFlagDirty; m_subscribed = false; }
    [Rva(0xb24df0)] public GroundBoundController() { }
    static GroundBoundController() { } // .cctor 0xb24db0: static data is imported from original memory
}
