using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SingleIdTargetValidator : TargetValidator
{
    public string _targetId;
    public bool _reverse;
    public bool _loadFromBlackboard;
    public string m_targetId;

    [Rva(0xadb440)] public override void SetData(Entity owner, Blackboard blackboard, bool ignoreTargetSide) { base.SetData(owner,blackboard,ignoreTargetSide);if(_loadFromBlackboard&&blackboard!=null&&blackboard.TryGetString("target",out m_targetId))return;m_targetId=_targetId; }
    [Rva(0xadb530)] public override bool Validate(Entity target) { return string.Equals(target.id,m_targetId)!=_reverse; }
    [Rva(0xadb5e0)] public SingleIdTargetValidator() { throw new NoImpl(0xadb5e0); }
}
