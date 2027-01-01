using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class SetAtkScaleAsHostBased : AbilityStandard.Behaviour
{
    public float m_atkScale;

    [Rva(0x10a3920)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_atkScale=blackboard.GetFloatOrDefault("atk_scale",1f,false); }
    [Rva(0x10a36c0)] public override void OnCastStart() { base.OnCastStart();var c=owner as Character;if(c==null)return;if(ability is AbstractBasicAttack attack){if(!c.TryGetAtkAsHostBased(out var atk))return;attack.ApplyAtkScale((FP)m_atkScale*atk/owner.atk,true,false);} }
    [Rva(0x10a39a0)] public SetAtkScaleAsHostBased() { throw new NoImpl(0x10a39a0); }
}
