using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.AutoChess;

public partial class AutoChessCameraPlugin : CameraController.Plugin
{
    public DG.Tweening.Ease _moveTween;
    public DG.Tweening.Ease _scaleTween;
    public CameraSettings m_settings;
    public Dictionary<PositionType, Param> m_option;
    public float m_moveTime;
    public PositionType m_positionType;
    public int m_indexOffset;
    public AutoChessObModelChecker m_obChecker;
    public Torappu.Battle.DataCenter.AutoChessMapInfoChecker m_mapChecker;
    public AutoChessGameStatus.UIStateChecker m_uiChecker;
    public AutoChessGameStatus.GameStateChecker m_stateChecker;
    public AutoChessMultiSceneHolder m_sceneHolder;
    public static System.Text.RegularExpressions.Regex PARAM_REGEX;
    public float m_sizeRatio;
    public const float CAMERA_SIZE_RATIO_PARAM = 0.639999986f;

    public bool isMoving
    {
        [Rva(0xc505b0)] get { throw new NoImpl(0xc505b0); }
    }
    [Rva(0xc4da10)] public void PostInit() { throw new NoImpl(0xc4da10); }
    [Rva(0xc4e350)] public void _InitOption() { throw new NoImpl(0xc4e350); }
    [Rva(0xc4fc20)] public void _RefreshSizeRatio() { throw new NoImpl(0xc4fc20); }
    [Rva(0xc4fd70)] public void _SetOption(PositionType positionType, string param) { throw new NoImpl(0xc4fd70); }
    [Rva(0xc4e1f0)] public void _HandleDataChanged(object arg) { throw new NoImpl(0xc4e1f0); }
    [Rva(0xc4f620)] public void _RefreshPosition() { throw new NoImpl(0xc4f620); }
    [Rva(0xc4ef80)] public void _RefreshCameraMapLayer() { throw new NoImpl(0xc4ef80); }
    [Rva(0xc50140)] public void _UpdateSubMap(bool disableOther) { throw new NoImpl(0xc50140); }
    [Rva(0xc4ee30)] public void _RefreshAreaIndexOffset() { throw new NoImpl(0xc4ee30); }
    [Rva(0xc4db10)] public bool _CheckCustomCharacterView() { throw new NoImpl(0xc4db10); }
    [Rva(0xc4f330)] public void _RefreshPositionInNoBattleState() { throw new NoImpl(0xc4f330); }
    [Rva(0xc4f590)] public void _RefreshPositionInSelfBattle() { throw new NoImpl(0xc4f590); }
    [Rva(0xc4f220)] public void _RefreshPositionInHelpBattle() { throw new NoImpl(0xc4f220); }
    [Rva(0xc4f110)] public void _RefreshPositionInBossBattle() { throw new NoImpl(0xc4f110); }
    [Rva(0xc4e9a0)] public void _MoveTo(PositionType pos, bool tween, bool force) { throw new NoImpl(0xc4e9a0); }
    [Rva(0xc4dde0)] public void _DoCameraMove(PositionType newPos, Param param, bool tween) { throw new NoImpl(0xc4dde0); }
    [Rva(0xc4ec80)] public IEnumerator _OnCameraMove(PositionType newPos, Param param, bool tween) { throw new NoImpl(0xc4ec80); }
    [Rva(0xc4ebe0)] public bool _NeedPlayerIndexOffset(PositionType pos) { throw new NoImpl(0xc4ebe0); }
    [Rva(0xc4e0d0)] public int _GetPositionAreaCode(PositionType pos) { throw new NoImpl(0xc4e0d0); }
    [Rva(0xc50310)] public AutoChessCameraPlugin() { throw new NoImpl(0xc50310); }
    static AutoChessCameraPlugin() { } // .cctor 0xc50270: static data is imported from original memory

    public enum PositionType {
    } // Empty shell: not translated

    public partial struct Param {
    } // Empty shell: not translated

    public partial class CameraSettings
    {
        public Dictionary<PositionType, string> cameraPos;
        public float moveTime;

        [Rva(0xc75bc0)] public CameraSettings() { throw new NoImpl(0xc75bc0); }
    }
}
