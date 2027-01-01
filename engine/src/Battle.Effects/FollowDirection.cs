using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class FollowDirection : Effect.Behaviour
{
    public bool _useFourDir;
    public bool _useOwnerDirection;
    public bool _useOwnerMoveDirection;
    public bool _leftIsDefault;
    public bool _useFaceToInsteadOfFaceVector;
    public bool _useFaceSwitcherFaceLORR;
    public bool _reverseWhenFaceToBack;
    public bool _flipWhenFaceToVertical;
    public bool _onlyFollowOnPlay;
    public bool _useDirectionLerp;
    public float _lerpDuration;
    public Vector2 m_sourceDir;
    public Vector2 m_targetDir;
    public Vector2 m_currDir;
    public float m_currTime;
    public bool m_isLerping;

    public bool useFaceToInsteadOfFaceVector
    {
        [Rva(0x12b4820)] [Visual] get { return default; }
    }
    public bool useFourDir
    {
        [Rva(0x12b4880)] [Visual] get { return default; }
    }
    public bool useOwnerDirection
    {
        [Rva(0x12b48e0)] [Visual] get { return default; }
    }
    public bool useOwnerMoveDirection
    {
        [Rva(0x12b4940)] [Visual] get { return default; }
    }
    public bool useFaceSwitcherFaceLORR
    {
        [Rva(0x12b47c0)] [Visual] get { return default; }
    }
    [Rva(0x12b3b40)] [Visual] public override void OnRecycle() { }
    [Rva(0x12b3ad0)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12b3d40)] [Visual] public void Update() { }
    [Rva(0x12b3c60)] [Visual] public void UpdateDirection() { }
    [Rva(0x12b3ee0)] [Visual] public void _FollowDirection(Entity entity) { }
    [Rva(0x12b3db0)] [Visual] public void _FaceTo(Entity entity, Vector3 direction) { }
    [Rva(0x12b4330)] [Visual] public void _LerpDirection(Enemy enemy) { }
    [Rva(0x12b46a0)] [Visual] public FollowDirection() { }
}
