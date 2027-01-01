using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class PauseEffectIf : Effect.Behaviour
{
    public bool _checkOnPlay;
    public bool _requireAllConditions;
    public bool _checkAbnormalFlag;
    public AbnormalFlag _pauseWhenAbnormalFlag;
    public List<AbnormalFlag> _pauseWhenAbnormalFlags;
    public bool _checkAbnormalImmune;
    public AbnormalFlag _pauseWhenAbnormalImmune;
    public CheckType _checkAbnormalCombo;
    public AbnormalCombo _pauseWhenAbnormalCombo;
    public CheckType _checkUnitModeIndex;
    public List<int> _pauseWhenModeIndexList;
    public CheckType _checkContainBuff;
    public string _pauseWhenContainBuffKey;
    public List<string> _pauseWhenContainBuffKeyList;
    public CheckType _checkCharacterSharedBlackboardKey;
    public List<string> _characterSharedBlackboardKeyList;
    public CheckType _checkFaceToBack;
    public CheckType _checkFaceToRight;
    public bool _disableMeshRendererWhenPause;
    public bool _checkDisappear;
    public bool _checkNotInAbnormalFlag;
    public AbnormalFlag _pauseWhenNotInAbnormalFlag;
    public CheckType _checkState;
    public Character.States.State _pauseWhenCharState;
    public List<MeshRenderer> m_meshRenderers;

    public bool checkAbnormalFlag
    {
        [Rva(0x12c3070)] [Visual] get { return default; }
    }
    public bool checkAbnormalImmune
    {
        [Rva(0x12c30d0)] [Visual] get { return default; }
    }
    public bool checkAbnormalCombo
    {
        [Rva(0x12c3010)] [Visual] get { return default; }
    }
    public bool checkContainBuff
    {
        [Rva(0x12c3190)] [Visual] get { return default; }
    }
    public bool checkUnitModeIndex
    {
        [Rva(0x12c32b0)] [Visual] get { return default; }
    }
    public bool checkNotInAbnormalFlag
    {
        [Rva(0x12c31f0)] [Visual] get { return default; }
    }
    public bool checkCharacterSharedBlackboardKey
    {
        [Rva(0x12c3130)] [Visual] get { return default; }
    }
    public bool checkState
    {
        [Rva(0x12c3250)] [Visual] get { return default; }
    }
    [Rva(0x12c2dc0)] [Visual] public bool? _CombinePauseFlag(bool? current, bool checkFlag) { return default; }
    [Rva(0x12c2770)] [Visual] public override void Init(Effect effect) { base.Init(effect); }
    [Rva(0x12c2870)] [Visual] public override void OnPlay() { }
    [Rva(0x12c28e0)] [Visual] public void Update() { }
    [Rva(0x12c2be0)] [Visual] public void _CheckPause() { }
    [Rva(0x12c1de0)] [Visual] public virtual bool? GetCheckResult() { return default; }
    [Rva(0x12c2b30)] [Visual] public bool _CheckPauseIfFlag(CheckType checkType, bool flag) { return default; }
    [Rva(0x12c2940)] [Visual] public bool _CheckContainBuffList() { return default; }
    [Rva(0x12c2ee0)] [Visual] public PauseEffectIf() { }

    public enum CheckType
    {
        NOT_CHECK = 0,
        CHECK_YES = 1,
        CHECK_NO = 2,
    }
}
