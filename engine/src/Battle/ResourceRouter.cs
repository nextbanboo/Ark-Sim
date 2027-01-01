using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class ResourceRouter
{
    public const string ENEMY_FOLDER = "battle/prefabs/enemies";
    public const string CHARACTER_FOLDER = "battle/prefabs/characters";
    public const string TOKEN_FOLDER = "battle/prefabs/[uc]tokens";
    public const string PROJECTILE_FOLDER = "battle/prefabs/[uc]projectiles";
    public const string SKILL_FOLDER = "battle/prefabs/[uc]skills";
    public const string TILE_FOLDER = "battle/prefabs/[uc]tiles";
    public const string GLOBAL_BUFF_PATH = "battle/prefabs/[uc]globalbuffs";
    public const string DYNAMIC_ABILITY_PATH = "battle/prefabs/[uc]dynamicabilities";
    public const string ENV_SYSTEM_PATH = "battle/prefabs/[uc]envsystems";
    public const string EQUIP_PATH = "battle/prefabs/[uc]equips";
    public const string EFFECT_FOLDER = "battle/prefabs/effects";
    public const string UNIT_SKIN_FOLDER = "battle/prefabs/skins";
    public const string LEVEL_DATA_PATH = "gamedata/levels";
    public const string LEVEL_SCRIPT_DATA_PATH = "gamedata/levelscripts/Formal";
    public const string SUB_LEVEL_PREFAB_PATH = "battle/prefabs/levelprefabs";
    public const string MAP_SCENE_PATH = "scenes";
    public const string LEVEL_OPERA_CONFIG_PATH = "config/leveloperaconfig";
    public const string CAMERA_PATH = "battle/[pack]common/prefabs";
    public const string STORY_FOLDER = "GameData/Story";
    public const string DIALOGUE_AVATOR_PATH = "AVG/Characters";
    public const string SPINE_SHADER_FOLDER = "[uc]shaders/spine";

    [Rva(0x989780)] public static string GetDialogueCharacterPath(string characterKey) { throw new NoImpl(0x989780); }
    [Rva(0x989720)] public static string GetCharacterPath(string characterKey) { return FileUtil.Combine(CHARACTER_FOLDER,characterKey); }
    [Rva(0x9898a0)] public static string GetEnemyPath(string enemyKey) { return FileUtil.Combine(ENEMY_FOLDER,enemyKey); }
    [Rva(0x98a160)] public static string GetTokenPath(string tokenKey) { return FileUtil.Combine(TOKEN_FOLDER,tokenKey); }
    [Rva(0x989c80)] public static string GetProjectilePath(string projectileKey) { return FileUtil.Combine(PROJECTILE_FOLDER,projectileKey); }
    [Rva(0x989ce0)] public static string GetSkillPath(string skillKey) { return FileUtil.Combine(SKILL_FOLDER,skillKey); }
    [Rva(0x989840)] public static string GetEffectPath(string effectKey) { return FileUtil.Combine(EFFECT_FOLDER,effectKey); }
    [Rva(0x989d40)] public static string GetSkinPath(SkinType skinType, string skinId, string bCharId) { return string.IsNullOrEmpty(bCharId)?string.Format("{0}/{1}/{2}","battle/prefabs/skins",skinType,skinId):string.Format("{0}/{1}/{2}/{3}","battle/prefabs/skins",skinType,bCharId,skinId); }
    [Rva(0x989490)] public static string GetBakeMuzzleDataPath(BakeMuzzleType bmType, string skinOrUnitId, string prefix) { var root = ResourceUrls.GetBakeMuzzleDataRootPath(); var kind = _GetPathForBakeMuzzleType(bmType); return string.IsNullOrEmpty(prefix) ? string.Format("{0}/{1}/{2}",root,kind,skinOrUnitId) : string.Format("{0}/{1}/{2}_{3}",root,kind,prefix,skinOrUnitId); }
    [Rva(0x98a1c0)] public static string _GetPathForBakeMuzzleType(BakeMuzzleType bmType) { if (bmType == BakeMuzzleType.CHARACTER) return "Character"; if (bmType == BakeMuzzleType.ENEMY) return "Enemy"; return bmType.ToString(); }
    [Rva(0x98a100)] public static string GetTilePath(string tileKey) { throw new NoImpl(0x98a100); }
    [Rva(0x9899c0)] public static string GetGlobalBuffPath(string globalBuffKey) { throw new NoImpl(0x9899c0); }
    [Rva(0x989a20)] public static string GetLevelDataPath(string levelId, BattleMiscDB miscDB) { throw new NoImpl(0x989a20); }
    [Rva(0x989b80)] public static string GetLevelScriptDataPath(string levelId) { throw new NoImpl(0x989b80); }
    [Rva(0x9897e0)] public static string GetDynamicAbilityPath(string abilityKey) { return FileUtil.Combine("battle/prefabs/[uc]dynamicabilities", abilityKey); }
    [Rva(0x989900)] public static string GetEnvSystemPath(string envSystemKey) { throw new NoImpl(0x989900); }
    [Rva(0x989fa0)] public static string GetSpineShaderPath(string shaderName) { throw new NoImpl(0x989fa0); }
    [Rva(0x989960)] public static string GetEquipPath(string equipKey) { throw new NoImpl(0x989960); }
    [Rva(0x989b20)] public static string GetLevelOperaConfigPath(string levelId) { throw new NoImpl(0x989b20); }
    [Rva(0x9896c0)] public static string GetCameraControllerPath(string cameraName) { throw new NoImpl(0x9896c0); }
    [Rva(0x98a000)] public static string GetStoryPath(string key) { throw new NoImpl(0x98a000); }
    [Rva(0x989be0)] public static string GetMapScenePath(string sceneId) { throw new NoImpl(0x989be0); }
    [Rva(0x98a060)] public static string GetSubScenePrefabPath(string sceneId) { throw new NoImpl(0x98a060); }
}
