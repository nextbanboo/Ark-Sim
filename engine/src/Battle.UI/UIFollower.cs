using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UI;

public partial class UIFollower : MonoBehaviour
{
    public Vector2 _moveThreshold;
    public bool _inactiveWhenUnFollow;
    public bool _targetInGameSpace;
    public Transform m_target;
    public Vector2 m_offset;
    public Vector2 m_lastPos;
    public bool m_targetInGameSpace;

    public Transform target
    {
        [Rva(0x13860d0)] [Visual] get { return default; }
        [Rva(0x1386130)] [Visual] set { }
    }
    [Rva(0x1385720)] [Visual] public void Follow(Transform target, Vector2 offset) { }
    [Rva(0x1385890)] [Visual] public void Follow(Transform target, Vector2 offset, bool targetInGameSpace) { }
    [Rva(0x1385b40)] [Visual] public void UnFollow(Transform target) { }
    [Rva(0x1385ab0)] [Visual] public void UnFollow() { }
    [Rva(0x1385990)] [Visual] public virtual void LateUpdate() { }
    [Rva(0x1385c70)] [Visual] public Vector2 _GetTargetPosition() { return default; }
    [Rva(0x1385f40)] [Visual] public void _SetPosition(Vector2 pos) { }
    [Rva(0x1385e90)] [Visual] public float _GetValue(float newVal, float oldVal, float threshold) { return default; }
    [Rva(0x1386030)] [Visual] public UIFollower() { }
}
