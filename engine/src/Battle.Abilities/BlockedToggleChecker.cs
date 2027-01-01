using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BlockedToggleChecker : ToggleablePassiveBuffAbility.Checker, IBuffSource
{
    public int _blockMinCnt;
    public int _blockMaxCnt;
    public bool _useBlockAsMin;
    public BuffData[] _buffsToBlockee;
    public int m_blockMaxCnt;
    public int m_blockMinCnt;
    public ListDict<ObjectPtr<Entity>, uint[]> m_blockeeBuffList;
    public Unit m_unit;

    public bool hasBlockeeBuff
    {
        [Rva(0xfee500)] get { return _buffsToBlockee!=null && _buffsToBlockee.Length!=0; }
    }
    [Rva(0xfecc80)] public override void LoadData(Blackboard blackboard) { m_blockMinCnt=_blockMinCnt;m_blockMaxCnt=_blockMaxCnt;if(blackboard!=null){if(_useBlockAsMin)m_blockMinCnt=blackboard.GetIntOrDefault("cnt",_blockMinCnt,false);else m_blockMaxCnt=blackboard.GetIntOrDefault("cnt",_blockMaxCnt,false);} }
    [Rva(0xfed160)] public override void OnTick(FP deltaTime) { toggled=_CheckCondition(m_unit); }
    [Rva(0xfecd40)] public override void OnAttached() { m_unit=owner as Unit;owner.eventPool.On((Entity.Event)24,_OnBlockeeChanged);BattleController.instance.eventPool.On((BattleEvent)28,_OnRallyPointBlockeeChanged);_UpdateBlockeeBuffs(); }
    [Rva(0xfecfc0)] public override void OnDetached() { owner.eventPool.Remove((Entity.Event)24, _OnBlockeeChanged); BattleController.instance.eventPool.Remove((BattleEvent)28, _OnRallyPointBlockeeChanged); _ClearBlockeeBuffs(); }
    [Rva(0xfecb90)] public override bool CheckInitialToggled() { return _CheckCondition(m_unit); }
    [Rva(0xfed230)] public bool _CheckCondition(Unit unit) { if(unit==null)return false;int n=unit is Character c?c.blockedEnemies.Count:(unit.isInCombat?1:0);return n>=m_blockMinCnt && (m_blockMaxCnt<0 || n<=m_blockMaxCnt); }
    [Rva(0xfed640)] public void _OnRallyPointBlockeeChanged(object arg) { var e=m_unit as Enemy;if(e!=null&&e.blocker!=null&&e.blocker==(arg as Character))_UpdateBlockeeBuffs(); }
    [Rva(0xfed5d0)] public void _OnBlockeeChanged(object arg) { _UpdateBlockeeBuffs(); }
    [Rva(0xfed800)] public void _UpdateBlockeeBuffs() { if(m_unit is Character)_UpdateCharacterBlockeeBuffs();else if(m_unit is Enemy)_UpdateEnemyBlockeeBuffs(); }
    [Rva(0xfed960)] public void _UpdateCharacterBlockeeBuffs()
    {
        var character = m_unit as Character;
        if (character == null || !hasBlockeeBuff) return;
        m_blockeeBuffList ??= new ListDict<ObjectPtr<Entity>, uint[]>();
        for (int i = m_blockeeBuffList.Count - 1; i >= 0; --i)
        {
            var pair = m_blockeeBuffList[i];
            var enemy = pair.Key.Lock() as Enemy;
            if (enemy != null && !character.blockedEnemies.Contains(enemy))
            {
                enemy.RemoveBuffs(pair.Value);
                m_blockeeBuffList.RemoveAt(i);
            }
        }
        for (int i = 0; i < character.blockedEnemies.Count; ++i)
        {
            var enemy = character.blockedEnemies[i];
            if (!m_blockeeBuffList.ContainsKey(enemy))
                m_blockeeBuffList[enemy] = enemy.AddBuffs(_buffsToBlockee, owner, ability, blackboard, null, null);
        }
    }
    [Rva(0xfedfa0)] public void _UpdateEnemyBlockeeBuffs() { throw new NoImpl(0xfedfa0); }
    [Rva(0xfed400)] public void _ClearBlockeeBuffs() { if (m_blockeeBuffList == null) return;
        for (int i = 0; i < m_blockeeBuffList.Count; i++)
        {
            var entity = m_blockeeBuffList[i].Key.Lock();
            if (entity != null) entity.RemoveBuffs(m_blockeeBuffList[i].Value);
        }
        m_blockeeBuffList.Clear(); }
    [Rva(0xfecbf0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xfecbf0); }
    [Rva(0xfee430)] public BlockedToggleChecker() { throw new NoImpl(0xfee430); }
}
