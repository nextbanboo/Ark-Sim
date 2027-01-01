using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SkillDB : Torappu.DB.SimpleKVTable<SkillDataBundle, SkillDB>
{
    [Rva(0x2157310)] public SkillData GetSkillOrDefault(string key, int lvl) { throw new NoImpl(0x2157310); }
    [Rva(0x21576c0)] public bool TryGetSkill(CharacterData.MainSkill mainSkill, int lvl, out SkillData skillData) { throw new NoImpl(0x21576c0); }
    [Rva(0x2157620)] public bool TryGetSkill(string key, int lvl, out SkillData skillData) { throw new NoImpl(0x2157620); }
    [Rva(0x2157770)] public bool _TryGetSkill(string key, int lvl, string overridePrefabKey, out SkillData skillData) { throw new NoImpl(0x2157770); }
    [Rva(0x2157420)] public bool TryGetSkillBundle(string key, out SkillDataBundle skillBundle) { throw new NoImpl(0x2157420); }
    [Rva(0x21574d0)] public bool TryGetSkillOverrideRange(string key, int lvl, out string rangeId) { throw new NoImpl(0x21574d0); }
    [Rva(0x2157890)] public SkillDB() { throw new NoImpl(0x2157890); }
}
