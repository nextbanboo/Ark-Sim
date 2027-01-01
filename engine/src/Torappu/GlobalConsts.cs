using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class GlobalConsts
{
    public const string GAME_NAME = "torappu";
    public const string DEFAULT_LAYER = "Default";
    public const string UI_LOWER_LAYER = "UILower";
    public const string UI_UPPER_LAYER = "UIUpper";
    public const string UI_SORT_LAYER = "UI";
    public static int UI_LAYER;
    public static int UI_CULL_MASK_LAYER;
    public const float BGM_FADEOUT_TIME = 0.5f;
    public const float SE_FADEOUT_TIME = 0.300000012f;
    public const float VOICE_FADEOUT_TIME = 0.300000012f;
    public const float STANDARD_RATIO = 1.77777779f;
    public static float HALF_FIXED_DELTA_TIME;
    public static RangeInt SCENE_CAMERA_DEPTH;
    public const int MAX_RARITY_RANK = 6;
    public const int MAX_EVOLVE_PHASE = 4;
    public const float HOME_ILLUST_IDLE_TIME_FIRST = 60f;
    public const float HOME_ILLUST_IDLE_TIME_NOT_FIRST = 120f;
    public const RarityRank TOP_RARITY = (RarityRank)(5);
    public const int BATCHED_GACHA_COUNT = 10;
    public const string FILE_STORAGE_STORE_ORDER_CENTER = "order_center";
    public const string SIDE_A_STR = "Side_A";
    public const string SIDE_B_STR = "Side_B";
    public const string SIDE_SHARE_STR = "Shared";
    public static System.Text.RegularExpressions.Regex GRIDPOS_REGEX;
    public static System.Text.RegularExpressions.Regex VECTOR2_REGEX;
    public static System.Text.RegularExpressions.Regex VECTOR3_REGEX;
    public static System.Text.RegularExpressions.Regex RECT_REGEX;
    public static System.Text.RegularExpressions.Regex RECT_REGEX_WITH_ACTIVE_FLAG;
    public static FP FIXED_DELTA_TIME_FP;
    public static FP HALF_FIXED_DELTA_TIME_FP;
    public const int SYSTEM_MEMORY_LIMIT_FOR_UI = 1200;
    public const string GAMEDATA_PATH = "GameData/Excel/";
    public const int TIME_MIN_FRAME_RATE = 15;
    public const int TIME_ROUGH_LOGIC_RATE = 30;

    public static int SYSTEM_MEMORY_SIZE
    {
        [Rva(0x6a405b0)] get { throw new NoImpl(0x6a405b0); }
    }
    static GlobalConsts() { } // .cctor 0x6a40240: static data is imported from original memory
}
