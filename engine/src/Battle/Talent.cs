using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Talent : BasicTalent
{
    public bool _attachInDummy;
    public int _defaultModeIndex;
    public int _attackBlackboardModeIndex;
    public int[] _extraAttackBlackboardModeIndices;
    public bool _overrideDefaultRangeId;
    public bool _applyTalentScale;
    public bool _influenceSkillBlackboard;
    public bool _fromRawDataToSkill;
    public bool _applyTalentRange;
    public bool _applyBlackboardBySkill;
    public bool _applyStrBlackboardBySkill;
    public bool _writeRangeIdToProjectileBlackboard;
    public bool _affectWhenNotRootTalent;
    public bool _scaleCertainKeyFlag;
    public string[] _scaleCertainKeyList;
    public bool _scaleCertainMode;
    public List<int> _scaleModeIndices;

    public override bool attachInDummy
    {
        [Rva(0xa08e90)] get { return _attachInDummy; }
    }
    public override bool affectWhenNotRootTalent
    {
        [Rva(0xa08a40)] get { return _affectWhenNotRootTalent; }
    }
    public override bool overrideDefaultRangeId
    {
        [Rva(0xa08fb0)] get { return _overrideDefaultRangeId; }
    }
    public override bool applyTalentScale
    {
        [Rva(0xa08cd0)] get { if(!_applyTalentScale)return false; if(!_scaleCertainMode || _scaleModeIndices==null || _scaleModeIndices.Count==0 || parentMode==null)return true;return _scaleModeIndices.Contains(parentMode.index); }
    }
    public bool scaleCertainMode
    {
        [Rva(0xa090d0)] get { return _scaleCertainMode; }
    }
    public override int defaultModeIndex
    {
        [Rva(0xa08ef0)] get { return _defaultModeIndex; }
    }
    public override bool scaleCertainKeyFlag
    {
        [Rva(0xa09010)] get { return _scaleCertainKeyFlag; }
    }
    public override string[] scaleCertainKeyList
    {
        [Rva(0xa09070)] get { return _scaleCertainKeyList; }
    }
    public override bool applyTalentRangeBySkill
    {
        [Rva(0xa08b60)] get { return _applyTalentRange; }
    }
    public override bool applyBlackboardBySkill
    {
        [Rva(0xa08aa0)] get { return _applyBlackboardBySkill; }
    }
    public override bool applyStrBlackboardBySkill
    {
        [Rva(0xa08b00)] get { return _applyStrBlackboardBySkill; }
    }
    public override bool writeRangeIdToProjectileBlackboard
    {
        [Rva(0xa09190)] get { return _writeRangeIdToProjectileBlackboard; }
    }
    public bool useAttackBlackboardModeIndex
    {
        [Rva(0xa09130)] get { throw new NoImpl(0xa09130); }
    }
    public bool influenceSkillBlackboard
    {
        [Rva(0xa08f50)] get { return _influenceSkillBlackboard; }
    }
    public bool applyTalentScaleModeValid
    {
        [Rva(0xa08bc0)] get { throw new NoImpl(0xa08bc0); }
    }
    [Rva(0xa086c0)] public override Blackboard GenerateAttackBlackboard(UnitMode mode) { if(_attackBlackboardModeIndex>=0 && mode.index!=_attackBlackboardModeIndex && (_extraAttackBlackboardModeIndices==null || Array.IndexOf(_extraAttackBlackboardModeIndices,mode.index)<0))return base.GenerateAttackBlackboard(mode);Blackboard bb=null;if(data.blackboard!=null)data.blackboard.GenerateBlackboardWithPrefix(ref bb,"attack@");return bb; }
    [Rva(0xa087f0)] public override Blackboard GetSkillBlackboardFromRawData(TalentData talentData) { if(!_fromRawDataToSkill)talentData=data;Blackboard bb=null;if(_influenceSkillBlackboard && talentData!=null && talentData.blackboard!=null)talentData.blackboard.GenerateBlackboardWithPrefix(ref bb,"skill@");return bb; }
    [Rva(0xa08970)] public Talent() { throw new NoImpl(0xa08970); }
}
