using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class OnPlayEmitterIf : OnPlayEmitter
{
    public CheckType _checkType;
    public MotionMode _motionMode;
    public string _buffKey;
    public bool _playWhenFaceToBack;

    public bool _showMotionMode
    {
        [Rva(0x12be7c0)] [Visual] get { return default; }
    }
    public bool _showBuffKey
    {
        [Rva(0x12be760)] [Visual] get { return default; }
    }
    public bool _ownerSpineFaceToMatch
    {
        [Rva(0x12be700)] [Visual] get { return default; }
    }
    [Rva(0x12be3d0)] [Visual] public override void OnPlay() { }
    [Rva(0x12be620)] [Visual] public OnPlayEmitterIf() { }

    public enum CheckType
    {
        MOTION_MODE = 1,
        OWNER_CONTAINS_BUFF = 2,
        OWNER_SPINE_FACE_TO_MATCH = 4,
    }
}
