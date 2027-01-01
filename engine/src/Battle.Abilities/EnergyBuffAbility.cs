using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class EnergyBuffAbility : EmptyAbility
{
    public BuffData _buff;
    public bool _overEnergied;
    public string _castAbility;
    public ObjectPtr<Buff> m_buff;
    public Ability m_castAbility;

    public int maxEnergy { get; set; }
    public int energyCnt
    {
        [Rva(0xfd8780)] get { throw new NoImpl(0xfd8780); }
    }
    public bool overEnergyIsCasting
    {
        [Rva(0xfd8890)] get { throw new NoImpl(0xfd8890); }
    }
    public FP castProgress
    {
        [Rva(0xfd8650)] get { throw new NoImpl(0xfd8650); }
    }
    [Rva(0xfd7b60)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xfd7b60); }
    [Rva(0xfd79d0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);maxEnergy=blackboard.GetIntOrDefault("max_stack_cnt",1,true);m_buff=(Buff)null; }
    [Rva(0xfd7900)] public override void DoDetach() { base.DoDetach();blackboard.Assign("blacksteel_energy",0f);UpdateEnergy(); }
    [Rva(0xfd7c00)] public override void OnOwnerLocated() { base.OnOwnerLocated();if(_buff==null)return;int n=blackboard.GetIntOrDefault("init_stack_cnt",0,true);if(maxEnergy<n)n=maxEnergy;blackboard.Assign("blacksteel_energy",(float)n);if(_overEnergied)m_castAbility=owner.TryFindFirstAttachedAbility<Ability>(_castAbility);UpdateEnergy(); }
    [Rva(0xfd83c0)] public void _InitEnergy() { throw new NoImpl(0xfd83c0); }
    [Rva(0xfd8320)] public void _ClearEnergy() { throw new NoImpl(0xfd8320); }
    [Rva(0xfd7df0)] public void UpdateEnergy() { if(m_castAbility!=null&&m_castAbility.isAffecting||_buff==null)return;int want=blackboard.GetIntOrDefault("blacksteel_energy",0,true),max=maxEnergy;if(want<0)want=0;else if(max<want)want=max;blackboard.Assign("blacksteel_energy",(float)want);int left=want-(m_buff.isValid?m_buff.Lock().stackCnt:0);if(left<1){for(;left<0;left++){if(!m_buff.isValid)return;owner.RemoveBuffs(m_buff.Lock().key,true,true,1,null);if(m_buff.isValid&&m_buff.Lock().stackCnt==0)m_buff=(Buff)null;}return;}for(;left>0;left--){var one=owner.AddBuff(_buff,owner,this,blackboard,null,null,null);if(one!=null)m_buff=one;}if(_overEnergied&&m_castAbility!=null&&m_buff.isValid&&m_buff.Lock().stackCnt==maxEnergy)m_castAbility.CastToTarget(owner,null,true); }
    [Rva(0xfd8560)] public EnergyBuffAbility() { throw new NoImpl(0xfd8560); }
}
