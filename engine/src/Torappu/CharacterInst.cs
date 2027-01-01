using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharacterInst
{
    public Metadata inst;
    public int skillIndex;
    public int mainSkillLvl;
    public string skinId;
    public string tmplId;
    public Blackboard overrideSkillBlackboard;
    public TalentInst[] overrideTalents;

    public virtual bool isPredefined
    {
        [Rva(0x522190)] get { return default; }
    }
    public virtual bool isHidden
    {
        [Rva(0x522190)] get { return default; }
    }
    public bool isValid
    {
        [Rva(0x71f890)] get { return !string.IsNullOrEmpty(inst.characterKey); }
    }
    public virtual void DuplicateRef<T>(ref T newInst) where T : CharacterInst { throw new NoImpl(0x0); }
    [Rva(0x2467100)] public override string ToString() { throw new NoImpl(0x2467100); }
    [Rva(0x52e660)] public virtual string GetAliasId() { throw new NoImpl(0x52e660); }
    [Rva(0x24670b0)] public CharQuery GetCharQuery() { throw new NoImpl(0x24670b0); }
    [Rva(0x2463680)] public CharacterInst() { mainSkillLvl = 1; }

    public partial struct Metadata
    {
        public string characterKey;
        public int level;
        public EvolvePhase phase;
        public int favorBattlePhase;
        public int potentialRank;
        public int playerInstId;

    }

    public partial struct TalentInst
    {
        public string prefabKey;
        public Blackboard blackboard;

    }
}
