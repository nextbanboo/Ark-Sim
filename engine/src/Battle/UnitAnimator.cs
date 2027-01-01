using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class UnitAnimator : MonoBehaviour, IEffectSource
{
    public const float L_OR_R_THRESHOLD = 0.0500000007f;
    public int m_faceSign;
    public Vector3 m_originScale;
    public TransformGroup m_muzzlesGroup;
    public Behaviour[] m_behaviours;

    public abstract Color color { get; set; }
    public virtual Color emissionColor { get; set; }
    public virtual int faceSign
    {
        [Rva(0x696b80)] get { return m_faceSign; }
    }
    public virtual bool faceToBack
    {
        [Rva(0x696be0)] get { return false; }
    }
    public virtual bool faceToDown
    {
        [Rva(0x696c40)] get { return false; }
    }
    public virtual SharedConsts.Direction faceLOrR
    {
        [Rva(0x696af0)] get { return faceSign >= 0 ? SharedConsts.Direction.RIGHT : SharedConsts.Direction.LEFT; }
    }
    public virtual Renderer meshRenderer
    {
        [Rva(0x696f20)] get { return null; }
    }
    public virtual MeshFilter meshFilter
    {
        [Rva(0x696ec0)] get { return null; }
    }
    public float scale
    {
        [Rva(0x6970e0)] set { transform.localScale = m_originScale * value; }
    }
    public abstract Transform graphicTransform { get; }
    public abstract Transform hitTransform { get; }
    public abstract Transform footTransform { get; }
    public virtual Transform graphicFootTransform
    {
        [Rva(0x696ca0)] get { return graphicTransform; }
    }
    public abstract Transform headTransform { get; }
    public abstract Transform shadowTransform { get; }
    public abstract Transform muzzleTransform { get; }
    public Unit host { get; set; }
    public virtual CharacterSkinHooker skinHooker
    {
        [Rva(0x696f80)] get { return null; }
    }
    public UnitAnimatorHooker hooker
    {
        [Rva(0x696d20)] get { return host != null ? host.animatorHooker : null; }
    }
    [Rva(0x695a80)] public virtual void Init(Unit host) { this.host = host; if(muzzleTransform != null) m_muzzlesGroup = muzzleTransform.GetComponent<TransformGroup>(); for(int i=0;i<m_behaviours.Length;i++) m_behaviours[i].Init(this); }
    [Rva(0x6953c0)] public virtual void EnableVisualPart(bool enable) { }
    [Rva(0x696590)] public virtual void Stop() { OnEvent(Behaviour.Event.ON_ANIMATION_STOP, default); }
    [Rva(0x696640)] public virtual void SyncFrom(UnitAnimator from) { }
    [Rva(0x695420)] public Transform FetchMuzzleTransform() { return m_muzzlesGroup==null ? muzzleTransform : m_muzzlesGroup.PickTransform(); }
    [Rva(0x6969a0)] public virtual void UpdateTimeScale(float speed) { }
    [Rva(0x695f70)] public virtual void OnReset(UnitAnimator oldAnimator) { for(int i=0;i<m_behaviours.Length;i++) m_behaviours[i].OnReset(oldAnimator); DoResetColor(oldAnimator); scale=1f; }
    [Rva(0x695e30)] public virtual void OnFinish() { foreach(var b in m_behaviours) b.OnFinish(); }
    [Rva(0x696140)] public virtual void OnTick(FP deltaTime) { if(m_behaviours == null) return; foreach (var b in m_behaviours) b.OnTick(deltaTime); }
    [Rva(0x695c70)] public virtual void NoLogicTick(float delta) { }
    [Rva(0x696260)] public virtual void OnUnitPostInit() { }
    [Rva(0x695f10)] public virtual void OnGameOver() { }
    public bool TryGetBehaviour<T>(out T behaviour) where T : Behaviour { for(int i=0;i<(m_behaviours?.Length??0);i++){if(m_behaviours[i] is T found){behaviour=found;return true;}}behaviour=null;return false; }
    [Rva(0x6962c0)] public float PlayAnimation(string animKey, bool forceFromStart, float speed) { if (hooker != null && hooker.TryHookAnimation(animKey, out var replaced)) { animKey = replaced; if (animKey == null) { return 0f; } } if (string.IsNullOrEmpty(animKey)) return 0f; var result=PlayAnimationInternal(animKey,forceFromStart,speed); OnEvent(Behaviour.Event.ON_PLAY_ANIMATION,new ValueBundle{strVal=animKey}); return result; }
    [Rva(0x694f30)] public bool ContainsAnimation(string animKey, bool allowEmpty) { if (hooker != null && hooker.TryHookAnimation(animKey, out var replaced)) { animKey = replaced; if (animKey == null) { return false; } } return ContainsAnimationInternal(animKey,allowEmpty); }
    [Rva(0x695720)] public bool GetAnimationTime(string animKey, out float time) { if (hooker != null && hooker.TryHookAnimation(animKey, out var replaced)) { animKey = replaced; if (animKey == null) { time = 0f; return false; } } return GetAnimationTimeInternal(animKey, out time); }
    [Rva(0x695890)] public bool GetAnimationTime(string animKey, out float time, out float speed) { if (hooker != null && hooker.TryHookAnimation(animKey, out var replaced)) { animKey = replaced; if (animKey == null) { time=0f; speed=1f; return false; } } return GetAnimationTimeInternal(animKey,out time,out speed); }
    [Rva(0x696930)] public virtual bool TryLoadEffectOverrideMap(ref ListDict<string, string> effectMap) { return false; }
    public abstract void OnFaceChanged(Vector2 newDir, Vector2 oldDir, bool force, bool isIdle);
    public abstract void OnTakeDamage(ref Modifier modifier);
    [Rva(0x694d10)] public virtual void ApplyDummyRenderState() { }
    [Rva(0x695a10)] public virtual Transform GetMountPoint(Entity.MountPointType mountPointType) { return null; }
    [Rva(0x696760)] public virtual bool TryHookEffect(string originEffectKey, out string newEffectKey) { newEffectKey=null; return false; }
    [Rva(0x6968c0)] public virtual bool TryIgnoreEffect(string originEffectKey) { return false; }
    [Rva(0x6966a0)] public virtual bool TryHookAudio(string signal, string subSignal, out string newSignal, out string newSubsignal) { newSignal=null; newSubsignal=null; return false; }
    [Rva(0x696800)] public virtual bool TryHookProjectile(string originProjectileKey, out string graphicProjectileKey, out string logicProjectile, out Entity.MountPointType muzzlePoint) { graphicProjectileKey=null; logicProjectile=null; muzzlePoint=Entity.MountPointType.MUZZLE; return false; }
    public abstract CurrentAniState GetCurrentAniState();
    public abstract float PlayAnimationInternal(string animKey, bool forceFromStart, float speed);
    public abstract bool ContainsAnimationInternal(string animKey, bool allowEmpty);
    public abstract bool GetAnimationTimeInternal(string animKey, out float time);
    public abstract bool GetAnimationTimeInternal(string animKey, out float time, out float speed);
    [Rva(0x6950a0)] public virtual void DoResetColor(UnitAnimator oldAnimator) { color = host != null ? host.defaultBodyColor : SharedConsts.DEFAULT_UNIT_COLOR; }
    [Rva(0x695cd0)] public void OnEvent(Behaviour.Event @event, ValueBundle arg) { if (m_behaviours == null) return; foreach(var b in m_behaviours) b.OnEvent(@event,arg); }
    [Rva(0x694e30)] public static SharedConsts.Direction CalculateDirection(Vector2 newDir, Vector2 oldDir) { var d = MapUtil.ParseDirection(newDir,0f); if(d == SharedConsts.Direction.LEFT || d == SharedConsts.Direction.RIGHT) return d; if (newDir.x < -L_OR_R_THRESHOLD) return SharedConsts.Direction.LEFT; if (newDir.x <= L_OR_R_THRESHOLD) return d; return SharedConsts.Direction.RIGHT; }
    [Rva(0x6964c0)] public void SetLeftOrRight(SharedConsts.Direction lOrR) { if(lOrR != SharedConsts.Direction.LEFT && lOrR != SharedConsts.Direction.RIGHT) return; m_faceSign=lOrR == SharedConsts.Direction.RIGHT ? 1 : -1; DoUpdateFaceSign(m_faceSign); }
    [Rva(0x695290)] public virtual void DoUpdateFaceSign(int faceSign) { throw new NoImpl(0x695290); }
    [Rva(0x694d70)] public virtual void Awake() { m_originScale=transform.localScale;m_behaviours=GetComponents<Behaviour>(); }
    [Rva(0x695610)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x695610); }
    [Rva(0x695500)] public void GatherAudio(List<string> audioSignals) { throw new NoImpl(0x695500); }
    [Rva(0x696a00)] public UnitAnimator() { m_faceSign=1; }

    public abstract partial class Behaviour : MonoBehaviour
    {
        public UnitAnimator animator { get; set; }
        [Rva(0x68f230)] public virtual void Init(UnitAnimator unitAnimator) { animator = unitAnimator; }
        [Rva(0x68f370)] public virtual void OnFinish() { }
        [Rva(0x68f3d0)] public virtual void OnReset(UnitAnimator oldAnimator) { }
        [Rva(0x68f430)] public virtual void OnTick(FP deltaTime) { }
        [Rva(0x68f2e0)] public virtual void OnEvent(Event ev, ValueBundle arg) { }
        [Rva(0x68f490)] public Behaviour() { throw new NoImpl(0x68f490); }

        public enum Event
        {
            ON_SPINE_ANIMATOR_RESET_SKELETON = 0,
            ON_ANIMATION_STOP = 1,
            ON_PLAY_ANIMATION = 2,
            ON_CUSTOM_TRIGGER = 3,
            ENUM = 4,
        }
    }

    public partial struct CurrentAniState
    {
        public string animKey;
        public float playSpeed;

    }
}
