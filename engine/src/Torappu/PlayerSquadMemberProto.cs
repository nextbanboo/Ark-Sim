using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class PlayerSquadMemberProto : ISquadMemberCompInfo
{
    public int charInstId;
    public int m_skillIndex;
    public string m_currentEquip;
    public string currentTmpl;
    public ListDict<string, PlayerSquadTmpl> tmpl;

    [Rva(0x22602a0)] public int GetSkillIndex() { throw new NoImpl(0x22602a0); }
    [Rva(0x2260120)] public string GetDefaultEquipId() { throw new NoImpl(0x2260120); }
    [Rva(0x2260200)] public string GetEquipId() { throw new NoImpl(0x2260200); }
    [Rva(0x2260340)] public int InternalSkillIndex() { throw new NoImpl(0x2260340); }
    [Rva(0x2260070)] public IEnumerator<KeyValuePair<string, PlayerSquadTmpl>> ExtraTmplInfo() { throw new NoImpl(0x2260070); }
    [Rva(0x2260000)] public int ExtraTmplCount() { throw new NoImpl(0x2260000); }
    [Rva(0x22603a0)] public PlayerSquadMemberProto() { throw new NoImpl(0x22603a0); }
}
