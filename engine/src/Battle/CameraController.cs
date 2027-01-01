using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CameraController : SingletonMonoBehaviour<CameraController>, ISingletonNotAutoCreate, ISafeAreaListener
{
    public const string PERSPECTIVE_UI_CAMERA_NAME = "PerspectiveUICamera";
    public const DG.Tweening.Ease EASE_TYPE_SCALE = (DG.Tweening.Ease)(7);
    public Camera _camera;
    public Camera _fakeCamera;
    public Camera _uiPerspectiveCamera;
    public Transform _offset;
    public float _moveTime;
    public DG.Tweening.Ease _easeType;
    public Transform[] _placeholders;
    public Vector2 _fromResolution;
    public Vector2 _toResolution;
    public Vector3 _fromLocalPosition;
    public Vector3 _toLocalPosition;
    public MapLayer m_originalLayer;
    public UnityEngine.Rendering.PostProcessing.PostProcessLayer m_postProcessLayer;
    public bool m_cameraMoveDirectlyDisableState;
    public List<Vector3> m_layerOrigins;
    public Vector3 m_originPos;
    public float? m_overrideScale;
    public CameraPosition m_cameraPosition;
    public DG.Tweening.Tween m_moveTween;
    public DG.Tweening.Tween m_scaleTween;
    public int m_isTweening;
    public int m_isPerspectiveCameraOn;
    public bool m_disableCameraSideBy;
    public Plane[] m_planes;
    public Vector3 m_cacheCameraPos;
    public Quaternion m_cacheCameraRotation;
    public float m_cacheFov;

    public bool hasPPLayer
    {
        [Rva(0x6f8f50)] [Visual] get { return default; }
    }
    public MapLayer currentLayer { get; set; }
    public Vector3 originPos
    {
        [Rva(0x6f9180)] [Visual] get { return default; }
        [Rva(0x6f9450)] [Visual] set { }
    }
    public bool isTweening
    {
        [Rva(0x6f90c0)] [Visual] get { return default; }
    }
    public bool isMoving
    {
        [Rva(0x6f8fe0)] [Visual] get { return default; }
    }
    public bool isScaling
    {
        [Rva(0x6f9050)] [Visual] get { return default; }
    }
    public CameraPosition cameraPosition
    {
        [Rva(0x6f8e30)] [Visual] get { return default; }
    }
    public Camera camera
    {
        [Rva(0x6f8e90)] get { return _camera; }
    }
    public Camera uiPerspectiveCamera
    {
        [Rva(0x6f9380)] [Visual] get { return default; }
    }
    public Plugin plugin { get; set; }
    public Vector3 cameraOffset
    {
        [Rva(0x6f8c20)] [Visual] get { return default; }
    }
    public Transform offsetTransform
    {
        [Rva(0x6f9120)] [Visual] get { return default; }
    }
    [Rva(0x6f5410)] [Visual] public void ResetAll(bool tween) { }
    [Rva(0x6f3170)] [Visual] public bool CheckSameLayer(MapLayer sourceLayer) { return default; }
    [Rva(0x6f5cb0)] [Visual] public void SetCameraMoveDirectlyDisableState(bool disableState) { }
    [Rva(0x6f60a0)] [Visual] public void SetPerspectiveCameraOn(PerpectiveCameraMask mask, bool isOn) { }
    [Rva(0x6f7c80)] [Visual] public void _SetPerspectiveCameraImp() { }
    [Rva(0x6f3230)] [Visual] public void DisableCameraSideBy(bool disable) { }
    [Rva(0x6f5d20)] [Visual] public void SetCameraPosition(CameraPosition cameraPos, bool tween) { }
    [Rva(0x6f4a20)] [Visual] public DG.Tweening.Tween MoveCameraDirectly(Vector3 cameraPos, bool tween) { return default; }
    [Rva(0x6f5a90)] [Visual] public void SetCameraDefaultView(CameraViewLevel cameraView) { }
    [Rva(0x6f5920)] [Visual] public void SetCameraDefaultView(Vector3 pos) { }
    [Rva(0x6f4360)] [Visual] public void InitCameraDefaultView() { }
    [Rva(0x6f54f0)] [Visual] public void ResetCameraPosition(bool tween) { }
    [Rva(0x6f61c0)] [Visual] public void ShakeCamera(float duration, Vector3 strength, int vibrato, float randomness) { }
    [Rva(0x6f4fd0)] [Visual] public void PutDown(Transform ts) { }
    [Rva(0x6f5790)] [Visual] public void ResetFocus(bool tween) { }
    [Rva(0x6f39a0)] [Visual] public void Focus(Transform focusTo, bool tween) { }
    [Rva(0x6f3c20)] [Visual] public void Focus(Transform focusTo, float ratio, bool tween) { }
    [Rva(0x6f3ee0)] [Visual] public void Focus(Vector3 pos, float scale, float moveTime, bool tween, DG.Tweening.Ease scaleEase, DG.Tweening.Ease moveEase) { }
    [Rva(0x6f38a0)] [Visual] public void FocusFree(Vector3 pos, float scale, float moveTime, bool tween, DG.Tweening.Ease scaleEase, DG.Tweening.Ease moveEase) { }
    [Rva(0x6f5810)] [Visual] public void ScaleOn(float value, float time, DG.Tweening.Ease scaleEase, bool tween) { }
    [Rva(0x6f5570)] [Visual] public void ResetFocusAndScale(float time, DG.Tweening.Ease scaleEase, DG.Tweening.Ease moveEase) { }
    [Rva(0x6f7400)] [Visual] public void _FocusInternal(Vector3 pos, bool tween) { }
    [Rva(0x6f7510)] [Visual] public void _FocusInternal(Vector3 pos, float scale, float moveTime, bool tween, DG.Tweening.Ease scaleEase, DG.Tweening.Ease moveEase) { }
    [Rva(0x6f46c0)] [Visual] public bool IsValidPut(int touchId) { return default; }
    [Rva(0x6f36d0)] [Visual] public void FaceToCamera(Transform obj) { }
    [Rva(0x6f34b0)] public void FaceToCameraOnlyX(Transform obj) { obj.rotation = Quaternion.Euler(_camera.transform.rotation.eulerAngles.x, 0f, 0f); }
    [Rva(0x6f6c50)] public Vector2 WorldToViewportDirectionV2(Vector3 origin, Vector2 direction) {
        Vector3 to = _fakeCamera.WorldToViewportPoint(new Vector3(origin.x + direction.x, origin.y + direction.y, origin.z + 0f)), from = _fakeCamera.WorldToViewportPoint(origin);
        return new Vector2(to.x - from.x, to.y - from.y).normalized;
    }
    [Rva(0x6f6e70)] [Visual] public void _DoAdaptCameraPosition() { }
    [Rva(0x6f71f0)] [Visual] public void _DoAdaptDefaultCameraPosition() { }
    [Rva(0x6f4240)] [Visual] public Vector3 GetCameraPos() { return default; }
    [Rva(0x6f42e0)] [Visual] public float GetCameraScale() { return default; }
    [Rva(0x6f41b0)] [Visual] public float GetCameraHeight() { return default; }
    [Rva(0x6f67f0)] [Visual] public void UpdateCameraControllerPos(Vector3 pos) { }
    [Rva(0x6f68d0)] [Visual] public void UpdateCameraControllerScale(float scale) { }
    [Rva(0x6f4cf0)] [Visual] public void ParseCameraBasic(Blackboard blackboard) { }
    [Rva(0x6f32d0)] [Visual] public void DoSetCameraStartPos(Vector2 startPos) { }
    [Rva(0x6f69b0)] [Visual] public bool UpdateLayerCameraOrigins(PlayerSide playerSide) { return default; }
    [Rva(0x6f6550)] [Visual] public void UpdateAudioListener() { }
    [Rva(0x6f37d0)] [Visual] public void FinishTweenIfNot() { }
    [Rva(0x6f8410)] [Visual] public void _TryCreatePlugin() { }
    [Rva(0x6f7d00)] [Visual] public void _TryCreatePluginByActivity() { }
    [Rva(0x6f8020)] [Visual] public void _TryCreatePluginByLevelData() { }
    [Rva(0x6f8900)] [Visual] public void _UpdateTransparencySortMode() { }
    [Rva(0x6f5150)] [Visual] public void ReplaceCamera(Camera newCamera) { }
    [Rva(0x6f3060)] [Visual] public override void Awake() { }
    [Rva(0x6f62c0)] [Visual] public void Start() { }
    [Rva(0x6f6bf0)] [Visual] public void Update() { }
    [Rva(0x6f4bc0)] [Visual] public override void OnDestroy() { }
    [Rva(0x6f4c70)] [Visual] public void OnSafeRectUpdated(SafeRect safeRect) { }
    [Rva(0x6f7ba0)] [Visual] public void _InitPostProcessLayer() { }
    [Rva(0x6f45c0)] [Visual] public void InitPostProcessAA() { }
    [Rva(0x6f85f0)] [Visual] public void _UpdateFrustumPlanesIfNeeded() { }
    [Rva(0x6f4840)] [Visual] public bool IsVisible(Vector3 center, float radius) { return default; }
    [Rva(0x6f7a30)] [Visual] public void _InitCameraRTScaler() { }
    [Rva(0x6f89c0)] [Visual] public bool _ValidateBattleCameraRTDownScale() { return default; }
    [Rva(0x6f8a70)] [Visual] public CameraController() { }
    [Rva(0x6f6540)] [Visual] public void __FocusInternal_b__80_0() { }
    [Rva(0x6f6540)] [Visual] public void __FocusInternal_b__80_1() { }

    public abstract partial class Plugin : MonoBehaviour
    {
        public CameraController controller { get; set; }
        public bool controllerNotNull
        {
            [Rva(0x7166a0)] [Visual] get { return default; }
        }
        public Camera camera
        {
            [Rva(0x7165f0)] [Visual] get { return default; }
        }
        public MapLayer currentLayer
        {
            [Rva(0x7167d0)] [Visual] get { return default; }
            [Rva(0x7170d0)] [Visual] set { }
        }
        public Vector3 originPos
        {
            [Rva(0x716c50)] [Visual] get { return default; }
            [Rva(0x717190)] [Visual] set { }
        }
        public Vector3 fromResolution
        {
            [Rva(0x716a00)] [Visual] get { return default; }
        }
        public Vector3 toResolution
        {
            [Rva(0x716ea0)] [Visual] get { return default; }
        }
        public Vector3 fromLocalPosition
        {
            [Rva(0x716930)] [Visual] get { return default; }
        }
        public Vector3 toLocalPosition
        {
            [Rva(0x716dd0)] [Visual] get { return default; }
        }
        public Transform[] placeholders
        {
            [Rva(0x716d20)] [Visual] get { return default; }
        }
        public Transform offset
        {
            [Rva(0x716ba0)] [Visual] get { return default; }
        }
        public float moveTime
        {
            [Rva(0x716af0)] [Visual] get { return default; }
        }
        public DG.Tweening.Ease easeType
        {
            [Rva(0x716880)] [Visual] get { return default; }
        }
        public CameraPosition cameraPosition
        {
            [Rva(0x716540)] [Visual] get { return default; }
            [Rva(0x716f90)] [Visual] set { }
        }
        public virtual Vector2 audioVolumeSyncCameraPosRange
        {
            [Rva(0x712df0)] [Visual] get { return default; }
        }
        [Rva(0x7163a0)] [Visual] public virtual void OnCreate(CameraController controller) { }
        [Rva(0x712cc0)] [Visual] public virtual void DoAdaptCameraPosition() { }
        [Rva(0x716300)] [Visual] public virtual DG.Tweening.Tween DoMoveCameraDirectly(Vector3 targetPos, bool tween) { return default; }
        [Rva(0x712b80)] [Visual] public virtual Vector3 CalculateCameraFocusPos(Vector3 targetPos) { return default; }
        [Rva(0x712c20)] [Visual] public virtual Vector3 CalculateCameraOffset(Vector3 originPos) { return default; }
        [Rva(0x716450)] [Visual] public virtual bool TrySetCameraPosition(CameraPosition cameraPos, bool tween) { return default; }
        [Rva(0x712d90)] [Visual] public virtual void PutDown(Transform ts) { }
        [Rva(0x712d20)] [Visual] public virtual bool IsValidPut(int touchId) { return default; }
        [Rva(0x7164e0)] [Visual] public Plugin() { }
    }

    public enum CameraPosition
    {
        DEFAULT = 0,
        SIDE_BY = 1,
    }

    public enum PostprocessMask : byte
    {
        NONE = 0,
        COLOR_GRADING = 1,
    }

    public enum PerpectiveCameraMask
    {
        BATTLE = 0,
        UI_PAGE = 1,
    }
}
