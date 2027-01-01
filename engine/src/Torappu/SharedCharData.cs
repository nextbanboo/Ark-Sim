using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SharedCharData
{
    public const int INVALID_SKILL_INDEX = -1;
    public string charId;
    public int potentialRank;
    public int m_skillIndex;
    public string m_skinId;
    public SharedCharSkillData[] m_skills;
    public string m_selectEquip;
    public ListDict<string, CharEquipInfo> m_equips;
    public int mainSkillLvl;
    public int evolvePhase;
    public int level;
    public int favorPoint;
    public Dictionary<string, int> crisisRecord;
    public Dictionary<string, int> crisisV2Record;
    public string currentTmpl;
    public ListDict<string, TmplData> tmpl;
    public int overrideSkillIndex;
    public string overrideEquipId;

    public int FBOnly_skillIndex
    {
        [Rva(0x247af80)] get { throw new NoImpl(0x247af80); }
        [Rva(0x247b1a0)] set { throw new NoImpl(0x247b1a0); }
    }
    public string FBOnly_skinId
    {
        [Rva(0x247b040)] get { throw new NoImpl(0x247b040); }
        [Rva(0x247b290)] set { throw new NoImpl(0x247b290); }
    }
    public SharedCharSkillData[] FBOnly_skills
    {
        [Rva(0x247afe0)] get { throw new NoImpl(0x247afe0); }
        [Rva(0x247b210)] set { throw new NoImpl(0x247b210); }
    }
    public string FBOnly_currentEquip
    {
        [Rva(0x247aec0)] get { throw new NoImpl(0x247aec0); }
        [Rva(0x247b0a0)] set { throw new NoImpl(0x247b0a0); }
    }
    public ListDict<string, CharEquipInfo> FBOnly_equip
    {
        [Rva(0x247af20)] get { throw new NoImpl(0x247af20); }
        [Rva(0x247b120)] set { throw new NoImpl(0x247b120); }
    }
    [Rva(0x247a8c0)] public TmplData SafeTmpl(string tmplId) { throw new NoImpl(0x247a8c0); }
    [Rva(0x247a600)] public int GetSkillIndex(bool forceFriendSet) { throw new NoImpl(0x247a600); }
    [Rva(0x247a770)] public string GetSkinId() { throw new NoImpl(0x247a770); }
    [Rva(0x247a6e0)] public SharedCharSkillData[] GetSkills() { throw new NoImpl(0x247a6e0); }
    [Rva(0x247a4d0)] public SharedCharSkillData GetSelectSkill(bool forceFriendSet) { throw new NoImpl(0x247a4d0); }
    [Rva(0x247a800)] public bool HaveEquip() { throw new NoImpl(0x247a800); }
    [Rva(0x247a140)] public ListDict<string, CharEquipInfo> GetEquips() { throw new NoImpl(0x247a140); }
    [Rva(0x247a1d0)] public string GetSelectEquipId(bool forceFriendSet) { throw new NoImpl(0x247a1d0); }
    [Rva(0x247a2d0)] public CharEquipInfo GetSelectEquipInfo(bool forceFriendSet) { throw new NoImpl(0x247a2d0); }
    [Rva(0x247ab00)] public void SetSelectEquipId(string equipId) { throw new NoImpl(0x247ab00); }
    [Rva(0x247aa30)] public void SetOverrideSkillIndex(int index) { throw new NoImpl(0x247aa30); }
    [Rva(0x247a960)] public void SetOverrideEquipId(string equip) { throw new NoImpl(0x247a960); }
    [Rva(0x2479f80)] public void ApplyModifiedCharData() { throw new NoImpl(0x2479f80); }
    public static T _SafeGet<T>(IList<T> list, int index, T defaultVal) { throw new NoImpl(0x0); }
    [Rva(0x247ad10)] public int _TryGetOverrideSkillIndex(bool forceFriendSet) { throw new NoImpl(0x247ad10); }
    [Rva(0x247ac70)] public string _TryGetOverrideEquipId(bool forceFriendSet) { throw new NoImpl(0x247ac70); }
    [Rva(0x247abd0)] public void _SetSelectedSkillIndex(int index) { throw new NoImpl(0x247abd0); }
    [Rva(0x247ada0)] public SharedCharData() { throw new NoImpl(0x247ada0); }

    public partial class SharedCharSkillData
    {
        public string skillId;
        public int specializeLevel;

        [Rva(0x52acc0)] public SharedCharSkillData() { }
    }

    public partial class TmplData
    {
        public int skillIndex;
        public string skinId;
        public SharedCharSkillData[] skills;
        public string selectEquip;
        public ListDict<string, CharEquipInfo> equips;
        public int overrideSkillIndex;
        public string overrideEquipId;

        [Rva(0x247c150)] public int TryGetOverrideSkillIndex(bool forceFriendSet) { throw new NoImpl(0x247c150); }
        [Rva(0x247c120)] public string TryGetOverrideEquipId(bool forceFriendSet) { throw new NoImpl(0x247c120); }
        [Rva(0x247c170)] public TmplData() { throw new NoImpl(0x247c170); }
    }

    public partial class CharEquipInfo
    {
        public bool locked;
        public int level;

        [Rva(0x52acc0)] public CharEquipInfo() { }
    }
}
