using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class FeverBehaviour : BasicSkill.Behaviour, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
{
    public string _feverKey;
    public bool _leaveFeverWhenSkillEnd;
    public bool _skipSkillStateTickJoinFever;
    public FeverSystemManager m_feverManager;
    public bool m_isJoinDuringSkill;
    public bool m_isSelfInFever;
    public ObjectPtr<Entity> m_ownerPtr;

    public bool needDisplayFeverCast
    {
        [Rva(0x9d6680)] get { throw new NoImpl(0x9d6680); }
    }
    public bool isSelfInFever
    {
        [Rva(0x9d6620)] get { return m_isSelfInFever; }
    }
    public virtual bool needInFever
    {
        [Rva(0x9d6750)] get { throw new NoImpl(0x9d6750); }
    }
    public virtual bool isDirectlyJoinFeverTypeSkill
    {
        [Rva(0x9d65c0)] get { return false; }
    }
    public FeverSystemManager feverManager
    {
        [Rva(0x9d6500)] get { throw new NoImpl(0x9d6500); }
    }
    public long attributeMask
    {
        [Rva(0x9d64a0)] get { return 0; }
    }
    public long abnormalFlagMask
    {
        [Rva(0x9d63e0)] get { return 0x1000000; }
    }
    public long abnormalImmuneMask
    {
        [Rva(0x9d6440)] get { return 0; }
    }
    public long abnormalAntiMask
    {
        [Rva(0x9d62c0)] get { return 0; }
    }
    public long abnormalComboMask
    {
        [Rva(0x9d6380)] get { return 0; }
    }
    public long abnormalComboImmuneMask
    {
        [Rva(0x9d6320)] get { return 0; }
    }
    [Rva(0x9d4a20)] public override void AssignData(Blackboard blackboard) { throw new NoImpl(0x9d4a20); }
    [Rva(0x9d5a50)] public FeverResult _JoinFeverDuringSkill() { throw new NoImpl(0x9d5a50); }
    [Rva(0x9d5c70)] public FeverResult _JoinFever() { throw new NoImpl(0x9d5c70); }
    [Rva(0x9d5fd0)] public FeverResult _LeaveFever() { throw new NoImpl(0x9d5fd0); }
    [Rva(0x9d5180)] public override void OnOwnerFinish(Entity.FinishReason reason) { throw new NoImpl(0x9d5180); }
    [Rva(0x9d5250)] public override void OnSkillEnd() { throw new NoImpl(0x9d5250); }
    [Rva(0x9d5300)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x9d5300); }
    [Rva(0x9d4e90)] public override void OnCastSucceed() { throw new NoImpl(0x9d4e90); }
    [Rva(0x9d4d70)] public override void OnCastFailed() { throw new NoImpl(0x9d4d70); }
    [Rva(0x9d5770)] public void _CheckJoinFeverOrTickUseSkill() { throw new NoImpl(0x9d5770); }
    [Rva(0x9d5f20)] public void _LeaveFeverIfNecessary() { throw new NoImpl(0x9d5f20); }
    [Rva(0x9d4cb0)] public virtual void OnBeforeJoinFever(bool isJoinDuringSkill) { }
    [Rva(0x9d5120)] public virtual void OnJoinFeverFail(bool isJoinDuringSkill) { }
    [Rva(0x9d4bf0)] public virtual void OnAfterJoinFever(bool isJoinDuringSkill) { }
    [Rva(0x9d4d10)] public virtual void OnBeforeLeaveFever(bool isJoinDuringSkill) { }
    [Rva(0x9d4c50)] public virtual void OnAfterLeaveFever(bool isJoinDuringSkill) { }
    [Rva(0x9d5480)] public void UseSkillByFeverLogic() { throw new NoImpl(0x9d5480); }
    [Rva(0x9d5940)] public bool _IsDuringSkill() { throw new NoImpl(0x9d5940); }
    [Rva(0x9d4b10)] public bool GetValue(AttributeType attributeType, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0x9d4b10); }
    [Rva(0x9d61f0)] public FeverBehaviour() { throw new NoImpl(0x9d61f0); }

    public partial struct FeverResult
    {
        public bool joinSuccess;
        public bool isHandled;

        public static FeverResult FAIL
        {
            [Rva(0x9d83c0)] get { throw new NoImpl(0x9d83c0); }
        }
        public static FeverResult SUCCESS
        {
            [Rva(0x9d8440)] get { throw new NoImpl(0x9d8440); }
        }
    }
}
