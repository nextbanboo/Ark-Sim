using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SkillDataBundle : ISkillData
{
    public string skillId;
    public string iconId;
    public bool hidden;
    public List<LevelData> levels;

    [Rva(0x257aad0)] public bool TryGetSkill(int skillLevel, string overridePrefabKey, out SkillData data) { throw new NoImpl(0x257aad0); }
    [Rva(0x257ae10)] public bool _TryGetInternal(int skillLevel, out LevelData data) { throw new NoImpl(0x257ae10); }
    [Rva(0x52e660)] public string GetSkillId() { return skillId; }
    [Rva(0x523c50)] public string GetIconId() { return iconId; }
    [Rva(0x257adb0)] public string _GetPrefabKey(LevelData level, string overridePrefabKey, out bool isPrefabKeyOverrideen) { throw new NoImpl(0x257adb0); }
    [Rva(0x257aee0)] public SkillDataBundle() { throw new NoImpl(0x257aee0); }

    public partial class LevelData
    {
        public string name;
        public string rangeId;
        public string description;
        public SkillType skillType;
        public SkillDurationType durationType;
        public SpData spData;
        public string prefabId;
        public Blackboard blackboard;

        [Rva(0x25676e0)] public LevelData() { throw new NoImpl(0x25676e0); }
    }
}
