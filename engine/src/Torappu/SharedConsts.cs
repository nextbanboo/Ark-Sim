using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class SharedConsts
{
    public const int ATTRIBUTES_NUM = 38;
    public const int ABNORMAL_FLAGS_NUM = 46;
    public const int ABNORMAL_COMBO_NUM = 4;
    public const int MOTION_MODE_NUM = 2;
    public const int DYNAMIC_CONDITION_NUM = 2;
    public const float ANIM_SLOW_DOWN_FACTOR = 1f;
    public const float ANIM_SLOW_DOWN_MIN = 0.0299999993f;
    public const float ANIM_SLOW_DOWN_MAX = 4f;
    public const float ANIM_MAX_CONVERT_BY_SLOWDOWN_MAX = 2.5f;
    public const int MAX_MAIN_SKILL_LEVEL = 7;
    public const int MAX_SPECIALIZE_SKILL_LEVEL = 3;
    public const int INITIAL_MAIN_SKILL_LEVEL = 1;
    public const bool ASSIST_CHAR_CLAMP_FLAG = false;
    public const int MAX_POTENTIAL_RANK = 5;
    public const int GAME_DAY_DIVISION_HOUR = 4;
    public const string EMPTY_BUFF_TEMPLATE_KEY = "empty";
    public const string PALSY_BUFF_KEY = "palsy[stack]";
    public static string[] SPAWN_ON_TILE_BLACKLIST;
    public static string[] TILE_INVALID_KEYS;
    public const string TILE_START = "tile_start";
    public const string TILE_START_FLY = "tile_flystart";
    public const string TILE_END = "tile_end";
    public const string TILE_TELIN = "tile_telin";
    public const string TILE_TELOUT = "tile_telout";
    public const string TILE_HOLE = "tile_hole";
    public const string TILE_FORBIDDEN = "tile_forbidden";
    public const string TILE_WALL = "tile_wall";
    public const string TILE_ROAD = "tile_road";
    public const string TILE_ALLY_GOAL_KEY = "tile_allygoal";
    public const string TILE_ENEMY_GOAL_KEY = "tile_enemygoal";
    public const float MIN_ONE_MINUS_STATUS_RESISTANCE = 0.00100000005f;
    public const float MAX_ONE_MINUS_STATUS_RESISTANCE = 1000f;
    public const int MAX_UNIEQUIP_LEVEL = 3;
    public const int INITIAL_UNIEQUIP_LEVEL = 1;
    public const string DEFAULT_SKIN = "DefaultSkin";
    public const string VIDEO_FILE_EXT = ".mp4";
    public const int INITIAL_MASTER_LEVEL = 1;
    public const int DIRECTIONS_NUM = 4;
    public const int EIGHT_DIRECTIONS_NUM = 8;
    public const int ALL_DIRECTION_PASSABLE_MASK = 15;
    public static Direction[] REVERSE_FOUR_WAYS;
    public static Vector2 LEFT;
    public static Vector2 RIGHT;
    public static Vector2 UP;
    public static Vector2 DOWN;
    public static Vector2 UP_LEFT;
    public static Vector2 UP_RIGHT;
    public static Vector2 DOWN_LEFT;
    public static Vector2 DOWN_RIGHT;
    public static Vector2[] FOUR_WAYS;
    public static Vector2[] FOUR_DIAGONAL_WAYS;
    public static Vector2[] EIGHT_WAYS;
    public static int[] FOUR_ANGLE;
    public static Dictionary<string, Direction> DIRECTION_DIC;
    public const int DEFAULT_CHARACTER_LIMIT = 99;
    public const int DEFAULT_MAX_LIFE_POINT = 15;
    public const int DEFAULT_ENEMY_TAUNT_LEVEL_MUL = 1;
    public const int DEFAULT_MAX_COST = 99;
    public const int DEFAULT_INITIAL_COST = 3;
    public const int DEFAULT_MIN_COST = 0;
    public const float NEGATIVE_COST_RECOVERY_MULTIPLIER = 0.5f;
    public const float DEFAULT_COST_INCREASE_TIME = 1f;
    public const float DEFAULT_MOVE_MULTIPLIER = 0.5f;
    public const int DEFAULT_SP_RECOVERY_DELTA = 1;
    public const float DEFAULT_ATTACK_SPEED = 100f;
    public static Color DEFAULT_UNIT_COLOR;
    public static Color BUILDABLE_COLOR;
    public static Color TRAP_TINT_COLOR;
    public static Color EMISSION_COLOR;
    public const Direction DEFAULT_MAP_EFFECT_DIRECTION = (Direction)(0);
    public const float BUFF_ESTIMATE_PRIORITY_OFFSET = 1000f;
    public const string RELIC_STABLE_UNLOCK_GAIN_RES = "StableGainResource";
    public const string RELIC_STABLE_UNLOCK_RECRUIT = "StableRecruitChar";
    public const string RELIC_STABLE_UNLOCK_UPGRADE = "StableUpgradeChar";
    public const string RELIC_STABLE_UNLOCK_INTO_NODE_NO_BATTLE = "StableIntoNodeNoBattle";
    public const string RELIC_STABLE_UNLOCK_COMPLETE_BATTLE = "StableCompleteBattle";
    public const string RELIC_STABLE_UNLOCK_COST_GOLD = "StableShopCostGold";
    public const string RELIC_STABLE_UNLOCK_COST_HP = "StableCostHP";
    public const string RELIC_STABLE_UNLOCK_SCENE_COUNT = "StableSceneCount";
    public const string RELIC_STABLE_UNLOCK_ENEMY_KILL = "StableEnemyKillCount";
    public const string RELIC_STABLE_UNLOCK_STABLE_CHOICE = "StableChoiceCount";

    [Rva(0x6a48ca0)] public static bool CheckDirectionValid(Direction direction) { throw new NoImpl(0x6a48ca0); }
    [Rva(0x6a48cd0)] public static LeftOrRight Opposite(LeftOrRight side) { throw new NoImpl(0x6a48cd0); }
    [Rva(0x6a48ce0)] public static Direction Opposite(Direction dir) { throw new NoImpl(0x6a48ce0); }
    [Rva(0x6a48cb0)] public static Direction OppositeLR(Direction dir) { throw new NoImpl(0x6a48cb0); }
    static SharedConsts() { } // .cctor 0x6a48d10: static data is imported from original memory

    public enum LeftOrRight
    {
        LEFT = 0,
        RIGHT = 1,
    }

    public enum Direction
    {
        UP = 0,
        RIGHT = 1,
        DOWN = 2,
        LEFT = 3,
        E_NUM = 4,
        INVALID = 4,
    }

    public enum EightWaysDirection
    {
        UP = 0,
        UP_RIGHT = 1,
        RIGHT = 2,
        DOWN_RIGHT = 3,
        DOWN = 4,
        DOWN_LEFT = 5,
        LEFT = 6,
        UP_LEFT = 7,
        E_NUM = 8,
        INVALID = 8,
    }
}
