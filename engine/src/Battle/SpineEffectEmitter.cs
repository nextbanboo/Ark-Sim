using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SpineEffectEmitter : MonoBehaviour, IEffectSource
{
    public SpineEffectPreset[] _spineEffectPresets;
    public Unit m_owner;

    [Rva(0x72a440)] public void Init(Unit owner) { m_owner = owner; }
    [Rva(0x72a4c0)] public void PlayEffect(int index) { throw new NoImpl(0x72a4c0); }
    [Rva(0x72a270)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x72a270); }
    [Rva(0x72a720)] public SpineEffectEmitter() { throw new NoImpl(0x72a720); }

    public partial class SpineEffectPreset
    {
        public Transform bone;
        public DirectionType _directionType;
        public bool createAtWorldPos;
        public string[] _effects;

        public string effect
        {
            [Rva(0x72ac90)] get { throw new NoImpl(0x72ac90); }
            [Rva(0x72acd0)] set { throw new NoImpl(0x72acd0); }
        }
        public string[] effects
        {
            [Rva(0x523c40)] get { return _effects; }
            [Rva(0x525050)] set { _effects = value; }
        }
        public bool isSingle
        {
            [Rva(0x72acc0)] get { return _directionType == SpineEffectEmitter.SpineEffectPreset.DirectionType.NONE; }
        }
        [Rva(0x72ab40)] public SharedConsts.Direction _GetDirection(Entity entity) { throw new NoImpl(0x72ab40); }
        [Rva(0x72a8c0)] public string GetEffect(Entity owner) { throw new NoImpl(0x72a8c0); }
        [Rva(0x72a780)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x72a780); }
        [Rva(0x72ac30)] public SpineEffectPreset() { throw new NoImpl(0x72ac30); }

        public enum DirectionType
        {
            NONE = 0,
            L_OR_R = 1,
            U_OR_D = 2,
            FOUR_DIR = 3,
            UD_OR_LR = 4,
        }
    }
}
