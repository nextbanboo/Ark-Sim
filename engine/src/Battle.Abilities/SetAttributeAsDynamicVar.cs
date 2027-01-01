using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class SetAttributeAsDynamicVar : AbilityStandard.Behaviour
{
    public AttributeType _attributeType;
    public string _scaleVar;
    public string _durationKey;
    public float m_nextEscapeTime;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_effectHolder;

    [Rva(0x1078990)] public override void OnCastStart() { _UpdateDynamicVar(); }
    [Rva(0x10789f0)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);if((int)ev==0)_UpdateDynamicVar(); }
    [Rva(0x1078a70)] public void _UpdateDynamicVar() { var bb=ability.blackboard;var value=owner.attributes.GetValue(_attributeType)*(string.IsNullOrEmpty(_scaleVar)?(FP)1f:bb.GetFpOrDefault(_scaleVar,(FP)1f,true));bb.Assign("dynamic",value);if(bb.TryGetFloat(_durationKey,out float duration)&&MathUtil.GT(duration,0f))bb.Assign("dynamic_spd",value/(FP)duration); }
    [Rva(0x1078d50)] public SetAttributeAsDynamicVar() { throw new NoImpl(0x1078d50); }
}
