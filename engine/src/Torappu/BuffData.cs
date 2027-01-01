using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuffData
{
    public AttributeModifierData attributes;
    public string buffKey;
    public bool loadFromDB;
    public bool isDurableBuff;
    public bool isDamageMissable;
    public bool isSilenceable;
    public bool isStunnable;
    public bool isFreezable;
    public bool isLevitatable;
    public bool isGroundBoundable;
    public StatusResistable statusResistable;
    public string templateKey;
    public bool disableOverride;
    public string overrideKey;
    public OverrideType overrideType;
    public int maxStackCnt;
    public bool refreshRemainingTimeWhenStackMax;
    public bool clearAllStackCntWhenTimeUp;
    public int maxValidStackCnt;
    public bool independentCharacterSource;
    public string overrideEffectKey;
    public bool overrideOnEventPriority;
    public OnEventPriority onEventPriority;
    public string audioSignal;
    public LifeType lifeTimeType;
    public bool takeSnapshotWhenExtend;
    public string durationKey;
    public string remainingTimeKey;
    public float lifeTime;
    public LifeType triggerLifeType;
    public int triggerCnt;
    public float triggerInterval;
    public bool waitFirstTriggerInterval;
    public float firstTriggerInterval;
    public int priority;
    public string[] priorityBBKeys;
    public bool stripBlackboardParamsWithBuffKey;
    public List<Blackboard.DataPair> blackboard;
    public bool enableInitDirectionFromSource;

    public bool isAutoPriority
    {
        [Rva(0x237c540)] get { return priority < 0; }
    }
    [Rva(0x237c110)] public string GetOverrideKey() { if(disableOverride)return string.Empty; return string.IsNullOrEmpty(overrideKey) ? buffKey : overrideKey; }
    [Rva(0x237c1b0)] public override string ToString() { throw new NoImpl(0x237c1b0); }
    [Rva(0x237c080)] public BuffData EnsureBuffData() { throw new NoImpl(0x237c080); }
    [Rva(0x237bc70)] public BuffData DeepClone() { var copy=new BuffData{attributes=attributes.DeepClone(),buffKey=buffKey,loadFromDB=loadFromDB,isDurableBuff=isDurableBuff,isDamageMissable=isDamageMissable,isSilenceable=isSilenceable,isStunnable=isStunnable,isFreezable=isFreezable,isLevitatable=isLevitatable,statusResistable=statusResistable,templateKey=templateKey,disableOverride=disableOverride,overrideKey=overrideKey,overrideType=overrideType,maxStackCnt=maxStackCnt,refreshRemainingTimeWhenStackMax=refreshRemainingTimeWhenStackMax,clearAllStackCntWhenTimeUp=clearAllStackCntWhenTimeUp,maxValidStackCnt=maxValidStackCnt,independentCharacterSource=independentCharacterSource,overrideEffectKey=overrideEffectKey,overrideOnEventPriority=overrideOnEventPriority,onEventPriority=onEventPriority,audioSignal=audioSignal,lifeTimeType=lifeTimeType,takeSnapshotWhenExtend=takeSnapshotWhenExtend,durationKey=durationKey,lifeTime=lifeTime,triggerLifeType=triggerLifeType,triggerCnt=triggerCnt,triggerInterval=triggerInterval,waitFirstTriggerInterval=waitFirstTriggerInterval,firstTriggerInterval=firstTriggerInterval,priority=priority,stripBlackboardParamsWithBuffKey=stripBlackboardParamsWithBuffKey,enableInitDirectionFromSource=enableInitDirectionFromSource,priorityBBKeys=priorityBBKeys==null?null:(string[])priorityBBKeys.Clone()};if(blackboard!=null && blackboard.Count!=0)copy.blackboard=new Blackboard(blackboard);return copy; }
    [Rva(0x237c400)] public BuffData() { attributes=new AttributeModifierData();statusResistable=StatusResistable.AUTOMATIC;templateKey="empty";maxStackCnt=1;maxValidStackCnt=-1;lifeTimeType=LifeType.LIMITED;triggerInterval=-1f;waitFirstTriggerInterval=true;firstTriggerInterval=-1f;priority=-1; }

    public enum OverrideType
    {
        DEFAULT = 0,
        STACK = 1,
        UNIQUE = 2,
        EXTEND = 3,
        EXTEND_TIME = 4,
    }

    public enum StatusResistable : byte
    {
        NO = 0,
        YES = 1,
        AUTOMATIC = 2,
    }

    public enum OnEventPriority
    {
        HIGHER_PRIORITY = 2000,
        HIGH_PRIORITY = 1000,
        DEFAULT = 0,
        LOW_PRIORITY = -1000,
        LOWER_PRIORITY = -2000,
        LOWEST_PRIORITY = -3000,
        TITI_DOZE_PRIORITY = -4000,
    }
}
