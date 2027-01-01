using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class Consts
{
    public const float MODIFIER_CRIT_THRESHOLD = 1.5f;
    public const string BLACKBOARD_PREFIX_TO_STRIP_FORMAT = "{0}.";
    public const string BUFF_INDEPENDENT_FLAG = "^";
    public static Vector3[] CAMERA_VIEWS;
    public static FP MAP_MAX_SQRMAGNITUDE;
    public static FP MAP_MAX_MAGNITUDE;
    public const string TILE_START_POS_KEY = "tile_start";
    public const string TILE_END_POS_KEY = "tile_end";
    public const string TILE_TELOUT_POS_KEY = "tile_telout";
    public const string TILE_TELIN_POS_KEY = "tile_telin";
    public const int MAX_UNITS = 512;
    public const int MAX_SELECTED_TARGET = 128;
    public const int MAX_SELECTED_TILE = 256;
    public const int MAX_PROJECTILES = 2048;
    public const float UNIT_HP_RECOVERY_DELTA = 1f;
    public const float UNIT_EP_RECOVERY_DELTA = 1f;
    public const float MIN_UNIT_BORN_MAX_HP = 1f;
    public const float BLOCK_RADIUS = 0.707099974f;
    public const float BLOCK_RADIUS_SQUARE = 0.499990374f;
    public const float BLOCK_RADIUS_LARGE = 0.894400001f;
    public const float BLOCK_RADIUS_LARGE_SQUARE = 0.799951375f;
    public const float MIN_BLOCK_DIST_TO_TAREGT = 0.5f;
    public const float CHARACTER_DEAD_TIME = 1f;
    public const float CHARACTER_BORN_TIME = 1f;
    public const float ENEMY_DEAD_TIME = 1f;
    public const float ENEMY_BORN_TIME = 1f;
    public const float CHARACTER_RESPAWN_COST_MULTIPLIER = 0.5f;
    public const float CHARACTER_RESPAWN_COST_MAX_MULTIPLIER = 2f;
    public const string CHARACTER_SKILL_RETRIGGER_KEY = "skill_retrigger";
    public const float MIN_ANIM_SPEED = 0.00999999978f;
    public const float MAX_ANIM_SPEED = 100f;
    public const int PRELOAD_ENTITY_LIST_POOL_SIZE = 2;
    public const int PRELOAD_TILE_LIST_POOL_SIZE = 2;
    public const int SPINE_VERTEX_COUNT_FOR_CHARACTER_RECOMMEND = 1000;
    public const int SPINE_VERTEX_COUNT_FOR_CHARACTER_MAX = 1400;
    public const int SPINE_VERTEX_COUNT_FOR_ENEMY_MAX = 300;
    public const int SPINE_VERTEX_COUNT_FOR_TOKEN_MAX = 300;
    public const int LEVITATE_TIME_REDUCE_MASS_LEVEL = 3;
    public const int LEVITATE_TIME_REDUCE_RATIO = 2;
    public const int GROUND_BOUND_TIME_REDUCE_MASS_LEVEL = 3;
    public const int GROUND_BOUND_TIME_REDUCE_RATIO = 2;
    public static int[] ENEMY_EXTRA_EP;
    public const string IS_HEIGHT_UNCHANGEABLE_TRAP = "is_height_unchangeable_trap";
    public const string IS_OVERLAP_BUILDABLE_TRAP = "is_overlap_buildable_trap";
    public const float ROUTE_REACH_DISTANCE = 0.0500000007f;
    public const float ROUTE_MIN_CHANGE_FACE_DISTANCE_SQR = 0.0625f;
    public const float ROUTE_GOPASS_DISTANCE = 0.25f;
    public const float TILE_HALF_SIZE = 0.5f;
    public const float TILE_CENTER_HALF_SIZE = 0.25f;
    public const float MAX_STEERING_FACTOR = 100f;
    public const float MAX_STEERING_FORCE = 100f;
    public const int TILE_OBSTACLE_LIKE_MOVE_COST = 1000;
    public const int TILE_DANGEROUS_OBSTACLE_LIKE_MOVE_COST = 1000000;
    public const float TILE_COLLIDE_DISTANCE = 0.00499999989f;
    public const float TILE_COLLIDE_DISTANCE_WIDE = 0.00999999978f;
    public static FP INFINITY_TIME;
    public static FP LARGE_TIME;
    public const float OVERLOAD_RATIO = 0.5f;
    public const float PROJECTILE_REACHED_DISTANCE = 0.100000001f;
    public static float[] TIMESCALE_PER_SPEED_LEVELS;
    public const EntityCategory ALL_ENTITY_CATEGORIES = (EntityCategory)(7);
    public const int DEFAULT_RESOURCE_POOL_COUNT = 500;
    public const int LOAD_POOL_CNT_PER_FRAME_INITED_BUT_NOT_START = 2;
    public const int LOAD_POOL_CNT_PER_FRAME_PLAYING = 1;
    public const float UNIT_GRAPHIC_BOUND_RADIUS = 1f;
    public const string ILLUST_OFFSET = "ILLUST_OFFSET";
    public const string ILLUST_SIZE = "ILLUST_SIZE";
    public const string DYNAMIC_ABILITY_AT_ROOT = "DYNAMIC_ABILITY_AT_ROOT";
    public static float GRAVITY;
    public const float FRICTION_FACTOR = 0.5f;
    public const float UNBALANCE_MIN_SPEED = 0.100000001f;
    public const float UNBALANCE_PROTECT_TIME = 0.100000001f;
    public const float KNOCKBACK_FACTOR = 0.0199999996f;
    public const float PULL_FACTOR = 1f;
    public const float HARPOON_BROKEN_FORCE_LEVEL_OFFSET = -2f;
    public const float HARPOON_BROKEN_DURATION = 0.5f;
    public static string[] PROJECTILE_NAME_REFIX;
    public const string COMMON_EFFECT_PREFIX = "common_";
    public const int TARGET_EXIT_WEIGHT = 2000;
    public const int TARGET_ENTER_WEIGHT = 1000;
    public const int TARGET_STAY_WEIGHT = 0;
    public const string DECK_DEFAULT_HIDDEN_KEY = "deck_default_hidden";
    public const string SANDBOX_HIDDEN_IN_HAND = "sandbox_hidden_in_hand";
    public const string LEGION_HIDDEN_IN_HAND = "legion_hidden_in_hand";
    public const string HALFIDLE_HIDDEN_IN_HAND = "halfidle_hidden_in_hand";
    public const string ROGUELIKE_DUEL_HIDDEN_IN_HAND = "roguelike_duel_hidden_in_hand";
    public const string ACT47SIDE_HIDE_HAND_REBUILD = "act47side_hide_hand_rebuild";
    public const string DECK_FALLBACK_HIDDEN_KEY = "deck_fallback_hidden";
    public const string VASE_HIDDEN = "vase_hidden";
    public const string HIDDEN_BY_LEVEL_SCRIPT_DEFAULT = "hidden_by_level_script_default";
    public const string HIDDEN_BY_LEVEL_SCRIPT_REASON = "hidden_by_level_script_reason_{0}";

    static Consts() { } // .cctor 0x611f20: static data is imported from original memory

    public enum BattlePauseKey
    {
        UI_CONTROLLER = 0,
        CANCEL_AUTO_BATTLE = 1,
        INTERNAL = 2,
        GAMEMODE_UI_CONTROLLER = 3,
        BOSSRUSH_MOVE_CAMERA = 4,
        UI_BRIDGE = 5,
        DIALOG_STATE = 6,
        AUTOCHESS_ROUND_BATTLE_SERVICE_INTERNAL = 7,
        SANDBOX_V3_UI = 8,
        ARK_DEX_SERVER_LOST = 9,
        ARK_DEX_CAPTURE_PAGE_DIALOG = 10,
        VASE_SELECT_CARD = 11,
    }
}
