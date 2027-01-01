using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle;

public partial class MeshChangeableAnimator : MeshAnimator
{
    public Renderer[] _changeableRenders;
    public bool activeObjInsteadEnableRender;
    public float worldZAngleOffset;
    public bool enableSingleRenderWhenDummy;
    public int dummyRenderIndex;
    public Quaternion[] _originLocalRotations;

    [Rva(0x638fa0)] public override void Init(Unit host) { base.Init(host); }
    [Rva(0x639020)] public override void OnUnitPostInit() { base.OnUnitPostInit(); _InitOriginRotations(); }
    [Rva(0x638320)] [Visual] public override void ApplyDummyRenderState() { }
    [Rva(0x638b90)] [Visual] public void EnableAllRenderers(bool enable) { }
    [Rva(0x638e60)] [Visual] public void EnableRenderer(int index, bool enable) { }
    [Rva(0x638ce0)] [Visual] public void EnableRendererByName(string name, bool enable) { }
    [Rva(0x639840)] public void _InitOriginRotations() { if (_changeableRenders == null) return; if (_originLocalRotations == null || _originLocalRotations.Length != _changeableRenders.Length) _originLocalRotations = new Quaternion[_changeableRenders.Length]; for (int i = 0; i < _changeableRenders.Length; i++) { var r = _changeableRenders[i]; _originLocalRotations[i] = r != null ? r.transform.localRotation : Quaternion.identity; } }
    [Rva(0x639a40)] public MeshChangeableAnimator() { throw new NoImpl(0x639a40); }
}
