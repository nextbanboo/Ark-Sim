using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BlockedSelector : TargetSelector
{
    public int _maxTargetNum;
    public TargetOptions m_targetOptions;
    public Enemy m_enemy;

    public Character character { get; set; }
    public virtual bool ignoreTargetFree
    {
        [Rva(0xa6aa90)] get { return true; }
    }
    public virtual bool ignoreAllyTargetFree
    {
        [Rva(0xa6a9d0)] get { return false; }
    }
    public virtual bool ignoreHealFree
    {
        [Rva(0xa6aa30)] get { return false; }
    }
    public virtual bool onlyIgnoreSomeOfTargetFreeCase
    {
        [Rva(0xa6ab60)] get { return false; }
    }
    public virtual AbnormalFlag abnormalFlag
    {
        [Rva(0xa6a850)] get { return AbnormalFlag.E_NUM; }
    }
    public virtual AbnormalCombo abnormalCombo
    {
        [Rva(0xa6a7f0)] get { return AbnormalCombo.E_NUM; }
    }
    public virtual bool excludeSomeAbnormalFlags
    {
        [Rva(0xa6a970)] get { return false; }
    }
    public virtual AbnormalFlag excludeAbnormalFlag
    {
        [Rva(0xa6a910)] get { return AbnormalFlag.E_NUM; }
    }
    public int maxTargetNum
    {
        [Rva(0xa6aaf0)] get { return _maxTargetNum; }
    }
    [Rva(0xa6a020)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator);character=owner as Character;if(character==null)m_enemy=owner as Enemy;m_targetOptions=TargetOptions.AdvancedOptions(SideType.BOTH_ALLY_AND_ENEMY,MotionMask.ALL,(EntityCategory)7,owner,owner.side,PlayerSideCategories.ToMask(owner.playerSide),ability.purposeMask,ignoreTargetFree,ignoreAllyTargetFree,ignoreHealFree,onlyIgnoreSomeOfTargetFreeCase,abnormalFlag,abnormalCombo,default,excludeSomeAbnormalFlags,excludeAbnormalFlag,false); }
    [Rva(0xa69900)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var list=BattleController.AllocateEntityList_DISPOSE();int limit=_maxTargetNum<0?0x80:_maxTargetNum;if(!owner.alive)return list;if(character!=null){for(int i=0;i<character.blockedEnemies.Count&&list.Count<limit;i++){var e=character.blockedEnemies[i];if(ValidateTarget(e))list.Add(e);}return list;}if(m_enemy==null)return list;if(m_enemy.isInCombat&&m_enemy.blocker!=null&&ValidateTarget(m_enemy.blocker))list.Add(m_enemy.blocker);if(!m_enemy.isInCombat||(m_enemy.blockedEnemies?.Count??0)<1)return list;for(int i=0;i<m_enemy.blockedEnemies.Count&&list.Count<limit;i++){var e=m_enemy.blockedEnemies[i];if(!list.Contains(e)&&ValidateTarget(e))list.Add(e);}return list; }
    [Rva(0xa69fb0)] public override List<Tile> FindTiles(Vector2 pos) { return null; }
    [Rva(0xa695e0)] public override bool CheckTargetIn(ILocatable target) { if(target is Enemy one&&character!=null)return character.blockedEnemies.Contains(one);if(m_enemy!=null){if(target is Character c)return c==(m_enemy.blocker as Character);if(target is Enemy e){if(m_enemy.blocker==e)return true;return m_enemy.blockedEnemies.Contains(e);}}return false; }
    [Rva(0xa6a6c0)] public override bool ValidateTarget(Entity target) { return base.ValidateTarget(target)&&m_targetOptions.VerifyTargetWithoutCheckingTargetSide(target,false)&&!target.isInvincible; }
    [Rva(0xa6a780)] public BlockedSelector() { throw new NoImpl(0xa6a780); }
}
