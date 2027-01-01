using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Fx;

public partial class FxLODSetting : MonoBehaviour
{
    public List<GameObject> _disableObjects;
    public List<ParticleDetailsHooker> _particleDetailsHookers;

    public List<GameObject> disableObjects
    {
        [Rva(0x5db4a0)] [Visual] get { return default; }
    }
    public List<ParticleDetailsHooker> particleDetailsHookers
    {
        [Rva(0x5db500)] [Visual] get { return default; }
    }
    [Rva(0x5daf30)] [Visual] public void ReplayEffect() { }
    [Rva(0x5daed0)] [Visual] public void ApplyLowDetail() { }
    [Rva(0x5daa80)] [Visual] public void ApplyLowDetail(bool force) { }
    [Rva(0x5dafd0)] [Visual] public void RevertToHighDetail() { }
    [Rva(0x5db3a0)] [Visual] public FxLODSetting() { }

    public partial class ParticleDetailsHooker {
    } // Empty shell: not translated
}
