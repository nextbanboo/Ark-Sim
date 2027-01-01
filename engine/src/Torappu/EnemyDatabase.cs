using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EnemyDatabase
{
    public List<KeyValuePair<string, List<EnemyLevel>>> enemies;

    [Rva(0x246a650)] public EnemyData GetEnemyLevelData(string id, int level, out bool isDefaultLevel) { throw new NoImpl(0x246a650); }
    [Rva(0x246a8e0)] public static void OverwriteEnemyData(EnemyData levelData, EnemyData overwrittenData, out bool isOverwritten) { throw new NoImpl(0x246a8e0); }
    [Rva(0x246a340)] public LevelData.EnemyData GetComputedEnemyData(string id, int level) { throw new NoImpl(0x246a340); }
    [Rva(0x246a7c0)] public bool IsEnemyExist(string id, int level) { throw new NoImpl(0x246a7c0); }
    [Rva(0x246a860)] public bool IsEnemyLevelsExist(string id) { throw new NoImpl(0x246a860); }
    [Rva(0x246a220)] public KeyValuePair<string, List<EnemyLevel>> FindEnemyLevelsById(string id) { throw new NoImpl(0x246a220); }
    [Rva(0x246a030)] public static void ApplyDefinedData(LevelData.EnemyData data, EnemyData delta) { throw new NoImpl(0x246a030); }
    [Rva(0x246b900)] public static void _ApplyUndefinableData(object data, object delta) { throw new NoImpl(0x246b900); }
    [Rva(0x246bcf0)] public static void _ConvertEnemyAttributes(Torappu.AttributesData target, AttributesData source) { throw new NoImpl(0x246bcf0); }
    [Rva(0x246b0c0)] public static void _ApplyBlackboardData(Blackboard data, Blackboard delta) { throw new NoImpl(0x246b0c0); }
    [Rva(0x246b360)] public static void _ApplySkillData(List<LevelData.EnemyData.ESkillData> data, IEnumerable<LevelData.EnemyData.ESkillData> delta) { throw new NoImpl(0x246b360); }
    [Rva(0x246c230)] public EnemyData _FindEnemyLevel(List<EnemyLevel> enemyLevels, int targetLevel) { throw new NoImpl(0x246c230); }
    [Rva(0x246c2e0)] public EnemyDatabase() { throw new NoImpl(0x246c2e0); }

    public partial class EnemyData
    {
        public Undefinable<string> name;
        public Undefinable<string> description;
        public Undefinable<string> prefabKey;
        public AttributesData attributes;
        public Undefinable<SourceApplyWay> applyWay;
        public Undefinable<MotionMode> motion;
        public Undefinable<string[]> enemyTags;
        public Undefinable<int> lifePointReduce;
        public Undefinable<EnemyLevelType> levelType;
        public Undefinable<float> rangeRadius;
        public Undefinable<int> numOfExtraDrops;
        public Undefinable<float> viewRadius;
        public Undefinable<bool> notCountInTotal;
        public Blackboard talentBlackboard;
        public LevelData.EnemyData.ESkillData[] skills;
        public LevelData.EnemyData.ESpData spData;

        [Rva(0x2469da0)] public EnemyData() { throw new NoImpl(0x2469da0); }
    }

    public partial class EnemyLevel
    {
        public int level;
        public EnemyData enemyData;

        [Rva(0x246c400)] public EnemyLevel() { throw new NoImpl(0x246c400); }
    }

    public partial class AttributesData
    {
        public Undefinable<int> maxHp;
        public Undefinable<int> atk;
        public Undefinable<int> def;
        public Undefinable<float> magicResistance;
        public Undefinable<int> cost;
        public Undefinable<int> blockCnt;
        public Undefinable<float> moveSpeed;
        public Undefinable<float> attackSpeed;
        public Undefinable<float> baseAttackTime;
        public Undefinable<int> respawnTime;
        public Undefinable<float> hpRecoveryPerSec;
        public Undefinable<float> spRecoveryPerSec;
        public Undefinable<int> maxDeployCount;
        public Undefinable<int> massLevel;
        public Undefinable<int> baseForceLevel;
        public Undefinable<int> tauntLevel;
        public Undefinable<float> epDamageResistance;
        public Undefinable<float> epResistance;
        public Undefinable<float> damageHitratePhysical;
        public Undefinable<float> damageHitrateMagical;
        public Undefinable<float> epBreakRecoverSpeed;
        public Undefinable<int> blockVolume;
        public Undefinable<bool> stunImmune;
        public Undefinable<bool> silenceImmune;
        public Undefinable<bool> sleepImmune;
        public Undefinable<bool> frozenImmune;
        public Undefinable<bool> levitateImmune;
        public Undefinable<bool> disarmedCombatImmune;
        public Undefinable<bool> fearedImmune;
        public Undefinable<bool> palsyImmune;
        public Undefinable<bool> attractImmune;
        public Undefinable<bool> teleportImmune;
        public Undefinable<bool> groundBoundImmune;
        public Undefinable<bool> isolateImmune;

        [Rva(0x2463e80)] public AttributesData() { throw new NoImpl(0x2463e80); }
    }
}
