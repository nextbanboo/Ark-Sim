using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BakeMuzzleController
{
    public SpineAnimator m_host;
    public BakedSpineData m_spineBakedData;
    public SkinBattleLogicConfig m_inheritedBattleLogic;
    public float m_inheritedEventLastTime;
    public int m_inheritedEventVersion;
    public bool m_preserveInheritedFaceTime;
    public float m_currentAnimSpeed;
    public float m_currentAnimTime;
    public float m_currentDelta;
    public float m_previousAnimTime;
    public float m_loopTime;
    public string m_activeFaceKey;
    public bool m_isLoop;
    public bool m_isPlaying;
    public FP m_animLength;
    public BakedEventTimeline m_bakedEventTimeline;
    public Dictionary<int, BakedMountPointData> m_bakedMountPointDict;
    public bool[] m_hasTriggeredEvent;
    public bool m_isMixing;
    public FP m_mixDelay;
    public string m_targetAnimName;
    public FP m_animLastTime;
    public bool m_isSpineMixing;
    public FP m_spineMixDuration;
    public string m_mixingFromAnimName;
    public Dictionary<int, BakedMountPointData> m_mixingFromBakedMPDict;
    public string m_mixingFromFaceKey;
    public FP m_mixingFromTime;
    public FP m_mixingEnd;
    public Dictionary<Entity.MountPointType, CachePointData> m_cachePointDict;
    public string m_animationName;

    public bool isValid { get; set; }
    public string animationName
    {
        [Rva(0x68c680)] get { return m_animationName; }
        [Rva(0x68c7a0)] set { if(!isValid)return; if(string.Equals(m_animationName,value) && !m_isLoop && string.Equals(m_activeFaceKey,m_host.GetActiveFaceKey()) && (m_inheritedBattleLogic==null || m_bakedMountPointDict!=null))return; if(m_inheritedBattleLogic==null){m_animationName=value; value=m_animationName;} OnSetAnimation(value,m_isLoop); }
    }
    public bool loop
    {
        [Rva(0x68c740)] get { return m_isLoop; }
        [Rva(0x68c9b0)] set { m_isLoop = value; }
    }
    [Rva(0x687fa0)] public void TryInitialize(SpineAnimator host) { var config=host!=null ? host.skinHooker?.battleLogicConfig : null; if(m_inheritedBattleLogic!=null || (config!=null && config.enabled)) _ResetInheritedPlayback(); if(host!=null){if(config!=null && config.enabled){_InitializeInheritedBattleLogic(host,config);return;} var path=host.host.GetBakeMuzzleDataPath(); var dh=BakeMuzzleDataHolder.instanceOrNull; if(dh!=null && !string.IsNullOrEmpty(path) && dh.TryGetCached(path,out var data) && data!=null){m_host=host; m_spineBakedData=data; isValid=true;return;}} _MarkInvalidAndClear(); }
    [Rva(0x689d20)] public void _InitializeInheritedBattleLogic(SpineAnimator host, SkinBattleLogicConfig config) { throw new NoImpl(0x689d20); }
    [Rva(0x68a200)] public void _ResetInheritedPlayback() { throw new NoImpl(0x68a200); }
    [Rva(0x6876f0)] public void OnTick(FP delta) { throw new NoImpl(0x6876f0); }
    [Rva(0x687bb0)] public void OnUpdate(FP delta) { if(!isValid || !m_isPlaying)return; _CheckAnimTime(); float previousTime=m_inheritedEventLastTime>=0f ? (m_isLoop?m_loopTime:m_currentAnimTime) : -1f; m_currentAnimTime=(float)delta*m_currentAnimSpeed+m_currentAnimTime; if(m_isLoop)m_loopTime=(float)delta*m_currentAnimSpeed+m_loopTime; if(m_isSpineMixing)m_mixingFromTime=m_mixingFromTime+(FP)m_currentAnimSpeed*delta; if(m_inheritedBattleLogic!=null)_UpdateInheritedMixingAnim(previousTime,(float)delta*m_currentAnimSpeed); _UpdateBakedData(); if(m_inheritedBattleLogic==null){_CheckBakedEvent();_UpdateMixingAnim();}else _CheckInheritedBakedEvent(); }
    [Rva(0x686c00)] public void OnSetAnimation(string animationName, bool loop) { if(!isValid)return;bool preserve=m_inheritedBattleLogic!=null && string.Equals(m_animationName,animationName) && !string.IsNullOrEmpty(m_activeFaceKey) && m_activeFaceKey!=m_host.GetActiveFaceKey();float saved=m_currentAnimTime,savedLoop=m_loopTime,savedEvent=m_inheritedEventLastTime;OnReset();_ClearMixingData();m_preserveInheritedFaceTime=preserve;m_isPlaying=true;m_isLoop=loop;var entry=m_host.skeleton.AnimationState.GetCurrent(0);if(entry!=null){m_currentAnimTime=entry.AnimationTime==0f?0f:entry.AnimationTime;m_animLastTime=(FP)entry.nextAnimationLast;m_loopTime=m_isLoop?entry.trackTime:0f;m_animLength=(FP)(entry.animationEnd-entry.animationStart);}if(!m_isLoop)m_loopTime=0f;if(preserve){m_currentAnimTime=saved;m_loopTime=m_isLoop?savedLoop:0f;m_animLastTime=(FP)savedEvent;}var face=m_host.GetActiveFaceKey();if(m_inheritedBattleLogic!=null && string.IsNullOrEmpty(m_activeFaceKey))m_activeFaceKey=face;_InitSpineMixingData(entry);_InitBakedData(animationName,face);if(preserve)m_inheritedEventLastTime=savedEvent;if(m_inheritedBattleLogic==null && (m_spineBakedData?.bakedAnimDatas==null || !m_spineBakedData.bakedAnimDatas.ContainsKey(m_animationName) || m_spineBakedData.bakedAnimDatas[m_animationName].skipZeroFrameUpdate))return;_UpdateBakedData(); }
    [Rva(0x686870)] public void OnAddAnimation(string animName, bool loop, float delay) { if(!isValid)return;m_isMixing=true;m_targetAnimName=animName;if(delay<=0f)delay=m_host.skeleton.state.GetCurrent(0).next.delay;m_mixDelay=(FP)delay; }
    [Rva(0x687130)] public void OnSetRawAnimationName(string animationName) { throw new NoImpl(0x687130); }
    [Rva(0x686a10)] public void OnAnimatorStop() { if(isValid) m_isPlaying=false; }
    [Rva(0x687af0)] public void OnUpdateTimeScale(float speed) { if(isValid) m_currentAnimSpeed=speed; }
    [Rva(0x687200)] public void OnSyncAnimationState(IFaceConfiguration to, IFaceConfiguration from) { if(!isValid)return;var faceKey=m_host.GetFaceKey(to);var skel=m_host.skeleton;if(skel is null || skel.state==null)return;var track=skel.state.GetCurrent(0);if(track==null)return;if(track.next!=null){_ClearMixingData();m_isMixing=true;m_targetAnimName=track.next.animation.name;m_mixDelay=(FP)track.next.delay;}if(m_inheritedBattleLogic!=null && m_preserveInheritedFaceTime){float saved=m_inheritedEventLastTime;m_animLastTime=(FP)saved;_InitSpineMixingData(track);_InitBakedData(m_animationName,faceKey);m_inheritedEventLastTime=saved;_UpdateBakedData();m_preserveInheritedFaceTime=false;return;}if(string.Equals(track.animation.name,m_animationName)){m_currentAnimTime=track.AnimationTime;if(m_isLoop){m_loopTime=track.trackTime;if(m_inheritedBattleLogic==null && m_currentAnimTime<track.animationLast && m_bakedEventTimeline?.events!=null){for(int i=0;i<m_bakedEventTimeline.events.Length;i++)if(track.animationLast<m_bakedEventTimeline.eventTime[i] && string.Equals(m_bakedEventTimeline.events[i],"OnAttack"))m_host.host.eventPool.Emit((Entity.Event)19,null);}}m_animLastTime=(FP)track.nextAnimationLast;}else m_currentAnimTime=0f;_InitSpineMixingData(track);_InitBakedData(m_animationName,faceKey);_UpdateBakedData(); }
    [Rva(0x686ac0)] public void OnReset() { if(!isValid)return;m_currentAnimTime=0f; m_hasTriggeredEvent=null;m_animLastTime=(FP)(-1);if(m_inheritedBattleLogic!=null){m_inheritedEventVersion++;m_inheritedEventLastTime=-1f;m_preserveInheritedFaceTime=false;m_isPlaying=false;m_animationName=null;m_bakedEventTimeline=null;} }
    [Rva(0x6866e0)] public MountPoint GetMountPoint(Entity.MountPointType mountType)
    {
        if (!isValid) return null;
        m_cachePointDict.TryGetValue(mountType, out var entry);
        if (entry == null) return null;
        return new MountPoint(m_host.host, entry.cachePoint.transform);
    }
    [Rva(0x688eb0)] public void _InitBakedData(string animName, string activeFaceKey)
    {
        if (m_inheritedBattleLogic != null)
        {
            m_animationName = animName;
            m_bakedMountPointDict = null;
            m_mixingFromBakedMPDict = null;
            m_bakedEventTimeline = null;
            m_inheritedEventVersion++;
        }

        m_spineBakedData.bakedAnimDatas.TryGetValue(activeFaceKey, out var face);
        if (face == null)
        {
            if (m_inheritedBattleLogic == null)
                DLog.LogError(string.Concat("Anim config not found! Face Key: ", activeFaceKey, ", animation name: ", animName));
            else
                DLog.LogError(string.Concat("[SkinBattleLogic] Missing inherited face ", activeFaceKey, ", animation ", animName, ", unit ", m_host.host.name, "."));
            return;
        }
        m_activeFaceKey = activeFaceKey;
        if (m_isSpineMixing && (FP)m_currentAnimTime < m_spineMixDuration)
        {
            _InitMixingFromBakedData();
            if (m_inheritedBattleLogic != null && m_mixingFromBakedMPDict == null) return;
        }

        face.bakedMPDatas.TryGetValue(animName, out var points);
        face.bakedEvents.TryGetValue(animName, out var timeline);
        if (points == null)
        {
            if (m_inheritedBattleLogic != null)
            {
                DLog.LogError(string.Concat("[SkinBattleLogic] Missing inherited animation data for ", m_host.host.name, ", face ", activeFaceKey, ", animation ", animName, "."));
                return;
            }
            DLog.LogError(string.Concat("Baked mount point data not found! Face Key: ", activeFaceKey, ", animation name: ", animName));
        }
        m_animationName = animName;
        m_bakedEventTimeline = timeline;
        m_bakedMountPointDict = points;
        if (m_inheritedBattleLogic != null) m_inheritedEventLastTime = m_animLastTime.AsFloat();

        int count = m_bakedEventTimeline?.events?.Length ?? 0;
        m_hasTriggeredEvent = new bool[count];
        if (count > 0)
        {
            CollectionExtensions.ResetAllElementAsDefault(m_hasTriggeredEvent);
            for (int i = 0; i < m_bakedEventTimeline.events.Length; i++)
                if (m_animLastTime > (FP)m_bakedEventTimeline.eventTime[i]) m_hasTriggeredEvent[i] = true;
        }
        foreach (int key in m_bakedMountPointDict.Keys)
        {
            var mountType = (Entity.MountPointType)key;
            if (!m_cachePointDict.ContainsKey(mountType))
                m_cachePointDict[mountType] = BattleController.instance.cachePointPool.Allocate();
        }
    }
    [Rva(0x688200)] public void _CheckAnimTime() { if(!float.IsInfinity(m_currentAnimTime)&&!float.IsInfinity(m_currentAnimSpeed))return;var entry=m_host!=null && m_host.skeleton!=null && m_host.skeleton.state!=null ? m_host.skeleton.state.GetCurrent(0) : null;m_currentAnimTime=entry!=null?entry.animationEnd:0f; m_currentAnimSpeed=1f;m_loopTime=0f;m_mixingFromTime=FP.Zero; }
    [Rva(0x68a5b0)] public void _UpdateBakedData() { if(m_inheritedBattleLogic==null || m_bakedMountPointDict!=null){if(m_isLoop && m_animLength!=(FP)0){float oldTime=m_currentAnimTime;m_currentAnimTime=m_loopTime%m_animLength.AsFloat();if(((FP)oldTime>m_animLength || m_currentAnimTime<m_currentDelta) && m_hasTriggeredEvent!=null)Array.Clear(m_hasTriggeredEvent,0,m_hasTriggeredEvent.Length);}if(m_isSpineMixing && (FP)m_currentAnimTime<m_spineMixDuration)_UpdateMixCachePoint(m_bakedMountPointDict,m_mixingFromBakedMPDict);else _UpdateCachePointDict(m_bakedMountPointDict);}if(m_isSpineMixing && (FP)m_currentAnimTime>=m_spineMixDuration)_ClearSpineMixingData(); }
    [Rva(0x6883b0)] public void _CheckBakedEvent() { if(m_bakedEventTimeline?.events==null)return;for(int i=0;i<m_bakedEventTimeline.events.Length;i++){if(!m_hasTriggeredEvent[i] && m_bakedEventTimeline.eventTime[i]<m_currentAnimTime && string.Equals(m_bakedEventTimeline.events[i],"OnAttack")){m_host.host.eventPool.Emit((Entity.Event)0x13,null);m_hasTriggeredEvent[i]=true;}} }
    [Rva(0x6885a0)] public void _CheckInheritedBakedEvent() { throw new NoImpl(0x6885a0); }
    [Rva(0x688790)] public void _ClearMixingData() { m_isMixing=false; m_mixDelay=FP.Zero; m_targetAnimName=string.Empty; }
    [Rva(0x688850)] public void _ClearSpineMixingData() { m_isSpineMixing=false; m_mixingFromTime=FP.Zero; m_mixingFromAnimName=string.Empty; m_spineMixDuration=FP.Zero; m_mixingFromFaceKey=string.Empty; m_mixingEnd=FP.Zero; }
    [Rva(0x68a7c0)] public void _UpdateCachePointDict(Dictionary<int, BakedMountPointData> bpDict) { foreach(var k in EnumInfoCache<Entity.MountPointType>.GetValues()){bpDict.TryGetValue((int)k,out var a);if(a==null)continue;FP step=GlobalConsts.FIXED_DELTA_TIME_FP/(FP)a.bakedStepInterval;int i=MathUtil.FloorToInt((FP)m_currentAnimTime/step);if(m_isSpineMixing && (FP)m_currentAnimTime<m_spineMixDuration && m_mixingFromTime<m_mixingEnd)i=MathUtil.FloorToInt(m_mixingFromTime/step);var tf=m_host.GetMountPoint(k);var parent=tf!=null && tf.parent!=null?tf.parent:m_host.skeleton.transform;m_cachePointDict[k].cachePoint.transform.parentInternal=parent;float st=(float)step;Vector3 pa,sa;Quaternion qa;float ta=(m_currentAnimTime-i*st)/st;if(i<0 || i>=a.frameCount)i=a.frameCount-1;if(i<a.frameCount-1){pa=Vector3.Lerp(a.GetPosition(i),a.GetPosition(i+1),ta);qa=BakeMuzzleUtil.SafeLerpQuaternion(a.GetRotation(i),a.GetRotation(i+1),ta);sa=Vector3.Lerp(a.GetScale(i),a.GetScale(i+1),ta);}else{pa=a.GetPosition(i);qa=a.GetRotation(i);sa=a.GetScale(i);}var tr=m_cachePointDict[k].cachePoint.transform;tr.SetLocalPositionAndRotation(pa,qa);tr.localScale=sa;} }
    [Rva(0x688cc0)] public void _GetInterpolatedTransform(BakedMountPointData bpData, float animTime, out Vector3 position, out Quaternion rotation, out Vector3 scale) { throw new NoImpl(0x688cc0); }
    [Rva(0x688960)] public void _GetInterpolatedTransform(BakedMountPointData bpData, int frame, float animTime, float bakedStep, out Vector3 position, out Quaternion rotation, out Vector3 scale) { throw new NoImpl(0x688960); }
    [Rva(0x68b330)] public void _UpdateMixCachePoint(Dictionary<int, BakedMountPointData> bakedMountPointDict, Dictionary<int, BakedMountPointData> mixMountPointDict) { if(m_spineMixDuration<=(FP)0)return;float aMix=Mathf.Clamp01(m_currentAnimTime/(float)m_spineMixDuration);foreach(var k in EnumInfoCache<Entity.MountPointType>.GetValues()){bakedMountPointDict.TryGetValue((int)k,out var a);mixMountPointDict.TryGetValue((int)k,out var b);if(a==null || b==null)continue;var tf=m_host.GetMountPoint(k);var parent=tf!=null && tf.parent!=null?tf.parent:m_host.skeleton.transform;m_cachePointDict[k].cachePoint.transform.parentInternal=parent;FP stepA=GlobalConsts.FIXED_DELTA_TIME_FP/(FP)a.bakedStepInterval;int i=MathUtil.FloorToInt((FP)m_currentAnimTime/stepA);float stA=(float)stepA;Vector3 pa,sa;Quaternion qa;float ta=(m_currentAnimTime-i*stA)/stA;if(i<0 || i>=a.frameCount)i=a.frameCount-1;if(i<a.frameCount-1){pa=Vector3.Lerp(a.GetPosition(i),a.GetPosition(i+1),ta);qa=BakeMuzzleUtil.SafeLerpQuaternion(a.GetRotation(i),a.GetRotation(i+1),ta);sa=Vector3.Lerp(a.GetScale(i),a.GetScale(i+1),ta);}else{pa=a.GetPosition(i);qa=a.GetRotation(i);sa=a.GetScale(i);}float timeB=(float)m_mixingFromTime;FP stepB=GlobalConsts.FIXED_DELTA_TIME_FP/(FP)b.bakedStepInterval;int j=MathUtil.FloorToInt((FP)timeB/stepB);float stB=(float)stepB;Vector3 pb,sb;Quaternion qb;float tb=(timeB-j*stB)/stB;if(j<0 || j>=b.frameCount)j=b.frameCount-1;if(j<b.frameCount-1){pb=Vector3.Lerp(b.GetPosition(j),b.GetPosition(j+1),tb);qb=BakeMuzzleUtil.SafeLerpQuaternion(b.GetRotation(j),b.GetRotation(j+1),tb);sb=Vector3.Lerp(b.GetScale(j),b.GetScale(j+1),tb);}else{pb=b.GetPosition(j);qb=b.GetRotation(j);sb=b.GetScale(j);}var tr=m_cachePointDict[k].cachePoint.transform;tr.SetLocalPositionAndRotation(Vector3.Lerp(pb,pa,aMix),BakeMuzzleUtil.SafeLerpQuaternion(qb,qa,aMix));tr.localScale=Vector3.Lerp(sb,sa,aMix);} }
    [Rva(0x68b050)] public void _UpdateInheritedMixingAnim(float previousTime, float delta) { throw new NoImpl(0x68b050); }
    [Rva(0x68c1e0)] public void _UpdateMixingAnim() { if(!m_isMixing || (FP)m_currentAnimTime<m_mixDelay)return;float previous=m_currentAnimTime,delay=(float)m_mixDelay;string face=m_host.GetActiveFaceKey();var cur=m_host.skeleton.state.GetCurrent(0);var next=cur.next;if(next==null){m_currentAnimTime=cur.trackTime;}else{m_currentAnimTime=cur.timeScale!=0f?((previous-delay)/cur.timeScale)*next.timeScale:0f;m_animLength=(FP)(next.animationEnd-next.animationStart);m_isLoop=next.loop;m_animLastTime=(FP)next.animationLast;}_InitBakedData(m_targetAnimName,face);_ClearMixingData(); }
    [Rva(0x689790)] public void _InitMixingFromBakedData() { m_spineBakedData.bakedAnimDatas.TryGetValue(m_mixingFromFaceKey,out var face);if(face==null){if(m_inheritedBattleLogic==null){if(!string.IsNullOrEmpty(m_mixingFromFaceKey))DLog.LogError(string.Concat("Anim config not found! Face Key: ",m_mixingFromFaceKey,", animation name: ",m_mixingFromAnimName));}else DLog.LogError(string.Concat("[SkinBattleLogic] Missing inherited mixing face ",m_mixingFromFaceKey,", animation ",m_mixingFromAnimName,", unit ",m_host.host.name,"."));return;}face.bakedMPDatas.TryGetValue(m_mixingFromAnimName,out m_mixingFromBakedMPDict);if(m_inheritedBattleLogic!=null && m_mixingFromBakedMPDict==null)DLog.LogError(string.Concat("[SkinBattleLogic] Missing inherited mixing animation data for ",m_host.host.name,", face ",m_mixingFromFaceKey,", animation ",m_mixingFromAnimName,".")); }
    [Rva(0x689b90)] public void _InitSpineMixingData(Spine.TrackEntry currentTrack) { if(currentTrack!=null && currentTrack.mixingFrom!=null && currentTrack.mixDuration>0f && currentTrack.mixTime<currentTrack.mixDuration){m_mixingFromAnimName=currentTrack.mixingFrom.animation.name; m_isSpineMixing=true;m_spineMixDuration=(FP)currentTrack.mixDuration;m_mixingFromFaceKey=m_activeFaceKey;m_mixingFromTime=(FP)currentTrack.mixingFrom.AnimationTime;m_mixingEnd=(FP)currentTrack.mixingFrom.animationEnd;}else{_ClearSpineMixingData();} }
    [Rva(0x68a130)] public void _MarkInvalidAndClear() { isValid = false; m_host = null; }
    [Rva(0x68c410)] public BakeMuzzleController() { throw new NoImpl(0x68c410); }
}
