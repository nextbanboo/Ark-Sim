using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCharacter
{
    public int instId;
    public string charId;
    public int level;
    public int exp;
    public EvolvePhase evolvePhase;
    public int potentialRank;
    public int favorPoint;
    public int mainSkillLvl;
    public long gainTime;
    public CharStarMarkState starMark;
    public string currentTmpl;
    public ListDict<string, PlayerCharPatch> tmpl;
    public PlayerCharSkill[] m_skills;
    public int m_defaultSkillIndex;
    public string m_skinId;
    public string m_selectEquip;
    public ListDict<string, PlayerCharEquipInfo> m_equips;
    public Dictionary<string, int> m_masterDict;
    public VoiceLangType m_voiceLan;

    [Rva(0x22535c0)] public int GetFinalSkillLvl(string tmplId, int skillIndex) { throw new NoImpl(0x22535c0); }
    [Rva(0x2253370)] public int GetEquipLvl(string equipId, string tmplId) { throw new NoImpl(0x2253370); }
    [Rva(0x2253a10)] public PlayerCharPatch SafeTmpl(string tmplId) { throw new NoImpl(0x2253a10); }
    [Rva(0x2253050)] public PlayerCharSkill[] GetCurSkills() { throw new NoImpl(0x2253050); }
    [Rva(0x22536f0)] public PlayerCharSkill[] GetSkills(string tmplId) { throw new NoImpl(0x22536f0); }
    [Rva(0x22531f0)] public int GetDefaultSkillIndex() { throw new NoImpl(0x22531f0); }
    [Rva(0x22530b0)] public int GetDefaultSkillIndexByTmpl(string tmplId) { throw new NoImpl(0x22530b0); }
    [Rva(0x22537b0)] public string GetSkinId(string tmplId) { throw new NoImpl(0x22537b0); }
    [Rva(0x2253690)] public Dictionary<string, int> GetMasterDict() { throw new NoImpl(0x2253690); }
    [Rva(0x22534f0)] public ListDict<string, PlayerCharEquipInfo> GetEquips(string tmplId) { throw new NoImpl(0x22534f0); }
    [Rva(0x22532a0)] public string GetEquipId(string tmplId) { throw new NoImpl(0x22532a0); }
    [Rva(0x2252f30)] public int GetCurEquipLevel(string tmplId) { throw new NoImpl(0x2252f30); }
    [Rva(0x2253880)] public VoiceLangType GetVoiceLan(string tmplId) { throw new NoImpl(0x2253880); }
    [Rva(0x2253970)] public bool IsTmplUnlocked(string tmplId) { throw new NoImpl(0x2253970); }
    [Rva(0x22538f0)] public bool HasMultiTmpls() { throw new NoImpl(0x22538f0); }
    [Rva(0x2253ab0)] public PlayerCharacter ShallowClone() { throw new NoImpl(0x2253ab0); }
    [Rva(0x2253b90)] public PlayerCharacter() { throw new NoImpl(0x2253b90); }
}
