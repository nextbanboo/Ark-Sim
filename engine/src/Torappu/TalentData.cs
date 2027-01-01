using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TalentData
{
    public CharacterData.UnlockCondition unlockCondition;
    public int requiredPotentialRank;
    public string prefabKey;
    public string name;
    public string description;
    public string rangeId;
    public Blackboard blackboard;
    public string tokenKey;
    public bool isHideTalent;

    public virtual bool displayRange
    {
        [Rva(0x269d270)] get { throw new NoImpl(0x269d270); }
    }
    [Rva(0x26a3810)] public bool ShouldSerializetokenKey() { throw new NoImpl(0x26a3810); }
    [Rva(0x269d210)] public virtual string GetDescription() { throw new NoImpl(0x269d210); }
    [Rva(0x26a3690)] public TalentData Duplicate() { throw new NoImpl(0x26a3690); }
    [Rva(0x26a3870)] public TalentData() { /* Original normal path: only the base constructor. */ }
}
