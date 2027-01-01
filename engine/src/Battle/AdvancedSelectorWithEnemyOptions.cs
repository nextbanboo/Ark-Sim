using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithEnemyOptions : AdvancedSelector
{
    public EnemyLevelMask _enemyLevelMask;
    public MotionMask _motionMask;
    public bool _allowNoneApplyWay;
    public SourceApplyWay _applyWay;
    public bool _filterByEnemiesKey;
    public EnemyKeyExcludeMode _filterEnemyKeyMode;
    public string _enemyKey;
    public bool _filterByEnemiesMode;
    public bool _filterByEnemiesTag;
    public int _enemyMode;
    public string _enemyTag;
    public bool _excludeDisappeared;
    public bool _excludeInCombat;
    public bool _filterBuff;
    public bool _buffKeyExcluded;
    public string _buffKey;
    public bool _checkReachableToOwner;
    public bool _avoidObstacleLike;
    public bool _checkOwnerCanBlockEnemy;
    public bool _filterUnbalance;
    public bool _filterNotInUnbalance;
    public bool _filterAbnormalImmune;
    public AbnormalFlag _abnormalFlagImmune;
    public bool _filterEnemyMassLevel;
    public CompareType _massCompareType;
    public int _massLevel;
    public string m_enemyKey;
    public int m_filterMassLevel;

    public bool filterBuff
    {
        [Rva(0xa2be90)] get { return _filterBuff; }
    }
    public bool checkReachableToOwner
    {
        [Rva(0xa2be30)] get { return _checkReachableToOwner; }
    }
    public bool checkOwnerCanBlockEnemy
    {
        [Rva(0xa2bdd0)] get { return _checkOwnerCanBlockEnemy; }
    }
    public bool filterUnbalance
    {
        [Rva(0xa2bf50)] get { return _filterUnbalance; }
    }
    public bool filterEnemyMassLevel
    {
        [Rva(0xa2bef0)] get { return _filterEnemyMassLevel; }
    }
    [Rva(0xa2ba50)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);if(blackboard!=null){m_enemyKey=blackboard.GetStringOrDefault("enemy_key",_enemyKey,true);m_filterMassLevel=blackboard.GetIntOrDefault("mass_level",_massLevel,false);} }
    [Rva(0xa2b480)] public override void OnPostFilter(List<Entity> candidates) { for(int i=(candidates?.Count??0)-1;i>=0;i--){var e=candidates[i] as Enemy;if(e==null){candidates.RemoveAt(i);continue;}bool level=((1<<(int)e.data.levelType)&(int)_enemyLevelMask)>0;bool motion=((1<<(int)e.changeableMotionMode)&(int)_motionMask)>0;bool way=_allowNoneApplyWay&&e.allApplyWay==0||(int)(_applyWay&e.allApplyWay)>0;bool keyMatch=string.Equals(m_enemyKey,e.data.key);bool key=!_filterByEnemiesKey||(_filterEnemyKeyMode==0?keyMatch:!keyMatch);bool mode=!_filterByEnemiesMode||e.currentModeIndex==_enemyMode;bool tag=!_filterByEnemiesTag||e.CheckHasFilterTag(_enemyTag);bool visible=!_excludeDisappeared||!e.isDisappeared;bool buff=!_filterBuff||e.ContainsBuff(_buffKey)!=_buffKeyExcluded;bool combat=!_excludeInCombat||!e.isInCombat;bool reach=!_checkReachableToOwner||Map.instance.CheckReachable(e.data.motion,e.gridPosition,owner.gridPosition,_avoidObstacleLike);bool block=!_checkOwnerCanBlockEnemy||_CheckOwnerCanBlockEnemy(e);bool balance=!_filterUnbalance||!e.isUnbalanced;bool immune=!_filterAbnormalImmune||e.attributes.GetAbnormalImmune(_abnormalFlagImmune)==_filterNotInUnbalance;bool mass=!_filterEnemyMassLevel||MathUtil.GetCompareFuncFP(_massCompareType)((FP)e.massLevel,(FP)m_filterMassLevel);if(!(level&&motion&&way&&key&&mode&&tag&&visible&&buff&&combat&&reach&&block&&balance&&immune&&mass))candidates.RemoveAt(i);}base.OnPostFilter(candidates); }
    [Rva(0xa2bb50)] public bool _CheckOwnerCanBlockEnemy(Enemy enemy) { { var c = owner as Character; return c != null && enemy.CheckBlockableWithoutCheckRange(c) && c.blockManager.CheckBlockVolumeNotExceeded(enemy, c.blockCnt); } }
    [Rva(0xa2bcf0)] public AdvancedSelectorWithEnemyOptions() { throw new NoImpl(0xa2bcf0); }
}
