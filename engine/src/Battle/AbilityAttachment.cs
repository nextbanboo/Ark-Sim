using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AbilityAttachment : IAbilityAttachment
{
    public Entity source;
    public BuffData[] activeBuffData;
    public Blackboard extraBlackboard;
    public float prob;
    public TargetValidator m_targetValidator;

    [Rva(0x52d090)] public void Init(TargetValidator targetValidator) { m_targetValidator = targetValidator; }
    [Rva(0x603a10)] public void Apply(Entity target, Entity owner, Ability ability, Blackboard blackboard) { if (activeBuffData==null || (m_targetValidator!=null && !m_targetValidator.Validate(target))) return; if (prob>=0f && !BattleController.randomImp.Dice(prob)) return; for (int i=0;i<activeBuffData.Length;i++) target.AddBuff(activeBuffData[i],owner,ability,blackboard,extraBlackboard,null,null); }
    [Rva(0x603cc0)] public static void Apply(IList<IAbilityAttachment> attachments, Entity target, Entity owner, Ability ability, Blackboard blackboard) { if (attachments==null) return; for(int i=0;i<attachments.Count;i++) attachments[i].Apply(target,owner,ability,blackboard); }
    [Rva(0x603fd0)] public AbilityAttachment() { throw new NoImpl(0x603fd0); }
}
