using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct TargetOptions
{
    public SideType targetSide;
    public MotionMask targetMotion;
    public EntityCategory targetCategory;
    public bool enableAdvancedOptions;
    public bool ignoreTargetFree;
    public bool ignoreAllyTargetFree;
    public bool ignoreHealFree;
    public bool ignoreMotionMode;
    public bool ignoreTargetSide;
    public bool excludeSomeAbnormalFlags;
    public bool containSomeAbnormalFlags;
    public AbnormalFlag excludeAbnormalFlag;
    public AbnormalFlag containAbnormalFlag;
    public string[] excludedBuffKeys;
    public ActionPurposeMask purposeMask;
    public ProfessionCategory professionMask;
    public bool checkUnitType;
    public UnitTypeMask unitTypeMask;
    public bool onlyIgnoreSomeOfTargetFreeCase;
    public AbnormalFlag abnormalFlag;
    public AbnormalCombo abnormalCombo;
    public MapLayer m_mapLayer;
    public SideType m_sourceSide;
    public SideType? m_originTargetSide;
    public SideType m_targetSideMask;
    public KeyValuePair<PtrObjRef<Entity>, SourceSnapshot> m_sourceSnapshot;
    public PlayerSideMask m_sourcePlayerSideMask;

    public bool enableAdvanced
    {
        [Rva(0xa98300)] get { return enableAdvancedOptions; }
    }
    public bool ignoreTargetFreeOptions
    {
        [Rva(0xa98320)] get { return ignoreTargetFree; }
    }
    public bool onlyIgnoreSomeOfTargetFreeCaseOptions
    {
        [Rva(0xa98330)] get { throw new NoImpl(0xa98330); }
    }
    public bool forceExcludeSomeAbnormalFlags
    {
        [Rva(0x5309e0)] get { return excludeSomeAbnormalFlags; }
    }
    public bool forceContainSomeAbnormalFlags
    {
        [Rva(0xa98310)] get { return containSomeAbnormalFlags; }
    }
    public SideType targetSideMask
    {
        [Rva(0xa98350)] get { return m_targetSideMask; }
    }
    public PlayerSideMask sourcePlayerSideMask
    {
        [Rva(0xa98340)] get { return m_sourcePlayerSideMask; }
    }
    [Rva(0xa97840)] public static TargetOptions EasyOptions(SideType sideType, MotionMask motionMask, EntityCategory category) { throw new NoImpl(0xa97840); }
    [Rva(0xa97750)] public static TargetOptions AdvancedOptions(SideType targetSide, MotionMask motionMask, EntityCategory category, Entity source, SideType sourceSide, PlayerSideMask playerSide, ActionPurposeMask purposeMask, bool ignoreTargetFree, bool ignoreAllyTargetFree, bool ignoreHealFree, bool onlyIgnoreSomeOfTargetFreeCase, AbnormalFlag abnormalFlag, AbnormalCombo abnormalCombo, ProfessionCategory professionMask, bool excludeSomeAbnormalFlags, AbnormalFlag excludeAbnormalFlag, bool ignoreMotionMode) { var o=new TargetOptions{targetSide=targetSide,targetMotion=motionMask,targetCategory=category,enableAdvancedOptions=true,purposeMask=purposeMask,ignoreTargetFree=ignoreTargetFree,ignoreAllyTargetFree=ignoreAllyTargetFree,ignoreHealFree=ignoreHealFree,onlyIgnoreSomeOfTargetFreeCase=onlyIgnoreSomeOfTargetFreeCase,abnormalFlag=abnormalFlag,abnormalCombo=abnormalCombo,professionMask=professionMask,excludeSomeAbnormalFlags=excludeSomeAbnormalFlags,excludeAbnormalFlag=excludeAbnormalFlag,ignoreMotionMode=ignoreMotionMode};o.Init(sourceSide,playerSide,source,MapLayer.DEFAULT);return o; }
    [Rva(0xa978d0)] public void Init(SideType sourceType, PlayerSideMask sourcePlayerSideMask, Entity source, MapLayer mapLayer) { _InitSourceSnapshot(source); _InitSourceMapLayer(source,mapLayer); m_sourceSide=sourceType; m_sourcePlayerSideMask=sourcePlayerSideMask; m_originTargetSide??=targetSide; m_targetSideMask=ignoreTargetSide ? SideType.ALL : BattleUtil.ConvertSideType(m_sourceSide,m_originTargetSide.Value); }
    [Rva(0xa97880)] public void Init(SideType sourceType, PlayerSide sourcePlayerSide, Entity source) { Init(sourceType, PlayerSideCategories.ToMask(sourcePlayerSide),source,MapLayer.DEFAULT); }
    [Rva(0x531480)] public void SetPurposeMask(ActionPurposeMask purposeMask) { throw new NoImpl(0x531480); }
    [Rva(0xa97870)] public int GetLayerMask() { int result=0; if ((m_targetSideMask&SideType.ENEMY)!=0) result=Layers.ENEMY_MASK; if((m_targetSideMask&SideType.ALLY)!=0) result|=Layers.ALLY_MASK; if((m_targetSideMask&SideType.NEUTRAL)!=0) result|=Layers.NEUTRAL_MASK; return result; }
    [Rva(0xa97af0)] public bool VerifyTarget(Entity target, bool checkExtraProfession) { return (m_targetSideMask & target.side)==target.side && BattleUtil.VerifyTarget(target,targetMotion,targetCategory,m_sourcePlayerSideMask) && _VerifyAdvanced(target,checkExtraProfession); }
    [Rva(0xa979f0)] public bool VerifyTargetWithPlayerSide(Entity target, bool checkExtraProfession) { return (m_targetSideMask & target.side) == target.side && BattleUtil.VerifyTargetWithPlayerSide(target, targetMotion, targetCategory, m_sourcePlayerSideMask) && _VerifyAdvanced(target, checkExtraProfession); }
    [Rva(0xa97a80)] public bool VerifyTargetWithoutCheckingTargetSide(Entity target, bool checkExtraProfession) { return BattleUtil.VerifyTarget(target,targetMotion,targetCategory,m_sourcePlayerSideMask) && _VerifyAdvanced(target,checkExtraProfession); }
    [Rva(0xa97e70)] public bool _TryGetSourceMotionMode(out MotionMode motion) { var source=m_sourceSnapshot.Key.Get();if(source!=null&&source.aliveOrDying){motion=source.changeableMotionMode;return true;} if(m_sourceSnapshot.Value==null){motion=MotionMode.E_NUM;return false;} motion=m_sourceSnapshot.Value.sourceMotionMode;return true; }
    [Rva(0xa97ce0)] public void _InitSourceSnapshot(Entity source) { if(source==null){m_sourceSnapshot=new KeyValuePair<PtrObjRef<Entity>,SourceSnapshot>(PtrObjRef<Entity>.NULL_REF,null);return;} var reference=new PtrObjRef<Entity>(source);var snap=new SourceSnapshot{sourceMotionMode=source.changeableMotionMode};m_sourceSnapshot=new KeyValuePair<PtrObjRef<Entity>,SourceSnapshot>(reference,snap); }
    [Rva(0xa97b80)] public void _InitSourceMapLayer(Entity source, MapLayer mapLayer) { if (mapLayer!=MapLayer.DEFAULT) {m_mapLayer=mapLayer;return;}if(source!=null){m_mapLayer=source.mapLayer;return;}var contextSource=BattleController.instance.context.m_source.Peek();m_mapLayer=contextSource!=null?contextSource.mapLayer:MapLayer.DEFAULT; }
    [Rva(0xa97f70)] public bool _VerifyAdvanced(Entity target, bool checkExtraProfession) { if(m_mapLayer!=MapLayer.DEFAULT&&m_mapLayer!=target.mapLayer)return false; if(!enableAdvancedOptions)return true; if(excludedBuffKeys!=null) for(int i=0;i<excludedBuffKeys.Length;i++) {var key=excludedBuffKeys[i];if(!string.IsNullOrEmpty(key)&&target.ContainsBuff(key)) return false;} if(checkUnitType&&!BattleUtil.CheckEntityUnitType(unitTypeMask,target))return false; if(m_sourceSide!=SideType.NONE){if(!ignoreTargetFree && target.side!=m_sourceSide){if(target.isTargetFree)return false; _TryGetSourceMotionMode(out var motion);if(!ignoreMotionMode && target.isStillMotionTargetFreeWithImmuneFlag(AbnormalFlag.E_NUM,AbnormalCombo.E_NUM,motion)) return false;} if(ignoreTargetFree&&onlyIgnoreSomeOfTargetFreeCase){if(target.IsStillTargetFreeWithImmuneFlag(abnormalFlag,abnormalCombo))return false;_TryGetSourceMotionMode(out var motion);if(!ignoreMotionMode && target.isStillMotionTargetFreeWithImmuneFlag(abnormalFlag,abnormalCombo,motion))return false;}if(!ignoreAllyTargetFree&&target.isAllyTargetFree&&target.side==m_sourceSide)return false; if(excludeSomeAbnormalFlags&&target.attributes.GetAbnormalFlag(excludeAbnormalFlag))return false; if(containSomeAbnormalFlags&&!target.attributes.GetAbnormalFlag(containAbnormalFlag))return false;} if((purposeMask&ActionPurposeMask.HEAL)!=0&&!ignoreHealFree&&target.isHealFree)return false; var character=target as Character; if(character!=null){if(!BattleUtil.CheckProfessionMask(professionMask,character.data.profession,true)){if(!checkExtraProfession)return false;var extra=character.sharedData.extraProfession;return extra!=ProfessionCategory.NONE && (int)(professionMask&extra)>0;}} else if(target.side==SideType.ALLY) return professionMask==ProfessionCategory.NONE;return true; }
    [Rva(0xa982f0)] public bool _VerifyExtraProfession(ProfessionCategory extraProfession) { throw new NoImpl(0xa982f0); }

    public partial class SourceSnapshot
    {
        public MotionMode sourceMotionMode;

        [Rva(0x52acc0)] public SourceSnapshot() { }
    }
}
