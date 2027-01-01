using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class ResourceUrls
{
    public const string CHR_ILLUST_PATH = "Arts/Characters";
    public const string CHR_DYN_ILLUST_PATH = "Arts/DynChars";
    public const string CHR_DYN_ILLUST_SPECIAL_PATH = "Arts/DynCharsSp";
    public const string CHR_DYN_PORTRAIT_PATH = "Arts/DynPortraits";
    public const string CHR_DYN_ENTRANCE_PATH = "Arts/DynCharStart";
    public const string NPC_ILLUST_PATH = "Arts/NPCs";
    public const string SKILL_ICON_PATH = "Arts/Skills/hub_skillicon";
    public const string ITEM_ICON_HUB_PATH = "Arts/Items/Icons/icon_hub";
    public const string ITEM_ICON_NO_TINY_HUB = "Arts/Items/item_icons_no_tiny_hub";
    public const string ITEM_ICON_STACK_PATH = "Arts/Items/item_icons_stack_hub";
    public const string VOUCHER_ITEM_BACK_HUB = "Arts/Items/VoucherItemIcons/pic_hub";
    public const string OPTIONAL_VOUCHER_BG_DEC_HUB = "Arts/Items/OptionalVoucherItemBgDecs/pic_hub";
    public const string ENEMY_ICON_HUB_PATH = "Arts/Enemies/ahub_enemy_icons";
    public const string ENEMY_BOSS_HPICON_HUB = "Arts/UI/[UC]BattleCommon/UI_BATTLE_NEW/EnemyBossInfo/hpicon_hub/enemy_boss_hpicon_hub";
    public const string PROFESSION_ICON_PATH = "Arts/Misc/profession_icons_hub";
    public const string PROFESSION_V2_ICON_PATH = "Arts/Misc/profession_icons_v2_hub";
    public const string SORTTYPE_ICON_PATH = "Arts/UI/CharacterSortArrtIcons/icon_hub";
    public const string TEAM_ICON_PATH = "Arts/TeamIcon/team_icon_hub";
    public const string BRAND_ICON_PATH = "Arts/UI/BrandImage/pic_hub";
    public const string SKIN_KV_HUB_PATH = "UI/KVImg/pic_hub";
    public const string PROFESSION_TEXT_PATH = "Arts/profession_hub";
    public const string CHAR_AVATAR_HUB_PATH = "Arts/CharAvatars/avatar_hub";
    public const string CHAR_PORTRAIT_HUB_PATH = "Arts/CharPortraits/portraits_hub";
    public const string SKIN_PORTRAIT_HIGH_QUALITY_HUB_PATH = "Arts/ShopSkinPortraits/portrait_hub";
    public const string RARITY_HUB_PATH = "Arts/rarity_hub";
    public const string GACHAWITHSPECIFIED6_ROOT = "Arts/UI/[UC]Specified6GachaPool";
    public const string GACHA_POOL_SPECIFIED6_PATH = "Arts/UI/[UC]Specified6GachaPool/SPECIFIED6_NORM";
    public const string PURE_BLACK_RARITY_HUB_PATH = "Arts/UI/[UC]CharCommon/Rarity/rarity_hub";
    public const string CLUE_HUB_PATH = "Arts/clue_hub";
    public const string FURNITURE_ICON_HUB_PATH = "Arts/UI/FurnitureIcons/furni_icon_hub";
    public const string FURNITURE_THEME_HUB_PATH = "Arts/UI/FurniThemes/furni_theme_hub";
    public const string CASH_HUB_PATH = "Arts/Shop/cash_hub";
    public const string ZONE_BACK_MAP_PATH = "Arts/UI/Stage/[PACK]MainlineZoneItems/zone_back_{0}";
    public const string MAINLINE_RES_HOLDER_PATH = "Arts/UI/Stage/HomeMainlineRes/[UC]{0}/res_holder";
    public const string ZONE_PAGE_MAP_PATH = "Arts/UI/Stage/[PACK]MainlineZoneItems/zone_page_{0}";
    public const string ZONE_WEEKLY_ITEM_IMAGE = "Arts/UI/Stage/[PACK]WeeklyZoneItems/zone_item_{0}";
    public const string ACTIVITY_ROOT = "Activity";
    public const string ACTIVITY_MISSION_PATH = "Activity/[UC]{0}/{0}";
    public const string ACTIVITY_MILESTONE_PRIZE_PATH = "Activity/[UC]{0}/Prefabs/milestone_prize";
    public const string ACTIVITY_ITEM_ICON_HUB_PATH = "Activity/CommonAssets/[UC]Items/act_item_hub";
    public const string STORY_READ_TIPS_HUB_PATH = "Arts/UI/StoryReadTips/Hubs/pic_hub";
    public const string STORY_READ_TIPS_DIALOG_PATH = "UI/StoryReadTips/story_read_tips_dialog";
    public const string TIMELY_DROP_HOLDER = "UI/TimelyDrop/{0}/timely_drop_holder";
    public const string COMMON_TIMELY_DROP_HOLDER_PATH = "UI/TimelyDrop/Common/timely_drop_holder";
    public const string MAP_REOUSRCE_PATH = "Arts/Maps";
    public const string MAP_COMMON_REOUSRCE_PATH = "Arts/Maps/CommonResource";
    public const string MAP_TEXTURE_OPTIMIZER_RECORDS_PATH = "Arts/Maps/map_texture_optimizer_records";
    public const string HANDBOOK_GROUP_VIEW = "UI/HandBookV2/Group/{0}_group";
    public const string RETRO_MAP_DECRO_PREFAB = "UI/Retro/MapDecro/retro_{0}";
    public const string RETRO_MISC_FOLDER_PATH = "Retro/{0}";
    public const string MAIN_MAP_DECRO_PREFAB = "UI/MainMapDecro/{0}_map_decro";
    public const string RETRO_BLUR_BACK_HUB = "Arts/UI/Stage/[UC]RetroBlurBack/pic_hub";
    public const string RETRO_SQUAD_HOME_PLUGIN_PREFAB = "UI/Retro/SquadHomePlugin/retro_squad_plugin_{0}";
    public const string SUB_PROF_ICON_HUB = "Arts/UI/SubProfessionIcon/icon_hub";
    public const string UNI_EQUIP_PIC = "Arts/UI/UniEquipImg/pic_hub";
    public const string UNI_EQUIP_SMALL_PIC = "Arts/UI/UniEquipImgSmall/pic_hub";
    public const string UNI_EQUIP_TYPE_PIC = "Arts/UI/UniEquipType/icon_hub";
    public const string UNI_EQUIP_EXTRA_TYPE_PIC = "Arts/UI/UniEquipExtraType/icon_hub";
    public const string UNI_EQUIP_TYPE_SHINING_PIC = "Arts/UI/UniEquipColorShining/pic_hub";
    public const string UNI_EQUIP_TYPE_DIRECTION_PIC = "Arts/UI/UniEquipDirection/pic_hub";
    public const string UNI_EQUIP_UNLOCK_DIALOG_PATH = "UI/UniEquip/Dialog/uniequip_unlock_dialog";
    public const string EFFECT_LIGHT = "UI/[UC]Common/effect_lights";
    public const string UI_COMMON_DOT_BKG = "Arts/UI/[UC]Common/Textures/NoPack/dot_bkg";
    public const string UI_COMMON_ITEM_DESC_DIALOG = "UI/[UC]Common/dialog_item_desc";
    public const string UI_COMMON_FLASH_ALERT_DIALOG = "UI/[UC]Common/flash_alert_dialog";
    public const string MAIL_SENDER_AVATAR_HUB = "Arts/UI/[UC]MailSender/avatar_hub";
    public const string MAIL_UI_BACK_HUB = "Arts/UI/MailStyle/pic_hub";
    public const string START_BATTLE_BUTTON_HUB = "Arts/UI/StartBattleButton/pic_hub";
    public const string STAGE_MAINLINE_ZONE_BG_PATH = "Arts/UI/Stage/[PACK]MainlineZoneBg/{0}";
    public const string STAGE_WEEKLY_GROUP_ZONE_PATH = "Arts/UI/Stage/[PACK]WeeklyGroupZoneItems/{0}";
    public const string STAGE_MAP_PREVIEW_PATH = "Arts/UI/Stage/MapPreviews";
    public const string STAGE_SPECIAL_SIZE_MAP_PREVIEW_PATH = "Arts/UI/Stage/[UC]MapPreviewsSpecial/{0}";
    public const string STAGE_CAMPAIGNRULE_PATH = "Arts/UI/Stage/[PACK]CampaignRules/rule_{0}";
    public const string LOGO_HUB_PATH = "Arts/CampLogo/logo_hub";
    public const string ELITE_HUB_PATH = "Arts/elite_hub";
    public const string POTENTIAL_HUB_PATH = "Arts/potential_hub";
    public const string PROFESSION_LARGE_HUB_PATH = "Arts/profession_large_hub";
    public const string PROFESSION_NO_SHADOW_HUB_PATH = "Arts/profession_no_shadow_hub";
    public const string PROFESSION_BIG_WHITE_HUB_PATH = "Arts/UI/[UC]CharCommon/DynProfession/hub";
    public const string NUMBER_HUB_PATH = "Arts/number_hub";
    public const string SPECIALIZED_HUB_PATH = "Arts/specialized_hub";
    public const string GACHA_POOL_PATH = "UI/Gacha/{0}";
    public const string GACHA_COST_ADD_PATH = "Arts/[PACK]CmGachaPool/Prefabs/item_cost_add";
    public const string ANNOUNCE_POOL_PATH = "UI/[UC]Announce/{0}";
    public const string SKIN_PREFAB_PATH = "UI/Skin/{0}";
    public const string COST_ITEM_DIALOG_PATH = "UI/[UC]Common/cost_item_dialog";
    public const string SHOP_RECOMMEND_PATH = "UI/RecommendShop/{0}";
    public const string SHOP_IMAGE_HUB_PATH = "Arts/Shop/RecommendShopGroup/{0}";
    public const string SHOP_FURN_HUB_PATH = "Arts/Shop/FurnGroup/{0}";
    public const string SHOP_LMTGS_RES_PATH = "Arts/Shop/[UC]LmtgsShop/{0}";
    public const string SHOP_LMTGS_SHOP_BTNS_PATH = "Arts/Shop/[UC]LmtgsShop/Btns/lmtgs_btn_hub";
    public const string SHOP_RECOMMEND_TEMPLATE_GIFT_LOGO_HUB_PATH = "Arts/Shop/RecommendTemplate/GiftIcon/gift_icon_hub";
    public const string SHOP_GP_PANEL_PATH = "UI/GiftPackageShop/{0}";
    public const string SHOP_GP_TAB_ICON_HUB_PATH = "Arts/Shop/GPTabImage/TabIcon/icon_hub";
    public const string SHOP_GP_TAB_MARKER_HUB_PATH = "Arts/Shop/GPTabImage/TabMarker/marker_hub";
    public const string TEMPLATE_SHOP_RARITY_HUB_PATH = "Arts/Shop/[UC]TemplateShop/rairity_bg/{0}";
    public const string LOW_QC_SHOP_UNLOCK_TOAST_PATH = "UI/[UC]Shop/qcshop_low_unlock_toast";
    public const string ITEM_REPO_PANEL_OBTAIN_PATH = "UI/[UC]ItemRepo/panel_obtain";
    public const string ITEM_REPO_AP_SUPPLY_TIPS_PATH = "UI/[UC]ItemRepo/ap_supply_tips";
    public const string ITEM_REPO_PANEL_PACK_PATH = "UI/[UC]ItemRepo/panel_pack";
    public const string ITEM_REPO_COMMON_DETAIL_PATH = "UI/[UC]ItemRepo/Dialog/item_repo_item_detail_dialog";
    public const string GIFT_PACKAGE_HUB_PATH = "Arts/Shop/GPImages/gp_hub";
    public const string GACHA_DETAIL_HUB_PATH = "Arts/gacha_detail_hub";
    public const string LOADING_ILLUSTS_PATH = "Arts/LoadingIllusts";
    public const string LOADING_DECORS_PATH = "Arts/LoadingDecors";
    public const string WORLD_TIPS_PATH = "HotUpdate/[UC]WorldTips";
    public const string GUIDEBOOK_PAGES_PATH = "Arts/GuideBookPages";
    public const string GUIDEBOOK_TRIGGERS_PATH = "Config/GuideBookTriggers";
    public const string GUIDEBOOK_TEXT_PREFAB_FOLDER_PATH = "Arts/GuidebookTextPrefab/[PACK]{0}";
    public const string GUIDEBOOK_TEXT_PREFAB_NAME = "style_prefab";
    public const string VOICE_JP_PATH = "Audio/Sound_Beta_2/Voice/{0}";
    public const string VOICE_CN_PATH = "Audio/Sound_Beta_2/Voice_CN/{0}";
    public const string VOICE_EN_PATH = "Audio/Sound_Beta_2/Voice_EN/{0}";
    public const string VOICE_KR_PATH = "Audio/Sound_Beta_2/Voice_KR/{0}";
    public const string VOICE_CUSTOM_PATH = "Audio/Sound_Beta_2/Voice_Custom/{0}";
    public const string AUDIO_SPATIAL_BLEND_PROFILE = "Audio/[UC]Profiles/SpatialBlend/";
    public const string AUDIO_SPATIAL_VOLUME_PROFILE = "Audio/[UC]Profiles/SpatialVolume/";
    public const string BUILDING_BUFF_ICON_PATH = "Arts/Building/Buffs/buff_icon_hub";
    public const string BUILDING_BUFF_IMAGE_CONFIG_PATH = "Arts/Building/Buffs/buff_image_config";
    public const string BUILDING_BUFF_SKILL_ICON_PATH = "Arts/Building/Skills/icon_hub";
    public const string BUILDING_ARCH_ICON_HUB_PATH = "Arts/Building/Architect/room_icon_sprite_hub";
    public const string BUILDING_STATION_ICON_BKG_HUB_PATH = "Arts/Building/StationRoomBkgs/building_station_icon_bkg";
    public const string BUILDING_WS_BONUS_HUB_PATH = "Arts/Building/[UC]WSBonus/ws_bonus";
    public const string BUILDING_DIY_SHOP_PATH = "Building/UI/[UC]DIY/DynUse/diy_shop_panel";
    public const string BUILDING_CLUE_ICON_HUB_PATH = "Arts/Building/Clues/clue_icon_hub";
    public const string MESSAGE_LEAVE_BOARD_ROOT_PATH = "Building/UI/MessageLeaveBoard/{0}";
    public const string VISITOR_INFO_PREFAB_NAME = "visitor_info_dialog";
    public const string LAST_WEEK_REWARD_PREFAB_NAME = "last_week_reward_dialog";
    public const string BUILDING_EMOJI_ICON_HUB_PATH = "Arts/Building/Emoji/Icon/building_emoji_icon_hub";
    public const string BUILDING_EMOJI_PREFAB_PATH = "Arts/Building/Emoji/Prefab";
    public const string BUILDING_VOUI_ORTHO_PREFAB_CONFIG_PATH = "Building/UI/VOUI/voui_ortho_prefab_config";
    public const string BUILDING_ROOM_STATE_PATH = "Building/[PACK]Room/State/{0}";
    public const string BUILDING_UI_OUTLINKS_PATH = "Building/UI/Common/building_static_outlinks";
    public const string BUILDING_RECYCLE_POOL_DETAIL_DIALOG_PATH = "Building/UI/Recycle/recycle_pool_detail_dialog";
    public const string BUILDING_TRADING_ORDER_ICON_HUB_PATH = "Arts/Building/TradingOrderIcon/trading_order_icon_hub";
    public const string SHOP_KEEPER_GRAPHIC_PATH = "Prefabs/Shop/ShopKeeper";
    public const string MISSION_TAB_PATH = "UI/Mission/MissionTab";
    public const string MAIN_MISSION_END_IMAGE_PATH = "Arts/UI/MainMission/{0}";
    public const string NEWBIE_RES_FULL_OPEN_DLG_PATH = "UI/Mission/Dialog/newbie_res_full_open_dlg";
    public const string SO_CHAR_REWARD_MISSION_DLG_PATH = "UI/Mission/Dialog/so_char_mission_reward_dlg";
    public const string SO_CHAR_EXP_OVER_DLG_VIEW_PATH = "UI/Mission/Dialog/so_char_exp_over_dlg_view";
    public const string SO_CHAR_EXP_OVER_CHANGE_CHAR_DLG_VIEW_PATH = "UI/Mission/Dialog/so_char_exp_over_change_char_dlg_view";
    public const string SO_CHAR_LIST_DLG_PATH = "UI/Mission/Dialog/so_char_select_dlg";
    public const string STAGE_START_BATTLE_BUTTON_STYLE = "Arts/UI/Stage/StartBattleButton/buildin_styles";
    public const string BUILDING_REFLECT_CONFIG_PATH = "Building/Vault/ReflectConfig";
    public const string STAGE_ZONE_HOME_ENTRY_HUB_PATH = "Arts/UI/Stage/[UC]HomeEntry/entry_hub";
    public const string STAGE_ZONE_HOME_THEME_HUB_PATH = "Arts/UI/Stage/HomeTheme/theme_hub";
    public const string STAGE_ZONE_WEEKLY_HUB_PATH = "Arts/UI/Stage/[UC]StageZoneWeekly/stage_zone_weekly_hub";
    public const string STAGE_CHAPTER_TITLE_BG_HUB_PATH = "Arts/UI/Stage/StageChapterTitleBg/chapter_title_bg_hub";
    public const string STAGE_SPECIAL_STORY_PANEL_PATH = "Arts/UI/Stage/SpecialStory/spst_img_hub";
    public const string STAGE_SPOILER_DIALOG_PATH = "UI/Stage/DynRes/popup_spoiler_confirm_dialog";
    public const string STAGE_COMMON_ANTI_SPOILER_DIALOG_PATH = "UI/Stage/DynRes/popup_common_anti_spoiler_dialog";
    public const string STAGE_DIFF_ICON_HUB_PATH = "Arts/UI/Stage/StageDiffGroup/icon_hub";
    public const string ACT_MAINLINE_BUFF_HUB_PATH = "Activity/[UC]{0}/Arts/dyn_img_hub";
    public const string ACT_FLOAT_PARADE_HUB_PATH = "Activity/[UC]{0}/Atlas/dyn_img_hub";
    public const string MIX_STORY_BACK_MOVIE = "video/mixstory/{0}.usm";
    public const string STAGE_KEY_ITEM_UNLOCK_DIALOG_PATH = "UI/Stage/DynRes/stage_keyItem_unlock_dialog";
    public const string STAGE_KEY_ITEM_UNLOCK_DIALOG_BKG_HUB_PATH = "Arts/UI/Stage/StageKeyItemUnlock/key_item_unlock_hub";
    public const string STAGE_MULTIPLE_BATTLE_TIMES_VIEW = "UI/Stage/DynRes/MultipleBattle/multiple_battle_times_view";
    public const string HG_REFLECTION_SHADER_PROFILE_PATH = "Graphics/HGReflectionShaderProfile";
    public const string HG_GRAPHIC_CPU_LADDER_PATH = "Graphics/CpuLadder";
    public const string HG_GRAPHIC_ANTI_ALIASING_PATH = "Graphics/AntialiasingProfile";
    public const string BUY_DIAMOND_SHARD_PANEL = "UI/Stage/DynRes/panel_buy_diamond_shard";
    public const string STAGE_ZONE_GROUP_HOLDER = "UI/Stage/DynRes/zone_group_holder";
    public const string STAGE_ITEM_USE_CONFIRM_PANEL = "UI/Stage/DynRes/item_use_confirm_float";
    public const string DIFF_GROUP_HOLDER_PANEL = "UI/Stage/DynRes/panel_diff_group_detail_view";
    public const string STAGE_PREVIEW_NORMAL = "UI/Stage/DynRes/Preview/preview_normal_part";
    public const string STAGE_PREVIEW_HARD = "UI/Stage/DynRes/Preview/preview_hard_part";
    public const string STAGE_DIFF_HOLDER = "UI/Stage/DynRes/Preview/diff_container";
    public const string STAGE_PREVIEW_BUFF = "UI/Stage/DynRes/Preview/reward_buff_dialog";
    public const string STAGE_PREVIEW_BUFF_REWARD = "Arts/UI/Stage/OverrideBuffHolder/{0}";
    public const string STAGE_SEASON_ENTRY_VIEW = "UI/Stage/DynRes/Season/{0}";
    public const string FRIEND_ASSIST_PREFAB_HOLDER = "UI/FriendAssist/friend_assist_tab";
    public const string SKIN_SHOP_ITEM_PREFAB_PATH = "UI/SkinShop/skin_shop_obj";
    public const string SKIN_SHOP_BLINDBOX_ITEM_PREFAB_PATH = "UI/SkinShop/skin_shop_blindbox_obj";
    public const string SKIN_SHOP_BLINDBOX_SKIN_LIST_PANEL_PREFAB_PATH = "UI/SkinShop/skin_shop_blindbox_skin_list_panel";
    public const string SKIN_SHOP_BLINDBOX_RULE_PANEL_PREFAB_PATH = "UI/SkinShop/skin_shop_blindbox_rule_panel";
    public const string SKIN_SHOP_BLINDBOX_THEME_CONFIG_PATH_FORMAT = "UI/SkinShop/SkinShopBlindBoxTheme/{0}/theme_config";
    public const string CRISIS_SHOP_BACK_HUB_PATH = "Arts/UI/[UC]CrisisV1/ShopBack/pic_hub";
    public const string CRISIS_SHOP_SEASON_BACK_HUB_PATH = "Arts/UI/[UC]CrisisV1/ShopSeasonBack/shop_season_back_pic_hub";
    public const string CRISIS_SEASON_STAGE_RES_PATH = "CrisisSeasons/[UC]{0}/stage_res_holder";
    public const string STORY_REVIEW_ACTIVITY_IMG_HUB_PATH = "Arts/UI/StoryReview/Hubs/Activity/pic_hub";
    public const string STORY_REVIEW_MINI_ACTIVITY_IMG_HUB_PATH = "Arts/UI/StoryReview/Hubs/Mini/pic_hub";
    public const string STORY_REVIEW_MINI_STORY_DETAIL_IMG_HUB_PATH = "Arts/UI/StoryReview/Hubs/MiniDetail/pic_hub";
    public const string STORY_REVIEW_MINI_STORY_CHAR_IMG_HUB_PATH = "Arts/UI/StoryReview/Hubs/MiniChar/pic_hub";
    public const string STORY_REVIEW_MINI_STORY_CUSTOM_ITEM_INFO = "Arts/UI/StoryReview/Prefabs/Mini/[UC]{0}/custom_item_info";
    public const string STORY_REVIEW_MINI_STORY_CUSTOM_LOCK = "Arts/UI/StoryReview/Prefabs/Mini/[UC]{0}/custom_lock";
    public const string HOME_BANNER_ZONE_HUB = "Arts/UI/HomeBanners/Zone/banner_hub";
    public const string HOME_BANNER_SHOP_HUB = "Arts/UI/HomeBanners/Shop/banner_hub";
    public const string HOME_BANNER_GACHA_HUB = "Arts/UI/HomeBanners/Gacha/banner_hub";
    public const string MEDAL_ICON_HUB_PATH = "Arts/UI/MedalIcon/pic_hub";
    public const string MEDAL_TITLE_HUB_PATH = "Arts/UI/MedalTitle/pic_hub";
    public const string MEDAL_DIY_FRAME_PATH = "UI/Medal/[UC]DIYFrame/{0}";
    public const string MEDAl_GROUP_FRAME_PATH = "UI/Medal/[UC]GroupFrame/{0}";
    public const string MEDAL_SUIT_BKG_HUB = "Arts/UI/Medal/SuitBkg/suit_hub";
    public const string MEDAL_GROUP_VIEW_OBJ = "UI/Medal/[PACK]Group/medal_group_view";
    public const string MEDAL_SIDE_BAR_LIST_VIEW = "UI/Medal/SideBar/medal_side_bar_list_view";
    public const string COMMON_MAP_PREVIEW_DLG_PATH = "UI/[UC]Common/common_map_preview_dlg";
    public const string CUSTOM_JUDGE_DLG_PATH = "UI/[UC]Common/custom_judge_dlg_path";
    public const string COMMON_CHAR_ATTR_DETAIL_VIEW_PATH = "UI/[UC]Common/panel_char_attr_detail_view";
    public const string COMMON_INPUT_DLG_PATH = "UI/[UC]Common/common_input_dialog";
    public const string COMMON_FADE_TRANS_TOAST = "UI/[UC]Common/fade_trans_notify_view";
    public const string COMMON_BATTLE_FADE_TRANS_TOAST = "UI/[UC]Common/battle_trans_notify_view";
    public const string CHARACTER_LEVEL_MAX_DIALOG_PATH = "UI/Character/character_level_max_dialog";
    public const string SET_DATE_DIALOG_PATH = "UI/[UC]Birthday/SetDateDialog/set_date_dialog";
    public const string CHARACTER_PROFESSION_FILTER_PATH = "UI/[UC]CharSortFilter/ProfessionFilter/profession_filter";
    public const string GACHA_CONTROLLER_DLG_MGR_HOST_PATH = "Prefabs/Gacha/gacha_dlg_mgr_host";
    public const string DISPLAY_SKIN_DIALOG_PATH = "UI/[UC]DisplaySkin/display_skin_dialog";
    public const string SQUAD_EXCLUDE_CHAR_DIALOG_PATH = "UI/[UC]Squad/Dialog/exclude_char_dialog";
    public const string SQUAD_REQUIRE_CHAR_DIALOG_PATH = "UI/[UC]Squad/Dialog/require_char_dialog";
    public const string MIX_STORY_ART_DIR = "Arts/UI/MixStory";
    public const string MIX_STORY_ABBR_SPRITE_HUB_PATH = "Arts/UI/MixStory/Abbrs/abbr_sprite_hub";
    public const string MIX_STORY_DECO_SPRITE_HUB_PATH = "Arts/UI/MixStory/Decos/deco_sprite_hub";
    public const string MIX_STORY_SPLIT_SPRITE_HUB_PATH = "Arts/UI/MixStory/Splits/split_sprite_hub";
    public const string MIX_STORY_KV_SPRITE_HUB_PATH = "Arts/UI/MixStory/Kvs/kv_sprite_hub";
    public const string MIX_STORY_TITLE_SPRITE_HUB_PATH = "Arts/UI/MixStory/Titles/title_sprite_hub";
    public const string MIX_STORY_BACKGROUND_SPRITE_HUB_PATH = "Arts/UI/MixStory/Backgrounds/background_sprite_hub";
    public const string MIX_STORY_RETRO_BKG_SPRITE_HUB_PATH = "Arts/UI/MixStory/RetroBkgs/retrobkg_sprite_hub";
    public const string MIX_STORY_LOGO_SPRITE_HUB_PATH = "Arts/UI/MixStory/Logos/logo_sprite_hub";
    public const string MIX_STORY_PANEL_ACT_VIEW = "UI/[UC]MixStory/Storyline/act_view";
    public const string MIX_STORY_PANEL_OTHER_LINE_VIEW = "UI/[UC]MixStory/Storyline/other_line_view";
    public const string MIX_STORY_PANEL_SPLIT_VIEW = "UI/[UC]MixStory/Storyline/split_view";
    public const string MIX_STORY_STORYLINE_VIEW = "UI/[UC]Mixstory/Storyline/storyline_view";
    public const string CG_GALLERY_THUMBNAIL_HUB_PATH = "Arts/UI/CGGallery/Thumbnails/cg_gallery_thumbnail_hub";
    public const string PREMAIN_PIC_PATH = "Premain/PremainBackImg/{0}";
    public const string PREMAIN_PIC_HUB_PATH = "Premain/PremainBackImg/[x]premain_back_img";
    public const string PREMAIN_PIC_LOGO_PATH = "Premain/PremainTitleBar/{0}";
    public const string PREMAIN_VIEW_PATH = "Premain/[Pack]PremainPanel/premain_view";
    public const string INIT_PC_MOUSE_VIEW_PATH = "Mouse/pc_mouse_mgr";
    public const string VIDEO_PLAYER_PATH = "Premain/[Pack]PremainPanel/video_player";
    public const string RECRUIT_PROB_BTN_PATH = "UI/Recruit/[UC]Prob/probability_btn";
    public const string HOTUPDATE_AGE_TIPS = "HotUpdate/[UC]AgeTips/panel_age_tips";
    public const string MAT_SPRITE_BLEND_RT_PATH = "UI/[UC]Common/Materials/MT_SpriteBlendRT";
    public const string MAT_GLASS_BLUR_PATH = "UI/[UC]Common/Materials/MT_GlassBlur";
    public const string SHADER_SKELETON_ZDISTORTED_ALPHASPLIT_LIT = "[UC]Shaders/Spine/Spine-Skeleton-ZDistorted-AlphaSplit-Lit";
    public const string UNIEQUIP_ARCHIVE_RARITY_HUB_PATH = "Arts/UI/UniEquipArchive/CharacterRarity/rarity_hub";
    public const string ROGUELIKE_UNDER_TEX_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/UnderTexPic/under_tex_hub";
    public const string ROGUELIKE_INIT_GIFT_TYPE_TEX_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Init/TexPic/gift_type_tex_hub";
    public const string ROGUELIKE_RECRUIT_GRP_HUB_PATH = "Arts/UI/RoguelikeTopic/RecruitGrpPic/recruit_gr_hub";
    public const string ROGUELIKE_CHOICE_HUB_PATH = "Arts/UI/RoguelikeTopic/ChoicePic/choice_pic";
    public const string ROGUELIKE_MONTH_TASK_STYLE_PATH = "UI/RoguelikeTopic/Topics/{0}/MonthTask/month_task_style";
    public const string ROGUELIKE_MONTH_SQUAD_STYLE_PATH = "UI/RoguelikeTopic/Topics/{0}/MonthSquad/month_squad_style";
    public const string ROGUELIKE_INIT_STYLE_PATH = "UI/RoguelikeTopic/Topics/{0}/Init/init_style";
    public const string ROGUELIKE_INIT_CHOICE_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Init/InitChoicePic/init_choice";
    public const string ROGUELIKE_RARITY_BAR_HUB_PATH = "Arts/UI/RoguelikeTopic/Rarity/rglk_rarity_hub";
    public const string ROGUELIKE_INIT_RELIC_ICON_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Init/InitRelicIconPic/init_relic_hub";
    public const string ROGUELIKE_BUFF_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/BuffIcon/buff_icon_hub";
    public const string RL01_FUSION_TOAST_PATH = "UI/RoguelikeTopic/Topics/{0}/Transition/fusion_toast";
    public const string ROGUE_DEFAULT_ZONE_PATH = "UI/Roguelike/Dungeon/dungeon_zone_container";
    public const string ROGUE_CUSTOM_ZONE_PATH = "UI/RoguelikeTopic/Topics/{0}/CustomZone/dungeon_custom_zone_container";
    public const string ROGUE_CUSTOM_ZONE_PLUGIN = "UI/RoguelikeTopic/Topics/{0}/CustomZone/dungeon_custom_zone_plugin";
    public const string ROGUELIKE_DEFAULT_START_BATTLE_BUTTON_PATH = "UI/Roguelike/Squad/default_button_start_battle";
    public const string ROGUELIKE_DEFAULT_MENU_BUTTON_HOLDER_PATH = "UI/Roguelike/SelectChar/default_menu_button_holder";
    public const string ROGUELIKE_TOPIC_MENU_BUTTON_HOLDER_PATH = "UI/RoguelikeTopic/Topics/{0}/SelectChar/menu_button_holder";
    public const string RL02_ZONE_LABEL_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/ZoneLabel/zone_label_hub";
    public const string RL03_ZONE_ICON_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/ZoneImage/zone_image_hub";
    public const string RL03_MISC_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Misc/misc_hub";
    public const string RL03_BATTLE_END_HP_DECO_PATH = "UI/RoguelikeTopic/Topics/{0}/Reward/battle_end_hp_deco";
    public const string ROGUELIKE_RELIC_CONFIRM_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_relic_confirm_dialog";
    public const string ROGUELIKE_GAIN_STASHED_TICKET_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_gain_stashed_ticket_dialog";
    public const string ROGUELIKE_ENDING_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_ending_dialog";
    public const string ROGUELIKE_MONTH_ARCHIVE_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_month_archive_dialog";
    public const string ROGUELIKE_MISSION_FINISH_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_mission_finish_dialog";
    public const string ROGUELIKE_ITEM_DETAIL_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_item_detail_dialog";
    public const string ROGUELIKE_EXPED_RETURN_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_exped_return_dialog";
    public const string ROGUELIKE_TRADER_RETURN_DIALOG_PATH = "UI/RoguelikeTopic/Topics/rogue_4/Dialog/panel_trader_return_dialog";
    public const string ROGUELIKE_COST_ITEM_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_cost_item_dialog";
    public const string ROGUELIKE_TRAVEL_LEAVE_TOAST_PATH = "UI/RoguelikeTopic/Topics/{0}/Toast/travel_leave_toast_view";
    public const string ROGUELIKE_TOPIC_REPORT_PATH = "UI/RoguelikeTopic/Topics/{0}/Ending/ending_report";
    public const string ROGUELIKE_ENDING_ICON_ATLAS_PATH = "UI/RoguelikeTopic/Topics/{0}/Ending/ending_icon";
    public const string ROGUELIKE_TOPIC_ENDING_PATH = "UI/RoguelikeTopic/Topics/{0}/Ending/ending_view";
    public const string ROGUELIKE_TOPIC_ENDING_CHAR_ITEM_VIEW_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/{0}/Ending/ClassicEnding/Stats/char_view_plugin";
    public const string ROGUELIKE_TOPIC_ENDING_CONTROLLER_PATH = "UI/RoguelikeTopic/Topics/{0}/Ending/topic_ending_view";
    public const string ROGUELIKE_TOPIC_END_BKG_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Ending/GameEndBg/game_end_bg";
    public const string ROGUELIKE_TOPIC_CHOICE_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/Choice/choice_view";
    public const string ROGUELIKE_TOPIC_FOCUS_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/FocusState/focus_view";
    public const string ROGUELIKE_TOPIC_FOCUS_STATE_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/{0}/FocusState/focus_state_plugin";
    public const string ROGUELIKE_TOPIC_SQUAD_STATE_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/{0}/SquadState/squad_state_plugin";
    public const string ROGUELIKE_TOPIC_ROLL_NODE_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_roll_node_dialog";
    public const string ROGUELIKE_TOPIC_TASK_COMPLETE_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/Task/task_complete_view";
    public const string ROGUELIKE_TOPIC_EFFECT_MANAGER_PATH = "UI/RoguelikeTopic/Topics/{0}/EffectManager/effect_manager";
    public const string ROGUELIKE_TOPIC_NODE_PATH = "UI/RoguelikeTopic/Topics/{0}/Dungeon/dungeon_node";
    public const string ROGUELIKE_TOPIC_LAYER_PATH = "UI/RoguelikeTopic/Topics/{0}/Dungeon/dungeon_layer";
    public const string ROGUELIKE_TOPIC_FOCUS_NODE_PATH = "UI/RoguelikeTopic/Topics/{0}/Dungeon/focus_node";
    public const string ROGUELIKE_TOPIC_DUNGEON_MODULE_PATH = "UI/RoguelikeTopic/Topics/{0}/Dungeon/dungeon_modules";
    public const string ROGUELIKE_TOPIC_DIALOG_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/topic_dialogs";
    public const string ROGUELIKE_SACRIFICE_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/Sacrifice/sacrifice_view";
    public const string ROGUELIKE_EXPEDITION_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/Expedition/expedition_view";
    public const string ROGUELIKE_REWARD_STYLE_PATH = "UI/RoguelikeTopic/Topics/{0}/Reward/reward_style";
    public const string ROGUELIKE_CHALLENGE_PLUGIN_CONTEXT_PATH = "UI/RoguelikeTopic/Topics/{0}/Challenge/roguelike_topic_challenge_plugin";
    public const string ROGUELIKE_COMMON_CHAR_CARD_PLUGIN_PATH = "UI/Roguelike/SelectChar/char_card_plugin";
    public const string ROGUELIKE_TOPIC_CHAR_CARD_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/{0}/SelectChar/char_card_plugin";
    public const string RL02_MUTATION_RARITY_BAR_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/SelectChar/MutationRarity/rglk_mutation_rarity_hub";
    public const string RL02_EVOLUTION_RARITY_BAR_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/SelectChar/EvolutionRarity/rglk_evolution_rarity_hub";
    public const string ROGUELIKE_TOPIC_COMMON_OUTER_BUFF_ICON_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/OuterBuffCommonIcon/buff_common_icon_hub";
    public const string ROGUELIKE_TOPIC_OUTER_BUFF_HIGHLIGHT_ICON_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/OuterBuffHighlightIcon/highlight_buff_icon_hub";
    public const string ROGUELIKE_TOPIC_OUTER_BUFF_DECO_ATLAS_PATH = "UI/RoguelikeTopic/Topics/{0}/OuterBuffDeco/outer_buff_deco_atlas";
    public const string ROGUELIKE_TOPIC_MAIN_TRANSITION_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/Transition/main_transition_view";
    public const string ROGUELIKE_TOPIC_SUB_TRANSITION_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/{0}/Transition/sub_transition_plugin";
    public const string ROGUELIKE_TOPIC_MODE_FOREGROUND_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/{0}/ModeForeGround/roguelike_topic_mode_foreground_plugin";
    public const string ROGUELIKE_REWARD_ITEM_EXTRA_INFO_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/{0}/Reward/roguelike_topic_reward_item_extra_info_plugin";
    public const string ROGUELIKE_FRAGMENT_WEIGHT_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/fragment_weight_dialog";
    public const string ROGUELIKE_STASHED_TICKET_USE_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/StashedTicketUse/stashed_ticket_use_view";
    public const string ROGUELIKE_COMMON_SHOP_CONTROLLER_PATH = "UI/Roguelike/Shop/roguelike_common_shop_controller";
    public const string ROGUELIKE_TOPIC_DICE_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/Dice/dice_view";
    public const string ROGUELIKE_TOPICS_DIR = "UI/RoguelikeTopic/Topics";
    public const string ROGUELIKE_TOPIC_THEM_PATH = "UI/RoguelikeTopic/Topics/{0}/Theme/roguelike_topic_theme";
    public const string ROGUELIKE_SEED_INPUT_DIALOG_PATH = "UI/RoguelikeTopic/Common/SeedInputDialog/seed_input_dialog";
    public const string ROGUELIKE_ACTIVITY_PREFAB_HOLDER_PATH = "UI/RoguelikeTopic/Activity/Topics/{0}/[UC]{1}/roguelike_activity_prefab_holder";
    public const string ROGUELIKE_ACTIVITY_SEED_MODE_LIST_DIALOG_PATH = "UI/RoguelikeTopic/Activity/Topics/{0}/[UC]{1}/seed_list_dialog";
    public const string ROGUELIKE_TOPIC_ITEM_HUB_PATH = "Arts/UI/RoguelikeTopic/ItemPic/relic_icons";
    public const string ROGUELIKE_TOPIC_OUTER_BUFF_ICON_HUB_PATH = "Arts/UI/RoguelikeTopic/OuterBuffIcon/outer_buff_icon_hub";
    public const string ROGUELIKE_TOPIC_CAPSULE_ICON_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Capsule/capsule_hub";
    public const string ROGUELIKE_TOPIC_CHALLENGE_MODE_INFO_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/ModeView/challenge_mode_info_view";
    public const string ROGUELIKE_TOPIC_CHALLENGE_THUMBNAIL_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/ChallengeModePic/challenge_mode_pic_hub";
    public const string ROGUELIKE_TOPIC_CHALLENGE_MODE_DETAIL_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/ModeView/challenge_mode_detail_view";
    public const string ROGUELIKE_ITEM_TINY_ICON_PATH = "Arts/UI/RoguelikeTopic/ItemTinyPic/item_tiny_icons";
    public const string ROGUELIKE_TOPIC_ALCHEMY_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/Alchemy/alchemy_view";
    public const string ROGUELIKE_GUIDEBOOK_DUNGEON_PATH = "UI/RoguelikeTopic/Topics/{0}/GuidebookTrigger/dungeon_trigger";
    public const string ROGUELIKE_GUIDEBOOK_SP_DUNGEON_PATH = "UI/RoguelikeTopic/Topics/{0}/GuidebookTrigger/sp_dungeon_trigger";
    public const string ROGUELIKE_GUIDEBOOK_CHAR_SELECT_CAN_STASH_PATH = "UI/RoguelikeTopic/Topics/{0}/GuidebookTrigger/char_select_stash_trigger";
    public const string ROGUELIKE_GUIDEBOOK_DEFAULT_CHAR_SELECT_PATH = "UI/Roguelike/SelectChar/default_char_select_guidebook_trigger";
    public const string ROGUELIKE_TOTEM_BUFF_PATH = "UI/RoguelikeTopic/Topics/{0}/TotemBuff/totem_buff_view";
    public const string ROGUELIKE_USE_TOTEM_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/TotemBuff/dialog_use_totem";
    public const string ROGUELIKE_TOPIC_BOSS_NODE_ICON_HOLDER_PATH = "UI/RoguelikeTopic/Topics/{0}/boss_icon_holder";
    public const string ROGUELIKE_SHOP_JUDGE_DIALOG_PATH = "UI/Roguelike/Shop/judge_dialog";
    public const string ROGUELIKE_SHOP_COST_PANEL_PATH = "UI/Roguelike/Shop/cost_panel";
    public const string ROGUELIKE_SHOP_BATCH_RECYCLE_VIEW_PATH = "UI/Roguelike/Shop/shop_batch_recycle_view";
    public const string ROGUELIKE_TOPIC_COMMON_JUDGE_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/judge_dialog";
    public const string ROGUELIKE_TOPIC_COMMON_CHECK_JUDGE_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/check_judge_dialog";
    public const string ROGUELIKE_SCRAP_RES_HOLDER_PATH = "UI/RoguelikeTopic/Topics/{0}/Scrap/scrap_res_holder";
    public const string ROGUELIKE_TOPIC_HUB_PATH_FORMAT = "UI/RoguelikeTopic/Topics/{0}/topic_res_holder";
    public const string ROGUELIKE_FRAGMENT_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Fragment/FragmentList/fragment_view";
    public const string RL04_NODE_UPGRADE_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/NodeUpgrade/DynLoad/game_node_upgrade_dialog";
    public const string RL04_NODE_UPGRADE_SUMMARY_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/NodeUpgrade/DynLoad/node_upgrade_summary_dialog";
    public const string RL04_NODE_UPGRADE_CONFIG_PATH = "UI/RoguelikeTopic/Topics/{0}/NodeUpgrade/DynLoad/node_{1}_config";
    public const string RL04_FRAGMENT_DETAIL_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Fragment/FragmentDetail/fragment_detail_view";
    public const string RL04_FRAGMENT_CHAR_SELECT_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Fragment/FragmentCharSelect/fragment_char_select_view";
    public const string RL04_FRAGMENT_GAIN_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Fragment/FragmentGain/fragment_gain_view";
    public const string RL04_FRAGMENT_ITEM_CARD_PATH = "UI/RoguelikeTopic/Topics/{0}/Fragment/Common/prefab_fragment_item_card";
    public const string RL04_MISC_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Misc/misc_hub";
    public const string RL04_ZONE_BG_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Transition/BG/zone_bg_hub";
    public const string RL04_BAG_WEIGHT_WORSE_TOAST_PATH = "UI/RoguelikeTopic/Topics/{0}/Toast/bag_weight_worse_toast_view";
    public const string RL04_BG_WEIGHT_UPGRADE_TOAST_PATH = "UI/RoguelikeTopic/Topics/{0}/Toast/bag_max_weight_up_toast_view";
    public const string RL04_FRAGMENT_TYPE_ICON_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Fragment/FragmentTypeIcon/type_icon_hub";
    public const string RL04_DIFFICULTY_ICON_ATLAS_PATH = "UI/RoguelikeTopic/Topics/{0}/Menu/DifficultyPic/rl04_menu_difficulty_hub";
    public const string RL04_ALCHEMY_IN_DISASTER_TOAST_PATH = "UI/RoguelikeTopic/Topics/{0}/Toast/alchemy_in_disaster_toast_view";
    public const string RL04_DISASTER_ENTER_NOTIFY_PATH = "UI/RoguelikeTopic/Topics/{0}/CustomNotify/disaster_enter_notify";
    public const string RL04_DISASTER_LEAVE_NOTIFY_PATH = "UI/RoguelikeTopic/Topics/{0}/CustomNotify/disaster_leave_notify";
    public const string ROGUELIKE_SWAP_COPPER_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/SwapCopper/swap_copper_view";
    public const string ROGUELIKE_COPPER_GUIDEBOOK_TRIGGER_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/guidebook_trigger";
    public const string ROGUELIKE_SWAP_COPPER_RESULT_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/SwapCopper/result_dialog";
    public const string ROGUELIKE_COPPER_RES_HOLDER_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/copper_res_holder";
    public const string ROGUELIKE_SWAP_COPPER_MENU_BUTTON_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/SwapCopper/swap_copper_menu_btn";
    public const string ROGUELIKE_DRAW_COPPER_VIEW_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/DrawCopper/draw_copper_view";
    public const string RL05_GAIN_COPPER_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_gain_copper_dialog";
    public const string RL05_COMMON_TOAST_PATH = "UI/RoguelikeTopic/Topics/{0}/Toast/common_toast";
    public const string RL05_CANDLE_TOAST_PATH = "UI/RoguelikeTopic/Topics/{0}/Toast/candle_toast";
    public const string RL05_WRATH_TOAST_PATH = "UI/RoguelikeTopic/Topics/{0}/Toast/wrath_toast";
    public const string RL05_ENDING_DIALOG_BOSS_ICON_HOLDER_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/ending_dialog_boss_icon_holder";
    public const string RL05_MISC_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Misc/misc_hub";
    public const string RL05_ZONE_BG_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Transition/BG/zone_bg_hub";
    public const string RL05_COPPER_ITEM_WITH_FRAME_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/Common/common_copper_item_with_frame";
    public const string RL05_COPPER_PACKAGE_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/Package/copper_package_dialog";
    public const string RL05_REDRAW_COPPER_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/DrawCopper/redraw_copper_dialog";
    public const string RL05_FREEZE_COPPER_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/FreezeCopper/freeze_copper_dialog";
    public const string RL05_COPPER_EXCHANGE_DETAIL_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Copper/ExchangeDetail/exchange_detail_dialog";
    public const string RL05_SPECIAL_SHOP_CONTROLLER_PATH = "UI/RoguelikeTopic/Topics/{0}/Shop/Special/rogue_5_special_shop_controller";
    public const string RL05_FOCUS_SKY_SHOP_PREVIEW_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/FocusState/sky_shop_preview_dialog";
    public const string RL05_NODE_STASHED_RECRUIT_TIPS_PATH = "UI/RoguelikeTopic/Topics/{0}/Dungeon/rl05_node_stashed_recruit_tips_dlg";
    public const string RL05_LEAVE_SKY_ZONE_NOTIFY_PATH = "UI/RoguelikeTopic/Topics/{0}/CustomNotify/leave_sp_zone_notify";
    public const string RL05_GILD_COMP_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Gild/gild_dialog";
    public const string ROGUELIKE_STASH_TICKET_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/StashTicket/StashTicketDialog/stash_ticket_dialog";
    public const string RL06_MISC_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Misc/misc_hub";
    public const string RL06_ZONE_BG_TRANSITION_PATH = "UI/RoguelikeTopic/Topics/{0}/Transition/BG/{1}";
    public const string RL06_ZONE_LAVA_LINE_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/CustomZone/LavaLinesPic/lava_lines_hub";
    public const string RL06_WEATHER_AREA_TILE_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/WeatherArea/AreaTile/area_tile_hub";
    public const string RL06_ZONE_BANNER_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/ZoneBannerPic/zone_banner_hub";
    public const string RL06_GAIN_SCRAP_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/panel_gain_scrap_dialog";
    public const string RL06_SCRAP_SIDEBAR_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Scrap/scrap_side_bar_dialog";
    public const string RL06_SPECIAL_BUOY_BANNER_PATH = "UI/RoguelikeTopic/Topics/{0}/CustomNotify/special_buoy_appear_tip";
    public const string RL06_SHADVR_DIE_BANNER_PATH = "UI/RoguelikeTopic/Topics/{0}/CustomNotify/shadvr_die_tip";
    public const string RL06_WEATHER_CLEAR_BANNER_PATH = "UI/RoguelikeTopic/Topics/{0}/CustomNotify/weather_clear_tip";
    public const string RL06_COMMON_TOAST_PATH = "UI/RoguelikeTopic/Topics/{0}/Toast/common_toast";
    public const string RL06_SCRAP_WAREHOUSE_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Scrap/Warehouse/warehouse_main_dialog";
    public const string RL06_SCRAP_DETAIL_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Scrap/Warehouse/Detail/rl06_scrap_detail_view";
    public const string RL06_FOCUS_VIEW_SHOP_DETAIL_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/FocusState/focus_shop_item_list_dialog";
    public const string RL06_SCRAP_SHOP_CONTROLLER_PATH = "UI/RoguelikeTopic/Topics/{0}/Shop/rogue_6_scrap_shop_controller";
    public const string RL06_EMPLOY_SHOP_CONTROLLER_PATH = "UI/RoguelikeTopic/Topics/{0}/Shop/rogue_6_employ_shop_controller";
    public const string RL06_SCRAP_SHOP_SEED_ANIM_PATH = "UI/RoguelikeTopic/Topics/{0}/Shop/ScrapShop/rogue_6_seed_grow_dialog";
    public const string RL06_COMMON_STEP_ZERO_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/StepZero/rogue_6_common_step_zero_dialog";
    public const string RL06_PORTAL_STEP_ZERO_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/StepZero/rogue_6_portal_step_zero_dialog";
    public const string RL06_ZONE_MISSION_TIP_PATH = "UI/RoguelikeTopic/Topics/{0}/CustomNotify/zone_mission_tip";
    public const string RL06_DOOR_ANIM_DIALOG_PATH = "UI/RoguelikeTopic/Topics/{0}/Dialog/door_anim_dialog";
    public const string RL06_ZONE_TRANSITION_ICON_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}/Transition/TransitionTitle/zone_transition_icon_hub";
    public const string ROGUELIKE_TOPIC_BP_GRAND_PRIZE_ICON_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}_update/BPGrandPrize/bg_prize_hub";
    public const string ROGUELIKE_TOPIC_BP_GRAND_PRIZE_CARD_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}_update/BPGrandPrizeCard/bg_prize_card_hub";
    public const string ACT_ARCHIVE_RECORD_PIC_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}_update/MonthSquadRecord/month_squad_hub";
    public const string ROGUELIKE_MONTH_SQUAD_SQUAD_INDEX_FILE_FORMAT = "file{0}";
    public const string ROGUELIKE_MONTH_SQUAD_SQUAD_INDEX_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}_update/MonthSquadIndex/squad_index_hub";
    public const string ROGUELIKE_MONTH_SQUAD_SQUAD_NAME_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}_update/MonthSquadName/squad_name_hub";
    public const string ROGUELIKE_TOPIC_KV_PATH = "UI/RoguelikeTopic/Topics/{0}_update/EntryKeyVisuals/{1}";
    public const string ROGUELIKE_LEVEL_BG_HUB_PATH = "UI/RoguelikeTopic/Topics/{0}_update/LevelBGPic/level_bg_pic";
    public const string ROGUELIKE_TOPIC_MENU_DIFFICULTY_ICON_PATH = "UI/RoguelikeTopic/Topics/{0}_update/DifficultyIcons/difficulty_icon_atlas";
    public const string ROGUELIKE_TOPIC_ENDING_SPRITE_HUB = "UI/RoguelikeTopic/Topics/{0}_update/EndingStats/ending_hub";
    public const string ROGUELIKE_TOPIC_BOSSS_ICON_PATH = "Arts/UI/RoguelikeTopic/Topics/[PACK]{0}/BossIcon";
    public const string ROGUELIKE_TOPIC_SCROLL_REPORT_ICON_PATH = "UI/RoguelikeTopic/Topics/{0}_update/EndingReports/icon_hub";
    public const string SANDBOX_PERM_ITEM_ICON_HUB = "UI/SandboxPerm/[UC]Common/ItemIcon/item_hub";
    public const string SANDBOX_PERM_TOPIC_HUB_PATH_FORMAT = "UI/SandboxPerm/Topics/[UC]{0}/topic_res_holder";
    public const string SANDBOX_PERM_HOME_ENTRY_HUB = "UI/SandboxPerm/Topics/[UC]{0}/{1}";
    public const string SANDBOX_PERM_HOME_VIEW_PATH = "UI/SandboxPerm/Topics/[UC]{0}/Home/home_view";
    public const string SANDBOX_PERM_DIFF_MODE_SPRITE = "UI/SandboxPerm/Topics/[UC]{0}/DiffMode/diff_mode_hub";
    public const string SANDBOX_PERM_SHOP_TYPE_ICON_HUB_PATH = "UI/SandboxPerm/[UC]Common/ShopCoinIcon/shop_coin_icon_hub";
    public const string SANDBOX_PERM_SHOP_GOOD_TRADE_DIALOG_PATH = "UI/SandboxPerm/[UC]Common/Shop/shop_good_trade_dialog";
    public const string SANDBOX_PERM_GAIN_ITEM_DIALOG_PATH = "UI/SandboxPerm/[UC]Common/GainItem/gain_item_dialog";
    public const string SANDBOX_PERM_SHOP_PANEL_PATH = "UI/SandboxPerm/[UC]Common/Shop/shop_panel";
    public const string SANDBOX_PERM_CONFIRM_DLG_ICON_HUB_PATH = "UI/SandboxPerm/[UC]Common/ConfirmDlgIcon/confirm_dialog_icon_hub";
    public const string SANDBOX_PERM_CONFIRM_DIALOG_PATH = "UI/SandboxPerm/[UC]Common/ConfirmDialog/common_confirm_dialog";
    public const string SANDBOX_PERM_TRAP_TYPE_ICON_HUB_PATH = "UI/SandboxPerm/[UC]Common/TrapTypeIcon/trap_type_icon_hub";
    public const string SANDBOX_PERM_FOOD_ATTR_ICON_HUB_PATH = "UI/SandboxPerm/[UC]Common/FoodAttrIcon/food_attr_icon_hub";
    public const string SANDBOX_PERM_ITEM_ICON_HUB_PATH = "UI/SandboxPerm/[UC]Common/ItemIcon/item_hub";
    public const string SANDBOX_V2_ITEM_TRAP_TAG_HUB_PATH = "UI/SandboxV2/[UC]Common/Arts/ItemTrapTag/item_trap_tag_hub";
    public const string SANDBOX_V2_BATTLE_FINISH_PATH = "UI/SandboxV2/[UC]Common/BattleFinish/sandbox_v2_battle_finish_view";
    public const string SANDBOX_V2_RACING_BATTLE_FINISH_PATH = "UI/SandboxV2/[UC]Common/BattleFinish/sandbox_v2_racing_battle_finish_view";
    public const string SANDBOX_V2_DUNGEON_MAP_BKG_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/MapBkg/{1}";
    public const string SANDBOX_V2_DUNGEON_VIEW_CONFIG_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/dungeon_view_config";
    public const string SANDBOX_V2_NODE_TYPE_ICON_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/NodeTypeIcons/node_type_icon_hub";
    public const string SANDBOX_V2_WEATHER_ICON_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/WeatherTypeIcons/weather_type_icon_hub";
    public const string SANDBOX_V2_MAT_ICON_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/MatTypeIcons/mat_type_icon_hub";
    public const string SANDBOX_V2_MAP_PREVIEW_SPRITE_PATH = "UI/SandboxV2/MapPreview/{0}/{1}";
    public const string SANDBOX_V2_MAP_PREVIEW_SPRITE_FOLDER_PATH = "UI/SandboxV2/MapPreview/";
    public const string SANDBOX_V2_SCIENCE_ICON_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/ScienceNodeIcons/sicence_hub";
    public const string SANDBOX_V2_MISC_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/Misc/misc_hub";
    public const string SANDBOX_V2_FLOAT_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/FloatHub/float_hub";
    public const string SANDBOX_V2_WEATHER_CLASS_ICON_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/WeatherClassTypeIcons/weather_class_icon_hub";
    public const string SANDBOX_V2_FOOD_ATTRIBUTE_ICON_HUB_PATH = "UI/SandboxV2/[UC]Common/Arts/FoodAttributeIcons/food_attribute_icon_hub";
    public const string SANDBOX_V2_COOK_FOOD_DIALOG_PATH = "UI/SandboxV2/[UC]Common/Administration/Main/Cook/sandbox_v2_cook_food_dialog";
    public const string SANDBOX_V2_RECIPE_MASTERY_DIALOG_PATH = "UI/SandboxV2/[UC]Common/Administration/Main/Cook/sandbox_v2_recipe_mastery_dialog";
    public const string SANDBOX_V2_WORKBENCH_MAKE_DIALOG_PATH = "UI/SandboxV2/[UC]Common/Administration/Main/Workbench/sandbox_v2_workbench_make_dialog";
    public const string SANDBOX_V2_CALC_DETAIL_DIALOG_PATH = "UI/SandboxV2/[UC]Common/Crossday/sandbox_v2_dungeon_cross_day_cal_detail_dialog";
    public const string SANDBOX_V2_EVENT_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/Event/event_hub";
    public const string SANDBOX_V2_TEMPLATE_SHOP_RES_HOLDER_PATH = "UI/SandboxV2/Topics/[UC]{0}/TemplateShop/templateshop_{0}";
    public const string SANDBOX_V2_TEMPLATE_SHOP_TITLE_PATH = "UI/SandboxV2/Topics/[UC]{0}/TemplateShop/title_{0}";
    public const string SANDBOX_V2_PROFESSION_ICON_PATH = "UI/SandboxV2/[UC]Common/Arts/ProfessionIcon/profession_icon_hub";
    public const string SANDBOX_V2_RARITY_ICON_PATH = "UI/SandboxV2/[UC]Common/Arts/RarityIcon/rarity_icon_hub";
    public const string SANDBOX_V2_NOTIFY_VIEW_PATH = "UI/SandboxV2/[UC]Common/sandbox_v2_notify_view";
    public const string SANDBOX_V2_RIFT_PARAM_ICON_HUB_PATH = "UI/SandboxV2/[UC]Common/Arts/RiftParamIcon/param_icon_hub";
    public const string SANDBOX_V2_RIFT_TEAM_ICON_HUB_PATH = "UI/SandboxV2/[UC]Common/Arts/RiftTeamIcon/team_icon_hub";
    public const string SANDBOX_V2_RIFT_TEAM_BG_HUB_PATH = "UI/SandboxV2/[UC]Common/Arts/RiftTeamBg/team_bg_hub";
    public const string SANDBOX_V2_CONFIRM_DIALOG_PATH = "UI/SandboxV2/[UC]Common/ConfirmDialog/sandbox_v2_confirm_dialog";
    public const string SANDBOX_V2_CONFIRM_DIALOG_VIEW_PATH = "UI/SandboxV2/[UC]Common/ConfirmDialog/sandbox_v2_confirm_dialog_view";
    public const string SANDBOX_V2_GAIN_ITEM_DIALOG_PATH = "UI/SandboxV2/[UC]Common/GainItem/sandbox_v2_gain_item_dialog";
    public const string SANDBOX_V2_GAIN_ITEM_VIEW_PREFAB_PATH = "UI/SandboxV2/[UC]Common/GainItem/sandbox_v2_gain_item_view";
    public const string SANDBOX_V2_CONFIRM_DIALOG_ICON_HUB_PATH = "UI/SandboxV2/[UC]Common/Arts/ConfirmDialogIcon/confirm_dialog_hub";
    public const string SANDBOX_V2_BASE_FUNC_HUB_PATH = "UI/SandboxV2/[UC]Common/Arts/BasementPreviewIcon/function_icon_hub";
    public const string SANDBOX_V2_HUD_PLUGIN = "UI/SandboxV2/[UC]Common/Battle/Widget";
    public const string SANDBOX_V2_DUNGEON_ZONE_UNLOCK_DIALOG_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/Dialog/zone_unlock_dialog";
    public const string SANDBOX_V2_DUNGEON_QUEST_STATUS_DIALOG_PATH = "UI/SandboxV2/Topics/[UC]{0}/Dungeon/Dialog/quest_status_dialog";
    public const string SANDBOX_V2_RACER_MEDAL_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Racer/Medal/Normal/racer_medal_hub";
    public const string SANDBOX_V2_RACER_SMALL_MEDAL_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Racer/Medal/Small/racer_small_medal_hub";
    public const string SANDBOX_V2_RACER_TALENT_HUB_PATH = "UI/SandboxV2/Topics/[UC]{0}/Racer/Talent/talent_icon_hub";
    public const string SANDBOX_V2_RACER_MEDAL_DIALOG_PATH = "UI/SandboxV2/[UC]Common/Racing/RacerInventory/sandbox_v2_racer_medal_dialog";
    public const string SANDBOX_V2_ENTRY_CHALLENGE_REWARD_DIALOG_PATH = "UI/SandboxPerm/Topics/[UC]{0}/Dialog/challenge_reward_dialog";
    public const string SANDBOX_V3_HUD_PLUGIN = "UI/SandboxV3/[UC]Common/Battle/Widget";
    public const string SANDBOX_V3_MAP_TILE_SPRITE_HUB_PATH = "UI/SandboxV3/Topics/[UC]{0}/Dungeon/Map/Tile/Sprite/map_sprite_hub";
    public const string SANDBOX_V3_MAP_TILE_BUILDING_PREFAB_PATH = "UI/SandboxV3/Topics/[UC]{0}/Dungeon/Map/Tile/Building/{1}";
    public const string SANDBOX_V3_MAP_BASEMENT_BUILDING_PREFAB_PATH = "UI/SandboxV3/Topics/[UC]{0}/Dungeon/Map/Tile/Building/Basement/{1}";
    public const string SANDBOX_V3_MAP_TILE_TEXTURE_DECO_PREFAB_PATH = "UI/SandboxV3/Topics/[UC]{0}/Dungeon/Map/Tile/Deco/{1}";
    public const string SANDBOX_V3_MAP_ZONE_PREFAB_PATH = "UI/SandboxV3/Topics/[UC]{0}/Dungeon/Map/Zone/{1}";
    public const string SANDBOX_V3_NPC_ICON_HUB_PATH = "UI/SandboxV3/Topics/[UC]{0}/NpcIcon/npc_icon_hub";
    public const string SANDBOX_V3_ARCHIVE_NPC_ICON_HUB_PATH = "UI/SandboxV3/Topics/[UC]{0}/ArchiveNpcIcon/archive_npc_icon_hub";
    public const string SANDBOX_V3_MAP_VIEW_STYLE_PATH = "UI/SandboxV3/Topics/[UC]{0}/Dungeon/map_view_style";
    public const string SANDBOX_V3_DUNGEON_MISC_HUB_PATH = "UI/SandboxV3/Topics/[UC]{0}/Dungeon/Misc/misc_hub";
    public const string SANDBOX_V3_DUNGEON_MAP_PREVIEW_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Dungeon/MapPreview/map_preview_dialog";
    public const string SANDBOX_V3_DUNGEON_SWITCH_MODE_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Dungeon/SwitchMode/switch_mode_dialog";
    public const string SANDBOX_V3_HARVEST_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Dungeon/Harvest/harvest_dialog";
    public const string SANDBOX_V3_DUNGEON_MAP_PREVIEW_SPRITE_HUB_PATH = "UI/SandboxV3/Topics/[UC]{0}/MapPreview/map_preview_hub";
    public const string SANDBOX_V3_DUNGEON_REWARD_PREVIEW_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Dungeon/RewardPreview/reward_preview_dialog";
    public const string SANDBOX_V3_DUNGEON_DIFFICULTY_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Dungeon/Difficulty/difficulty_dialog";
    public const string SANDBOX_V3_DUNGEON_ZONE_UNLOCK_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Dungeon/Dialog/zone_unlock_dialog";
    public const string SANDBOX_V3_DUNGEON_QUEST_LINE_START_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Dungeon/Dialog/quest_line_start_dialog";
    public const string SANDBOX_V3_DUNGEON_QUEST_LINE_FINISH_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Dungeon/Dialog/quest_line_finish_dialog";
    public const string SANDBOX_V3_BAND_ICON_HUB_PATH = "UI/SandboxV3/Topics/[UC]{0}/BandIcon/band_icon_hub";
    public const string SANDBOX_V3_DAY_PASS_CHAR_DETAIL_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Gap/Dialog/sandbox_v3_day_pass_recruit_char_detail_dialog";
    public const string SANDBOX_V3_GAP_GUEST_ITEM_VIEW_PATH = "UI/SandboxV3/[UC]Common/Gap/View/panel_guest_item";
    public const string SANDBOX_V3_BAG_PANEL_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Bag/bag_panel_dialog";
    public const string SANDBOX_V3_COMMON_ITEM_CARD_PATH = "UI/SandboxV3/[UC]Common/sandbox_v3_item_card";
    public const string SANDBOX_V3_BATTLE_TASK_LIST_DIALOG_PATH = "UI/SandboxV3/[UC]Common/BattlePage/Task/battle_task_list_dialog";
    public const string SANDBOX_V3_TOP_BAR_PATH = "UI/SandboxV3/[UC]Common/TopBar/sandbox_v3_top_bar";
    public const string SANDBOX_V3_WEATHER_PREFAB_PATH = "UI/SandboxV3/[UC]Common/TopBar/Weather/{0}";
    public const string SANDBOX_V3_WEATHER_ICON_PATH = "UI/SandboxV3/[UC]Common/Arts/WeatherIcon/weather_icon_hub";
    public const string SANDBOX_V3_DAY_PASS_SETTLEMENT_WEATHER_HUB_PATH = "UI/SandboxV3/[UC]Common/Arts/DayPassSettlementWeatherIcon/day_pass_settlement_weather_icon_hub";
    public const string SANDBOX_V3_TOAST_BG_HUB_PATH = "UI/SandboxV3/[UC]Common/Arts/ToastBg/toast_bg_hub";
    public const string SANDBOX_V3_TOAST_ICON_HUB_PATH = "UI/SandboxV3/[UC]Common/Arts/ToastIcon/toast_icon_hub";
    public const string SANDBOX_V3_NOTIFY_VIEW_PATH = "UI/SandboxV3/[UC]Common/notify_view";
    public const string SANDBOX_V3_BATTLE_START_END_DLG_PATH = "UI/SandboxV3/[UC]Common/BattlePage/StartEndDlg/sandbox_v3_start_end_dlg";
    public const string SANDBOX_V3_COMMON_RESOURCE_BAR_PATH = "UI/SandboxV3/[UC]Common/ResourceBar/common_resource_bar";
    public const string SANDBOX_V3_TRAP_TAG_ICON_HUB_PATH = "UI/SandboxV3/[UC]Common/Arts/TrapTagIcon/trap_tag_icon_hub";
    public const string SANDBOX_V3_WORKBENCH_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Workbench/sandbox_v3_workbench_dialog";
    public const string SANDBOX_V3_BATTLE_MILESTONE_DIALOG_PATH = "UI/SandboxV3/[UC]Common/BattlePage/Milestone/battle_milestone_dialog";
    public const string SANDBOX_V3_BUILD_SCORE_DETAIL_DIALOG_PATH = "UI/SandboxV3/[UC]Common/ScoreDetail/build_score_detail_dialog";
    public const string SANDBOX_V3_BATTLE_EMPTY_LEVEL_NAME = "Obt/Sandbox/sandbox_2/level_sandbox2_empty";
    public const string SANDBOX_V3_BUILD_LEVEL_FORMAT = "Obt/Sandbox/sandbox_2/{0}";
    public const string SANDBOX_V3_DEVELOPMENT_NODE_ICON_PATH = "UI/SandboxV3/Topics/[UC]{0}/DevelopmentIcon/development_icon_hub";
    public const string SANDBOX_V3_DEFEND_MISC_HUB_PATH = "UI/SandboxV3/Topics/[UC]{0}/DefendMisc/defend_misc_hub";
    public const string SANDBOX_V3_DEFEND_RULE_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Defend/sandbox_v3_defend_rule_dialog";
    public const string SANDBOX_V3_SETTLE_MODE_ICON_HUB_PATH = "UI/SandboxV3/Topics/[UC]{0}/SettleModeIcon/settle_mode_icon_hub";
    public const string SANDBOX_V3_BATTLE_SHOP_DIALOG_PATH = "UI/SandboxV3/[UC]Common/BattlePage/Shop/battle_shop_dialog";
    public const string SANDBOX_V3_BASE_PREVIEW_HUB_PATH = "UI/SandboxV3/[UC]Common/Arts/BasePreviewIcon/base_preview_icon_hub";
    public const string SANDBOX_V3_BASE_UPGRADE_DIALOG_PATH = "UI/SandboxV3/[UC]Common/Basement/sandbox_v3_base_upgrade_dialog";
    public const string SANDBOX_V3_POWER_STATS_DIALOG_PATH = "UI/SandboxV3/[UC]Common/PowerPage/Dialog/power_stats_dialog";
    public const string SANDBOX_V3_CONVERT_BUILDING_INFO_PATH = "UI/SandboxV3/[UC]Common/PowerPage/Dialog/convert_build_dialog";
    public const string SANDBOX_V3_TEMPLATE_SHOP_RES_HOLDER_PATH = "UI/SandboxV3/Topics/[UC]{0}/TemplateShop/templateshop_{0}";
    public const string SANDBOX_V3_TEMPLATE_SHOP_TITLE_PATH = "UI/SandboxV3/Topics/[UC]{0}/TemplateShop/title_{0}";
    public const string SANDBOX_V3_PROCESS_SKILL_ICON_HUB_PATH = "UI/SandboxV3/[UC]Common/Arts/ProcessSkillIcon/skill_icon_hub";
    public const string GROCERY_HOME_LAUNCH_ICON_HUB_PATH = "UI/[UC]Grocery/Arts/HomeLaunchIcon/grocery_launch_icon_hub";
    public const string GROCERY_SHOP_ICON_HUB_PATH = "UI/[UC]Grocery/Arts/ShopIcon/shop_icon_hub";
    public const string GROCERY_GOOD_ICON_HUB_PATH = "UI/[UC]Grocery/Arts/GoodIcon/grocery_good_icon_hub";
    public const string CUTIN_CONTROLLER = "UI/[UC]Common/cutin_controller";
    public const string CUTIN_CHAR_FOLDER = "Cutin/Characters/{0}";
    public const string CUTIN_BG_FOLDER = "AVG/Backgrounds/{0}";
    public const string AVG_MASK_TEMPLATE_FOLDER = "AVG/[UC]Common/MaskTemplate/{0}";
    public const string AVG_MATERIAL_SETTING_PATH = "AVG/[UC]Common/MaterialSetting/{0}";
    public const string ACT_MAINLINE_BP_DYN_HUB_FORMAT = "Activity/[UC]{0}/Arts/dyn_img_hub";
    public const string ACT_ACCESS_MAIN_SPRITE_FORMAT = "Activity/[UC]{0}/Arts/{0}";
    public const string ACT_TEAM_QUEST_LEFT_THEME_FORMAT = "Activity/[UC]{0}/Arts/left_theme_{0}";
    public const string STAGE_SIX_STAR_RUNE_SELECT_DIALOG_PATH = "UI/[UC]SixStar/RuneSelect/stage_six_star_rune_select_dialog";
    public const string STAGE_SIX_STAR_MILESTONE_DIALOG_PATH = "UI/[UC]SixStar/Milestone/stage_six_star_milestone_dialog";
    public const string STAGE_SIX_STAR_PREVIEW_PART_PATH = "UI/[UC]SixStar/Preview/preview_six_star_part";
    public const string STAGE_SIX_STAR_BATTLE_FINISH_VIEW_PATH = "UI/[UC]SixStar/BattleFinish/six_star_battle_finish_view";
    public const string SIX_STAR_STAGE_BUTTON_RANK_VIEW_PATH = "UI/[UC]SixStar/StageButton/panel_rank_six_star";
    public const string SIX_STAR_STAGE_BUTTON_FOG_PATH = "UI/[UC]SixStar/StageButton/panel_six_star_fog_on_button";
    public const string SIX_STAR_STAGE_DROP_REWARD_PANEL_PATH = "UI/[UC]SixStar/BattleFinish/panel_frame_six_star";
    public const string SIX_STAR_STAGE_MILESTONE_BUTTON = "UI/[UC]SixStar/Stage/panel_six_star_milestone_button";
    public const string COMMON_SQUAD_DEFAULT_RES_HOLDER_PATH = "UI/[UC]Squad/CommonSquad/DefaultViews/default_res_holder";
    public const string COMMON_SQUAD_DEFAULT_LAYOUT_VIEW_PATH = "UI/[UC]Squad/CommonSquad/DefaultViews/default_layout_view";
    public const string COMMON_SQUAD_DEFAULT_TOP_VIEW_PATH = "UI/[UC]Squad/CommonSquad/DefaultViews/default_top_view";
    public const string COMMON_SQUAD_CHAR_CARD_PATH = "UI/[UC]Squad/CommonSquad/panel_common_char_card";
    public const string VASEBREAKER_SQUAD_RES_HOLDER_PATH = "UI/[UC]Vasebreaker/Squad/vasebreaker_squad_res_holder";
    public const string VASEBREAKER_STICKER_TOAST_PATH = "UI/[UC]Vasebreaker/Toast/vasebreaker_sticker_toast";
    public const string VASEBREAKER_STAGE_CARD_PATH = "Activity/[UC]{0}/Prefabs/Cards/{1}";
    public const string VASEBREAKER_STICKER_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/StickerIcon/sticker_icon_hub";
    public const string ANNIV7TH_CLUE_REWARD_DIALOG_PATH = "UI/[UC]Anniv7thMainline/Dialog/clue_reward_dialog";
    public const string ANNIV7TH_CLUE_DETAIL_DIALOG_PATH = "UI/[UC]Anniv7thMainline/Dialog/clue_detail_dialog";
    public const string SIVENTH_ANNIV_CLUE_PAGE_PIC_HUB_PATH = "UI/[UC]Anniv7thMainline/Arts/CluePage/page_hub";
    public const string SIVENTH_ANNIV_CLUE_CHARACTER_PIC_HUB_PATH = "UI/[UC]Anniv7thMainline/Arts/ClueChar/character_hub";
    public const string SIVENTH_ANNIV_CLUE_PAGE_BKG_HUB_PATH = "UI/[UC]Anniv7thMainline/Arts/CluePageBkg/bkg_hub";
    public const string OPEN_SERVER_CHECK_IN_CHARACTER_HUB_PATH = "Arts/UI/[UC]OpenServer/CheckInCharacter/open_server_check_in_character_hub";
    public const string OPEN_SERVER_MILESTONE_REWARD_HUB_PATH = "Arts/UI/[UC]OpenServer/MilestoneReward/open_server_milestone_reward_hub";
    public const string OPEN_SERVER_GIFT_PACKAGE_HUB_PATH = "Arts/UI/[UC]OpenServer/GiftPackage/open_server_gift_package_hub";
    public const string CAMPAIGN_WORLD_MAP_PIECE_HUB_PATH = "Arts/UI/[UC]Campaign/WorldMapPiece/pic_hub";
    public const string CAMPAIGN_ZONE_ICON_HUB_PATH = "Arts/UI/[UC]Campaign/ZoneIcon/pic_hub";
    public const string CAMPAIGN_ZONE_BKG_HUB_PATH = "Arts/UI/[UC]Campaign/ZoneBkg/campaign_zone_bkg_hub";
    public const string CAMPAIGN_STAGE_ZONE_STAGE_HUB_PATH = "Arts/UI/[UC]Campaign/CampaignStageIcon/pic_hub";
    public const string CLIMB_TOWER_ICON_HUB_PATH = "Arts/UI/[UC]ClimbTower/TowerIcon/tower_icon_pic_hub";
    public const string CLIMB_TOWER_BKG_HUB_PATH = "Arts/UI/[UC]ClimbTower/TowerBkg/bkg_pic_hub";
    public const string CLIMB_TOWER_STAGE_BUTTON_ICON_HUB_PATH = "Arts/UI/[UC]ClimbTower/ClimbTowerStageBtn/btn_pic_hub";
    public const string CLIMB_TOWER_SQUAD_CHAR_MARK_HUB_PATH = "Arts/UI/[UC]ClimbTower/SquadCharMark/squad_pic_hub";
    public const string CLIMB_TOWER_BATTLE_FINISH_VIEW_PATH = "UI/[UC]ClimbTower/BattleFinish/tower_battle_finish_view";
    public const string CLIMB_TOWER_GOD_CARD_HUB_PATH = "Arts/UI/[UC]ClimbTower/GodCard/god_card_pic_hub";
    public const string META_UI_BATTLE_FINISH_PREFAB_PATH = "UI/[Pack]MetaUI/BattleFinish/{0}";
    public const string META_MAP_PREVIEW_PREFAB_PATH = "UI/[Pack]MetaUI/MapPreview/{0}";
    public const string META_FLASH_ALERT_PREFAB_PATH = "UI/[Pack]MetaUI/FlashAlert/{0}";
    public const string CAMPAIGN_SWEEP_RULE_PATH = "UI/[UC]Campaign/FastCamp/fast_camp_rule";
    public const string CAMPAIGN_BREAK_DETAIL_DIALOG_PATH = "UI/[UC]Campaign/Zone/Breaking/campaign_break_detail_dialog";
    public const string CAMPAIGN_FAST_FINISH_BKG_PATH = "UI/[UC]Campaign/FastCamp/fast_camp_finish_bkg";
    public const string ACTIVITY_ASSET_MAP_PATH = "Config/act_asset_map";
    public const string BATTLE_CHARACTER_PATH = "Battle/Prefabs/Characters/{0}";
    public const string BATTLE_SKIN_CHARACTER_PATH = "Battle/Prefabs/Skins/Character/{0}/{1}";
    public const string BUILDING_CHARACTER_PATH = "Building/Vault/Characters/{0}";
    public const string DYNAMIC_PAGE_HUB_PATH = "UI/Configs/dynamic_pages";
    public const string DYNAMIC_STATE_HUB_PATH = "UI/Configs/dyn_states";
    public const string UI_EFFECT_ROOT_PATH = "UI/[UC]Effect";
    public const string ACTIVITY_NEWS_CONTENT_PATH = "Activity/[UC]{0}/NewsImg/content/content";
    public const string ACTIVITY_NEWS_TITLE_PATH = "Activity/[UC]{0}/NewsImg/title/title";
    public const string ACTIVITY_NEWS_LOGO_PATH = "Activity/[UC]{0}/NewsImg/logo/small/newsLogo";
    public const string ACTIVITY_NEWS_LOGO_LARGE_PATH = "Activity/[UC]{0}/NewsImg/logo/large/newsLogoLarge";
    public const string ACTIVITY_ENTRY_KV_PATH = "Activity/[UC]{0}/KVs/kv_hub";
    public const string HANDBOOK_BATTLE_FINISH_VIEW_PATH = "UI/HandBook/hand_book_char_story_battle_finish";
    public const string DATA_VERSION_FILE = "GameData/Excel/data_version";
    public const string HANDBOOK_POS_DB = "GameData/Art/handbookpos_table";
    public const string HANDBOOK_FORCE_MAP_DB = "GameData/Art/handbook_force_map_table";
    public const string PLAYER_AVATAR_HUB_PATH = "Arts/UI/PlayerAvatar/pic_hub";
    public const string PlAYER_AVATAR_VIEW_PATH = "UI/PlayerAvatar/player_avatar_item";
    public const string FRIEND_ASSIST_PROFESSION_HUB_PATH = "Arts/friend_assist_profession_hub";
    public const string UI_COMMENTED_TEXT_PREFAB = "Prefabs/Texts/item_commentedTextBkg";
    public const string UI_TERM_DESCRIPTION_VIEW_PREFAB = "Prefabs/TermDescription/ui_term_description_panel";
    public const string CHARM_ICON_HUB_PATH = "Arts/UI/CharmIcon/charm_hub";
    public const string AVG_SHADER_PROFILE_PATH = "Arts/avg_shader_profile";
    public const string HOME_THEME_PREVIEW_ICON_HUB_PATH = "Arts/UI/HomeTheme/PreviewItem/home_theme_preview_hub";
    public const string HOME_THEME_ART_MAGAZINE_DIY_ITEM_HUB_PATH = "Arts/UI/HomeTheme/ArtMagazineDiyItem/home_theme_art_magazine_diy_item_hub";
    public const string HOME_BACKGROUND_PREVIEW_ICON_HUB_PATH = "Arts/UI/HomeBackground/PreviewItem/home_background_preview_hub";
    public const string HOME_BACKGROUND_ART_MAGAZINE_DIY_ITEM_HUB_PATH = "Arts/UI/HomeBackground/ArtMagazineDiyItem/home_background_art_magazine_diy_item_hub";
    public const string HOME_BACKGROUND_ITEM_ICON_HUB_PATH = "Arts/UI/HomeBackground/ItemIcon/home_background_icon_hub";
    public const string HOME_BACKGROUND_DIR = "Arts/UI/HomeBackground";
    public const string HOME_BACKGROUND_ASSETS_WRAPPER_DIR = "Arts/UI/HomeBackground/Wrapper";
    public const string HOME_BACKGROUND_TIMELINE_ASSET_DIR = "Arts/UI/HomeBackground/Timeline";
    public const string HOME_BACKGROUND_FORWARD_TIMELINE_ASSET_NAME = "{0}_forward";
    public const string HOME_BACKGROUND_BACKWARD_TIMELINE_ASSET_NAME = "{0}_backward";
    public const string HOME_CHECK_IN_PROGRESS_GP_ICON_HUB_PATH = "Arts/UI/HomeCheckInProgressGPIcon/home_check_in_gp_icon_hub";
    public const string HOME_CHAR_ROTATION_PRESET_LIST_VIEW_DIALOG_PATH = "UI/[UC]CharRotationPresetList/char_rotation_preset_list_dialog";
    public const string HOME_PRESET_CHANGE_SKIN_SELECT_DIALOG_PATH = "UI/[UC]Home/Preset/home_preset_change_skin_select_dialog";
    public const string HOME_PRESET_CHANGE_CLEAR_CONFIRM_DIALOG_PATH = "UI/[UC]Home/Preset/home_preset_change_clear_confirm_dialog";
    public const string PIXEL_MAP_DRAW_DIALOG_PATH = "UI/PixelMap/pixel_map_draw_dialog";
    public const string HOME_THEME_DIR = "Arts/UI/HomeTheme/";
    public const string HOME_THEME_PATH = "Arts/UI/HomeTheme/{0}";
    public const string HOME_THEME_FORWARD_TIMELINE_ASSET_PATH = "Arts/UI/HomeTheme/[UC]{0}/Timeline/{1}_forward";
    public const string HOME_THEME_BACKWARD_TIMELINE_ASSET_PATH = "Arts/UI/HomeTheme/[UC]{0}/Timeline/{1}_backward";
    public const string HOME_THEME_BLUR_HOLDER = "blur_camera";
    public const string NAMECARD_SKIN_STYLE_PATH = "Arts/UI/NameCardSkin/[UC]{0}/skin_style";
    public const string DYN_NAME_CARD_BG_SPINE_PATH = "Arts/UI/NameCardSkin/Spine/{0}";
    public const string DYN_NAME_CARD_BG_SPINE_FORMAT = "spine_{0}";
    public const string UI_SKILL_RANGE_DISPLAY_DIALOG_PATH = "UI/SkillRange/skill_range_display_dialog";
    public const string COMMON_SKILL_RANGE_BUTTON_VIEW_WHITE_PATH = "UI/SkillRange/common_skill_range_button_white";
    public const string COMMON_SKILL_RANGE_BUTTON_VIEW_BLACK_PATH = "UI/SkillRange/common_skill_range_button_black";
    public const string DEEP_SEA_ZONE_MAP_PATH = "Activity/[UC]{0}/ZoneMaps/zone_map_{1}";
    public const string DEEP_SEA_ZONE_MAP_BAR_PATH = "Activity/[UC]{0}/Prefabs/{0}_map_bar";
    public const string DEEP_SEA_ZONE_RETRO_MAP__BAR_PATH = "UI/[UC]DeepSea/Retro/retro_deep_sea_rp_map_bar";
    public const string CAR_ITEM_ICON_HUB_PATH = "UI/[UC]Cars/CompIcon/pic_hub";
    public const string ACT_ARCHIVE_COMPONENT_PATH = "UI/[UC]ActArchive/Component/{0}/{0}_panel";
    public const string ACT_ARCHIVE_IMAGE_HUB_PATH = "Arts/UI/ActArchive/act_archive_hub";
    public const string ACT_ARCHIVE_ILLU_IMAGE_HUB_PATH = "Arts/UI/ActArchiveIllustration/act_archive_illustration_hub";
    public const string ACT_ARCHIVE_FILE_ILLU_IMAGE_HUB_PATH = "Arts/UI/ActArchiveFileIllustration/act_archive_file_illust_hub";
    public const string ACT_ARCHIVE_RES_HOLDER_PATH = "Arts/UI/ActArchiveSkin/[UC]{0}/{0}_res_holder";
    public const string ACT_ARCHIVE_TITLE_ICON_HUB_PATH = "Arts/UI/ActArchiveItemTitleIcon/icon_hub";
    public const string ACT_ARCHIVE_ACTIVITY_ENRTY_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/archive_entry";
    public const string ACT_ARCHIVE_LANDMARK_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/landmark_panel";
    public const string ACT_ARCHIVE_LOG_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/log_panel";
    public const string ACT_ARCHIVE_MUSIC_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/music_panel";
    public const string ACT_ARCHIVE_PIC_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/pic_panel";
    public const string ACT_ARCHIVE_CHAT_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Chat/archive_chat";
    public const string ACT_ARCHIVE_TRAP_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Trap/trap_panel";
    public const string ACT_ARCHIVE_CAPSULE_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Capsule/capsule_panel";
    public const string ACT_ARCHIVE_RELIC_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Relic/relic_panel";
    public const string ACT_ARCHIVE_ENDBOOK_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Endbook/endbook_panel";
    public const string ACT_ARCHIVE_RECORD_TEXT_PATH = "GameData/Story/Obt/Rogue/{0}/MonthRecord/{1}";
    public const string ACT_ARCHIVE_ENDBOOK_BLUR_HUB_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Arts/DynLoad/EndBook/EndBookBlurBg/endbook_blurbg_hub";
    public const string ACT_ARCHIVE_ENDBOOK_CARD_HUB_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Arts/DynLoad/EndBook/EndBookCard/endbook_card_hub";
    public const string ACT_ARCHIVE_ENDBOOK_CARD_TITLE_HUB_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Arts/DynLoad/EndBook/EndBookCardTitle/endbook_card_title_hub";
    public const string ACT_ARCHIVE_ENDBOOK_TEXT_PATH = "GameData/Story/Obt/Rogue/{0}/Endbook/{1}";
    public const string ACT_ARCHIVE_BUFF_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Buff/buff_panel";
    public const string ACT_ARCHIVE_STORY_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/story_panel";
    public const string ACT_ARCHIVE_TOTEM_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Totem/totem_panel";
    public const string ACT_ARCHIVE_CHAOS_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Chaos/chaos_panel";
    public const string ACT_ARCHIVE_CHALLENGE_BOOK_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/ChallengeBook/challenge_book_panel";
    public const string ACT_ARCHIVE_ACHIEVEMENT_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/achievement_panel";
    public const string ACT_ARCHIVE_QUEST_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/quest_panel";
    public const string ACT_ARCHIVE_QUEST_ZONE_BKG_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Arts/Quest/Zone/{1}";
    public const string ACT_ARCHIVE_QUEST_AVG_SELECT_DIALOG_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Quest/quest_avg_select_dialog";
    public const string ACT_ARCHIVE_FRAGMENT_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/fragment_panel";
    public const string ACT_ARCHIVE_DISASTER_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Disaster/archive_disaster";
    public const string ACT_ARCHIVE_DISASTER_ICON_HUB_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Arts/DynLoad/DisasterIcon/disaster_icon_hub";
    public const string ACT_ARCHIVE_WRATH_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Wrath/archive_wrath";
    public const string ACT_ARCHIVE_WRATH_SMALL_ICON_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Arts/DynLoad/Wrath/IconSmall/wrath_small_hub";
    public const string ACT_ARCHIVE_WRATH_LARGE_ICON_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Arts/DynLoad/Wrath/IconLarge/wrath_large_hub";
    public const string ACT_ARCHIVE_WRATH_TITLE_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Arts/DynLoad/Wrath/Title/title_hub";
    public const string ACT_ARCHIVE_COPPER_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Copper/archive_copper";
    public const string ACT_ARCHIVE_COPPER_TITLE_HUB_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Arts/DynLoad/Copper/GroupTitle/group_title_hub";
    public const string ACT_ARCHIVE_SCRAP_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Scrap/archive_scrap";
    public const string ACT_ARCHIVE_WEATHER_PATH = "UI/ArchiveDynamicComponent/[UC]archive_{0}/Weather/archive_weather";
    public const string DEEP_SEA_RP_PIC_HUB_PATH = "Arts/UI/DeepSea/NormalPic/normal_pic_hub";
    public const string DEEP_SEA_RP_SPECIAL_PIC_HUB_PATH = "Arts/UI/DeepSea/SpecialPic/special_pic_hub";
    public const string ZONE_RECORD_TEXT_PATH = "GameData/Story/{0}";
    public const string ZONE_RECORD_PIC_PATH = "Arts/UI/Stage/NoteSprite/note_sprite";
    public const string ZONE_RECORD_REWARD_BUFF_PATH = "UI/[UC]Stage/Prefabs/Record/zone_record_reward_buff_dialog";
    public const string ZONE_RECORD_REWARDS_ALL_CLAIM_BG_ATLAS_PATH = "UI/[UC]Stage/Arts/Record/RecordRewards/AllClaimBg/all_claim_bg_atlas";
    public const string ZONE_RECORD_MISSION_PATH = "UI/[UC]Stage/Prefabs/zone_record_mission_dialog";
    public const string ZONE_RECORD_MISSION_NOTIFY_PATH = "UI/[UC]Stage/Prefabs/zone_record_mission_notify";
    public const string ZONE_RECORD_MISSION_NOTIFY_ATLAS_PATH = "UI/[UC]Stage/Arts/Record/RecordMissionNotify/mission_notify_atlas";
    public const string MISSION_ARCHIVE_BKG_SPRITE_HUB_PATH = "UI/MissionArchive/[UC]{0}/SpriteHubs/Bkg/bkg_hub";
    public const string MISSION_ARCHIVE_LCT_SPRITE_HUB_PATH = "UI/MissionArchive/[UC]{0}/SpriteHubs/Lct/lct_hub";
    public const string MISSION_ARCHIVE_CONTROLLER_PATH = "UI/MissionArchive/[UC]{0}/{0}_controller";
    public const string STAGE_ADDITIONAL_PANEL_PATH = "UI/[UC]Stage/Prefabs/AdditionalPanels/{0}/{0}_additional_panal";
    public const string ACT4FUN_COMMENT_USER_ICON_HUB_PATH = "Activity/[UC]ActFun/Arts/Act4funCommentIcon/act4fun_comment_icon_hub";
    public const string ACT4FUN_EMOJI_HUB_PATH = "Activity/[UC]ActFun/Arts/Act4funEmoji/act4fun_emoji_hub";
    public const string ACT4FUN_PHOTO_HUB_PATH = "Activity/[UC]ActFun/Arts/Act4funPhoto/act4fun_photo_hub";
    public const string ACT5FUN_USER_ICON_HUB_PATH = "Activity/[UC]ActFun/Arts/Act5funUserHeadIcon/act5fun_head_icon_hub";
    public const string ACT6FUN_CHAR_BIG_PIC_HUB_PATH = "Activity/[UC]ActFun/Arts/Act6funCharBigPic/act6fun_char_big_pic_hub";
    public const string ACT6FUN_CHAR_PREVIEW_SMALL_PIC_HUB_PATH = "Activity/[UC]ActFun/Arts/Act6funCharPreviewPic/act6fun_char_preview_small_pic_hub";
    public const string ACT7FUN_CHAR_SPINE_PATH = "Activity/[UC]ActFun/Arts/Act7funCharSpine/spine_{0}";
    public const string ACT7FUN_NEWS_CHAR_ICON_HUB_PATH = "Activity/[UC]ActFun/Arts/Act7funNewsCharIcon/act7fun_news_char_icon_hub";
    public const string ACT_BLESS_ONLY_REMAKE_HORIZONTAL_PREFAB = "UI/Activity/{0}/remake_{0}_horizontal_item_controller";
    public const string ACT_BLESS_ONLY_REMAKE_VERTICAL_PREFAB = "UI/Activity/{0}/remake_{0}_vertical_item_controller";
    public const string ACT_BLESS_ONLY_REMAKE_BLESS_COLLECTION_PREFAB = "UI/Activity/{0}/remake_{0}_panel_bless_collection";
    public const string ZONE_MAP_PATH = "UI/ZoneMaps";
    public const string ZONE_RECORD_CONTROLLER_PATH = "UI/ZoneRecords/{0}/{0}_zone_record_controller";
    public const string ZONE_RECORD_STAGE_ENTRY_BTN_PATH = "UI/ZoneRecords/{0}/{0}_stage_zone_record_btn_view";
    public const string ZONE_RECORD_TOUGH_PIC_PATH = "UI/ZoneRecords/{0}/ToughNote/{1}";
    public const string HIDDEN_STAGE_DECODE_VIEW_PATH = "Activity/[UC]{0}/Prefabs/{0}_hidden_stage_decode_view";
    public const string HIDDEN_STAGE_DECODE_VIEW_RETRO_PATH = "UI/[UC]HiddenStage/Retro/retro_hidden_stage_decode_view";
    public const string ACT_CART_BATTLE_FINISH_PATH = "UI/[UC]Cars/BattleFinish/car_competition_battle_finish_view";
    public const string BOSS_RUSH_BATTLE_FINISH_PATH = "UI/[UC]BossRush/BattleFinish/boss_rush_battle_finish_view";
    public const string CAR_VOTE_NPC_AVARTAR_PATH = "UI/[UC]Cars/NpcAvatar/atlas";
    public const string BOSS_RUSH_MAP_PREVIEW_HUB_PATH = "Activity/[UC]{0}/Arts/MapPreviews/map_preview_hub";
    public const string BOSS_RUSH_STAGE_PREVIEW_HUB_PATH = "Activity/[UC]{0}/Arts/StageMapPreviews/stage_map_preview_hub";
    public const string AUTO_CHESS_STAGE_MAP_PREVIEW_PATH = "Activity/[UC]{0}/Arts/StageMapPreviews/{1}";
    public const string BOSS_RUSH_TEAM_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/TeamIcon/team_icon_hub";
    public const string BOSS_RUSH_TEAM_BUFF_HUB_PATH = "Activity/[UC]{0}/Arts/TeamBuff/team_buff_hub";
    public const string BOSS_RUSH_REWARD_IMAGE_PATH = "Activity/[UC]{0}/Arts/Rewards/reward";
    public const string BOSS_RUSH_RELIC_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/RelicIcon/relic_icon_hub";
    public const string CHECKIN_DYN_HUB_PATH = "Activity/[UC]{0}/Arts/DynHub/sprite_hub";
    public const string CHECKIN_REDPACK_HUB_PATH = "Activity/[UC]{0}/Arts/hubs/hub";
    public const string SIRACUSA_MAP_CHAT_AVATAR_HUB_PATH = "Arts/UI/SiracusaMap/ChatAvatar/siracusa_chat_avatar_hub";
    public const string SIRACUSA_MAP_COMMENT_TITLE_HUB_PATH = "Arts/UI/SiracusaMap/CommentTitle/comment_title_hub";
    public const string SIRACUSA_CHAR_CARD_ITEM_HUB_PATH = "Arts/UI/SiracusaMap/CharCardItem/char_card_item_hub";
    public const string SIRACUSA_CHAR_CARD_HUB_PATH = "Arts/UI/SiracusaMap/CharCard/siracusa_char_card_hub";
    public const string SIRACUSA_CHAR_CARD_UNLOCK_DIALOG_PATH = "UI/[UC]SiracusaMap/Dialog/siracusa_char_card_unlock_dialog";
    public const string SIRACUSA_MAP_AREA_UNLOCK_DIALOG_PATH = "UI/[UC]SiracusaMap/Dialog/siracusa_area_unlock_dialog";
    public const string SIRACUSA_CHAR_ITALY_NAME_HUB_PATH = "Arts/UI/SiracusaMap/CharItalyNames/siracusa_char_italy_name_hub";
    public const string SIRACUSA_OPERA_FRAME_HUB_PATH = "Arts/UI/SiracusaMap/OperaFrame/siracusa_opera_back_hub";
    public const string SIRACUSA_MAP_AREA_POINT_ICON_HUB_PATH = "Arts/UI/SiracusaMap/AreaPointIcon/siracusa_area_point_icon_hub";
    public const string ACTIVITY_MELDING_HUB_PATH = "Activity/[UC]{0}/Arts/MeldingItem/melding_pic_hub";
    public const string ACTIVITY_MISSION_HUB_PATH = "Activity/[UC]{0}/Arts/Mission/mission_pic_hub";
    public const string ACTIVITY_HUNT_WIKI_HUB_PATH = "Activity/[UC]{0}/Arts/HuntWiki/hunt_wiki_pic_hub";
    public const string ACTIVITY_MEAL_HUB_PATH = "Activity/[UC]{0}/Arts/Eat/meal_pic_hub";
    public const string ACTIVITY_TOOL_HUB_PATH = "Activity/[UC]{0}/Arts/Tool/tool_pic_hub";
    public const string ACTIVITY_MELDING_RARE_HUB = "Activity/[UC]{0}/Arts/Melding/Rare/melding_rare_hub";
    public const string ACTIVITY_MULTI_BATTLE_TIMES_SELECT_DIALOG = "Activity/[UC]{0}/Prefabs/multiple_battle_times_dialog";
    public const string RHINE_COLLECTION_ICON_PATH = "Arts/UI/Rhine/Collection/collection_icon_hub";
    public const string GACHA_CLASSIC_PACK_PATH = "Arts/UI/[UC]ClassicGachaPool";
    public const string GACHA_POOL_CLASSIC_PATH = "Arts/UI/[UC]ClassicGachaPool/CLASSIC_NORM";
    public const string GACHA_CLASSIC_RULE_PIC_PATH = "Arts/UI/[UC]ClassicGachaPool/ImageTypePart/image_type_classic_SHD_rule";
    public const string GACHA_POOL_SPECIAL_PATH = "UI/[UC]SpecialGachaPool/SPECIAL_GACHA";
    public const string GACHA_POOL_RETURN_PATH = "UI/[UC]SpecialGachaPool/RETURN_GACHA";
    public const string GACHA_SPECIAL_MAIN_IMAGE_HUB_PATH = "Arts/UI/[UC]SpecialGachaPool/special_main_img_hub";
    public const string GACHA_POOL_SPECIAL_CHAR_LIST_DIALOG_PATH = "UI/[UC]SpecialGachaPool/Dialogs/special_gacha_char_list_dialog";
    public const string GACHA_POOL_SPECIAL_INTRO_DIALOG_PATH = "UI/[UC]SpecialGachaPool/Dialogs/special_gacha_intro_dialog";
    public const string RHINE_RESEARCH_PROGRESS_HUB_PATH = "Arts/UI/Rhine/ResearchProgress/progress_icon_hub";
    public const string RHINE_RESEARCH_AREA_BACK_PATH = "UI/[UC]Rhine/Research/Area/{0}";
    public const string RHINE_ARCH_AREA_ENG_HUB_PATH = "Arts/UI/Rhine/ArchEntryAreaEng/arch_entry_area_eng_hub";
    public const string GACHA_CLASSIC_CHAR_SELECT_DIALOG_PATH = "Arts/UI/[UC]ClassicGachaPool/FesClassic/Dialog/recruit_char_select_dialog";
    public const string GACHA_CLASSIC_FES_INIT_VIEW_PATH = "Arts/UI/[UC]ClassicGachaPool/FesClassic/classic_fes_init_view";
    public const string GACHA_CLASSIC_FES_UP_TITLE_PATH = "Arts/UI/[UC]ClassicGachaPool/FesClassic/classic_fes_up_title";
    public const string GACHA_CLASSIC_CHAR_SELECT_RULE_DIALOG_PATH = "Arts/UI/[UC]ClassicGachaPool/FesClassic/Dialog/recruit_char_select_rule_dialog";
    public const string COMMON_CHOOSE_CHAR_DIALOG_PATH = "UI/[UC]ChooseChar/Dialog/dialog_choose_char";
    public const string COMMON_PORTRAIT_CHOOSE_CHAR_DIALOG_PATH = "UI/[UC]ChooseChar/PortraitChooseChar/portrait_choose_char_dialog";
    public const string COMMON_SINGLE_CHOOSE_CHAR_GROUP_PATH = "UI/[UC]ChooseChar/common_single_choose_char_group";
    public const string COMMON_CHOOSE_CHAR_ROW_COMP_PATH = "UI/[UC]ChooseChar/common_choose_char_row_comp";
    public const string COMMON_INVITE_DIALOG_PATH = "UI/[UC]CommonInviteDialog/common_invite_dialog_view";
    public const string COMMON_CHAR_SELECT_MAIN_VIEW = "UI/[Pack]CommonCharSelect/common_char_select_main_view";
    public const string COMMON_CHAR_SELECT_DEFAULT_RES_HOLDER_PATH = "UI/[Pack]CommonCharSelect/common_char_select_default_res_holder";
    public const string COMMON_CHAR_SELECT_DEFAULT_DETAIL_ATTR_VIEW = "UI/[Pack]CommonCharSelect/common_char_select_default_detail_attr_view";
    public const string RETURN_MISSION_BKG_HUB_PATH = "Arts/UI/[UC]Return/MissionBkg/return_mission_bkg_hub";
    public const string RETURN_ALL_OPEN_BKG_HUB_PATH = "Arts/UI/[UC]Return/SpecialOpenBkg/return_special_open_bkg_hub";
    public const string RETURN_ALL_OPEN_ICON_HUB_PATH = "Arts/UI/[UC]Return/SpecialOpenIcon/return_special_open_icon_hub";
    public const string RETURN_ALL_OPEN_ENTRY_HUB_PATH = "Arts/UI/[UC]Return/SpecialOpenEntryIcon/return_special_open_entry_hub";
    public const string RETURN_NEWS_ITEM_IMG_HUB_PATH = "Arts/UI/[UC]Return/News/ItemImage/return_news_item_image_hub";
    public const string RETURN_NEWS_TYPE_ICON_HUB_PATH = "Arts/UI/[UC]Return/News/TypeIcon/return_news_type_icon_hub";
    public const string RETURN_NEWS_MAIN_BKG_HUB_PATH = "Arts/UI/[UC]Return/News/MainBkg/return_news_main_bkg_hub";
    public const string RETURN_NEWS_MAIN_TITLE_HUB_PATH = "Arts/UI/[UC]Return/News/MainTitle/return_news_main_title_hub";
    public const string RETURN_GIFT_PACKAGE_PIC_HUB_PATH = "Arts/UI/[UC]Return/GiftPackagePic/gift_package_pic_hub";
    public const string ACT_CHECKIN_VIDEO_DYN_IMAGE_VIEW_PATH_FORMAT = "Activity/[UC]{0}/Prefabs/panel_dyn_image_view_{1}";
    public const string ACT_CHECKIN_VIDEO_IMAGE_HUB_PATH_FORMAT = "Activity/[UC]{0}/Arts/{0}_dyn_img";
    public const string ACT_CHECKIN_VIDEO_SHARE_REMAKE_PREFAB_PATH_FORMAT = "Activity/[UC]{0}/remake_{0}_share_controller";
    public const string ACT_REWARD_ONLY_IMAGE_HUB_PATH_FORMAT = "Activity/[UC]{0}/Arts/reward_only_hub";
    public const string ACT_TEAM_QUEST_SHARE_REMAKE_PREFAB_PATH_FORMAT = "UI/Activity/TeamQuest/Remake/remake_share_controller";
    public const string ACT_TEAM_QUEST_SHARE_ICON_PATH_FORMAT = "UI/Activity/TeamQuest/Texture/{0}";
    public const string ACT42D0_AREA_UNLOCK_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/act42d0_unlock_area_dialog";
    public const string ACT42D0_DISPLAY_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/DisplayIcons/display_icon_hub";
    public const string ACT42D0_EFFECT_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/EffectIcons/effect_icon_hub";
    public const string ACT42D0_RATING_FLAT_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/RatingFlatIcons/rating_flat_icon_hub";
    public const string TUNING_PRODUCT_FORM_SEGMENT_HUB_PATH = "UI/[UC]Tuning/Arts/ProductFormSegment/tuning_product_form_segment_hub";
    public const string TUNING_CHAT_RESULT_UNLOCK_PATH = "UI/[UC]Tuning/tuning_chat_result_dialog";
    public const string TUNING_INVEST_HUB_PATH = "UI/[UC]Tuning/Arts/InvestCharacter/tuning_invest_char_hub";
    public const string TUNING_PRODUCT_COMMON_PIC_HUB_PATH = "UI/[UC]Tuning/Arts/ProductCommon/tuning_common_pic_hub";
    public const string TUNING_NOTIFY_PATH = "UI/[UC]Tuning/tuning_notify_view";
    public const string CRISIS_V2_STAGE_LOGO_HUB_PATH = "Arts/UI/[UC]CrisisV2/StageLogo/logo_hub";
    public const string CRISIS_V2_RUNE_ICON_HUB_PATH = "Arts/UI/[UC]CrisisV2/RuneIcon/rune_icon_hub";
    public const string CRISIS_V2_SEASON_ENTRY_RES_PATH = "CrisisV2Seasons/[UC]{0}/entry_res_holder";
    public const string CRISIS_V2_MAP_AREA_BG_HUB_PATH = "Arts/UI/[UC]CrisisV2/MapAreaBg/map_area_bg_hub";
    public const string CRISIS_V2_SEASON_ATLAS_PATH = "CrisisV2Seasons/[UC]{0}/season_atlas_res_holder";
    public const string CRISIS_V2_LONG_TERM_HUB_PATH = "CrisisV2LongTerm/[UC]{0}/long_term_res_holder";
    public const string CRISIS_V2_RANK_ICON_HUB_PATH = "Arts/UI/[UC]CrisisV2/RankIcon/rank_icon_hub";
    public const string CRISIS_V2_BATTLE_FINISH_PATH = "UI/[UC]CrisisV2/BattleFinish/crisis_v2_battle_finish_view";
    public const string CRISIS_V2_SHOP_BACK_HUB_PATH = "Arts/UI/[UC]CrisisV2/ShopBack/pic_hub";
    public const string CRISIS_V2_SHOP_SEASON_BACK_HUB_PATH = "Arts/UI/[UC]CrisisV2/ShopSeasonBack/shop_season_back_pic_hub";
    public const string ACTMULTIV3_SEASON_COLLECTOR_PATH = "Activity/[UC]{0}/Prefabs/season_res_collector";
    public const string ACTMULTIV3_SEASON_MANUAL_PHOTO_BG_HUB_PATH = "Activity/[UC]{0}/Arts/ManualPhotoBg/ManualPhotoBgHub";
    public const string ACTMULTIV3_CHAR_RAIRY_ICON_HUB_PATH = "Arts/UI/[UC]MultiV3/CharRarity/char_rarity_hub";
    public const string ACTMULTIV3_MAP_MODE_ICON_HUB_PATH = "Arts/UI/[UC]MultiV3/MapMode/map_mode_icon_hub";
    public const string ACTMULTIV3_MATCH_POS_ICON_HUB_PATH = "Arts/UI/[UC]MultiV3/MatchPos/match_pos_icon_hub";
    public const string ACTMULTIV3_EFFECT_ICON_HUB_PATH = "Arts/UI/[UC]MultiV3/EffectIcon/effect_icon_hub";
    public const string ACTMULTIV3_NOTIFY_VIEW_PATH = "Activity/[UC]MultiV3/DynLoad/act_multi_v3_notify_view";
    public const string ACT_MULTI_V3_BATTLE_FINISH_PATH = "Activity/[UC]MultiV3/DynLoad/act_multi_v3_battle_finish_view";
    public const string ACTMULTIV3_STAGE_DETAIL_DIALOG_PATH = "Activity/[UC]MultiV3/Dialog/stage_detail_dialog";
    public const string ACTMULTIV3_SQUAD_EFFECT_INFO_DIALOG_PATH = "Activity/[UC]MultiV3/Dialog/squad_effect_info_dialog";
    public const string ACTMULTIV3_STAGE_SMALL_PREVIEWS_HUB_PATH = "Activity/[UC]MultiV3/StageIcons/stage_icon_pack";
    public const string ACTMULTIV3_STAGE_LIST_INFO_DIALOG_PREFAB_PATH = "Activity/[UC]MultiV3/Dialog/stage_list_info_dialog";
    public const string ACTMULTIV3_STAGE_LIST_REWARD_DIALOG_PREFAB_PATH = "Activity/[UC]MultiV3/Dialog/stage_list_reward_dialog";
    public const string ACTMULTIV3_CONFIRM_DIALOG_PATH = "Activity/[UC]MultiV3/Dialog/confirm_dialog";
    public const string ACTMULTIV3_CONFIRM_DIALOG_IN_PAGE_PATH = "Activity/[UC]MultiV3/Dialog/confirm_dialog_in_page";
    public const string ACTMULTIV3_ENTRY_BOTTOM_BAR_PREFAB_PATH = "Activity/[UC]MultiV3/Common/bottom_bar_prefab";
    public const string ACTMULTIV3_STAGE_BIG_PREVIEW_HUB_PATH = "Activity/[UC]MultiV3/StageBigPreview/stage_big_preview_hub";
    public const string ACTMULTIV3_INVITE_DIALOG_PATH = "Activity/[UC]MultiV3/Dialog/invite_dialog";
    public const string RECAL_RUNE_RUNE_ICON_HUB_PATH = "Arts/UI/RecalRune/RuneIcons/rune_icon_hub";
    public const string RECAL_RUNE_CAMP_LOGO_HUB_PATH = "Arts/UI/RecalRune/CampLogos/camp_logo_hub";
    public const string RECAL_RUNE_SEASON_PIC_HUB_PATH = "Arts/UI/RecalRune/SeasonPics/season_pic_hub";
    public const string RECAL_RUNE_BATTLE_FINISH_PATH = "UI/[UC]RecalRune/BattleFinish/recal_rune_battle_finish_view";
    public const string RECAL_RUNE_STAGE_ENTRY_PATH = "UI/[UC]RecalRune/recal_rune_stage_entry";
    public const string AUTO_CHESS_CONFIRM_DIALOG_IN_PAGE_PATH = "UI/AutoChess/[UC]AutoChessCommon/Dialog/auto_chess_confirm_dialog_in_page";
    public const string AUTO_CHESS_COMMON_RECONNECT_MASK_PATH = "UI/AutoChess/[UC]AutoChessCommon/auto_chess_reconnect_mask";
    public const string AUTO_CHESS_GARRISON_TYPE_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessCommon/Arts/GarrisonTypeIcon/garrison_type_icon_hub";
    public const string AUTO_CHESS_NOTIFY_TOAST_PATH = "UI/AutoChess/[UC]AutoChessCommon/auto_chess_notify_taost";
    public const string AUTO_CHESS_PREPARE_BKG_PATH = "UI/AutoChess/[UC]AutoChessOuter/Common/prefab_auto_chess_prepare_page_bkg";
    public const string AUTO_CHESS_BOND_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessCommon/Arts/BondIcon/bond_icon_hub";
    public const string AUTO_CHESS_BUFF_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessBattle/Arts/BuffIcon/buff_icon_hub";
    public const string AUTO_CHESS_BOND_BOARD_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessBattle/Arts/BondBoardIcon/bond_board_icon_hub";
    public const string AUTO_CHESS_BOND_PHASE_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessBattle/Arts/BondPhaseIcon/bond_phase_icon_hub";
    public const string AUTO_CHESS_ENEMY_TYPE_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/EnemyTypeIcon/enemy_type_icon_hub";
    public const string AUTO_CHESS_CHAR_ELITE_SPRITE_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/CharEliteSprite/char_elite_sprite_hub";
    public const string AUTO_CHESS_CHAR_RARITY_SPRITE_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/CharRaritySprite/char_rarity_sprite_hub";
    public const string AUTO_CHESS_CHESS_LEVEL_SPRITE_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/ChessLevelSprite/chess_level_sprite_hub";
    public const string AUTO_CHESS_SHOP_LEVEL_SPRITE_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/ShopLevelSprite/shop_level_sprite_hub";
    public const string AUTO_CHESS_SHOP_ITEM_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessCommon/Arts/ShopItemIcon/shop_item_icon_hub";
    public const string AUTO_CHESS_COMMON_MISSION_VIEW_HOLDER_PATH = "UI/AutoChess/[UC]AutoChessCommon/Mission/autochess_common_custom_mission_view_holder";
    public const string AUTO_CHESS_COMMON_MISSION_RES_HOLDER_PATH = "UI/AutoChess/[UC]AutoChessCommon/Mission/autochess_common_custom_mission_res_holder";
    public const string AUTO_CHESS_DIY_CHOOSE_LEVEL_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/DiyChooseLevelSprite/diy_choose_level_sprite_hub";
    public const string AUTO_CHESS_VARIANT_SKIN_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/VariantSkin/List/autochess_variant_skin_hub";
    public const string AUTO_CHESS_VARIANT_SKIN_EFFECT_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/VariantSkin/EffectPreview/autochess_variant_skin_effect_icon_hub";
    public const string AUTO_CHESS_VARIANT_SKIN_AUDIO_BG_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/VariantSkin/Audio/autochess_variant_skin_audio_bg_hub";
    public const string AUTO_CHESS_STAGE_INFO_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessOuter/StageInfo/auto_chess_stage_info_dialog";
    public const string AUTO_CHESS_BAND_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessCommon/Arts/BandIcon/band_icon_hub";
    public const string AUTO_CHESS_MODE_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessCommon/Arts/ModeIcon/mode_icon_hub";
    public const string AUTO_CHESS_MEDAL_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/MedalIcon/medal_icon_hub";
    public const string AUTO_CHESS_PLAYER_TITLE_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessOuter/Arts/TitleIcon/title_icon_hub";
    public const string AUTO_CHESS_BAND_CHOOSE_SELF_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessOuter/BandChoose/auto_chess_band_choose_self_dialog";
    public const string AUTO_CHESS_BAND_DETAIL_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessCommon/Dialog/auto_chess_band_detail_dialog";
    public const string AUTO_CHESS_BATTLE_UI_GAME_START_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/game_start_dialog";
    public const string AUTO_CHESS_BATTLE_UI_ROUND_START_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/round_start_dialog";
    public const string AUTO_CHESS_BATTLE_UI_ROUND_RESULT_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/round_result_dialog";
    public const string AUTO_CHESS_BATTLE_UI_HELP_BATTLE_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/help_battle_dialog";
    public const string AUTO_CHESS_BATTLE_UI_SETTLE_ENDING_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/settle_ending_dialog";
    public const string AUTO_CHESS_BATTLE_UI_BOSS_PREPARE_WAITING_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/boss_prepare_waiting_dialog";
    public const string AUTO_CHESS_BATTLE_UI_SELF_DEAD_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/self_dead_dialog";
    public const string AUTO_CHESS_BATTLE_UI_HUD_BOND_DETAIL_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/HUD/Dialog/autochess_hud_bond_detail_dialog";
    public const string AUTO_CHESS_BATTLE_UI_HUD_PLAYER_INFO_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/HUD/Dialog/autochess_hud_player_info_dialog";
    public const string AUTO_CHESS_BATTLE_UI_HUD_BUFF_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/HUD/Dialog/autochess_hud_buff_dialog";
    public const string AUTO_CHESS_BATTLE_UI_HUD_SKILL_DETAIL_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/HUD/Dialog/autochess_hud_skill_detail_dialog";
    public const string AUTO_CHESS_BATTLE_UI_HUD_ENEMY_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/HUD/Dialog/autochess_hud_enemy_dialog";
    public const string AUTO_CHESS_ROOM_MATCHING_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessOuter/Matching/auto_chess_room_matching_dialog";
    public const string AUTO_CHESS_SOLO_MATCHING_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessOuter/Matching/auto_chess_solo_matching_dialog";
    public const string AUTO_CHESS_CANCEL_MATCHING_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessOuter/Matching/auto_chess_cancel_match_dialog";
    public const string AUTO_CHESS_PLAYER_SHOWCASE_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessOuter/PlayerShowcase/auto_chess_player_showcase_dialog";
    public const string AUTO_CHESS_BATTLE_UI_EQUIP_REPLACE_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/EquipReplace/equip_replace_dialog";
    public const string AUTO_CHESS_BATTLE_UI_MULTI_SLOT_EQUIP_REPLACE_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/EquipReplace/equip_multi_slot_replace_dialog";
    public const string AUTO_CHESS_BATTLE_UI_BATTLE_WAITING_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/battle_waiting_dialog";
    public const string AUTO_CHESS_BATTLE_UI_HIDDEN_BOSS_PREPARE_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/hidden_boss_prepare_dialog";
    public const string AUTO_CHESS_BATTLE_UI_SINGLE_BOSS_PREPARE_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/single_boss_prepare_dialog";
    public const string AUTO_CHESS_BATTLE_UI_MULTI_BOSS_PREPARE_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/Dialog/multi_boss_prepare_dialog";
    public const string AUTO_CHESS_BATTLE_UI_PLAYER_DETAIL_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessBattle/PlayerDetail/autochess_player_detail_dialog";
    public const string ACT_AUTO_CHESS_SEASON_LOGO_HUB_PATH = "Activity/[UC]{0}/Arts/SeasonLogo/season_logo_hub";
    public const string ACT_AUTO_CHESS_PERM_SHOP_LOGO_PATH = "Activity/[UC]{0}/Arts/SeasonShop/{1}";
    public const string ACT_AUTO_CHESS_ZONE_HOME_RES_HOLDER_PATH = "Activity/[UC]{0}/Arts/ZoneHome/zone_home_res_holder";
    public const string AUTO_CHESS_JOIN_ROOM_LOADING_DIALOG_PATH = "UI/AutoChess/[UC]AutoChessOuter/RoomSelect/auto_chess_join_in_loading_dialog";
    public const string AUTO_CHESS_MODE_SELECT_ICON_HUB_PATH = "UI/AutoChess/[UC]AutoChessCommon/Arts/ModeSelectIcon/auto_chess_mode_select_icon_hub";
    public const string AUTO_CHESS_MODE_INFO_TITLE_HUB_PATH = "UI/AutoChess/[UC]AutoChessBattle/Arts/ModeInfoTitle/mode_info_title_hub";
    public const string AUTO_CHESS_VARIANT_SKIN_DIR = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}";
    public const string AUTO_CHESS_VARIANT_SKIN_CONFIG_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/skin_config";
    public const string AUTO_CHESS_VARIANT_SKIN_EFFECT_PREVIEW_CONFIG_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/effect_preview_config";
    public const string AUTO_CHESS_VARIANT_SKIN_SECTION_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/{1}";
    public const string AUTO_CHESS_VARIANT_SKIN_SPECIAL_TRAP_DESC_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/Arts/EffectPreview/special_desc_trap";
    public const string AUTO_CHESS_VARIANT_SKIN_VOICE_PREVIEW_SPINE_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/Spines/{1}";
    public const string AUTO_CHESS_TEMPLATE_SHOP_TITLE_PATH = "Activity/[UC]{0}/Prefabs/TemplateShop/title_{1}";
    public const string AUTO_CHESS_TEMPLATE_PERMANENT_SHOP_TITLE_PATH = "UI/AutoChess/[UC]AutoChessTemplateShop/title_{0}";
    public const string AUTO_CHESS_TEMPLATE_SHOP_RES_HOLDER_PATH = "Activity/[UC]{0}/Prefabs/TemplateShop/templateshop_{1}";
    public const string AUTO_CHESS_TEMPLATE_PERMANENT_SHOP_RES_HOLDER_PATH = "UI/AutoChess/[UC]AutoChessTemplateShop/templateshop_{0}";
    public const string AUTO_CHESS_TEMPLATE_SHOP_PROGRESS_PATH = "Activity/[UC]{0}/Prefabs/TemplateShop/progress_{1}";
    public const string AUTO_CHESS_TEMPLATE_SHOP_GRAND_PIC_PATH = "Activity/[UC]{0}/Arts/GrandPrizePic/{1}";
    public const string AUTO_CHESS_STYLIZED_BOND_ICON_HUB_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/Arts/BondIcon/bond_icon_hub";
    public const string AUTO_CHESS_STYLIZED_BOND_ICON_VIEW_ITEM_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/Prefabs/BondIcon/bond_icon_view_item";
    public const string AUTO_CHESS_STYLIZED_CHESS_LEVEL_ICON_HUB_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/Arts/ChessLevelIcon/chess_level_icon_hub";
    public const string AUTO_CHESS_STYLIZED_CHESS_FRAME_HUB_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/Arts/ChessFrame/chess_frame_hub";
    public const string AUTO_CHESS_STYLIZED_SHOP_LEVEL_TEXT_HUB_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/Arts/Shop/LevelText/shop_level_text_hub";
    public const string AUTO_CHESS_STYLIZED_PLAYER_DETAIL_SHOP_LEVEL_HUB_PATH = "UI/AutoChess/AutoChessVariantSkin/[UC]{0}/Arts/PlayerDetailShopLevel/player_detail_shop_level_hub";
    public const string CARVING_MATERIAL_ICON_HUB_PATH = "UI/[UC]Carving/Arts/MaterialIcons/carving_material_icon_hub";
    public const string CARVING_DIALOGUE_DIALOG_PATH = "UI/[UC]Carving/CarvingDialogue/carving_dialogue_dialog";
    public const string CARVING_DIALOGUE_AVATAR_HUB_PATH = "UI/[UC]Carving/Arts/DIalogueCharAvatar/avatar_hub";
    public const string CARVING_HOME_CHALLENGE_TAB_PREFAB_FORMAT = "UI/[UC]Carving/CarvingHome/CarvingHomeEntryLesson/{0}";
    public const string CARVING_CONFIRM_DIALOG_PATH = "UI/[UC]Carving/CarvingConfirmDialog/carving_confirm_dialog";
    public const string CARVING_NOTIFY_PATH = "UI/[UC]Carving/carving_notify_view";
    public const string CARVING_HANDBOOK_DIALOG_PATH = "UI/[UC]Carving/CarvingMain/carving_handbook_dialog";
    public const string CARVING_HOME_ICON_HUB_PATH = "UI/[UC]Carving/Arts/CarvingHomeIcon/carving_home_icon_hub";
    public const string CARVING_SETTLE_DIALOG_PATH = "UI/[UC]Carving/CarvingSettle/carving_settle_dialog";
    public const string FIREWORK_PLATE_SLOT_ICON_HUB = "UI/Firework/[UC]FireworkCraft/Arts/PlateIcon/plate_icon_hub";
    public const string FIREWORK_CRAFT_ANIMAL_ICON_HUB = "UI/Firework/[UC]FireworkCraft/Arts/AnimalIcon/animal_icon_hub";
    public const string FIREWORK_PLATE_VIEW_PATH = "UI/Firework/[UC]FireworkCraft/pnl_plate";
    public const string FIREWORK_PLATE_SELECTION_VIEW_PATH = "UI/Firework/[UC]FireworkCraft/pnl_select";
    public const string FIREWORK_PLATE_LIST_VIEW_PATH = "UI/Firework/[UC]FireworkCraft/pnl_plate_list";
    public const string FIREWORK_FILLED_PLATE_LIST_VIEW_PATH = "UI/Firework/[UC]FireworkCraft/pnl_filled_list";
    public const string FIREWORK_PLATE_STYLE_PATH = "UI/Firework/[UC]FireworkCraft/Arts/PlateStyles/{0}";
    public const string FIREWORK_BG_PREFAB_PATH = "UI/Firework/[UC]FireworkCraft/DynLoadBg/{0}";
    public const string FIREWORK_PLATE_LIST_STYLE_PATH = "UI/Firework/[UC]FireworkCraft/Arts/PlateListStyles/{0}";
    public const string FIREWORK_ANIMAL_NOTIFY_PATH = "UI/Firework/[UC]FireworkCraft/firework_animal_notify_view";
    public const string FIREWORK_PLATE_NOTIFY_PATH = "UI/Firework/[UC]FireworkCraft/firework_plate_notify_view";
    public const string FIREWORK_CRAFT_PREVIEW_SPRITE = "UI/Firework/[UC]FireworkCraftPreview/CraftPreview/{0}";
    public const string VEC_BREAK_V2_SQUAD_BUFF_VIEW_PATH = "Activity/[UC]VecBreakV2/DynLoad/vec_break_v2_squad_buff_view";
    public const string VEC_BREAK_V2_SEASON_COLLECTOR_PATH = "Activity/[UC]{0}/Prefabs/season_res_collector";
    public const string VEC_BREAK_V2_SQUAD_BUFF_ICON_HUB_PATH = "Arts/UI/[UC]VecBreakV2/SquadBuff/squad_buff_icon_hub";
    public const string VEC_BREAK_V2_STAGE_ALPHA_ORDER_HUB_PATH = "Activity/[UC]VecBreakV2/DynLoad/StageAlphaOrder/alpha_order_hub";
    public const string VEC_BREAK_V2_STAGE_BOSS_DECO_HUB_PATH = "Arts/UI/[UC]VecBreakV2/StageBossDeco/boss_deco_hub";
    public const string VEC_BREAK_V2_ACHIV_ICON_HUB_PATH = "Arts/UI/[UC]VecBreakV2/Achievement/achv_icon_hub";
    public const string VEC_BREAK_V2_OFFENSE_STAGE_TOWER_NUMBER_HUB_PATH = "Activity/[UC]VecBreakV2/DynLoad/OffenseTowerNumber/offense_tower_number_hub";
    public const string VEC_BREAK_V2_OFFENSE_STAGE_TOWER_BOSS_ITEM_HUB_PATH = "Arts/UI/[UC]VecBreakV2/OffenseTowerBossItem/offense_tower_boss_item_hub";
    public const string VEC_BREAK_V2_OFFENSE_STAGE_TOWER_ITEM_DECO_PATH = "Activity/[UC]VecBreakV2/DynLoad/OffenseStages/{0}";
    public const string VEC_BREAK_V2_OFFENSE_BATTLE_FINISH_VIEW_PATH = "Activity/[UC]VecBreakV2/DynLoad/vec_break_v2_offense_battle_finish_view";
    public const string VEC_BREAK_V2_NOTIFY_TOAST_PATH = "Activity/[UC]VecBreakV2/DynLoad/vec_break_v2_notify_toast";
    public const string VEC_BREAK_V2_BOSS_ICON_HUB_PATH = "Arts/UI/[UC]VecBreakV2/BossIcon/boss_icon_hub";
    public const string VEC_BREAK_V2_OFFENSE_BOSS_ICON_HUB_PATH = "Arts/UI/[UC]VecBreakV2/OffenseBossIcon/offense_boss_icon_hub";
    public const string VEC_BREAK_V2_DEFENSE_BATTLE_FINISH_VIEW_PATH = "Activity/[UC]VecBreakV2/DynLoad/vec_break_v2_defense_battle_finish_view";
    public const string VEC_BREAK_V2_CHAR_SELECT_CARD_VIEW_PATH = "Activity/[UC]VecBreakV2/DynLoad/vec_break_char_select_card";
    public const string VEC_BREAK_V2_CHAR_SELECT_SHUFFLE_VIEW_PATH = "Activity/[UC]VecBreakV2/DynLoad/vec_break_v2_char_select_shuffle";
    public const string VEC_BREAK_V2_DEFENSE_SHARE_CONTROLLER_PATH = "Activity/[UC]VecBreakV2/DynLoad/vec_break_v2_defense_share_controller";
    public const string GUN_TASK_REWARD_DETAIL_DIALOG_PATH = "UI/[UC]GunTask/Dialog/reward_detail_dialog";
    public const string GUN_TASK_TOKEN_DETAIL_DIALOG_PATH = "UI/[UC]GunTask/Dialog/token_detail_dialog";
    public const string GUN_TASK_AVATAR_HUB = "UI/[UC]GunTask/Arts/Avatar/avatar_hub";
    public const string GUN_TASK_ITEM_ICON_HUB = "UI/[UC]GunTask/Arts/ItemIcon/item_hub";
    public const string GUN_TASK_NUM_ICON_HUB_PATH = "UI/[UC]GunTask/Arts/Num/num_hub";
    public const string GUN_TASK_GUN_SMALL_HUB_PATH = "UI/[UC]GunTask/Arts/GunSmall/hub";
    public const string GUN_TASK_TRUSTOR_AVATAR_LARGE_PATH = "UI/[UC]GunTask/Arts/AvatarLarge/avatar_hub";
    public const string GUN_TASK_CHAR_BG_HUB = "UI/[UC]GunTask/Arts/CharBg/char_bg_hub";
    public const string GUN_TASK_GUN_LARGE_HUB = "UI/[UC]GunTask/Arts/GunLarge/gun_hub";
    public const string ACT45SIDE_MAIL_HUB = "Activity/[UC]act45side/Arts/MailPic/act45side_mail_hub";
    public const string ACT45SIDE_CHAR_HUB = "Activity/[UC]act45side/Arts/CharPic/act45side_char_hub";
    public const string ACT45SIDE_DIALOG_PATH = "Activity/[UC]act45side/Prefabs/LivePage/Dialogs/{0}";
    public const string COMMON_TEMPLATE_TRAP_HUB = "Arts/UI/TemplateTrap/[UC]{0}/TrapIcon/template_trap_hub";
    public const string TEMPLATE_TRAP_TOAST_PREFAB = "Arts/UI/TemplateTrap/[UC]{0}/template_trap_toast";
    public const string RETRO_TEMPLATE_TRAP_VIEW_PREFAB = "UI/Retro/TemplateTrap/template_trap_view_{0}";
    public const string AUTOCHESS_BATTLE_UI_PLUGIN_PATH = "UI/AutoChess/[UC]AutoChessBattle/Battle/{0}_battle_ui_plugin";
    public const string AUTOCHESS_BATTLE_CAMERA_PLUGIN_PATH = "UI/AutoChess/[UC]AutoChessBattle/Battle/{0}_battle_camera_plugin";
    public const string ACT_ARCADE_ZONE_ENTRY_SPRITE_HUB_PATH = "Activity/[UC]ActArcadeV2/Arts/ZoneEntryImg/arcade_zone_entry_hub";
    public const string ACT_ARCADE_HOME_ZONE_ENTRY_SPRITE_HUB_PATH = "Activity/[UC]ActArcadeV2/Arts/HomeZoneEntryImg/home_zone_entry_hub";
    public const string ACT_ARCADE_RANK_SPRITE_HUB_PATH = "Activity/[UC]ActArcadeV2/Arts/RankImg/arcade_rank_hub";
    public const string ACT_ARCADE_ZONE_INFO_PREFAB_PATH = "Activity/[UC]ActArcadeV2/ZoneInfo/{0}";
    public const string ACT_ARCADE_TOP_MENU_PATH = "Activity/[UC]ActArcadeV2/btn_back";
    public const string ACT_ARCADE_STATUS_VIEW_PATH = "Activity/[UC]ActArcadeV2/StatusView/{0}";
    public const string ACT_ARCADE_BADGE_BOOK_COMMON_EFFECT_PATH = "Activity/[UC]ActArcadeV2/BadgeBook/ItemEffects/{0}";
    public const string ACT_ARCADE_BADGE_BOOK_ICON_HUB_PATH = "Activity/[UC]ActArcadeV2/Arts/BadgeBookIcons/badge_book_icon_hub";
    public const string ACT_ARCADE_BADGE_BOOK_DETAIL_DIALOG_PATH = "Activity/[UC]ActArcadeV2/BadgeBook/arcade_v2_badgebook_detail_dialog";
    public const string ACT_ARCADE_SELECT_STAGE_SCORE_INFO_DIALOG_PATH = "Activity/[UC]ActArcadeV2/StageSelect/arcade_v2_score_info_dialog";
    public const string ACT_ARCADE_BADGE_BOOK_SHARE_CONTROLLER_PATH = "Activity/[UC]ActArcadeV2/BadgeBook/arcade_v2_badgebook_share_remake";
    public const string ACT_ARCADE_BATTLE_FINISH_PATH = "Activity/[UC]ActArcadeV2/Settlement/settlement_view";
    public const string ACT_ARCADE_TOAST_PATH = "Activity/[UC]ActArcadeV2/arcade_toast";
    public const string ACT_ARCADE_GUIDE_BOOK_TRIGGER_PATH = "Activity/[UC]ActArcadeV2/GuideBookTrigger/{0}_guidebook_trigger";
    public const string ACT_ARCADE_MILESTONE_REWARD_PREFAB_PATH = "Activity/[UC]{0}/Prefabs/milestone_reward";
    public const string ACT_ARCADE_ENTRY_LOGO_PATH = "Activity/[UC]{0}/Prefabs/entry_logo";
    public const string ACT_ARCADE_ENTRY_ANIM_LOGO_HUB_PATH = "Activity/[UC]{0}/Arts/EntryAnimLogo/entry_anim_logo";
    public const string ACT_ARCADE_ULTIMATE_BADGE_BOOK_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/BadgeBookIcons/ultimate_badge_book_icon_hub";
    public const string ACT_ARCADE_BADGE_BOOK_ULTIMATE_EFFECT_PATH = "Activity/[UC]{0}/Prefabs/BadgeBook/ItemEffects/{1}";
    public const string ENEMY_DUEL_MILESTONE_REWARD_PREFAB_PATH = "Activity/[UC]{0}/Prefabs/milestone_reward";
    public const string ENEMY_DUEL_ENTRY_BACK_PREFAB_PATH = "Activity/[UC]{0}/Prefabs/entry_back_holder";
    public const string ENEMY_DUEL_ENTRY_FRONT_PREFAB_PATH = "Activity/[UC]{0}/Prefabs/entry_front_holder";
    public const string ENEMY_DUEL_ENTRY_SPINE_PREFAB_PATH = "Activity/[UC]{0}/Prefabs/entry_spine_holder";
    public const string ENEMY_DUEL_ENTRY_VIDEO_PREFAB_PATH = "Activity/[UC]{0}/Prefabs/entry_video_view";
    public const string ENEMY_DUEL_DAILY_DIALOG_PATH = "UI/EnemyDuel/[UC]EnemyDuelOuter/Dialog/enemy_duel_daily_dialog";
    public const string ENEMY_DUEL_REWARD_DIALOG_PATH = "UI/EnemyDuel/[UC]EnemyDuelOuter/Dialog/enemy_duel_reward_dialog";
    public const string ENEMY_DUEL_ENTER_ROOM_DIALOG_PATH = "UI/EnemyDuel/[UC]EnemyDuelOuter/Dialog/enemy_duel_search_dialog";
    public const string ENEMY_DUEL_MODE_BANNER_HUB_PATH = "Activity/[UC]{0}/Arts/ModeBanner/mode_banner_hub";
    public const string ENEMY_DUEL_MODE_BANNER_PREVIEW_HUB_PATH = "Activity/[UC]{0}/Arts/ModeBannerPreview/mode_banner_preview_hub";
    public const string ENEMY_DUEL_NOTIFY_VIEW_PREFAB_PATH = "UI/EnemyDuel/[UC]EnemyDuelOuter/enemy_duel_notify_view";
    public const string ENEMY_DUEL_NOTIFY_BG = "UI/EnemyDuel/[UC]EnemyDuelOuter/Arts/Notify/toast";
    public const string ENEMY_DUEL_SETTLEMENT_IMG_PATH = "Activity/[UC]{0}/Arts/SettlementImg/settlement_hub";
    public const string ENEMY_DUEL_NPC_AVATAR_PATH = "Activity/[UC]{0}/Arts/NpcAvatars/hub";
    public const string ENEMY_DUEL_MODE_AVATAR_HUB_PATH = "Activity/[UC]{0}/Arts/ModeAvatar/mode_avatar_hub";
    public const string ENEMY_DUEL_JUDGE_DIALOG_PATH = "UI/EnemyDuel/[UC]EnemyDuelOuter/Dialog/enemy_duel_common_judge_dialog";
    public const string ENEMY_DUEL_OK_DIALOG_PATH = "UI/EnemyDuel/[UC]EnemyDuelOuter/Dialog/enemy_duel_common_ok_dialog";
    public const string ENEMY_DUEL_BATTLE_FINISH_PATH = "UI/EnemyDuel/[UC]EnemyDuelOuter/BattleFinish/enemy_duel_battle_finish_view";
    public const string ENEMY_DUEL_BATTLE_FINISH_WAIT_DIALOG_PATH = "UI/EnemyDuel/[UC]EnemyDuelBattle/Dialog/enemy_duel_finish_wait_dialog";
    public const string ENEMY_DUEL_BATTLE_GIVE_UP_DIALOG_PATH = "UI/EnemyDuel/[UC]EnemyDuelBattle/Dialog/enemy_duel_give_up_dialog";
    public const string ENEMY_DUEL_BATTLE_STAFF_INFO_PREFAB_PATH = "UI/EnemyDuel/[UC]EnemyDuelBattle/StaffInfo/{0}";
    public const string ENEMY_DUEL_PREPARE_SHOW_ENTRANCE_DIALOG_PATH = "UI/EnemyDuel/[UC]EnemyDuelOuter/Dialog/enemy_duel_entrance_show_dialog";
    public const string ACT1VHALFIDLE_BATTLE_FINISH_RECOVER_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/BattleFinish/act1vhalfidle_battle_finish_recover_dlg";
    public const string ACT1VHALFIDLE_STAGE_INCOME_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/IdleIncome/idle_income_stage_dialog";
    public const string ACT1VHALFIDLE_STAGE_INFO_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/ZoneMap/act1vhalfidle_stage_info_dialog";
    public const string ACT1VHALFIDLE_ITEM_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/items/item_hub";
    public const string ACT1VHALFIDLE_BATTLE_ITEM_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/BattleItems/battle_item_hub";
    public const string ACT1VHALFIDLE_EQUIP_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/Equips/EquipIcon/equip_hub";
    public const string ACT1VHALFIDLE_EQUIP_RANK_HUB_PATH = "Activity/[UC]{0}/Arts/Equips/EquipRank/equip_rank_hub";
    public const string ACT1VHALFIDLE_RECRUIT_PACKAGE_GACHA_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Recruit/package_gacha_dialog";
    public const string ACT1VHALFIDLE_RECRUIT_NEWBEE_GACHA_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Recruit/newbee_gacha_dialog";
    public const string ACT1VHALFIDLE_RECRUIT_NORMAL_GACHA_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Recruit/normal_gacha_dialog";
    public const string ACT1VHALFIDLE_RECRUIT_DIRECT_GACHA_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Recruit/direct_gacha_dialog";
    public const string ACT1VHALFIDLE_RECRUIT_GACHA_POOL_ICON_PATH = "Activity/[UC]{0}/Arts/recruit/gacha_pool_icon_hub";
    public const string ACT1VHALFIDLE_RECRUIT_RESULT_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Recruit/result_dialog";
    public const string ACT1VHALFIDLE_DIRECT_GACHA_SELECT_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Recruit/direct_gacha_select_dialog";
    public const string ACT1VHALFIDLE_STUFF_DEPOT_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Depot/act1vhalfidle_stuff_depot_dialog";
    public const string ACT1VHALFIDLE_STUFF_DEPOT_ITEM_DETAIL_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Depot/act1vhalfidle_stuff_depot_item_detail_dialog";
    public const string ACT1VHALFIDLE_PLOT_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/Icon/Plot/plot_hub";
    public const string ACT1VHALFIDLE_CHAR_DEPOT_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Depot/act1VHalfIdle_char_depot_dialog";
    public const string ACT1VHALFIDLE_PLOT_DEPOT_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Depot/act1vhalfidle_plot_depot_dialog";
    public const string ACT1VHALFIDLE_PLOT_DEPOT_DETAIL_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Depot/act1vhalfidle_plot_depot_detail_dialog";
    public const string ACT1VHALFIDLE_PROFESSION_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/Icon/ProfessionLarge/hub";
    public const string ACT1VHALFIDLE_ZONE_MAP_HARD_STAGE_ITEM_PATH = "Activity/[UC]{0}/Prefabs/ZoneMap/act1vhalfidle_zone_hard_item";
    public const string ACT1VHALFIDLE_ZONE_MAP_NORMAL_STAGE_ITEM_PATH = "Activity/[UC]{0}/Prefabs/ZoneMap/act1vhalfidle_zone_normal_item";
    public const string ACT1VHALFIDLE_RECRUIT_DETAIL_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Recruit/recruit_detail_dialog";
    public const string ACT1VHALFIDLE_DEPOT_BUFF_DETAIL_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/DepotBuff/depot_buff_detail";
    public const string ACT1VHALFIDLE_TEXT_TOAST_PATH = "Activity/[UC]{0}/Prefabs/Toast/act1vhalfidle_text_toast";
    public const string ACT1VHALFIDLE_ITEM_CARD_TEXT_TOAST_PATH = "Activity/[UC]{0}/Prefabs/Toast/act1vhalfidle_item_toast";
    public const string ACT1VHALFIDLE_LEVEL_TOAST_PATH = "Activity/[UC]{0}/Prefabs/Toast/act1vhalfidle_level_toast";
    public const string ACT1VHALFIDLE_ELITE_TOAST_PATH = "Activity/[UC]{0}/Prefabs/Toast/act1vhalfidle_elite_toast";
    public const string ACT1VHALFIDLE_TECH_TREE_NODE_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/Icon/TechTreeIcon/tech_tree_node_icon";
    public const string ACT1VHALFIDLE_TECH_TREE_DETAIL_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/Icon/TechTreeDetailIcon/tech_tree_detail_icon";
    public const string ACT1VHALFIDLE_HARVEST_INCOME_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/IdleIncome/idle_income_harvest_dialog";
    public const string ACT1VHALFIDLE_SQUAD_RESHOLDER_PATH = "Activity/[UC]{0}/Prefabs/ActSquad/squad_res_holder";
    public const string ACT1VHALFIDLE_CHAR_SELECT_RESHOLDER_PATH = "Activity/[UC]{0}/Prefabs/CharSelect/char_select_res_holder";
    public const string ACT1VHALFIDLE_COMMON_JUDGE_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/Common/judge_dialog_view";
    public const string ACT54SIDE_COMMON_CARD_ITEM_PATH = "Activity/[UC]{0}/Prefabs/CardPage/common_card_item";
    public const string ACT54SIDE_CARD_IMG_HUB_PATH = "Activity/[UC]{0}/Arts/CardImg/card_img_hub";
    public const string ACT54SIDE_COMMON_TOAST_PATH = "Activity/[UC]{0}/Prefabs/common_toast";
    public const string ACT54SIDE_NEW_CARD_GET_PATH = "Activity/[UC]{0}/Prefabs/new_card_get_dialog";
    public const string ACT54SIDE_CARD_INFO_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/CardPage/Spread/{0}_card_info_dialog";
    public const string ACT54SIDE_SPREAD_CARD_NAME_ITEM_PATH = "Activity/[UC]{0}/Prefabs/CardPage/Spread/{0}_card_name_item";
    public const string ACT54SIDE_DIVINATION_JUDGE_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/CardPage/Spread/{0}_divination_judge_dialog";
    public const string ACT54SIDE_DIVINATION_DIALOG_PATH = "Activity/[UC]{0}/Prefabs/CardPage/Spread/{0}_divination_dialog";
    public const string BATTLE_FINISH_CAMP_SAVE_PREFAB = "UI/[UC]BattleFinish/Default/campaign_save_battlelog";
    public const string BATTLE_FINISH_CAMP_DISPLAY_PREFAB = "UI/[UC]BattleFinish/Default/campaign_display_battlelog";
    public const string BATTLE_FINISH_HOME_VIEW = "UI/[UC]BattleFinish/Default/battle_finish_home_view";
    public const string BATTLE_FINISH_LVLUP_VIEW = "UI/[UC]BattleFinish/Default/panel_lvl_up";
    public const string BATTLE_FINISH_CRISIS_VIEW = "UI/[UC]BattleFinish/Crisis/crisis_battle_finish_view";
    public const string BATTLE_FINISH_CRISIS_POINT = "UI/[UC]BattleFinish/Crisis/crisis_point_obj";
    public const string NAME_CARD_PATH = "UI/[UC]NameCard/name_card";
    public const string CROSS_APP_SHARE_NAME_CARD = "UI/[UC]NameCard/remake_name_card_controller";
    public const string NAME_CARD_V2_PATH = "UI/[UC]NameCardV2/name_card_v2";
    public const string NAME_CARD_V2_MODULE_SELECT_CONTAINER = "UI/[UC]NameCardV2/name_card_v2_select_module_panel";
    public const string NAME_CARD_V2_MODULE_PREFAB_PATH = "UI/[UC]NameCardV2/Prefabs/{0}";
    public const string NAME_CARD_V2_SKIN_LIST_ITEM_PREFAB_PATH = "UI/[UC]NameCardV2/skin_list_item";
    public const string NAME_CARD_SECRETARY_SKIN_SELECT_DIALOG_PATH = "UI/[UC]NameCardV2/SecretaryChange/name_card_secretary_skin_select_dialog";
    public const string NAME_CARD_V2_EDIT_RESUME_DIALOG = "UI/[UC]NameCardV2/edit_resume_dialog";
    public const string CROSS_APP_SHARE_NAME_CARD_V2 = "UI/[UC]NameCardV2/CrossAppShare/remake_name_card_v2_controller";
    public const string CROSS_APP_SHARE_SIMPLE_NAME_CARD_V2 = "UI/[UC]NameCardV2/CrossAppShare/remake_name_card_v2_simple_controller";
    public const string NAME_CARD_V2_ART_MAGAZINE_DIY_ITEM_HUB_PATH = "Arts/UI/NameCardSkin/ArtMagazineDiyItem/namecard_art_magazine_diy_item_hub";
    public const string NAME_CARD_V2_BACKGROUND_IMAGE_VIEW_PATH = "UI/[UC]NameCardV2/Prefabs/name_card_background_image";
    public const string NAME_CARD_V2_LONG_BG_PREFAB_PATH = "UI/[UC]NameCardV2/Prefabs/name_card_long_bg_image";
    public const string NAME_CARD_V2_SHORT_BG_PREFAB_PATH = "UI/[UC]NameCardV2/Prefabs/name_card_short_bg_image";
    public const string NAME_CARD_WITH_QR_DIALOG = "UI/[UC]NameCardV2/name_card_with_QR_dialog";
    public const string NAME_CARD_OTHER_MEDAL_DIALOG = "UI/[UC]NameCardV2/name_card_other_medal_dialog";
    public const string NAME_CARD_SELECT_MEDAL_GROUP_ITEM = "UI/[UC]NameCardV2/name_card_select_medal_group_item";
    public const string NAME_CARD_SELECT_MEDAL_GROUP_TYPE_ITEM = "UI/[UC]NameCardV2/name_card_select_medal_group_type_item";
    public const string CROSS_APP_SHARE_BOTTOM_MENU_DIALOG = "UI/[UC]CrossAppShare/standalone_cross_app_share_bottom_menu_dialog";
    public const string EMOTICON_RES_HOLDER_PATH = "UI/Emoticon/Theme/[UC]{0}/res_holder";
    public const string SPECIAL_OPERATOR_BOARD_BG_HUB_PATH = "Arts/UI/SpecialOperator/BoardBackground/board_background_hub";
    public const string SPECIAL_OPERATOR_BOARD_ELITE_ICON_HUB_PATH = "Arts/UI/SpecialOperator/EliteIcon/hub";
    public const string SPECIAL_OPERATOR_TARGET_TYPE_ICON_HUB_PATH = "Arts/UI/SpecialOperator/TargetTypeIcon/target_type_icon_hub";
    public const string SPECIAL_OPERATOR_TARGET_BACK_TYPE_ICON_HUB_PATH = "Arts/UI/SpecialOperator/TargetTypeBackIcon/target_type_back_icon_hub";
    public const string SPECIAL_OPERATOR_PARTICLE_EFFECT_PATH = "Arts/UI/SpecialOperator/[UC]ParticleEffect/{0}";
    public const string SPECIAL_OPERATOR_TARGET_ID_ICON_HUB_PATH = "Arts/UI/SpecialOperator/TargetInfoIcon/target_img_icon_hub";
    public const string RETRO_TEMPLATE_MISSION_RES_FORMAT = "Retro/{0}/{1}";
    public const string TEMPLATE_MISSION_COMMON_VIEW_CTR_PATH = "UI/[UC]TemplateMission/Common/mission_view_controller";
    public const string TEMPLATE_MISSION_COMMON_BIG_REWARD_ILLUST_CHAR_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_big_reward_illust_char_view";
    public const string TEMPLATE_MISSION_COMMON_BIG_REWARD_SKIN_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_big_reward_skin_view";
    public const string TEMPLATE_MISSION_COMMON_BIG_REWARD_PIC_REWARD_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_big_reward_pic_reward_view";
    public const string TEMPLATE_MISSION_COMMON_TITLE_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_title_view";
    public const string TEMPLATE_MISSION_COMMON_COIN_INFO_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_coin_info_view";
    public const string TEMPLATE_MISSION_COMMON_CLAIM_ALL_BTN_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_claim_all_btn_view";
    public const string TEMPLATE_MISSION_COMMON_ITEM_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_item_view";
    public const string TEMPLATE_MISSION_COMMON_REWARD_ITEM_ACTIVITY_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_reward_item_act_view";
    public const string TEMPLATE_MISSION_COMMON_REWARD_ITEM_BASIC_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_reward_item_basic_view";
    public const string TEMPLATE_MISSION_COMMON_BG_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_bg_view";
    public const string TEMPLATE_MISSION_COMMON_LIST_VIEW_PATH = "UI/[UC]TemplateMission/Common/mission_list_view";
    public const string LEVELS_META_PATH = "GameData/Levels/levels_meta";
    public const string BAKE_MUZZLE_ROOT_PATH = "GameData/BakeMuzzleData";
    public const string TRAINING_CAMP_STAGE_ICON_HUB = "Arts/UI/TrainingCamp/StageIcon/icon_hub";
    public const string TRAINING_CAMP_STAGE_BIG_ICON_HUB = "Arts/UI/TrainingCamp/StageIconBig/icon_hub";
    public const string ARKVENT_ADDITIVE_SCENE_CONTROLLER_PATH = "Arkvent/[UC]Common/scene_controller";
    public const string ARKVENT_SCENE_ASSET_PATH = "Scenes/Arkvent/{0}/{0}";
    public const string ARKVENT_SCENE_SVC_PATH = "Scenes/Arkvent/{0}/{0}_variants";
    public const string ARKVENT_SPINE_PREFAB_PATH = "Arkvent/Prefabs/Spines/{0}";
    public const string ARKVENT_TRAP_PREFAB_PATH = "Arkvent/Prefabs/Traps/{0}";
    public const string ARKVENT_TRAP_RES_PATH = "Arts/Maps/Common/Trap/{0}";
    public const string ARKVENT_EFFECT_PREFAB_PATH = "Arkvent/Prefabs/Effects/{0}";
    public const string ARKVENT_JOYSTICK_HOST_PATH = "Arkvent/[UC]Common/common_joystick_host";
    public const string ARKVENT_FALLBACK_SPINE_SHADOW_PATH = "Arkvent/[UC]Common/fallback_spine_shadow";
    public const string ARKVENT_SELF_CHAR_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/self_char_unit";
    public const string ARKVENT_REMOTE_CHAR_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/remote_char_unit";
    public const string ARKVENT_NPC_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/npc_unit";
    public const string ARKVENT_FOLLOW_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/follow_unit";
    public const string ARKVENT_FURNI_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/furni_unit";
    public const string ARKVENT_AREA_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/area_unit";
    public const string ARKVENT_STORY_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/story_unit";
    public const string ARKVENT_STORY_FURNI_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/story_furni_unit";
    public const string ARKVENT_EFFECT_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/effect_unit";
    public const string ARKVENT_STORY_EFFECT_UNIT_PREFAB_PATH = "Arkvent/[UC]Common/Unit/story_effect_unit";
    public const string ARKVENT_PLAYTEST_TEST_CHAR_UNIT_PREFAB_PATH = "Arkvent/[DEV]PlayTest/Prefabs/test_char_unit";
    public const string FIFTH_ANNIV_EXPLORE_VALUE_GROUP_VIEW_PREFAB = "UI/[UC]FifthAnnivMainline/Explore/explore_value_group_view";
    public const string FIFTH_ANNIV_EXPLORE_MISSION_DIALOG_PATH = "UI/[UC]FifthAnnivMainline/Explore/Mission/explore_mission_dialog";
    public const string FIFTH_ANNIV_EXPLORE_GROUP_CHOOSE_CONFIRM_DIALOG_PATH = "UI/[UC]FifthAnnivMainline/Explore/GroupChoose/choose_confirm_dialog";
    public const string FIFTH_ANNIV_EXPLORE_MAP_VIEW_CONFIG_PATH = "UI/[UC]FifthAnnivMainline/Explore/Map/map_view_config";
    public const string FIFTH_ANNIV_EXPLORE_ENDING_ICON_HUB = "UI/[UC]FifthAnnivMainline/Explore/CheckPointResult/EndingIcons/ending_icon";
    public const string FIFTH_ANNIV_QUIT_DIALOG_PATH = "UI/[UC]FifthAnnivMainline/Explore/TopMenu/quit_confirm_dialog";
    public const string FOOD_HANDBOOK_ITEM_NAME_PIC_HUB = "Activity/[UC]{0}/Arts/NamePic/name_pic_hub";
    public const string FOOD_HANDBOOK_ITEM_SMALL_ICON_HUB = "Activity/[UC]{0}/Arts/SmallIcon/small_icon_hub";
    public const string FOOD_HANDBOOK_ITEM_BIG_ICON_HUB = "Activity/[UC]{0}/Arts/BigIcon/big_icon_hub";
    public const string FOOD_HANDBOOK_IETM_DESC_PIC_HUB = "Activity/[UC]{0}/Arts/DescPic/desc_pic_hub";
    public const string DYN_AVATAR_PATH = "Arts/DynAvatars/Prefab/{0}";
    public const string DYN_AVATAR_SPINE_PATH = "Arts/DynAvatars/Spine/{0}";
    public const string ACT_ARKHUB_STORYMACHINE_STORY_ASSET_PATH = "Activity/[UC]{0}/StoryMachine/Stories/{1}";
    public const string ACT_ARKHUB_FUNC_MENU_DLG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Dialog/func_menu_dlg";
    public const string ACT_ARKHUB_EMOJI_DLG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Dialog/emoji_dlg";
    public const string ACT_ARKHUB_PLAYER_NAMECARD_DLG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Dialog/player_namecard_dlg";
    public const string ACT_ARKHUB_SELF_PLAYER_INFO_DLG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Dialog/self_player_info_dlg";
    public const string ACT_ARKHUB_SETTING_DLG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Dialog/setting_dlg";
    public const string ACT_ARKHUB_REPORT_DLG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Dialog/report_dlg";
    public const string ACT_ARKHUB_SELF_INFO_RIGHT_PINBEAN_DLG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Dialog/self_info_right_pinbean_dlg";
    public const string ACT_ARKHUB_PIXEL_MAP_ENTRY_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/PixelMap/ark_hub_pixel_map_entry_dialog";
    public const string ACT_ARKHUB_PIXEL_MAP_COLLECT_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/PixelMap/ark_hub_pixel_map_collect_dialog";
    public const string ACT_ARKHUB_PIXEL_MAP_ALBUM_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/PixelMap/ark_hub_pixel_map_album_dialog";
    public const string ACT_ARKHUB_PIXEL_MAP_ALBUM_SELECT_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/PixelMap/ark_hub_pixel_map_album_select_dialog";
    public const string ACT_ARKHUB_NPC_PIXEL_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Arts/NpcPixelIcon/npc_pixel_icon_hub";
    public const string ACT_ARKHUB_GAMEPLAY_CONTROLLER_PATH = "Activity/[UC]{0}/gameplay_controller";
    public const string ACT_ARKHUB_SEASON_ENTRY_DECO_HUB = "Activity/[UC]{0}/Arts/EntryDeco/season_entry_deco_hub";
    public const string ARKHUB_SPINE_CHANGE_DIALOG = "UI/ActArkhub/[UC]ActArkhubMain/PlayerInfo/player_spine_change_dialog";
    public const string ARKHUB_PLAYER_INFO_PLUGIN_PATH = "UI/ActArkhub/[UC]ActArkhubMain/PlayerInfo/InfoPanelPlugin/{0}";
    public const string ARKHUB_FUNC_MENU_PLUGIN_PATH = "UI/ActArkhub/[UC]ActArkhubMain/FuncMenu/MenuPlugin/{0}";
    public const string ARKHUB_HEAD_UP_PLUGIN_PATH = "UI/ActArkhub/[UC]ActArkhubMain/HeadUpDisplay/HeadUpPlugin/{0}";
    public const string ARKHUB_PLAYER_HEAD_UP_ITEM_VIEW_PATH = "UI/ActArkhub/[UC]ActArkhubMain/HeadUpDisplay/player_head_up_item_view";
    public const string ARKHUB_INTERACT_HEAD_UP_ITEM_VIEW_PATH = "UI/ActArkhub/[UC]ActArkhubMain/HeadUpDisplay/interact_head_up_item_view";
    public const string ARKHUB_FURNI_TAG_HEAD_UP_ITEM_VIEW_PATH = "UI/ActArkhub/[UC]ActArkhubMain/HeadUpDisplay/furni_tag_view";
    public const string ARKHUB_COMMON_UI_PLUGIN_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Common/CommonPlugin/{0}";
    public const string ACT_ARKHUB_COMMON_CREATURE_CARD_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Common/creature_common_card";
    public const string ACT_ARKHUB_COMMON_SCENE_BANNER_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Common/SceneBanner/prefab_scene_banner_dialog";
    public const string ACT_ARKHUB_COMMON_HANDBOOK_DETAIL_VIEW_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Common/Handbook/Detail/common_handbook_detail_view";
    public const string ACT_ARKHUB_COMMON_BAG_DETAIL_VIEW_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Common/CreatureBag/Detail/common_bag_detail_view";
    public const string ACT_ARKHUB_CREATURE_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Arts/CreatureIcon/creature_icon_hub";
    public const string ACT_ARKHUB_MENU_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Arts/MenuIcon/menu_icon_hub";
    public const string ACT_ARKHUB_ADVANTAGE_TYPE_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubCommon/Arts/AdvantageTypeIcon/advantage_type_icon_hub";
    public const string ACT_ARKHUB_STATE_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Arts/StateIcon/arkhub_state_icon_hub";
    public const string ACT_ARKHUB_INTERACT_BTN_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Arts/InteractBtnIcon/interact_btn_icon_hub";
    public const string ACT_ARKHUB_HEAD_UP_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Arts/HeadUpIcon/head_up_icon_hub";
    public const string ACT_ARKHUB_TRAIT_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubCommon/Arts/TraitIcon/trait_icon_hub";
    public const string ACT_ARKHUB_CREATURE_HANDBOOK_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Handbook/act_arkhub_handbook_dialog";
    public const string ACT_ARKHUB_CREATURE_BAG_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/CreatureBag/act_arkhub_creature_bag_dialog";
    public const string ACT_ARKHUB_CREATURE_EXCHANGE_PRESET_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/CreatureExchange/act_arkhub_exchange_self_preset_dialog";
    public const string ACT_ARKHUB_CREATURE_EXCHANGE_SEND_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/CreatureExchange/act_arkhub_exchange_self_send_dialog";
    public const string ACT_ARKHUB_CREATURE_EXCHANGE_REQUEST_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/CreatureExchange/act_arkhub_exchange_self_request_dialog";
    public const string ACT_ARKHUB_CREATURE_START_EXCHANGE_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/CreatureExchange/act_arkhub_start_exchange_dialog";
    public const string ACT_ARKHUB_CREATURE_AGREE_EXCHANGE_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/CreatureExchange/act_arkhub_agree_exchange_dialog";
    public const string ACT_ARKHUB_CREATURE_EXCHANGE_LIST_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/CreatureExchange/act_arkhub_exchange_list_dialog";
    public const string ACT_ARKHUB_ARKDEX_DUEL_BATTLE_WAITING_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/DuelBattle/arkdex_duel_waiting_dialog";
    public const string ACT_ARKHUB_ARKDEX_DUEL_BATTLE_START_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/DuelBattle/arkdex_duel_battle_start_dialog";
    public const string ACT_ARKHUB_ARKDEX_ROUND_START_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubArkdexBattle/Dialog/arkhub_battle_round_start_dialog";
    public const string ACT_ARKHUB_ARKDEX_BUILD_START_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubArkdexBattle/Dialog/arkhub_battle_build_start_dialog";
    public const string ACT_ARKHUB_ARKDEX_ROUND_SETTLE_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubArkdexBattle/Dialog/arkhud_battle_round_settle_dialog";
    public const string ACT_ARKHUB_COMMON_CONFIRM_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubCommon/Dialog/arkhub_common_confirm_dialog";
    public const string ACT_ARKHUB_COMMON_CONFIRM_VIEW_PATH = "UI/ActArkhub/[UC]ActArkhubCommon/Dialog/arkhub_common_confirm_view";
    public const string ACT_ARKHUB_DEX_STAGE_DETAIL_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/DexStageDetail/act_arkhub_dex_stage_detail_dialog";
    public const string ACT_ARKHUB_ARKDEX_BUFF_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Buff/act_arkhub_arkdex_buff_dialog";
    public const string ACT_ARKHUB_DEX_CATCH_BATTLE_FINISH_VIEW_PATH = "UI/ActArkhub/[UC]ActArkhubMain/CatchBattleFinish/act_arkhub_dex_catch_battle_finish_view";
    public const string ACT_ARKHUB_DEX_BATTLE_CREATURE_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubArkdexBattle/Arts/BattleCreatureIcon/battle_creature_icon_hub";
    public const string ACT_ARKHUB_DEX_BATTLE_ADVANTAGE_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubArkdexBattle/Arts/BattleAdvantageTypeIcon/battle_advantage_type_icon_hub";
    public const string ACT_ARKHUB_ARKDEX_ITEM_BAG_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/ArkdexItemBag/arkhub_item_bag_dialog";
    public const string ACT_ARKHUB_ARKDEX_ITEM_SHOP_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/ArkdexItemShop/arkhub_item_shop_dialog";
    public const string ACT_ARKHUB_ITEM_ICON_HUB_PATH = "UI/ActArkhub/[UC]ActArkhubCommon/Arts/ItemIcon/arkhub_item_icon_hub";
    public const string ACT_ARKHUB_COMMON_ITEM_COLLECTION_DETAIL_VIEW_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Common/ItemCollection/common_item_collection_detail_view";
    public const string ACT_ARKHUB_JOYSTICK_HOST_PATH = "UI/ActArkhub/[UC]ActArkhubMain/Common/joystick_host";
    public const string ACT_ARKHUB_PIXEL_MAP_DRAW_JUDGE_DLG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/PixelMap/ark_hub_pixel_map_judge_dialog";
    public const string ACT_ARKHUB_CREATURE_SQUAD_DIALOG_PATH = "UI/ActArkhub/[UC]ActArkhubMain/CreatureSquad/act_arkhub_creature_squad_dialog";
    public const string ACT_ARKHUB_COMMON_TOAST_PATH = "UI/ActArkhub/[UC]ActArkhubCommon/arkhub_common_toast";
    public const string ACT_ARKHUB_COMMON_GAIN_ITEM_TOAST_PATH = "UI/ActArkhub/[UC]ActArkhubCommon/arkhub_common_gain_item_toast";
    public const string ACT_ARKHUB_ARKDEX_DUEL_BATTLE_FINISH_VIEW_PATH = "UI/ActArkhub/[UC]ActArkhubArkdexBattle/DuelBattleFinish/arkhub_duel_battle_finish_view";
    public const string ACT_ARKHUB_COMMON_RECONNECT_MASK_PATH = "UI/ActArkhub/[UC]ActArkhubCommon/ScreenDisplay/panel_connect_banner";
    public const string ACT_ARKODC_STORYMACHINE_STORY_ASSET_PATH = "UI/ArkOdc/[UC]{0}/StoryMachine/Stories/{1}";
    public const string ACT_ARKODC_GAMEPLAY_CONTROLLER_PATH = "UI/ArkOdc/[UC]{0}/gameplay_controller";
    public const string ACT_ARKODC_STAGE_MAP_PREVIEW_DIALOG_PATH = "UI/ArkOdc/[UC]Common/Dialog/stage_map_preview_dialog";
    public const string ACT_ARKODC_MAIN_UI_DIALOG_PATH = "UI/ArkOdc/[UC]{0}/Dialog/main_ui_dialog";
    public const string ACT_ARKODC_HEAD_UP_PLUGIN_PATH = "UI/ArkOdc/[UC]{0}/HeadUp/{1}";
    public const string ACT_ARKODC_HEAD_UP_VIEW_PATH = "UI/ArkOdc/[UC]{0}/HeadUp/head_up_view";
    public const string ACT_ARKODC_JUDGE_DIALOG_PATH = "UI/ArkOdc/[UC]Common/Dialog/judge_dialog";
    public const string ACT_ARKODC_JUDGE_DIALOG_VIEW_PATH = "UI/ArkOdc/[UC]{0}/Dialog/judge_dialog_view";
    public const string ACT_ARKODC_COMMON_TOAST_PATH = "UI/ArkOdc/[UC]{0}/Common/text_toast";
    public const string ACT_ARKODC_LOADING_SUBVIEW_PATH = "UI/ArkOdc/[UC]{0}/Loading/{1}";
    public const string ACT_ARKODC_SCENE_BANNER_DIALOG_PATH = "UI/ArkOdc/[UC]{0}/Dialog/scene_banner_dialog";
    public const string ACT_ARKODC_TASK_BANNER_DIALOG_PATH = "UI/ArkOdc/[UC]{0}/Task/banner_task_start_dialog";
    public const string ACT_ARKODC_TASK_COMPLETED_DIALOG_PATH = "UI/ArkOdc/[UC]{0}/Task/task_complete";
    public const string ACT_ARKODC_TASK_ACTOR_HEAD_HUD_HUB_PATH = "UI/ArkOdc/[UC]{0}/Arts/TaskActorHeadHud/task_actor_head_hud_hub";
    public const string ACT_ARKODC_INTERACT_BTN_ICON_HUB_PATH = "UI/ArkOdc/[UC]{0}/Arts/InteractBtnIcon/hub";
    public const string BATTLE_UI_PLUGIN = "Arts/UI/[UC]BattleCommon/UI_BATTLE_PLUGIN/{0}";
    public const string BATTLE_HUD_PLUGIN = "Arts/UI/[UC]BattleCommon/UI_BATTLE_PLUGIN/HudPlugins/{0}";
    public const string BATTLE_CARD_EFFECT_PLUGIN = "Arts/UI/[UC]BattleCommon/UI_BATTLE_PLUGIN/CardEffect/{0}";
    public const string CARD_ADDITION_ICON_HUB_PATH = "Arts/UI/[UC]BattleCommon/UI_BATTLE_PLUGIN/CardEffect/card_addition_icon_hub";
    public const string BATTLE_CARD_ANIM = "Arts/UI/[UC]BattleCommon/UI_BATTLE_PLUGIN/CardEffect/CardAnim/{0}";
    public const string BATTLE_META_UI_PLUGIN = "UI/[Pack]MetaUI/Battle/{0}";
    public const string BATTLE_CAMERA_PLUGIN = "UI/LevelRelatedCameraPlugin/{0}";
    public const string WEB_WINDOW_DIALOG_PREFAB_PATH = "UI/[UC]Common/panel_web_window_dialog";
    public const string LONG_TERM_CHECK_IN_DIALOG_PATH = "UI/[UC]LongTermCheckIn/long_term_check_in_dialog";
    public const string LONG_TERM_CHECK_IN_DETAIL_DIALOG_PATH = "UI/[UC]LongTermCheckIn/long_term_check_in_detail_dialog";
    public const string LONG_TERM_CHECK_IN_DIALOG_RECEIVE_PATH = "UI/[UC]LongTermCheckIn/long_term_check_in_receive_dialog";
    public const string LONG_TERM_CHECK_IN_HUB_PATH = "Arts/UI/[UC]LongTermCheckIn/sprite_long_term_check_in";
    public const string LIPSYNC_JP_PATH = "[UC]LipSync/Voice/{0}";
    public const string LIPSYNC_CN_PATH = "[UC]LipSync/Voice_CN/{0}";
    public const string LIPSYNC_EN_PATH = "[UC]LipSync/Voice_EN/{0}";
    public const string LIPSYNC_KR_PATH = "[UC]LipSync/Voice_KR/{0}";
    public const string LIPSYNC_CUSTOM_PATH = "[UC]LipSync/Voice_Custom/{0}";
    public const string LIPSYNC_BAKEDDATA_ROOT_PATH = "[UC]LipSync";
    public const string INFORMANT_NEWS_ICON_HUB_PATH = "UI/[UC]Informant/Arts/NewsIcon/news_icon_hub";
    public const string INFORMANT_CUSTOMER_ICON_HUB_PATH = "UI/[UC]Informant/Arts/CustomerIcon/customer_icon_hub";
    public const string INFORMANT_CHOICE_TAB_ICON_HUB_PATH = "UI/[UC]Informant/Arts/ChoiceTabIcon/choice_tab_icon_hub";
    public const string INFORMANT_ENTRY_DIALOG_PATH = "UI/[UC]Informant/InformantEntry/informant_entry_dialog";
    public const string INFORMANT_SELECT_CHOICE_DIALOG_PATH = "UI/[UC]Informant/InformantSelectChoice/informant_select_choice_dialog";
    public const string INFORMANT_CHOICE_END_DIALOG_PATH = "UI/[UC]Informant/InformantChoiceEnd/informant_choice_end_dialog";
    public const string INFORMANT_INNER_RESULT_DIALOG_PREFAB_PATH = "UI/[UC]Informant/InformantResult/informant_result_dialog";
    public const string INFORMANT_NEWS_DIALOG_PATH = "UI/[UC]Informant/InformantNews/informant_news_dialog";
    public const string INFORMANT_CUSTOMER_INFO_DIALOG_PATH = "UI/[UC]Informant/InformantCustomerInfo/informant_customer_info_dialog";
    public const string INFORMANT_SINGLE_SETTLEMENT_DIALOG_PATH = "UI/[UC]Informant/InformantSingleSettlement/informant_single_settlement_dialog";
    public const string INFORMANT_CHOICE_HOST_DIALOG_PATH = "UI/[UC]Informant/InformantChoice/informant_choice_dialog";
    public const string PC_KEY_SETTING_PANEL_PATH = "UI/[UC]PC/Setting/pc_key_setting_panel";
    public const string PC_KEY_SETTING_SELECTED_DIALOG_PATH = "UI/[UC]PC/Setting/pc_key_selected_dialog";
    public const string PC_KEY_SETTING_CONFLICT_DIALOG_PATH = "UI/[UC]PC/Setting/pc_key_conflict_dialog";
    public const string PC_KEY_CARD_PREFAB_PATH = "UI/[UC]PC/Setting/pc_key_card";
    public const string COMMON_SETTING_DIALOG_PATH = "UI/Home/setting_dialog";
    public const string MONOPOLY_TOP_BUFF_WINDOW_DIALOG_PATH = "UI/[UC]Monopoly/Game/TopBuff/buff_dialog";
    public const string MONOPOLY_CARD_POINT_HUB_PATH = "UI/[UC]Monopoly/DynLoad/CardPoint/card_point_hub";
    public const string MONOPOLY_COMMON_CONFIRM_DIALOG_PATH = "UI/[UC]Monopoly/DynLoad/monopoly_common_confirm_dialog";
    public const string MONOPOLY_BUFF_ICON_HUB_PATH = "UI/[UC]Monopoly/DynLoad/BuffIcon/buff_icon_hub";
    public const string MONOPOLY_SETTLE_CHAR_AVATAR_HUB_PATH = "UI/[UC]Monopoly/DynLoad/SettleAvatar/settle_avatar_hub";
    public const string MONOPOLY_RESOURCE_ICON_HUB_PATH = "UI/[UC]Monopoly/DynLoad/ResourceIcon/icon_hub";
    public const string MONOPOLY_MAP_NODE_PREFAB_PATH = "UI/[UC]Monopoly/DynLoad/Map/monopoly_map_node_item";
    public const string MONOPOLY_MAP_LINE_PREFAB_PATH = "UI/[UC]Monopoly/DynLoad/Map/monopoly_map_line_item";
    public const string MONOPOLY_MAP_VIEW_PREFAB_PATH = "UI/[UC]Monopoly/DynLoad/Map/MapPrefabs/{0}";
    public const string MONOPOLY_MAP_NODE_ICON_ATLAS_PATH = "UI/[UC]Monopoly/DynLoad/NodeIcon/node_icon_atlas";
    public const string MONOPOLY_SETTLE_DIALOG_PREFAB_PATH = "UI/[UC]Monopoly/Settle/monopoly_settle_dialog";
    public const string MONOPOLY_TOAST_PREFAB_PATH = "UI/[UC]Monopoly/DynLoad/Toast/monopoly_notify_toast";
    public const string MONOPOLY_MAP_NODE_IMAGE_LAYER_PREFAB_PATH = "UI/[UC]Monopoly/DynLoad/Map/monopoly_map_node_image_layer_item";
    public const string ART_GALLERY_COLLECT_SET_PATH = "Arts/UI/ArtGallery/CollectSetPic/collect_set_hub";
    public const string ART_GALLERY_COLLECT_TYPE_PATH = "Arts/UI/ArtGallery/CollectTypePic/collect_type_hub";
    public const string ART_GALLERY_COLLECT_TYPE_FILTER_ENG_PATH = "Arts/UI/ArtGallery/CollectTypeFilterEngPic/collect_type_filter_eng_hub";
    public const string ART_GALLERY_COLLECT_TYPE_FILTER_ICON_PATH = "Arts/UI/ArtGallery/CollectTypeFilterIcon/collect_type_filter_icon_hub";
    public const string ART_GALLERY_COLLECT_ITEM_PREFAB_PATH = "UI/[UC]ArtGallery/Collection/CollectItems/{0}";
    public const string ART_GALLERY_DISPLAY_DIALOG_FORMAT = "UI/[UC]ArtGallery/Gallery/Dialog/{0}";
    public const string ART_GALLERY_DISPLAY_TYPE_DIALOG_NAME_FORMAT = "{0}_dialog";
    public const string ART_GALLERY_DISPLAY_TAB_DIALOG_NAME_FORMAT = "{0}_{1}_dialog";
    public const string ART_GALLERY_BOTTOM_DETAIL_FORMAT = "UI/[UC]ArtGallery/Gallery/BottomDetail/{0}";
    public const string ART_GALLERY_BOTTOM_DETAIL_VIEW_NAME_FORMAT = "{0}_bottom_detail";
    public const string ART_MAGAZINE_DIY_DIALOG_PATH = "UI/[UC]ArtMagazine/Diy/Dialog/{0}";
    public const string ART_MAGAZINE_DECOR_TYPE_DIALOG_FORMAT = "diy_decor_{0}_dialog";
    public const string ART_MAGAZINE_STICKER_PREVIEW_DIALOG_PATH = "UI/[UC]ArtMagazine/Dialog/art_magazine_sticker_preview_dialog";
    public const string ART_MAGAZINE_DECOR_ICON_HUB_PATH = "UI/[UC]ArtMagazine/Arts/DecorIcon/icon_hub";
    public const string ART_MAGAZINE_LEAF_BOTTOM_BAR_PREFAB_PATH = "UI/[UC]ArtMagazine/Diy/Leaf/leaf_common_bottom_bar";
    public const string ART_MAGAZINE_LEAF_PANEL_PREFAB_PATH = "Arts/UI/ArtMagazine/[UC]{0}/{0}";
    public const string ART_MAGAZINE_DIY_ITEM_STICKER_HUB_PATH = "Arts/UI/ArtMagazineSticker/art_magazine_diy_sticker_hub";
    public const string ART_MAGAZINE_DIY_SKIN_CHAR_RARITY_FILTER_DIALOG_NAME = "filter_skin_char_rarity_dialog";
    public const string ART_MAGAZINE_DIY_SKIN_CHAR_PROFESSION_FILTER_DIALOG_NAME = "filter_skin_char_profession_dialog";
    public const string ART_MAGAZINE_DIY_AVATAR_GROUP_FILTER_DIALOG_NAME = "filter_avatar_group_dialog";
    public const string ART_MAGAZINE_COVER_FIRST_REWARD_DIALOG_PATH = "UI/[UC]ArtMagazine/Cover/art_magazine_cover_reward_dialog";
    public const string ART_MAGAZINE_LEAF_DEFAULT_THUMBNAIL_HUB_PATH = "UI/[UC]ArtMagazine/Arts/LeafDefaultThumbnail/default_thumbnail_hub";
    public const string ART_MAGAZINE_TYPE_ICON_HUB_PATH = "Arts/UI/ArtMagazineTypeIcon/icon_hub";
    public const string ART_MAGAZINE_TEMPLATE_FIRST_SET_ANIM_DIALOG_NAME = "diy_template_first_set_dialog";
    public const string ACT_FOOTBALL_BATTLE_FINISH_PATH = "Activity/[UC]{0}/Prefabs/BattleFinish/{0}_battle_finish_view";
    public const string ACT_FOOTBALL_CHAR_SELECT_RES_HOLDER_PATH = "Activity/[UC]{0}/Prefabs/CharSelect/char_select_res_holder";
    public const string ACT_FOOTBALL_SQUAD_RES_HOLDER_PATH = "Activity/[UC]{0}/Prefabs/Squad/{0}_res_holder";
    public const string ACT_FOOTBALL_TEAM_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/TeamIcon/team_icon_hub";
    public const string ACT_FOOTBALL_BUFF_ICON_HUB_PATH = "Activity/[UC]{0}/Arts/BuffIcon/buff_icon_hub";
    public const string ACT_FOOTBALL_TOAST_PREFAB_PATH = "Activity/[UC]{0}/Prefabs/Toast/activity_toast";
    public const string ACT55SIDE_ARK_NEWS_ENTRY_DIALOG_PATH = "UI/[UC]ArkNews/Tabs/entry_tab";
    public const string ACT55SIDE_ARK_NEWS_STAGE_DIALOG_PATH = "UI/[UC]ArkNews/Tabs/stage_tab";
    public const string ACT55SIDE_ARK_NEWS_FINISH_DIALOG_PATH = "UI/[UC]ArkNews/Tabs/finish_tab";
    public const string ACT55SIDE_ARK_NEWS_PAPER_SHOW_DIALOG_PATH = "UI/[UC]ArkNews/Dialogs/paper_display_dialog";
    public const string ACT55SIDE_ARK_NEWS_BUFF_DETAIL_DIALOG_PATH = "UI/[UC]ArkNews/Prefabs/Trap/buff_detail_dialog";
    public const string ACT55SIDE_ARK_NEWS_CONFIRM_VIEW_PATH = "UI/[UC]ArkNews/Dialogs/ark_news_confirm_view";
    public const string ACT55SIDE_ARK_NEWS_STAGE_ICON_HUB_PATH = "UI/[UC]ArkNews/Arts/StageIcons/hub";
    public const string ACT55SIDE_ARK_NEWS_HAND_CARD_BG_HUB_PATH = "UI/[UC]ArkNews/Arts/HandCardBg/hub";
    public const string ACT55SIDE_ARK_NEWS_STAGE_BACK_PREFAB_PATH = "UI/[UC]ArkNews/Prefabs/StageBacks/{0}";
    public const string ACT55SIDE_ARK_NEWS_PAPER_PREFAB_PATH = "UI/[UC]ArkNews/Prefabs/Papers/{0}";
    public const string ACT55SIDE_ARK_NEWS_CARD_PREFAB_PATH = "UI/[UC]ArkNews/Prefabs/News/{0}";
    public const string UI_SIMPLE_DROPDOWN_ENTRY_PATH = "UI/[UC]Common/Dropdown/prefab_dropdown_entry";
    public const string UI_SIMPLE_DROPDOWN_DIALOG_PATH = "UI/[UC]Common/Dropdown/simple_dropdown_dialog";

    [Rva(0x1f62b00)] public static string _GetVoiceJPPath(string path) { throw new NoImpl(0x1f62b00); }
    [Rva(0x1f62950)] public static string _GetVoiceCNPath(string path) { throw new NoImpl(0x1f62950); }
    [Rva(0x1f62a70)] public static string _GetVoiceENPath(string path) { throw new NoImpl(0x1f62a70); }
    [Rva(0x1f62b90)] public static string _GetVoiceKRPath(string path) { throw new NoImpl(0x1f62b90); }
    [Rva(0x1f629e0)] public static string _GetVoiceCustomPath(string path) { throw new NoImpl(0x1f629e0); }
    [Rva(0x1f62740)] public static string _GetChrIllustResPath(CharQuery charQuery, string illustId) { throw new NoImpl(0x1f62740); }
    [Rva(0x1f628c0)] public static string _GetNpcIllustResPath(string npcId) { throw new NoImpl(0x1f628c0); }
    [Rva(0x1f41950)] public static string BattleOnlyChrIllustResPath(CharQuery charQuery, string illustId) { throw new NoImpl(0x1f41950); }
    [Rva(0x1f418c0)] public static string BattleFinishOnlyChrIllustResPath(CharQuery charQuery, string illustId) { throw new NoImpl(0x1f418c0); }
    [Rva(0x1f41fa0)] public static string GachaOnlyChrIllustResPath(CharQuery charQuery, string illustId) { throw new NoImpl(0x1f41fa0); }
    [Rva(0x1f623b0)] public static string IllustLoaderOnlyChrIllustResPath(CharQuery charQuery, string prefabName) { throw new NoImpl(0x1f623b0); }
    [Rva(0x1f62440)] public static string IllustLoaderOnlyNpcIllustPath(string npcId) { throw new NoImpl(0x1f62440); }
    [Rva(0x1f41c10)] public static string DynIllustResPath(CharQuery charQuery, string dynIllustId) { throw new NoImpl(0x1f41c10); }
    [Rva(0x1f41d20)] public static string DynIllustSpResPath(CharQuery charQuery, string dynIllustId) { throw new NoImpl(0x1f41d20); }
    [Rva(0x1f41e30)] public static string DynPortraitResPath(CharQuery charQuery, string dynPortraitId) { throw new NoImpl(0x1f41e30); }
    [Rva(0x1f41b00)] public static string DynEntranceResPath(CharQuery charQuery, string dynPortraitId) { throw new NoImpl(0x1f41b00); }
    [Rva(0x1f61bd0)] public static string GetVoiceJPPath(string path) { throw new NoImpl(0x1f61bd0); }
    [Rva(0x1f61960)] public static string GetVoiceCNPath(string path) { throw new NoImpl(0x1f61960); }
    [Rva(0x1f61b00)] public static string GetVoiceENPath(string path) { throw new NoImpl(0x1f61b00); }
    [Rva(0x1f61ca0)] public static string GetVoiceKRPath(string path) { throw new NoImpl(0x1f61ca0); }
    [Rva(0x1f61a30)] public static string GetVoiceCustomPath(string path) { throw new NoImpl(0x1f61a30); }
    [Rva(0x1f5ea70)] public static string GetSkillIconHubPath() { throw new NoImpl(0x1f5ea70); }
    [Rva(0x1f62500)] public static string ItemUtilOnlyItemIconHubPath() { throw new NoImpl(0x1f62500); }
    [Rva(0x1f419e0)] public static string BattleOnlyItemIconHubPath() { throw new NoImpl(0x1f419e0); }
    [Rva(0x1f4c8f0)] public static string GetBrandIconHubPath() { throw new NoImpl(0x1f4c8f0); }
    [Rva(0x1f5eb40)] public static string GetSkinKvHubPath() { throw new NoImpl(0x1f5eb40); }
    [Rva(0x1f61d70)] public static string GetVoucherItemBackHubPath() { throw new NoImpl(0x1f61d70); }
    [Rva(0x1f55490)] public static string GetOptionalVoucherBgDecHubPath() { throw new NoImpl(0x1f55490); }
    [Rva(0x1f52c70)] public static string GetItemIconNoTinyPath() { throw new NoImpl(0x1f52c70); }
    [Rva(0x1f52cd0)] public static string GetItemIconStackPath() { throw new NoImpl(0x1f52cd0); }
    [Rva(0x1f5f980)] public static string GetStageStartBattleButtonStylePath() { throw new NoImpl(0x1f5f980); }
    [Rva(0x1f50590)] public static string GetEnemyIconHubPath() { throw new NoImpl(0x1f50590); }
    [Rva(0x1f4fc40)] public static string GetEnemyBossHpIconHubPath() { throw new NoImpl(0x1f4fc40); }
    [Rva(0x1f4d340)] public static string GetCardAdditionIconHubPath() { throw new NoImpl(0x1f4d340); }
    [Rva(0x1f41a40)] public static string CharUtilOnlyCharPortraitHubPath() { throw new NoImpl(0x1f41a40); }
    [Rva(0x1f41aa0)] public static string CharUtilOnlyShopSkinPortraitHubPath() { throw new NoImpl(0x1f41aa0); }
    [Rva(0x1f55b40)] public static string GetProfessionIconHubPath() { throw new NoImpl(0x1f55b40); }
    [Rva(0x1f55ba0)] public static string GetProfessionIconV2HubPath() { throw new NoImpl(0x1f55ba0); }
    [Rva(0x1f57900)] public static string GetRarityHubPath() { throw new NoImpl(0x1f57900); }
    [Rva(0x1f55d20)] public static string GetPureBlackRarityHubPath() { throw new NoImpl(0x1f55d20); }
    [Rva(0x1f4d780)] public static string GetCashHubPath() { throw new NoImpl(0x1f4d780); }
    [Rva(0x1f600b0)] public static string GetTeamIconHubPath() { throw new NoImpl(0x1f600b0); }
    [Rva(0x1f5f280)] public static string GetSpecializedHubPath() { throw new NoImpl(0x1f5f280); }
    [Rva(0x1f5fb70)] public static string GetStageZoneMapPath(string zoneId) { throw new NoImpl(0x1f5fb70); }
    [Rva(0x1f57cd0)] public static string GetRetroMapPath(string retroId, string zoneId) { throw new NoImpl(0x1f57cd0); }
    [Rva(0x1f4f660)] public static string GetDiffGroupHolderViewPath() { throw new NoImpl(0x1f4f660); }
    [Rva(0x1f552b0)] public static string GetNoramlPreviewPath() { throw new NoImpl(0x1f552b0); }
    [Rva(0x1f51da0)] public static string GetHardPreviewPath() { throw new NoImpl(0x1f51da0); }
    [Rva(0x1f55a80)] public static string GetPreviewBuffPath() { throw new NoImpl(0x1f55a80); }
    [Rva(0x1f55590)] public static string GetOverrideBuffResHolder(string overrideBuffId) { throw new NoImpl(0x1f55590); }
    [Rva(0x1f5f780)] public static string GetStageSeasonEntryViewPath(string prefabName) { throw new NoImpl(0x1f5f780); }
    [Rva(0x1f61ed0)] public static string GetZoneDiffHolderPath() { throw new NoImpl(0x1f61ed0); }
    [Rva(0x1f50f20)] public static string GetFriendAssistPrefabHolder() { throw new NoImpl(0x1f50f20); }
    [Rva(0x1f5ed70)] public static string GetSkinShopItemPrefabPath() { throw new NoImpl(0x1f5ed70); }
    [Rva(0x1f5eba0)] public static string GetSkinShopBlindboxItemPrefabPath() { throw new NoImpl(0x1f5eba0); }
    [Rva(0x1f5ec60)] public static string GetSkinShopBlindboxSkinListPanelPrefabPath() { throw new NoImpl(0x1f5ec60); }
    [Rva(0x1f5ec00)] public static string GetSkinShopBlindboxRulePanelPrefabPath() { throw new NoImpl(0x1f5ec00); }
    [Rva(0x1f5ecc0)] public static string GetSkinShopBlindboxThemeConfig(SkinBlindBoxTheme theme) { throw new NoImpl(0x1f5ecc0); }
    [Rva(0x1f61dd0)] public static string GetWeeklyGroupZoneSpritePath(string zoneId) { throw new NoImpl(0x1f61dd0); }
    [Rva(0x1f5fc00)] public static string GetStageZonePageImage(string zoneId) { throw new NoImpl(0x1f5fc00); }
    [Rva(0x1f5f9e0)] public static string GetStageZoneBackImage(string zoneId) { throw new NoImpl(0x1f5f9e0); }
    [Rva(0x1f5f6c0)] public static string GetStageKeyItemUnlockDialogPath() { throw new NoImpl(0x1f5f6c0); }
    [Rva(0x1f5f660)] public static string GetStageKeyItemUnlockDialogBkgHubPath() { throw new NoImpl(0x1f5f660); }
    [Rva(0x1f4cf80)] public static string GetBuyDiamondShardPanel() { throw new NoImpl(0x1f4cf80); }
    [Rva(0x1f4e2c0)] public static string GetCommonCharAttrDetailViewPath() { throw new NoImpl(0x1f4e2c0); }
    [Rva(0x1f4e6e0)] public static string GetCommonMapPreviewDlgPath() { throw new NoImpl(0x1f4e6e0); }
    [Rva(0x1f4f210)] public static string GetCustomJudgeDialogPath() { throw new NoImpl(0x1f4f210); }
    [Rva(0x1f4e620)] public static string GetCommonIputDlgPath() { throw new NoImpl(0x1f4e620); }
    [Rva(0x1f4d840)] public static string GetCharacterLevelMaxDialogPath() { throw new NoImpl(0x1f4d840); }
    [Rva(0x1f5e1b0)] public static string GetSetDateDialogPath() { throw new NoImpl(0x1f5e1b0); }
    [Rva(0x1f559c0)] public static string GetPreMainBackPath() { throw new NoImpl(0x1f559c0); }
    [Rva(0x1f41f40)] public static string EditorGetPreMainBackHubPath() { throw new NoImpl(0x1f41f40); }
    [Rva(0x1f55960)] public static string GetPreMainBackLOGOPath() { throw new NoImpl(0x1f55960); }
    [Rva(0x1f55a20)] public static string GetPreMainViewPath() { throw new NoImpl(0x1f55a20); }
    [Rva(0x1f61880)] public static string GetVideoPlayerPath() { throw new NoImpl(0x1f61880); }
    [Rva(0x1f54b00)] public static string GetMouseMgrPath() { throw new NoImpl(0x1f54b00); }
    [Rva(0x1f4d8a0)] public static string GetCharacterProfessionFilterPath() { throw new NoImpl(0x1f4d8a0); }
    [Rva(0x1f51110)] public static string GetGachaControllerDlgMgrHostPath() { throw new NoImpl(0x1f51110); }
    [Rva(0x1f4f6c0)] public static string GetDisplaySkinDialogPath() { throw new NoImpl(0x1f4f6c0); }
    [Rva(0x1f5f340)] public static string GetSquadExcludeCharDialogPath() { throw new NoImpl(0x1f5f340); }
    [Rva(0x1f5f3a0)] public static string GetSquadRequireCharDialogPath() { throw new NoImpl(0x1f5f3a0); }
    [Rva(0x1f60d50)] public static string GetUniEquipArchiveCharacterRarityHubPath() { throw new NoImpl(0x1f60d50); }
    [Rva(0x1f54120)] public static string GetMixStoryArtDir() { throw new NoImpl(0x1f54120); }
    [Rva(0x1f540c0)] public static string GetMixStoryAbbrSpriteHubPath() { throw new NoImpl(0x1f540c0); }
    [Rva(0x1f54250)] public static string GetMixStoryDecoSpriteHubPath() { throw new NoImpl(0x1f54250); }
    [Rva(0x1f54550)] public static string GetMixStorySplitSpriteHubPath() { throw new NoImpl(0x1f54550); }
    [Rva(0x1f542b0)] public static string GetMixStoryKvSpriteHubPath() { throw new NoImpl(0x1f542b0); }
    [Rva(0x1f545b0)] public static string GetMixStoryTitleSpriteHubPath() { throw new NoImpl(0x1f545b0); }
    [Rva(0x1f541f0)] public static string GetMixStoryBackgroundSpriteHubPath() { throw new NoImpl(0x1f541f0); }
    [Rva(0x1f544f0)] public static string GetMixStoryRetroBkgSpriteHubPath() { throw new NoImpl(0x1f544f0); }
    [Rva(0x1f54310)] public static string GetMixStoryLogoSpriteHubPath() { throw new NoImpl(0x1f54310); }
    [Rva(0x1f54370)] public static string GetMixStoryPanelActViewPath() { throw new NoImpl(0x1f54370); }
    [Rva(0x1f543d0)] public static string GetMixStoryPanelOtherLineViewPath() { throw new NoImpl(0x1f543d0); }
    [Rva(0x1f54430)] public static string GetMixStoryPanelSplitViewPath() { throw new NoImpl(0x1f54430); }
    [Rva(0x1f54490)] public static string GetMixStoryPanelStorylineViewPath() { throw new NoImpl(0x1f54490); }
    [Rva(0x1f4cfe0)] public static string GetCGGalleryThumbnailHubPath() { throw new NoImpl(0x1f4cfe0); }
    [Rva(0x1f5b940)] public static string GetSandboxPermItemIconHubPath() { throw new NoImpl(0x1f5b940); }
    [Rva(0x1f5bac0)] public static string GetSandboxPermTopicHubPath(string topicId) { throw new NoImpl(0x1f5bac0); }
    [Rva(0x1f52470)] public static string GetHomeSandboxPermEntryResHolder(string topicId, string displayId) { throw new NoImpl(0x1f52470); }
    [Rva(0x1f5b8d0)] public static string GetSandboxPermHomeViewPath(string topicId) { throw new NoImpl(0x1f5b8d0); }
    [Rva(0x1f5ba60)] public static string GetSandboxPermShopTypeIconHubPath() { throw new NoImpl(0x1f5ba60); }
    [Rva(0x1f5b9a0)] public static string GetSandboxPermShopGoodTradeDlgPath() { throw new NoImpl(0x1f5b9a0); }
    [Rva(0x1f5b870)] public static string GetSandboxPermGainItemDlgPath() { throw new NoImpl(0x1f5b870); }
    [Rva(0x1f5ba00)] public static string GetSandboxPermShopPanelPath() { throw new NoImpl(0x1f5ba00); }
    [Rva(0x1f5b7b0)] public static string GetSandboxPermConfirmDlgIconHubPath() { throw new NoImpl(0x1f5b7b0); }
    [Rva(0x1f5b750)] public static string GetSandboxPermConfirmDialogPath() { throw new NoImpl(0x1f5b750); }
    [Rva(0x1f5bb30)] public static string GetSandboxPermTrapTypeIconHubPath() { throw new NoImpl(0x1f5bb30); }
    [Rva(0x1f5b810)] public static string GetSandboxPermFoodAttrIconHubPath() { throw new NoImpl(0x1f5b810); }
    [Rva(0x1f5c6d0)] public static string GetSandboxV2RacerMedalDialogPath() { throw new NoImpl(0x1f5c6d0); }
    [Rva(0x1f5c730)] public static string GetSandboxV2RacerMedalHubPath(string topicId) { throw new NoImpl(0x1f5c730); }
    [Rva(0x1f5c7a0)] public static string GetSandboxV2RacerSmallMedalHubPath(string topicId) { throw new NoImpl(0x1f5c7a0); }
    [Rva(0x1f5c810)] public static string GetSandboxV2RacerTalentHubPath(string topicId) { throw new NoImpl(0x1f5c810); }
    [Rva(0x1f5cb30)] public static string GetSandboxV2TemplateShopResHolderPath() { throw new NoImpl(0x1f5cb30); }
    [Rva(0x1f5cb90)] public static string GetSandboxV2TemplateShopTitlePath() { throw new NoImpl(0x1f5cb90); }
    [Rva(0x1f5be30)] public static string GetSandboxV2DiffModeHubPath(string topicId) { throw new NoImpl(0x1f5be30); }
    [Rva(0x1f5c340)] public static string GetSandboxV2ItemTrapTagHubPath() { throw new NoImpl(0x1f5c340); }
    [Rva(0x1f5bbf0)] public static string GetSandboxV2BattleFinishViewPath() { throw new NoImpl(0x1f5bbf0); }
    [Rva(0x1f5c880)] public static string GetSandboxV2RacingBattleFinishViewPath() { throw new NoImpl(0x1f5c880); }
    [Rva(0x1f5bea0)] public static string GetSandboxV2DungeonMapBkgPrefabPath(string topicId, string mapBkgId) { throw new NoImpl(0x1f5bea0); }
    [Rva(0x1f5bf90)] public static string GetSandboxV2DungeonViewConfigPath(string topicId) { throw new NoImpl(0x1f5bf90); }
    [Rva(0x1f5c5a0)] public static string GetSandboxV2NodeTypeIconHubPath(string topicId) { throw new NoImpl(0x1f5c5a0); }
    [Rva(0x1f5cc60)] public static string GetSandboxV2WeatherIconHubPath(string topicId) { throw new NoImpl(0x1f5cc60); }
    [Rva(0x1f5cbf0)] public static string GetSandboxV2WeatherClassIconHubPath(string topicId) { throw new NoImpl(0x1f5cbf0); }
    [Rva(0x1f5c4c0)] public static string GetSandboxV2MatIconHubPath(string topicId) { throw new NoImpl(0x1f5c4c0); }
    [Rva(0x1f5bb90)] public static string GetSandboxV2BasementFunctionIconHubPath() { throw new NoImpl(0x1f5bb90); }
    [Rva(0x1f5c3c0)] public static string GetSandboxV2MapPreviewSpriteFolderPath() { throw new NoImpl(0x1f5c3c0); }
    [Rva(0x1f5c440)] public static string GetSandboxV2MapPreviewSpritePath(string topicId, string stageId) { throw new NoImpl(0x1f5c440); }
    [Rva(0x1f5cac0)] public static string GetSandboxV2ScienceHubPath(string topicId) { throw new NoImpl(0x1f5cac0); }
    [Rva(0x1f5c530)] public static string GetSandboxV2MiscHubPath(string topicId) { throw new NoImpl(0x1f5c530); }
    [Rva(0x1f5c150)] public static string GetSandboxV2FloatHubPath(string topicId) { throw new NoImpl(0x1f5c150); }
    [Rva(0x1f5c670)] public static string GetSandboxV2ProfessionIconHubPath() { throw new NoImpl(0x1f5c670); }
    [Rva(0x1f5c8e0)] public static string GetSandboxV2RarityIconHubPath() { throw new NoImpl(0x1f5c8e0); }
    [Rva(0x1f5c1c0)] public static string GetSandboxV2FoodAttributeIconHubPath() { throw new NoImpl(0x1f5c1c0); }
    [Rva(0x1f5bd70)] public static string GetSandboxV2CookFoodDialogPath() { throw new NoImpl(0x1f5bd70); }
    [Rva(0x1f5c940)] public static string GetSandboxV2RecipeMasteryDialogPath() { throw new NoImpl(0x1f5c940); }
    [Rva(0x1f5bdd0)] public static string GetSandboxV2CrossDayCalcDetailDialogPath() { throw new NoImpl(0x1f5bdd0); }
    [Rva(0x1f5ccd0)] public static string GetSandboxV2WorkbenchMakeDialogPath() { throw new NoImpl(0x1f5ccd0); }
    [Rva(0x1f5c0e0)] public static string GetSandboxV2EventIconPath(string topicId) { throw new NoImpl(0x1f5c0e0); }
    [Rva(0x1f5c610)] public static string GetSandboxV2NotifyPath() { throw new NoImpl(0x1f5c610); }
    [Rva(0x1f534c0)] public static string GetLowQCShopUnlockToastPath() { throw new NoImpl(0x1f534c0); }
    [Rva(0x1f5c9a0)] public static string GetSandboxV2RiftIconHubPath() { throw new NoImpl(0x1f5c9a0); }
    [Rva(0x1f5ca60)] public static string GetSandboxV2RiftTeamIconHubPath() { throw new NoImpl(0x1f5ca60); }
    [Rva(0x1f5ca00)] public static string GetSandboxV2RiftTeamBgHubPath() { throw new NoImpl(0x1f5ca00); }
    [Rva(0x1f5bcb0)] public static string GetSandboxV2ConfirmDialogPath() { throw new NoImpl(0x1f5bcb0); }
    [Rva(0x1f5bd10)] public static string GetSandboxV2ConfirmDialogViewPath() { throw new NoImpl(0x1f5bd10); }
    [Rva(0x1f5c220)] public static string GetSandboxV2GainItemDialogPath() { throw new NoImpl(0x1f5c220); }
    [Rva(0x1f5c280)] public static string GetSandboxV2GainItemViewPrefabPath() { throw new NoImpl(0x1f5c280); }
    [Rva(0x1f5bc50)] public static string GetSandboxV2ConfirmDialogIconHubPath() { throw new NoImpl(0x1f5bc50); }
    [Rva(0x1f5c2e0)] public static string GetSandboxV2HudPluginPath() { throw new NoImpl(0x1f5c2e0); }
    [Rva(0x1f5c000)] public static string GetSandboxV2DungeonZoneUnlockDialogPath(string topicId) { throw new NoImpl(0x1f5c000); }
    [Rva(0x1f5bf20)] public static string GetSandboxV2DungeonQuestStatusDialogPath(string topicId) { throw new NoImpl(0x1f5bf20); }
    [Rva(0x1f5c070)] public static string GetSandboxV2EntryChallengeRewardDialogPath(string topicId) { throw new NoImpl(0x1f5c070); }
    [Rva(0x1f5d960)] public static string GetSandboxV3HudPluginPath() { throw new NoImpl(0x1f5d960); }
    [Rva(0x1f5d240)] public static string GetSandboxV3CommonItemIcon() { throw new NoImpl(0x1f5d240); }
    [Rva(0x1f5dac0)] public static string GetSandboxV3MapTileSpriteHubPath(string topicId) { throw new NoImpl(0x1f5dac0); }
    [Rva(0x1f5da40)] public static string GetSandboxV3MapTileBuildingPrefabPath(string topicId, string prefabId) { throw new NoImpl(0x1f5da40); }
    [Rva(0x1f5d9c0)] public static string GetSandboxV3MapBasementBuildingPrefabPath(string topicId, string wonderId) { throw new NoImpl(0x1f5d9c0); }
    [Rva(0x1f5db30)] public static string GetSandboxV3MapTileTextureDecoPrefabPath(string topicId, string prefabId) { throw new NoImpl(0x1f5db30); }
    [Rva(0x1f5dc20)] public static string GetSandboxV3MapZonePrefabPath(string topicId, string zoneId) { throw new NoImpl(0x1f5dc20); }
    [Rva(0x1f5dd00)] public static string GetSandboxV3NpcIconHubPath(string topicId) { throw new NoImpl(0x1f5dd00); }
    [Rva(0x1f5cd30)] public static string GetSandboxV3ArchiveNpcIconHubPath(string topicId) { throw new NoImpl(0x1f5cd30); }
    [Rva(0x1f5dbb0)] public static string GetSandboxV3MapViewStylePath(string topicId) { throw new NoImpl(0x1f5dbb0); }
    [Rva(0x1f5d650)] public static string GetSandboxV3DungeonMiscHubPath(string topicId) { throw new NoImpl(0x1f5d650); }
    [Rva(0x1f5d580)] public static string GetSandboxV3DungeonMapPreviewDialogPath() { throw new NoImpl(0x1f5d580); }
    [Rva(0x1f5d7e0)] public static string GetSandboxV3DungeonSwitchModeDialogPath() { throw new NoImpl(0x1f5d7e0); }
    [Rva(0x1f5d900)] public static string GetSandboxV3HarvestDialogPath() { throw new NoImpl(0x1f5d900); }
    [Rva(0x1f5d5e0)] public static string GetSandboxV3DungeonMapPreviewSpriteHubPath(string topicId) { throw new NoImpl(0x1f5d5e0); }
    [Rva(0x1f5d780)] public static string GetSandboxV3DungeonRewardPreviewDialogPath() { throw new NoImpl(0x1f5d780); }
    [Rva(0x1f5d520)] public static string GetSandboxV3DungeonDifficultyDialogPath() { throw new NoImpl(0x1f5d520); }
    [Rva(0x1f5d840)] public static string GetSandboxV3DungeonZoneUnlockDialogPath() { throw new NoImpl(0x1f5d840); }
    [Rva(0x1f5d720)] public static string GetSandboxV3DungeonQuestLineStartDialogPath() { throw new NoImpl(0x1f5d720); }
    [Rva(0x1f5d6c0)] public static string GetSandboxV3DungeonQuestLineFinishDialogPath() { throw new NoImpl(0x1f5d6c0); }
    [Rva(0x1f5ce00)] public static string GetSandboxV3BandIconHubPath(string topicId) { throw new NoImpl(0x1f5ce00); }
    [Rva(0x1f5d300)] public static string GetSandboxV3DayPassRecruitCharDetailPath() { throw new NoImpl(0x1f5d300); }
    [Rva(0x1f5d8a0)] public static string GetSandboxV3GapGuestItemViewPath() { throw new NoImpl(0x1f5d8a0); }
    [Rva(0x1f5cda0)] public static string GetSandboxV3BagPanelDialogPath() { throw new NoImpl(0x1f5cda0); }
    [Rva(0x1f5d1e0)] public static string GetSandboxV3CommonItemCardPath() { throw new NoImpl(0x1f5d1e0); }
    [Rva(0x1f5d0b0)] public static string GetSandboxV3BattleTaskListDialogPath() { throw new NoImpl(0x1f5d0b0); }
    [Rva(0x1f5cf90)] public static string GetSandboxV3BattleMilestoneDialogPath() { throw new NoImpl(0x1f5cf90); }
    [Rva(0x1f5d180)] public static string GetSandboxV3BuildScoreDetailDialogPath() { throw new NoImpl(0x1f5d180); }
    [Rva(0x1f5cf30)] public static string GetSandboxV3BattleEmptyLevelName() { throw new NoImpl(0x1f5cf30); }
    [Rva(0x1f5d110)] public static string GetSandboxV3BuildLevelName(string buildLevelName) { throw new NoImpl(0x1f5d110); }
    [Rva(0x1f5dfc0)] public static string GetSandboxV3TopBarPath() { throw new NoImpl(0x1f5dfc0); }
    [Rva(0x1f5e080)] public static string GetSandboxV3WeatherIconPath() { throw new NoImpl(0x1f5e080); }
    [Rva(0x1f5d380)] public static string GetSandboxV3DayPassSettlementWeatherIconPath() { throw new NoImpl(0x1f5d380); }
    [Rva(0x1f5e0e0)] public static string GetSandboxV3WeatherPrefabPath(string weatherId) { throw new NoImpl(0x1f5e0e0); }
    [Rva(0x1f5df00)] public static string GetSandboxV3ToastBgHubPath() { throw new NoImpl(0x1f5df00); }
    [Rva(0x1f5df60)] public static string GetSandboxV3ToastIconHubPath() { throw new NoImpl(0x1f5df60); }
    [Rva(0x1f5dca0)] public static string GetSandboxV3NotifyPath() { throw new NoImpl(0x1f5dca0); }
    [Rva(0x1f5d050)] public static string GetSandboxV3BattleStartEndDlgPath() { throw new NoImpl(0x1f5d050); }
    [Rva(0x1f5d2a0)] public static string GetSandboxV3CommonResourceBarPath() { throw new NoImpl(0x1f5d2a0); }
    [Rva(0x1f5e020)] public static string GetSandboxV3TrapTagIconHubPath() { throw new NoImpl(0x1f5e020); }
    [Rva(0x1f5e150)] public static string GetSandboxV3WorkbenchDialogPath() { throw new NoImpl(0x1f5e150); }
    [Rva(0x1f5d4b0)] public static string GetSandboxV3DevelopmentNodeIconPath(string topicId) { throw new NoImpl(0x1f5d4b0); }
    [Rva(0x1f5d3e0)] public static string GetSandboxV3DefendMiscHubPath(string topicId) { throw new NoImpl(0x1f5d3e0); }
    [Rva(0x1f5d450)] public static string GetSandboxV3DefendRuleDialogPath() { throw new NoImpl(0x1f5d450); }
    [Rva(0x1f5ddd0)] public static string GetSandboxV3SettleModeIconHubPath(string topicId) { throw new NoImpl(0x1f5ddd0); }
    [Rva(0x1f5cff0)] public static string GetSandboxV3BattleShopDialogPath() { throw new NoImpl(0x1f5cff0); }
    [Rva(0x1f5ce70)] public static string GetSandboxV3BasementPreviewIconHubPath() { throw new NoImpl(0x1f5ce70); }
    [Rva(0x1f5ced0)] public static string GetSandboxV3BasementUpgradeDialogPath() { throw new NoImpl(0x1f5ced0); }
    [Rva(0x1f625c0)] public static string SandboxV3PowerStatsDialogPath() { throw new NoImpl(0x1f625c0); }
    [Rva(0x1f62560)] public static string SandboxV3ConvertBuildingInfoDialogPath() { throw new NoImpl(0x1f62560); }
    [Rva(0x1f5de40)] public static string GetSandboxV3TemplateShopResHolderPath() { throw new NoImpl(0x1f5de40); }
    [Rva(0x1f5dea0)] public static string GetSandboxV3TemplateShopTitlePath() { throw new NoImpl(0x1f5dea0); }
    [Rva(0x1f5dd70)] public static string GetSandboxV3ProcessSkillIconHubPath() { throw new NoImpl(0x1f5dd70); }
    [Rva(0x1f515e0)] public static string GetGroceryHomeLaunchIconHubPath() { throw new NoImpl(0x1f515e0); }
    [Rva(0x1f51640)] public static string GetGroceryShopIconHubPath() { throw new NoImpl(0x1f51640); }
    [Rva(0x1f51580)] public static string GetGroceryGoodIconHubPath() { throw new NoImpl(0x1f51580); }
    [Rva(0x1f53650)] public static string GetMainlineBpDynImageHubPath(string actId) { throw new NoImpl(0x1f53650); }
    [Rva(0x1f43f60)] public static string GetActAccessMainDynImagePath(string actId) { throw new NoImpl(0x1f43f60); }
    [Rva(0x1f60110)] public static string GetTeamQuestSharePath() { throw new NoImpl(0x1f60110); }
    [Rva(0x1f48220)] public static string GetActTeamQuestIconImagePath(string spriteId) { throw new NoImpl(0x1f48220); }
    [Rva(0x1f482c0)] public static string GetActTeamQuestLeftThemeImagePath(string actId) { throw new NoImpl(0x1f482c0); }
    [Rva(0x1f5f850)] public static string GetStageSixStarRuneSelectDialogPath() { throw new NoImpl(0x1f5f850); }
    [Rva(0x1f5f7f0)] public static string GetStageSixStarMilestoneDialogPath() { throw new NoImpl(0x1f5f7f0); }
    [Rva(0x1f5e890)] public static string GetSixStarPreviewPath() { throw new NoImpl(0x1f5e890); }
    [Rva(0x1f5e830)] public static string GetSixStarBattleFinishViewPath() { throw new NoImpl(0x1f5e830); }
    [Rva(0x1f5e950)] public static string GetSixStarStageButtonRankViewPath() { throw new NoImpl(0x1f5e950); }
    [Rva(0x1f5e8f0)] public static string GetSixStarStageButtonFogPath() { throw new NoImpl(0x1f5e8f0); }
    [Rva(0x1f5e9b0)] public static string GetSixStarStageDropRewardPanelPath() { throw new NoImpl(0x1f5e9b0); }
    [Rva(0x1f5ea10)] public static string GetSixStarStageMilestoneButtonPath() { throw new NoImpl(0x1f5ea10); }
    [Rva(0x1f57ae0)] public static string GetRecalRuneStageEntryViewPath() { throw new NoImpl(0x1f57ae0); }
    [Rva(0x1f57a20)] public static string GetRecalRuneRuneIconHubPath() { throw new NoImpl(0x1f57a20); }
    [Rva(0x1f579c0)] public static string GetRecalRuneCampLogoHubPath() { throw new NoImpl(0x1f579c0); }
    [Rva(0x1f57a80)] public static string GetRecalRuneSeasonPicHubPath() { throw new NoImpl(0x1f57a80); }
    [Rva(0x1f57960)] public static string GetRecalRuneBattleFinishPath() { throw new NoImpl(0x1f57960); }
    [Rva(0x1f53e00)] public static string GetMetaUIMapPreviewPrefabPath(string prefabId) { throw new NoImpl(0x1f53e00); }
    [Rva(0x1f53d20)] public static string GetMetaUIBattleFinishPrefabPath(string prefabKey) { throw new NoImpl(0x1f53d20); }
    [Rva(0x1f53d90)] public static string GetMetaUIFlashAlertPrafebPath(string prefabId) { throw new NoImpl(0x1f53d90); }
    [Rva(0x1f60c90)] public static string GetUISimpleDropdownEntryPath() { throw new NoImpl(0x1f60c90); }
    [Rva(0x1f60c30)] public static string GetUISimpleDropdownDialogPath() { throw new NoImpl(0x1f60c30); }
    [Rva(0x1f4e020)] public static string GetClimbTowerIconHubPath() { throw new NoImpl(0x1f4e020); }
    [Rva(0x1f4df00)] public static string GetClimbTowerBkgHubPath() { throw new NoImpl(0x1f4df00); }
    [Rva(0x1f4e080)] public static string GetClimbTowerStageButtonIconHubPath() { throw new NoImpl(0x1f4e080); }
    [Rva(0x1f4df60)] public static string GetClimbTowerCharMarkHubPath() { throw new NoImpl(0x1f4df60); }
    [Rva(0x1f4dea0)] public static string GetClimbTowerBattleFinishViewPath() { throw new NoImpl(0x1f4dea0); }
    [Rva(0x1f4dfc0)] public static string GetClimbTowerGodCardHubPath() { throw new NoImpl(0x1f4dfc0); }
    [Rva(0x1f5f4e0)] public static string GetStageCampaignZoneStageHubPath() { throw new NoImpl(0x1f5f4e0); }
    [Rva(0x1f4d100)] public static string GetCampaignSweepRulePath() { throw new NoImpl(0x1f4d100); }
    [Rva(0x1f4d0a0)] public static string GetCampaignBreakDetailDialogPath() { throw new NoImpl(0x1f4d0a0); }
    [Rva(0x1f4d040)] public static string GetCampaigeFastFinishBkgPath() { throw new NoImpl(0x1f4d040); }
    [Rva(0x1f57c60)] public static string GetRetroMapDecroPath(string retroId) { throw new NoImpl(0x1f57c60); }
    [Rva(0x1f57d50)] public static string GetRetroMiscFolderPath(string retroId) { throw new NoImpl(0x1f57d50); }
    [Rva(0x1f42030)] public static string GeMainMapDecroPath(string mainZoneId) { throw new NoImpl(0x1f42030); }
    [Rva(0x1f57dc0)] public static string GetRetroSquadHomePluginPath(string retroId) { throw new NoImpl(0x1f57dc0); }
    [Rva(0x1f57c00)] public static string GetRetroBlurBackHubPath() { throw new NoImpl(0x1f57c00); }
    [Rva(0x1f60050)] public static string GetSubProfessionHubPath() { throw new NoImpl(0x1f60050); }
    [Rva(0x1f60e10)] public static string GetUniEquipImgHubPath() { throw new NoImpl(0x1f60e10); }
    [Rva(0x1f60e70)] public static string GetUniEquipSmallImgHubPath() { throw new NoImpl(0x1f60e70); }
    [Rva(0x1f60f30)] public static string GetUniEquipTypeHubPath() { throw new NoImpl(0x1f60f30); }
    [Rva(0x1f60db0)] public static string GetUniEquipExtraTypeHubPath() { throw new NoImpl(0x1f60db0); }
    [Rva(0x1f60f90)] public static string GetUniEquipTypeShiningHubPath() { throw new NoImpl(0x1f60f90); }
    [Rva(0x1f60ed0)] public static string GetUniEquipTypeDirectionHubPath() { throw new NoImpl(0x1f60ed0); }
    [Rva(0x1f60ff0)] public static string GetUniEquipUnlockDialogPath() { throw new NoImpl(0x1f60ff0); }
    [Rva(0x1f4fb10)] public static string GetEffectLightPrefabPath() { throw new NoImpl(0x1f4fb10); }
    [Rva(0x1f4e4a0)] public static string GetCommonDotBkgPath() { throw new NoImpl(0x1f4e4a0); }
    [Rva(0x1f4e680)] public static string GetCommonItemDescDialogPath() { throw new NoImpl(0x1f4e680); }
    [Rva(0x1f4e560)] public static string GetCommonFlashAlertDialogPath() { throw new NoImpl(0x1f4e560); }
    [Rva(0x1f5f470)] public static string GetStageCampaginRule(string campaginId) { throw new NoImpl(0x1f5f470); }
    [Rva(0x1f55310)] public static string GetNumberPath() { throw new NoImpl(0x1f55310); }
    [Rva(0x1f4d7e0)] public static string GetCharAvatarHubPath() { throw new NoImpl(0x1f4d7e0); }
    [Rva(0x1f4e200)] public static string GetClueHubPath() { throw new NoImpl(0x1f4e200); }
    [Rva(0x1f50fe0)] public static string GetFurnitureGroupDetailHubPath(string path) { throw new NoImpl(0x1f50fe0); }
    [Rva(0x1f51050)] public static string GetFurnitureIconHubPath() { throw new NoImpl(0x1f51050); }
    [Rva(0x1f53580)] public static string GetMailUIBackHub() { throw new NoImpl(0x1f53580); }
    [Rva(0x1f5fcd0)] public static string GetStartBattleButton() { throw new NoImpl(0x1f5fcd0); }
    [Rva(0x1f5fd90)] public static string GetStoryReadTipsHub() { throw new NoImpl(0x1f5fd90); }
    [Rva(0x1f5fd30)] public static string GetStoryReadTipsDialogPath() { throw new NoImpl(0x1f5fd30); }
    [Rva(0x1f510b0)] public static string GetFurnitureThemeHubPath() { throw new NoImpl(0x1f510b0); }
    [Rva(0x1f53520)] public static string GetMailSenderAvatarHubPath() { throw new NoImpl(0x1f53520); }
    [Rva(0x1f5f720)] public static string GetStageMapPreviewPath() { throw new NoImpl(0x1f5f720); }
    [Rva(0x1f5f8b0)] public static string GetStageSpecialSizeMapPreviewPath(string spriteId) { throw new NoImpl(0x1f5f8b0); }
    [Rva(0x1f532e0)] public static string GetLogoHubPath() { throw new NoImpl(0x1f532e0); }
    [Rva(0x1f55cc0)] public static string GetProfessionTextPath() { throw new NoImpl(0x1f55cc0); }
    [Rva(0x1f4fb70)] public static string GetEliteHubPath() { throw new NoImpl(0x1f4fb70); }
    [Rva(0x1f55900)] public static string GetPotentialHubPath() { throw new NoImpl(0x1f55900); }
    [Rva(0x1f55c00)] public static string GetProfessionLargeHubPath() { throw new NoImpl(0x1f55c00); }
    [Rva(0x1f50f80)] public static string GetFriendAssistProfessionHubPath() { throw new NoImpl(0x1f50f80); }
    [Rva(0x1f55c60)] public static string GetProfessionNoShadowHubPath() { throw new NoImpl(0x1f55c60); }
    [Rva(0x1f55ae0)] public static string GetProfessionBigWhiteHubPath() { throw new NoImpl(0x1f55ae0); }
    [Rva(0x1f5edd0)] public static string GetSortTypeIconHubPath() { throw new NoImpl(0x1f5edd0); }
    [Rva(0x1f511d0)] public static string GetGachaDetailHubPath() { throw new NoImpl(0x1f511d0); }
    [Rva(0x1f53790)] public static string GetMapResourcePath() { throw new NoImpl(0x1f53790); }
    [Rva(0x1f53730)] public static string GetMapCommonResource() { throw new NoImpl(0x1f53730); }
    [Rva(0x1f537f0)] public static string GetMapTextureOptimizerRecordsPath() { throw new NoImpl(0x1f537f0); }
    [Rva(0x1f51d30)] public static string GetHandBookGroupView(string groupId) { throw new NoImpl(0x1f51d30); }
    [Rva(0x1f51230)] public static string GetGachaPath(string poolId) { throw new NoImpl(0x1f51230); }
    [Rva(0x1f5ef50)] public static string GetSpecialGachaPath() { throw new NoImpl(0x1f5ef50); }
    [Rva(0x1f57fc0)] public static string GetReturnGachaPath() { throw new NoImpl(0x1f57fc0); }
    [Rva(0x1f5eef0)] public static string GetSpecialGachaMainImgHubPath() { throw new NoImpl(0x1f5eef0); }
    [Rva(0x1f5ee30)] public static string GetSpecialGachaCharListDialogPath() { throw new NoImpl(0x1f5ee30); }
    [Rva(0x1f5ee90)] public static string GetSpecialGachaIntroDialogPath() { throw new NoImpl(0x1f5ee90); }
    [Rva(0x1f4eab0)] public static string GetCostItemDialogPath() { throw new NoImpl(0x1f4eab0); }
    [Rva(0x1f5f2e0)] public static string GetSpecified6GachaPath() { throw new NoImpl(0x1f5f2e0); }
    [Rva(0x1f4dde0)] public static string GetClassicGachaPath() { throw new NoImpl(0x1f4dde0); }
    [Rva(0x1f51170)] public static string GetGachaCostAdditionPath() { throw new NoImpl(0x1f51170); }
    [Rva(0x1f4dd80)] public static string GetClassicGachaPackPath() { throw new NoImpl(0x1f4dd80); }
    [Rva(0x1f4de40)] public static string GetClassicGachaRulePicPath() { throw new NoImpl(0x1f4de40); }
    [Rva(0x1f4dc00)] public static string GetClassicCharSelectDialogPath() { throw new NoImpl(0x1f4dc00); }
    [Rva(0x1f4dcc0)] public static string GetClassicFesInitViewPath() { throw new NoImpl(0x1f4dcc0); }
    [Rva(0x1f4dd20)] public static string GetClassicFesUpTitleViewPath() { throw new NoImpl(0x1f4dd20); }
    [Rva(0x1f4dba0)] public static string GetChooseCharDialogPath() { throw new NoImpl(0x1f4dba0); }
    [Rva(0x1f558a0)] public static string GetPortraitChooseCharDialogPath() { throw new NoImpl(0x1f558a0); }
    [Rva(0x1f4dc60)] public static string GetClassicCharSelectRuleDialogPath() { throw new NoImpl(0x1f4dc60); }
    [Rva(0x1f4e740)] public static string GetCommonSingleChooseCharGroupPath() { throw new NoImpl(0x1f4e740); }
    [Rva(0x1f4e440)] public static string GetCommonChooseCharRowCompPath() { throw new NoImpl(0x1f4e440); }
    [Rva(0x1f4e5c0)] public static string GetCommonInviteDialogPath() { throw new NoImpl(0x1f4e5c0); }
    [Rva(0x1f4e3e0)] public static string GetCommonCharSelectMainViewPath() { throw new NoImpl(0x1f4e3e0); }
    [Rva(0x1f4e380)] public static string GetCommonCharSelectDefaultResPath() { throw new NoImpl(0x1f4e380); }
    [Rva(0x1f4e320)] public static string GetCommonCharSelectDefaultDetailAttrViewPath() { throw new NoImpl(0x1f4e320); }
    [Rva(0x1f5e360)] public static string GetShopRecommendHubPath(string recommendId) { throw new NoImpl(0x1f5e360); }
    [Rva(0x1f513a0)] public static string GetGiftPackageHubPath() { throw new NoImpl(0x1f513a0); }
    [Rva(0x1f51330)] public static string GetGiftPackageDisplayPanelPath(string panelType) { throw new NoImpl(0x1f51330); }
    [Rva(0x1f51400)] public static string GetGiftPackageTabIconHubPath() { throw new NoImpl(0x1f51400); }
    [Rva(0x1f51460)] public static string GetGiftPackageTabMarkerHubPath() { throw new NoImpl(0x1f51460); }
    [Rva(0x1f52eb0)] public static string GetLMTGSResPath(string resName) { throw new NoImpl(0x1f52eb0); }
    [Rva(0x1f5e400)] public static string GetShopRecommendPath(string typeId) { throw new NoImpl(0x1f5e400); }
    [Rva(0x1f48b70)] public static string GetAnnouncePath(string announceId) { throw new NoImpl(0x1f48b70); }
    [Rva(0x1f5ead0)] public static string GetSkinGroupPath(string skinGroupId) { throw new NoImpl(0x1f5ead0); }
    [Rva(0x1f62340)] public static string GetZoneWeeklyItemImage(string zoneId) { throw new NoImpl(0x1f62340); }
    [Rva(0x1f53250)] public static string GetLoadingIllustPath(string illustId) { throw new NoImpl(0x1f53250); }
    [Rva(0x1f531c0)] public static string GetLoadingDecorPath(string illustId) { throw new NoImpl(0x1f531c0); }
    [Rva(0x1f61e40)] public static string GetWorldTipsPath(string tipId) { throw new NoImpl(0x1f61e40); }
    [Rva(0x1f516a0)] public static string GetGuidebookPagePath(string pageId) { throw new NoImpl(0x1f516a0); }
    [Rva(0x1f51880)] public static string GetGuidebookTriggerPath(string configPath) { throw new NoImpl(0x1f51880); }
    [Rva(0x1f51730)] public static string GetGuidebookTextPrefabFolderPath(string prefabFolderName) { throw new NoImpl(0x1f51730); }
    [Rva(0x1f517a0)] public static string GetGuidebookTextPrefabPath(string prefabFolderName) { throw new NoImpl(0x1f517a0); }
    [Rva(0x1f4c9b0)] public static string GetBuildingBuffIconPath() { throw new NoImpl(0x1f4c9b0); }
    [Rva(0x1f4ca10)] public static string GetBuildingBuffImageConfigPath() { throw new NoImpl(0x1f4ca10); }
    [Rva(0x1f4ca70)] public static string GetBuildingBuffSkillIconPath() { throw new NoImpl(0x1f4ca70); }
    [Rva(0x1f4c950)] public static string GetBuildingArchIconHubPath() { throw new NoImpl(0x1f4c950); }
    [Rva(0x1f4cce0)] public static string GetBuildingReflectConfigPath() { throw new NoImpl(0x1f4cce0); }
    [Rva(0x1f51c70)] public static string GetHGReflectionShaderProfilePath() { throw new NoImpl(0x1f51c70); }
    [Rva(0x1f51520)] public static string GetGraphicCPULadderPath() { throw new NoImpl(0x1f51520); }
    [Rva(0x1f514c0)] public static string GetGraphicAntiAliasingPath() { throw new NoImpl(0x1f514c0); }
    [Rva(0x1f4cda0)] public static string GetBuildingStationRoomIconBkgHubPath() { throw new NoImpl(0x1f4cda0); }
    [Rva(0x1f4cf20)] public static string GetBuildingWSBonusHubPath() { throw new NoImpl(0x1f4cf20); }
    [Rva(0x1f4cb30)] public static string GetBuildingDIYShopPath() { throw new NoImpl(0x1f4cb30); }
    [Rva(0x1f4cad0)] public static string GetBuildingClueIconPath() { throw new NoImpl(0x1f4cad0); }
    [Rva(0x1f4ce00)] public static string GetBuildingTradingOrderIconHubPath() { throw new NoImpl(0x1f4ce00); }
    [Rva(0x1f618e0)] public static string GetVisitorInfoDlgPath() { throw new NoImpl(0x1f618e0); }
    [Rva(0x1f53000)] public static string GetLastWeekRewardDlgPath() { throw new NoImpl(0x1f53000); }
    [Rva(0x1f4cb90)] public static string GetBuildingEmojiIconHubPath() { throw new NoImpl(0x1f4cb90); }
    [Rva(0x1f4cbf0)] public static string GetBuildingEmojiPrefabPath(string emojiId) { throw new NoImpl(0x1f4cbf0); }
    [Rva(0x1f4cec0)] public static string GetBuildingVOUIOrthoPrefabConfigPath() { throw new NoImpl(0x1f4cec0); }
    [Rva(0x1f4cd40)] public static string GetBuildingRoomPrefabConfigPath() { throw new NoImpl(0x1f4cd40); }
    [Rva(0x1f4ce60)] public static string GetBuildingUIOutlinksPath() { throw new NoImpl(0x1f4ce60); }
    [Rva(0x1f4cc80)] public static string GetBuildingRecyclePoolDetailDialogPath() { throw new NoImpl(0x1f4cc80); }
    [Rva(0x1f512a0)] public static string GetGachaWithSpecified6ResHolderPath(string gachaPoolId) { throw new NoImpl(0x1f512a0); }
    [Rva(0x1f48a20)] public static string GetActivityStagePath(string activityId) { throw new NoImpl(0x1f48a20); }
    [Rva(0x1f48450)] public static string GetActivityDynEntryPath(string activityId, string dynEntryId) { throw new NoImpl(0x1f48450); }
    [Rva(0x1f48920)] public static string GetActivityResHolderPath(string activityId) { throw new NoImpl(0x1f48920); }
    [Rva(0x1f48880)] public static string GetActivityPicGroupResHolderPath(string activityId, string displayId) { throw new NoImpl(0x1f48880); }
    [Rva(0x1f487e0)] public static string GetActivityPath(string activityId, string item) { throw new NoImpl(0x1f487e0); }
    [Rva(0x1f489b0)] public static string GetActivityResMissionPrefab(string activityId) { throw new NoImpl(0x1f489b0); }
    [Rva(0x1f485c0)] public static string GetActivityMilestonePrizePath() { throw new NoImpl(0x1f485c0); }
    [Rva(0x1f484f0)] public static string GetActivityItemIconHub() { throw new NoImpl(0x1f484f0); }
    [Rva(0x1f4ea50)] public static string GetCommonTimelyDropHolderPath() { throw new NoImpl(0x1f4ea50); }
    [Rva(0x1f607c0)] public static string GetTimelyDropHolderPath(string dropId) { throw new NoImpl(0x1f607c0); }
    [Rva(0x1f5e2d0)] public static string GetShopKeeperGraphicPath(string shopKeeperId) { throw new NoImpl(0x1f5e2d0); }
    [Rva(0x1f52220)] public static string GetHomeBannerZoneHubPath() { throw new NoImpl(0x1f52220); }
    [Rva(0x1f52160)] public static string GetHomeBannerGachaHubPath() { throw new NoImpl(0x1f52160); }
    [Rva(0x1f521c0)] public static string GetHomeBannerShopHubPath() { throw new NoImpl(0x1f521c0); }
    [Rva(0x1f53fc0)] public static string GetMissionDailyTabPath(string missionTagID) { throw new NoImpl(0x1f53fc0); }
    [Rva(0x1f535e0)] public static string GetMainMissionEndImagePath(string picId) { throw new NoImpl(0x1f535e0); }
    [Rva(0x1f55250)] public static string GetNewbieResFullOpenDlgPath() { throw new NoImpl(0x1f55250); }
    [Rva(0x1f5b6f0)] public static string GetSOCharMissionDialogPath() { throw new NoImpl(0x1f5b6f0); }
    [Rva(0x1f5b630)] public static string GetSOCharExpOverDlgViewPath() { throw new NoImpl(0x1f5b630); }
    [Rva(0x1f5b5d0)] public static string GetSOCharExpOverChangeCharDlgViewPath() { throw new NoImpl(0x1f5b5d0); }
    [Rva(0x1f5b690)] public static string GetSOCharListDlgPath() { throw new NoImpl(0x1f5b690); }
    [Rva(0x1f60ba0)] public static string GetUIEffectPath(string effectName) { throw new NoImpl(0x1f60ba0); }
    [Rva(0x1f53ac0)] public static string GetMedalIconPicHubPath() { throw new NoImpl(0x1f53ac0); }
    [Rva(0x1f53be0)] public static string GetMedalTitlePicHubPath() { throw new NoImpl(0x1f53be0); }
    [Rva(0x1f4eb70)] public static string GetCrisisShopBackHubPath() { throw new NoImpl(0x1f4eb70); }
    [Rva(0x1f4ebd0)] public static string GetCrisisShopSeasonBackHubPath() { throw new NoImpl(0x1f4ebd0); }
    [Rva(0x1f4ec30)] public static string GetCrisisStageSeasonResHolderPath(string seasonId) { throw new NoImpl(0x1f4ec30); }
    [Rva(0x1f48360)] public static string GetActivityAssetMapPath() { throw new NoImpl(0x1f48360); }
    [Rva(0x1f62680)] public static string UIPageControllerGetDynamicPageHubPath() { throw new NoImpl(0x1f62680); }
    [Rva(0x1f62620)] public static string StateEngineGetDynStateHubPath() { throw new NoImpl(0x1f62620); }
    [Rva(0x1f4f3b0)] public static string GetDataVersionFilePath() { throw new NoImpl(0x1f4f3b0); }
    [Rva(0x1f52f80)] public static string GetLMTGShopDetailPrefabPath() { throw new NoImpl(0x1f52f80); }
    [Rva(0x1f52f20)] public static string GetLMTGSShopButtonHub() { throw new NoImpl(0x1f52f20); }
    [Rva(0x1f5e470)] public static string GetShopRecommendTemplateGiftLogoPath() { throw new NoImpl(0x1f5e470); }
    [Rva(0x1f60670)] public static string GetTemplateShopRareBgHubPath() { throw new NoImpl(0x1f60670); }
    [Rva(0x1f52e50)] public static string GetItemRepoPanelObtainPrefabPath() { throw new NoImpl(0x1f52e50); }
    [Rva(0x1f52d90)] public static string GetItemRepoPanelApSupplyTipsPrefabPath() { throw new NoImpl(0x1f52d90); }
    [Rva(0x1f52df0)] public static string GetItemRepoPanelItemPackContentPath() { throw new NoImpl(0x1f52df0); }
    [Rva(0x1f52d30)] public static string GetItemRepoCommonDetailDlgPath() { throw new NoImpl(0x1f52d30); }
    [Rva(0x1f5fdf0)] public static string GetStoryReviewActivityImageHubPath() { throw new NoImpl(0x1f5fdf0); }
    [Rva(0x1f5fe50)] public static string GetStoryReviewMiniActivityImageHubPath() { throw new NoImpl(0x1f5fe50); }
    [Rva(0x1f5fff0)] public static string GetStoryReviewMiniStoryDetailImageHubPath() { throw new NoImpl(0x1f5fff0); }
    [Rva(0x1f5feb0)] public static string GetStoryReviewMiniStoryCharImageHubPath() { throw new NoImpl(0x1f5feb0); }
    [Rva(0x1f5ff10)] public static string GetStoryReviewMiniStoryCustomItemInfoPath(string storyGroupId) { throw new NoImpl(0x1f5ff10); }
    [Rva(0x1f5ff80)] public static string GetStoryReviewMiniStoryCustomLockBgPath(string storyGroupId) { throw new NoImpl(0x1f5ff80); }
    [Rva(0x1f53980)] public static string GetMedalDIYFramePath(string frameId) { throw new NoImpl(0x1f53980); }
    [Rva(0x1f539f0)] public static string GetMedalGroupFramePath(string groupId) { throw new NoImpl(0x1f539f0); }
    [Rva(0x1f53b80)] public static string GetMedalSuitBkgHubPath() { throw new NoImpl(0x1f53b80); }
    [Rva(0x1f53a60)] public static string GetMedalGroupViewPath() { throw new NoImpl(0x1f53a60); }
    [Rva(0x1f53b20)] public static string GetMedalSideBarListViewPath() { throw new NoImpl(0x1f53b20); }
    [Rva(0x1f58820)] public static string GetRoguelikeChoiceHubPath() { throw new NoImpl(0x1f58820); }
    [Rva(0x1f59340)] public static string GetRoguelikeGuidebookDungeonPath(string topicId) { throw new NoImpl(0x1f59340); }
    [Rva(0x1f59200)] public static string GetRoguelikeGuideBookSpDungeonPath(string topicId) { throw new NoImpl(0x1f59200); }
    [Rva(0x1f59270)] public static string GetRoguelikeGuidebookCharSelectCanStashPath(string topicId) { throw new NoImpl(0x1f59270); }
    [Rva(0x1f592e0)] public static string GetRoguelikeGuidebookDefaultCharSelectPath() { throw new NoImpl(0x1f592e0); }
    [Rva(0x1f59500)] public static string GetRoguelikeInitStyle(string topicId) { throw new NoImpl(0x1f59500); }
    [Rva(0x1f59ab0)] public static string GetRoguelikeMonthTaskStylePath(string topicId) { throw new NoImpl(0x1f59ab0); }
    [Rva(0x1f59a40)] public static string GetRoguelikeMonthSquadStylePath(string topicId) { throw new NoImpl(0x1f59a40); }
    [Rva(0x1f593b0)] public static string GetRoguelikeInitChoiceHubPath(string topicId) { throw new NoImpl(0x1f593b0); }
    [Rva(0x1f58f60)] public static string GetRoguelikeEndingIconAtlasPath(string topicId) { throw new NoImpl(0x1f58f60); }
    [Rva(0x1f59b90)] public static string GetRoguelikeRarityBarHubPath() { throw new NoImpl(0x1f59b90); }
    [Rva(0x1f55e60)] public static string GetRL02MutationRarityBarHubPath(string topicId) { throw new NoImpl(0x1f55e60); }
    [Rva(0x1f55df0)] public static string GetRL02EvolutionRarityBarHubPath(string topicId) { throw new NoImpl(0x1f55df0); }
    [Rva(0x1f59490)] public static string GetRoguelikeInitRelicIconHubPath(string topicId) { throw new NoImpl(0x1f59490); }
    [Rva(0x1f58740)] public static string GetRoguelikeBuffHubPath(string topicId) { throw new NoImpl(0x1f58740); }
    [Rva(0x1f58bf0)] public static string GetRoguelikeDefaultStartButtonPath() { throw new NoImpl(0x1f58bf0); }
    [Rva(0x1f58b90)] public static string GetRoguelikeDefaultMenuButtonHolderPath() { throw new NoImpl(0x1f58b90); }
    [Rva(0x1f5ad40)] public static string GetRoguelikeTopicMenuButtonHolderPath(string topicId) { throw new NoImpl(0x1f5ad40); }
    [Rva(0x1f59650)] public static string GetRoguelikeLevelBGHubPath(string topicId) { throw new NoImpl(0x1f59650); }
    [Rva(0x1f59730)] public static string GetRoguelikeMenuDifficultyIconAtlasPath(string topicId) { throw new NoImpl(0x1f59730); }
    [Rva(0x1f586d0)] public static string GetRoguelikeBossNodeIconPath(string topicId) { throw new NoImpl(0x1f586d0); }
    [Rva(0x1f5a940)] public static string GetRoguelikeTopicEndingSpriteHubPath(string topicId) { throw new NoImpl(0x1f5a940); }
    [Rva(0x1f59e20)] public static string GetRoguelikeScrollReportIconPath(string topicId) { throw new NoImpl(0x1f59e20); }
    [Rva(0x1f58660)] public static string GetRoguelikeBossNodeIconHolderPath(string topicId) { throw new NoImpl(0x1f58660); }
    [Rva(0x1f55d80)] public static string GetRL01FusionToastPath(string topicId) { throw new NoImpl(0x1f55d80); }
    [Rva(0x1f59fb0)] public static string GetRoguelikeShopJudgeDialogPath() { throw new NoImpl(0x1f59fb0); }
    [Rva(0x1f59f50)] public static string GetRoguelikeShopCostPanelPath() { throw new NoImpl(0x1f59f50); }
    [Rva(0x1f59ef0)] public static string GetRoguelikeShopBatchRecycleViewPath() { throw new NoImpl(0x1f59ef0); }
    [Rva(0x1f58950)] public static string GetRoguelikeCommonJudgeDialogPath(string topicId) { throw new NoImpl(0x1f58950); }
    [Rva(0x1f588e0)] public static string GetRoguelikeCommonCheckJudgeDialogPath(string topicId) { throw new NoImpl(0x1f588e0); }
    [Rva(0x1f55ed0)] public static string GetRL02ZoneLabelHubPath(string topicId) { throw new NoImpl(0x1f55ed0); }
    [Rva(0x1f56020)] public static string GetRL03ZoneIconHubPath(string topicId) { throw new NoImpl(0x1f56020); }
    [Rva(0x1f55fb0)] public static string GetRL03MiscHubPath(string topicId) { throw new NoImpl(0x1f55fb0); }
    [Rva(0x1f4f600)] public static string GetDefaultRoguelikeDungeonZonePath() { throw new NoImpl(0x1f4f600); }
    [Rva(0x1f58d30)] public static string GetRoguelikeDungeonCustomZonePath(string topicId) { throw new NoImpl(0x1f58d30); }
    [Rva(0x1f58da0)] public static string GetRoguelikeDungeonCustomZonePluginPath(string topicId) { throw new NoImpl(0x1f58da0); }
    [Rva(0x1f55f40)] public static string GetRL03BattleEndHpDecoPath(string topicId) { throw new NoImpl(0x1f55f40); }
    [Rva(0x1f596c0)] public static string GetRoguelikeMainTransitionViewPath(string topicId) { throw new NoImpl(0x1f596c0); }
    [Rva(0x1f5a0f0)] public static string GetRoguelikeSubTransitionPluginPath(string topicId) { throw new NoImpl(0x1f5a0f0); }
    [Rva(0x1f59040)] public static string GetRoguelikeExpeditionViewPath(string topicId) { throw new NoImpl(0x1f59040); }
    [Rva(0x1f59d40)] public static string GetRoguelikeSacrificeViewPath(string topicId) { throw new NoImpl(0x1f59d40); }
    [Rva(0x1f5a080)] public static string GetRoguelikeStashedTicketUseViewPath(string topicId) { throw new NoImpl(0x1f5a080); }
    [Rva(0x1f59cd0)] public static string GetRoguelikeRewardStyle(string topicId) { throw new NoImpl(0x1f59cd0); }
    [Rva(0x1f587b0)] public static string GetRoguelikeChallengePluginContext(string topicId) { throw new NoImpl(0x1f587b0); }
    [Rva(0x1f59810)] public static string GetRoguelikeModeForegroundPluginContext(string topicId) { throw new NoImpl(0x1f59810); }
    [Rva(0x1f58880)] public static string GetRoguelikeCommonCharCardViewPluginPath() { throw new NoImpl(0x1f58880); }
    [Rva(0x1f5a5c0)] public static string GetRoguelikeTopicCharCardViewPluginPath(string topicId) { throw new NoImpl(0x1f5a5c0); }
    [Rva(0x1f59c60)] public static string GetRoguelikeRewardItemExtraInfoPluginPath(string topicId) { throw new NoImpl(0x1f59c60); }
    [Rva(0x1f59120)] public static string GetRoguelikeFragmentWeightDialogPath(string topicId) { throw new NoImpl(0x1f59120); }
    [Rva(0x1f4e920)] public static string GetCommonSquadDefaultResHolderPath() { throw new NoImpl(0x1f4e920); }
    [Rva(0x1f4e8c0)] public static string GetCommonSquadDefaultLayoutViewPath() { throw new NoImpl(0x1f4e8c0); }
    [Rva(0x1f4e980)] public static string GetCommonSquadDefaultTopViewPath() { throw new NoImpl(0x1f4e980); }
    [Rva(0x1f4e860)] public static string GetCommonSquadCharCardPath() { throw new NoImpl(0x1f4e860); }
    [Rva(0x1f61050)] public static string GetVasebreakerSquadResHolderPath() { throw new NoImpl(0x1f61050); }
    [Rva(0x1f611a0)] public static string GetVasebreakerStickerToastPath() { throw new NoImpl(0x1f611a0); }
    [Rva(0x1f610b0)] public static string GetVasebreakerStageCardPath(string actId, string stageId) { throw new NoImpl(0x1f610b0); }
    [Rva(0x1f61130)] public static string GetVasebreakerStickerIconHubPath(string actId) { throw new NoImpl(0x1f61130); }
    [Rva(0x1f4d160)] public static string GetCampaignWorldMapPieceHubPath() { throw new NoImpl(0x1f4d160); }
    [Rva(0x1f4d220)] public static string GetCampaignZoneIconHubPath() { throw new NoImpl(0x1f4d220); }
    [Rva(0x1f4d1c0)] public static string GetCampaignZoneBkgHubPath() { throw new NoImpl(0x1f4d1c0); }
    [Rva(0x1f48620)] public static string GetActivityNewsContentPath(string activityId) { throw new NoImpl(0x1f48620); }
    [Rva(0x1f48770)] public static string GetActivityNewsTitlePath(string activityId) { throw new NoImpl(0x1f48770); }
    [Rva(0x1f48700)] public static string GetActivityNewsLogoPath(string activityId) { throw new NoImpl(0x1f48700); }
    [Rva(0x1f48690)] public static string GetActivityNewsLogoLargePath(string activityId) { throw new NoImpl(0x1f48690); }
    [Rva(0x1f48550)] public static string GetActivityKVPath(string activityId) { throw new NoImpl(0x1f48550); }
    [Rva(0x1f51cd0)] public static string GetHandBookBattleFinishViewPath() { throw new NoImpl(0x1f51cd0); }
    [Rva(0x1f557e0)] public static string GetPlayerAvatarPicHubPath() { throw new NoImpl(0x1f557e0); }
    [Rva(0x1f55840)] public static string GetPlayerAvatarViewPath() { throw new NoImpl(0x1f55840); }
    [Rva(0x1f60b40)] public static string GetUICommentedTextPrefabResPath() { throw new NoImpl(0x1f60b40); }
    [Rva(0x1f5fab0)] public static string GetStageZoneHomeEntryHub() { throw new NoImpl(0x1f5fab0); }
    [Rva(0x1f5fb10)] public static string GetStageZoneHomeThemeHub() { throw new NoImpl(0x1f5fb10); }
    [Rva(0x1f5fc70)] public static string GetStageZoneWeeklyHub() { throw new NoImpl(0x1f5fc70); }
    [Rva(0x1f52340)] public static string GetHomeMainlineResHolder(string zoneId) { throw new NoImpl(0x1f52340); }
    [Rva(0x1f5fa50)] public static string GetStageZoneGroupHolder() { throw new NoImpl(0x1f5fa50); }
    [Rva(0x1f5f540)] public static string GetStageChapterTitleBgHub() { throw new NoImpl(0x1f5f540); }
    [Rva(0x1f5f920)] public static string GetStageSpoilerDialog() { throw new NoImpl(0x1f5f920); }
    [Rva(0x1f48be0)] public static string GetAntiSpoilerDialog() { throw new NoImpl(0x1f48be0); }
    [Rva(0x1f5f5a0)] public static string GetStageDiffIconHub() { throw new NoImpl(0x1f5f5a0); }
    [Rva(0x1f536c0)] public static string GetMainlineBuffHubPath(string actId) { throw new NoImpl(0x1f536c0); }
    [Rva(0x1f5f220)] public static string GetSpecialStoryPath() { throw new NoImpl(0x1f5f220); }
    [Rva(0x1f50cf0)] public static string GetFloatParadeHubPath(string actId) { throw new NoImpl(0x1f50cf0); }
    [Rva(0x1f54bd0)] public static string GetMultipleBattleTimesViewPath() { throw new NoImpl(0x1f54bd0); }
    [Rva(0x1f59bf0)] public static string GetRoguelikeRelicConfirmDialog(string topicId) { throw new NoImpl(0x1f59bf0); }
    [Rva(0x1f59190)] public static string GetRoguelikeGainStashedTicketDialog(string topicId) { throw new NoImpl(0x1f59190); }
    [Rva(0x1f58ef0)] public static string GetRoguelikeEndingDialog(string topicId) { throw new NoImpl(0x1f58ef0); }
    [Rva(0x1f597a0)] public static string GetRoguelikeMissonFinishDialog(string topicId) { throw new NoImpl(0x1f597a0); }
    [Rva(0x1f59570)] public static string GetRoguelikeItemListDialog(string topicId) { throw new NoImpl(0x1f59570); }
    [Rva(0x1f58fd0)] public static string GetRoguelikeExpedReturnDialog(string topicId) { throw new NoImpl(0x1f58fd0); }
    [Rva(0x1f5b470)] public static string GetRoguelikeTraderReturnDialog() { throw new NoImpl(0x1f5b470); }
    [Rva(0x1f58b20)] public static string GetRoguelikeCostItemDialog(string topicId) { throw new NoImpl(0x1f58b20); }
    [Rva(0x1f5b4f0)] public static string GetRoguelikeTravelLeaveToastPath(string topicId) { throw new NoImpl(0x1f5b4f0); }
    [Rva(0x1f59880)] public static string GetRoguelikeMonthArchiveDialog(string topicId) { throw new NoImpl(0x1f59880); }
    [Rva(0x1f584f0)] public static string GetRogueTopicReportPath(string topicId) { throw new NoImpl(0x1f584f0); }
    [Rva(0x1f5a8d0)] public static string GetRoguelikeTopicEndingPath(string topicId) { throw new NoImpl(0x1f5a8d0); }
    [Rva(0x1f5a7f0)] public static string GetRoguelikeTopicEndingCharItemViewPluginPath(string topicId) { throw new NoImpl(0x1f5a7f0); }
    [Rva(0x1f5a860)] public static string GetRoguelikeTopicEndingControllerPath(string topicId) { throw new NoImpl(0x1f5a860); }
    [Rva(0x1f5a780)] public static string GetRoguelikeTopicEndBkgHubPath(string topicId) { throw new NoImpl(0x1f5a780); }
    [Rva(0x1f5a630)] public static string GetRoguelikeTopicChoiceViewPath(string topicId) { throw new NoImpl(0x1f5a630); }
    [Rva(0x1f5aab0)] public static string GetRoguelikeTopicFocusViewPath(string topicId) { throw new NoImpl(0x1f5aab0); }
    [Rva(0x1f5aa40)] public static string GetRoguelikeTopicFocusStatePluginPath(string topicId) { throw new NoImpl(0x1f5aa40); }
    [Rva(0x1f5b240)] public static string GetRoguelikeTopicSquadStatePluginPath(string topicId) { throw new NoImpl(0x1f5b240); }
    [Rva(0x1f5b0b0)] public static string GetRoguelikeTopicRollNodeDialogPath(string topicId) { throw new NoImpl(0x1f5b0b0); }
    [Rva(0x1f5b2b0)] public static string GetRoguelikeTopicTaskCompleteViewPath(string topicId) { throw new NoImpl(0x1f5b2b0); }
    [Rva(0x1f58e80)] public static string GetRoguelikeEffectManagerPath(string topicId) { throw new NoImpl(0x1f58e80); }
    [Rva(0x1f59b20)] public static string GetRoguelikeNodePrefabPath(string topicId) { throw new NoImpl(0x1f59b20); }
    [Rva(0x1f595e0)] public static string GetRoguelikeLayerPrefabPath(string topicId) { throw new NoImpl(0x1f595e0); }
    [Rva(0x1f590b0)] public static string GetRoguelikeFocusNodePrefabPath(string topicId) { throw new NoImpl(0x1f590b0); }
    [Rva(0x1f58e10)] public static string GetRoguelikeDungeonModulePath(string topicId) { throw new NoImpl(0x1f58e10); }
    [Rva(0x1f5a710)] public static string GetRoguelikeTopicDialogPluginPath(string topicId) { throw new NoImpl(0x1f5a710); }
    [Rva(0x1f58c50)] public static string GetRoguelikeDiceView(string topicId) { throw new NoImpl(0x1f58c50); }
    [Rva(0x1f5b390)] public static string GetRoguelikeTopicTotemBuffView(string topicId) { throw new NoImpl(0x1f5b390); }
    [Rva(0x1f5b400)] public static string GetRoguelikeTopicUseTotemDialog(string topicId) { throw new NoImpl(0x1f5b400); }
    [Rva(0x1f5ab90)] public static string GetRoguelikeTopicHubPath(string topicId) { throw new NoImpl(0x1f5ab90); }
    [Rva(0x1f5ab20)] public static string GetRoguelikeTopicFragmentDialogPath(string topicId) { throw new NoImpl(0x1f5ab20); }
    [Rva(0x1f566a0)] public static string GetRL04NodeUpgradeDialogPath(string topicId) { throw new NoImpl(0x1f566a0); }
    [Rva(0x1f56710)] public static string GetRL04NodeUpgradeSummaryDialogPath(string topicId) { throw new NoImpl(0x1f56710); }
    [Rva(0x1f565d0)] public static string GetRL04NodeUpgradeConfigPath(string topicId, RoguelikeEventType eventType) { throw new NoImpl(0x1f565d0); }
    [Rva(0x1f563a0)] public static string GetRL04FragmentDetailDialogPath(string topicId) { throw new NoImpl(0x1f563a0); }
    [Rva(0x1f56330)] public static string GetRL04FragmentCharSelectDialogPath(string topicId) { throw new NoImpl(0x1f56330); }
    [Rva(0x1f5a2b0)] public static string GetRoguelikeTopicAlchemyView(string topicId) { throw new NoImpl(0x1f5a2b0); }
    [Rva(0x1f56480)] public static string GetRL04FragmentItemCardPath(string topicId) { throw new NoImpl(0x1f56480); }
    [Rva(0x1f56410)] public static string GetRL04FragmentGainDialogPath(string topicId) { throw new NoImpl(0x1f56410); }
    [Rva(0x1f56560)] public static string GetRL04MiscHubPath(string topicId) { throw new NoImpl(0x1f56560); }
    [Rva(0x1f56780)] public static string GetRL04ZoneBgHubPath(string topicId) { throw new NoImpl(0x1f56780); }
    [Rva(0x1f56170)] public static string GetRL04BagWeightWorseToastPath(string topicId) { throw new NoImpl(0x1f56170); }
    [Rva(0x1f56100)] public static string GetRL04BagWeightUpgradeToastPath(string topicId) { throw new NoImpl(0x1f56100); }
    [Rva(0x1f564f0)] public static string GetRL04FragmentTypeIconHubPath(string topicId) { throw new NoImpl(0x1f564f0); }
    [Rva(0x1f561e0)] public static string GetRL04DifficultyIconAtlasPath(string topicId) { throw new NoImpl(0x1f561e0); }
    [Rva(0x1f56090)] public static string GetRL04AlchemyInDisasterToastPath(string topicId) { throw new NoImpl(0x1f56090); }
    [Rva(0x1f56250)] public static string GetRL04DisasterEnterNotifyPath(string topicId) { throw new NoImpl(0x1f56250); }
    [Rva(0x1f562c0)] public static string GetRL04DisasterLeaveNotifyPath(string topicId) { throw new NoImpl(0x1f562c0); }
    [Rva(0x1f5a240)] public static string GetRoguelikeSwapCopperViewPath(string topicId) { throw new NoImpl(0x1f5a240); }
    [Rva(0x1f58a40)] public static string GetRoguelikeCopperGuidebookTrigger(string topicId) { throw new NoImpl(0x1f58a40); }
    [Rva(0x1f5a1d0)] public static string GetRoguelikeSwapCopperResultDialogPath(string topicId) { throw new NoImpl(0x1f5a1d0); }
    [Rva(0x1f5a010)] public static string GetRoguelikeStashTicketDialogPath(string topicId) { throw new NoImpl(0x1f5a010); }
    [Rva(0x1f598f0)] public static string GetRoguelikeMonthSquadIndexFileNameFormat(string indexId) { throw new NoImpl(0x1f598f0); }
    [Rva(0x1f59960)] public static string GetRoguelikeMonthSquadIndexHubPath(string topicId) { throw new NoImpl(0x1f59960); }
    [Rva(0x1f599d0)] public static string GetRoguelikeMonthSquadNameHubPath(string topicId) { throw new NoImpl(0x1f599d0); }
    [Rva(0x1f58ab0)] public static string GetRoguelikeCopperResHolderPath(string topicId) { throw new NoImpl(0x1f58ab0); }
    [Rva(0x1f5a160)] public static string GetRoguelikeSwapCopperMenuButtonPluginPath(string topicId) { throw new NoImpl(0x1f5a160); }
    [Rva(0x1f58cc0)] public static string GetRoguelikeDrawCopperViewPath(string topicId) { throw new NoImpl(0x1f58cc0); }
    [Rva(0x1f56b60)] public static string GetRL05GainCopperDialogPath(string topicId) { throw new NoImpl(0x1f56b60); }
    [Rva(0x1f56860)] public static string GetRL05CommonToastPath(string topicId) { throw new NoImpl(0x1f56860); }
    [Rva(0x1f56e70)] public static string GetRL05WrathToastPath(string topicId) { throw new NoImpl(0x1f56e70); }
    [Rva(0x1f567f0)] public static string GetRL05CandleToastPath(string topicId) { throw new NoImpl(0x1f567f0); }
    [Rva(0x1f56a50)] public static string GetRL05EndingDialogBossIconHolderPath(string topicId) { throw new NoImpl(0x1f56a50); }
    [Rva(0x1f56cb0)] public static string GetRL05MiscHubPath(string topicId) { throw new NoImpl(0x1f56cb0); }
    [Rva(0x1f56ee0)] public static string GetRL05ZoneBgHubPath(string topicId) { throw new NoImpl(0x1f56ee0); }
    [Rva(0x1f56970)] public static string GetRL05CopperItemWithFramePath(string topicId) { throw new NoImpl(0x1f56970); }
    [Rva(0x1f569e0)] public static string GetRL05CopperPackageDialog(string topicId) { throw new NoImpl(0x1f569e0); }
    [Rva(0x1f56d90)] public static string GetRL05RedrawCopperDialogPath(string topicId) { throw new NoImpl(0x1f56d90); }
    [Rva(0x1f56ac0)] public static string GetRL05FreezeCopperDialogPath(string topicId) { throw new NoImpl(0x1f56ac0); }
    [Rva(0x1f568d0)] public static string GetRL05CopperExchangeialogPath(string topicId) { throw new NoImpl(0x1f568d0); }
    [Rva(0x1f56e00)] public static string GetRL05SpecialShopControllerPath(string topicId) { throw new NoImpl(0x1f56e00); }
    [Rva(0x1f58480)] public static string GetRl05FocusSkyShopPreviewDialogPath(string topicId) { throw new NoImpl(0x1f58480); }
    [Rva(0x1f56d20)] public static string GetRL05NodeStashedRecruitTipsPath(string topicId) { throw new NoImpl(0x1f56d20); }
    [Rva(0x1f56c40)] public static string GetRL05LeaveSkyZoneNotifyPath(string topicId) { throw new NoImpl(0x1f56c40); }
    [Rva(0x1f56bd0)] public static string GetRL05GildCompDialogPath(string topicId) { throw new NoImpl(0x1f56bd0); }
    [Rva(0x1f59db0)] public static string GetRoguelikeScrapResHolderPath(string topicId) { throw new NoImpl(0x1f59db0); }
    [Rva(0x1f571f0)] public static string GetRL06MiscHubPath(string topicId) { throw new NoImpl(0x1f571f0); }
    [Rva(0x1f57730)] public static string GetRL06ZoneBgTransitionPath(string topicId, string effectId) { throw new NoImpl(0x1f57730); }
    [Rva(0x1f57180)] public static string GetRL06GainScrapDialogPath(string topicId) { throw new NoImpl(0x1f57180); }
    [Rva(0x1f57490)] public static string GetRL06ScrapWarehouseDialogPath(string topicId) { throw new NoImpl(0x1f57490); }
    [Rva(0x1f572d0)] public static string GetRL06ScrapDetailDialogPath(string topicId) { throw new NoImpl(0x1f572d0); }
    [Rva(0x1f57110)] public static string GetRL06FocusViewShopDetailDialogPath(string topicId) { throw new NoImpl(0x1f57110); }
    [Rva(0x1f57420)] public static string GetRL06ScrapSideBarDialog(string topicId) { throw new NoImpl(0x1f57420); }
    [Rva(0x1f573b0)] public static string GetRL06ScrapShopSeedGrowAnimDialog(string topicId) { throw new NoImpl(0x1f573b0); }
    [Rva(0x1f577b0)] public static string GetRL06ZoneLavaLineHubPath(string topicId) { throw new NoImpl(0x1f577b0); }
    [Rva(0x1f575e0)] public static string GetRL06WeatherAreaTileHubPath(string topicId) { throw new NoImpl(0x1f575e0); }
    [Rva(0x1f576c0)] public static string GetRL06ZoneBannerHubPath(string topicId) { throw new NoImpl(0x1f576c0); }
    [Rva(0x1f57650)] public static string GetRL06WeatherClearBannerPath(string topicId) { throw new NoImpl(0x1f57650); }
    [Rva(0x1f57570)] public static string GetRL06SpecialBuoyAppearBannerPath(string topicId) { throw new NoImpl(0x1f57570); }
    [Rva(0x1f57500)] public static string GetRL06ShadvrDieBannerPath(string topicId) { throw new NoImpl(0x1f57500); }
    [Rva(0x1f56fc0)] public static string GetRL06CommonToastPath(string topicId) { throw new NoImpl(0x1f56fc0); }
    [Rva(0x1f57340)] public static string GetRL06ScrapShopControllerPath(string topicId) { throw new NoImpl(0x1f57340); }
    [Rva(0x1f570a0)] public static string GetRL06EmployShopControllerPath(string topicId) { throw new NoImpl(0x1f570a0); }
    [Rva(0x1f56f50)] public static string GetRL06CommonStepZeroDialogPath(string topicId) { throw new NoImpl(0x1f56f50); }
    [Rva(0x1f57260)] public static string GetRL06PortalStepZeroDialogPath(string topicId) { throw new NoImpl(0x1f57260); }
    [Rva(0x1f57820)] public static string GetRL06ZoneMissionTipPath(string topicId) { throw new NoImpl(0x1f57820); }
    [Rva(0x1f57030)] public static string GetRL06DoorAnimDialogPath(string topicId) { throw new NoImpl(0x1f57030); }
    [Rva(0x1f57890)] public static string GetRL06ZoneTransitionIconHubPath(string topicId) { throw new NoImpl(0x1f57890); }
    [Rva(0x1f54180)] public static string GetMixStoryBackMovie(string backId) { throw new NoImpl(0x1f54180); }
    [Rva(0x1f5f600)] public static string GetStageItemUseConfirmPanel() { throw new NoImpl(0x1f5f600); }
    [Rva(0x1f60760)] public static string GetTermDesciptionPrefabResPath() { throw new NoImpl(0x1f60760); }
    [Rva(0x1f4d900)] public static string GetCharmIconHubPath() { throw new NoImpl(0x1f4d900); }
    [Rva(0x1f42180)] public static string GetAVGShaderProfilePath() { throw new NoImpl(0x1f42180); }
    [Rva(0x1f42110)] public static string GetAVGMaterialSettingPath(string settingName) { throw new NoImpl(0x1f42110); }
    [Rva(0x1f44720)] public static string GetActArchiveComponentPath(string componentType) { throw new NoImpl(0x1f44720); }
    [Rva(0x1f44cc0)] public static string GetActArchiveImageHubPath() { throw new NoImpl(0x1f44cc0); }
    [Rva(0x1f44c60)] public static string GetActArchiveIlluImageHubPath() { throw new NoImpl(0x1f44c60); }
    [Rva(0x1f44d20)] public static string GetActArchiveItemTitleIconHubPath() { throw new NoImpl(0x1f44d20); }
    [Rva(0x1f44b90)] public static string GetActArchiveFileIlluImageHubPath() { throw new NoImpl(0x1f44b90); }
    [Rva(0x1f45200)] public static string GetActArchiveResHolderPath(string archiveId) { throw new NoImpl(0x1f45200); }
    [Rva(0x1f44480)] public static string GetActArchiveActivityEntryPath(string archiveId) { throw new NoImpl(0x1f44480); }
    [Rva(0x1f44d80)] public static string GetActArchiveLandmarkPath(string archiveId) { throw new NoImpl(0x1f44d80); }
    [Rva(0x1f44df0)] public static string GetActArchiveLogPath(string archiveId) { throw new NoImpl(0x1f44df0); }
    [Rva(0x1f44e60)] public static string GetActArchiveMusicPath(string archiveId) { throw new NoImpl(0x1f44e60); }
    [Rva(0x1f44ed0)] public static string GetActArchivePicPath(string archiveId) { throw new NoImpl(0x1f44ed0); }
    [Rva(0x1f446b0)] public static string GetActArchiveChatPath(string archiveId) { throw new NoImpl(0x1f446b0); }
    [Rva(0x1f453c0)] public static string GetActArchiveTrapPath(string archiveId) { throw new NoImpl(0x1f453c0); }
    [Rva(0x1f44560)] public static string GetActArchiveCapsulePath(string archiveId) { throw new NoImpl(0x1f44560); }
    [Rva(0x1f45190)] public static string GetActArchiveRelicPath(string archiveId) { throw new NoImpl(0x1f45190); }
    [Rva(0x1f45110)] public static string GetActArchiveRecordTextPath(string archiveId, string textId) { throw new NoImpl(0x1f45110); }
    [Rva(0x1f450a0)] public static string GetActArchiveRecordPicHubPath(string archiveId) { throw new NoImpl(0x1f450a0); }
    [Rva(0x1f44950)] public static string GetActArchiveEndbookBgPicHubPath(string archiveId) { throw new NoImpl(0x1f44950); }
    [Rva(0x1f449c0)] public static string GetActArchiveEndbookCardPicHubPath(string archiveId) { throw new NoImpl(0x1f449c0); }
    [Rva(0x1f44a30)] public static string GetActArchiveEndbookCardTitlePicHubPath(string archiveId) { throw new NoImpl(0x1f44a30); }
    [Rva(0x1f44aa0)] public static string GetActArchiveEndbookPath(string archiveId) { throw new NoImpl(0x1f44aa0); }
    [Rva(0x1f44b10)] public static string GetActArchiveEndbookTextPath(string archiveId, string textId) { throw new NoImpl(0x1f44b10); }
    [Rva(0x1f444f0)] public static string GetActArchiveBuffPath(string archiveId) { throw new NoImpl(0x1f444f0); }
    [Rva(0x1f452e0)] public static string GetActArchiveStoryPath(string archiveId) { throw new NoImpl(0x1f452e0); }
    [Rva(0x1f45350)] public static string GetActArchiveTotemPath(string archiveId) { throw new NoImpl(0x1f45350); }
    [Rva(0x1f44640)] public static string GetActArchiveChaosPath(string archiveId) { throw new NoImpl(0x1f44640); }
    [Rva(0x1f445d0)] public static string GetActArchiveChallengeBookPath(string archiveId) { throw new NoImpl(0x1f445d0); }
    [Rva(0x1f44410)] public static string GetActArchiveAchievementPath(string archiveId) { throw new NoImpl(0x1f44410); }
    [Rva(0x1f44fb0)] public static string GetActArchiveQuestPath(string archiveId) { throw new NoImpl(0x1f44fb0); }
    [Rva(0x1f44bf0)] public static string GetActArchiveFragmentPath(string archiveId) { throw new NoImpl(0x1f44bf0); }
    [Rva(0x1f448e0)] public static string GetActArchiveDisasterPath(string archiveId) { throw new NoImpl(0x1f448e0); }
    [Rva(0x1f44870)] public static string GetActArchiveDisasterIconHubPath(string topicId) { throw new NoImpl(0x1f44870); }
    [Rva(0x1f45020)] public static string GetActArchiveQuestZoneImgPath(string archiveId, string zonePicId) { throw new NoImpl(0x1f45020); }
    [Rva(0x1f44f40)] public static string GetActArchiveQuestAvgSelectDialogPath(string archiveId) { throw new NoImpl(0x1f44f40); }
    [Rva(0x1f45510)] public static string GetActArchiveWrathPath(string archiveId) { throw new NoImpl(0x1f45510); }
    [Rva(0x1f45580)] public static string GetActArchiveWrathSmallIconPath(string topicId) { throw new NoImpl(0x1f45580); }
    [Rva(0x1f454a0)] public static string GetActArchiveWrathLargeIconPath(string topicId) { throw new NoImpl(0x1f454a0); }
    [Rva(0x1f455f0)] public static string GetActArchiveWrathTitleImgPath(string topicId) { throw new NoImpl(0x1f455f0); }
    [Rva(0x1f44790)] public static string GetActArchiveCopperPath(string archiveId) { throw new NoImpl(0x1f44790); }
    [Rva(0x1f44800)] public static string GetActArchiveCopperTitlePath(string archiveId) { throw new NoImpl(0x1f44800); }
    [Rva(0x1f45270)] public static string GetActArchiveScrapPath(string archiveId) { throw new NoImpl(0x1f45270); }
    [Rva(0x1f45430)] public static string GetActArchiveWeatherPath(string archiveId) { throw new NoImpl(0x1f45430); }
    [Rva(0x1f4f580)] public static string GetDeepSeaZoneMapPath(string actId, string zoneId) { throw new NoImpl(0x1f4f580); }
    [Rva(0x1f4f4d0)] public static string GetDeepSeaZoneMapBarPath(bool isRetro, string groupId) { throw new NoImpl(0x1f4f4d0); }
    [Rva(0x1f4f410)] public static string GetDeepSeaRPPicHubPath() { throw new NoImpl(0x1f4f410); }
    [Rva(0x1f4c650)] public static string GetBossRushMapPreviewHubPath(string actId) { throw new NoImpl(0x1f4c650); }
    [Rva(0x1f4c7a0)] public static string GetBossRushStageMapPreviewHubPath(string actId) { throw new NoImpl(0x1f4c7a0); }
    [Rva(0x1f4b790)] public static string GetAutoChessStageMapPreviewPath(string actId, string mapId) { throw new NoImpl(0x1f4b790); }
    [Rva(0x1f4c880)] public static string GetBossRushTeamIconHubPath(string actId) { throw new NoImpl(0x1f4c880); }
    [Rva(0x1f4c810)] public static string GetBossRushTeamBuffHubPath(string actId) { throw new NoImpl(0x1f4c810); }
    [Rva(0x1f4c730)] public static string GetBossRushRewardImagePath(string actId) { throw new NoImpl(0x1f4c730); }
    [Rva(0x1f4c6c0)] public static string GetBossRushRelicIconHubPath(string actId) { throw new NoImpl(0x1f4c6c0); }
    [Rva(0x1f4f470)] public static string GetDeepSeaRPSpecialPicHubPath() { throw new NoImpl(0x1f4f470); }
    [Rva(0x1f52680)] public static string GetHomeThemePreviewHubPath() { throw new NoImpl(0x1f52680); }
    [Rva(0x1f524f0)] public static string GetHomeThemeArtMagazineDiyItemHubPath() { throw new NoImpl(0x1f524f0); }
    [Rva(0x1f525b0)] public static string GetHomeThemeDir() { throw new NoImpl(0x1f525b0); }
    [Rva(0x1f52610)] public static string GetHomeThemePath(string homeThemeId) { throw new NoImpl(0x1f52610); }
    [Rva(0x1f526e0)] public static string GetHomeThemeTimelinePath(string homeThemeId, bool isForward) { throw new NoImpl(0x1f526e0); }
    [Rva(0x1f52550)] public static string GetHomeThemeBlurCameraHolder() { throw new NoImpl(0x1f52550); }
    [Rva(0x1f54e10)] public static string GetNameCardSkinStyle(string skinId) { throw new NoImpl(0x1f54e10); }
    [Rva(0x1f60cf0)] public static string GetUISkillRangeDisplayDialog() { throw new NoImpl(0x1f60cf0); }
    [Rva(0x1f4e800)] public static string GetCommonSkillRangeButtonViewWhitePath() { throw new NoImpl(0x1f4e800); }
    [Rva(0x1f4e7a0)] public static string GetCommonSkillRangeButtonViewBlackPath() { throw new NoImpl(0x1f4e7a0); }
    [Rva(0x1f52040)] public static string GetHomeBackgroundPreviewHubPath() { throw new NoImpl(0x1f52040); }
    [Rva(0x1f51eb0)] public static string GetHomeBackgroundArtMagazineDiyItemHubPath() { throw new NoImpl(0x1f51eb0); }
    [Rva(0x1f51fe0)] public static string GetHomeBackgroundItemIconHubPath() { throw new NoImpl(0x1f51fe0); }
    [Rva(0x1f52280)] public static string GetHomeCharRotationPresetListViewDialogPath() { throw new NoImpl(0x1f52280); }
    [Rva(0x1f52410)] public static string GetHomePresetChangeSkinSelectDialogPath() { throw new NoImpl(0x1f52410); }
    [Rva(0x1f523b0)] public static string GetHomePresetChangeClearConfirmDialogPath() { throw new NoImpl(0x1f523b0); }
    [Rva(0x1f55780)] public static string GetPixelMapDrawDialogPath() { throw new NoImpl(0x1f55780); }
    [Rva(0x1f4d280)] public static string GetCarItemIconHubPath() { throw new NoImpl(0x1f4d280); }
    [Rva(0x1f51f80)] public static string GetHomeBackgroundDir() { throw new NoImpl(0x1f51f80); }
    [Rva(0x1f51f10)] public static string GetHomeBackgroundAssetsWrapperPath(string bgId) { throw new NoImpl(0x1f51f10); }
    [Rva(0x1f520a0)] public static string GetHomeBackgroundTimelinePath(string bgId, bool isForward) { throw new NoImpl(0x1f520a0); }
    [Rva(0x1f522e0)] public static string GetHomeCheckInCondTrigGPIconHubPath() { throw new NoImpl(0x1f522e0); }
    [Rva(0x1f51e00)] public static string GetHiddenStageDecodePath(string actId, bool isRetro) { throw new NoImpl(0x1f51e00); }
    [Rva(0x1f61f90)] public static string GetZoneRecordControllerPath(string zoneId) { throw new NoImpl(0x1f61f90); }
    [Rva(0x1f62250)] public static string GetZoneRecordStageEntryBtnPath(string zoneId) { throw new NoImpl(0x1f62250); }
    [Rva(0x1f47850)] public static string GetActCartBattleFinishViewPath() { throw new NoImpl(0x1f47850); }
    [Rva(0x1f4c5f0)] public static string GetBossRushBattleFinishViewPath() { throw new NoImpl(0x1f4c5f0); }
    [Rva(0x1f4d2e0)] public static string GetCarVoteNpcAvatarAtlasObjectPath() { throw new NoImpl(0x1f4d2e0); }
    [Rva(0x1f4d960)] public static string GetCheckInDynHubPath(string actId) { throw new NoImpl(0x1f4d960); }
    [Rva(0x1f4d9d0)] public static string GetCheckInRedpackHubPath(string actId) { throw new NoImpl(0x1f4d9d0); }
    [Rva(0x1f53c40)] public static string GetMeldingItemHubPath(string actId) { throw new NoImpl(0x1f53c40); }
    [Rva(0x1f54050)] public static string GetMissionItemHubPath(string actId) { throw new NoImpl(0x1f54050); }
    [Rva(0x1f527e0)] public static string GetHuntWikiHubPath(string actId) { throw new NoImpl(0x1f527e0); }
    [Rva(0x1f60830)] public static string GetToolHubPath(string actId) { throw new NoImpl(0x1f60830); }
    [Rva(0x1f53910)] public static string GetMealItemHubPath(string actId) { throw new NoImpl(0x1f53910); }
    [Rva(0x1f53cb0)] public static string GetMeldingRareHubPath(string actId) { throw new NoImpl(0x1f53cb0); }
    [Rva(0x1f54b60)] public static string GetMultiBattleTimesSelectDialogPath(string actId) { throw new NoImpl(0x1f54b60); }
    [Rva(0x1f58350)] public static string GetRhineCollectionIconPath() { throw new NoImpl(0x1f58350); }
    [Rva(0x1f507d0)] public static string GetFifthAnnivExploreValueGroupViewPrefab() { throw new NoImpl(0x1f507d0); }
    [Rva(0x1f50710)] public static string GetFifthAnnivExploreMissionDialog() { throw new NoImpl(0x1f50710); }
    [Rva(0x1f50650)] public static string GetFifthAnnivExploreGroupChooseConfirmDialog() { throw new NoImpl(0x1f50650); }
    [Rva(0x1f506b0)] public static string GetFifthAnnivExploreMapViewConfigPath() { throw new NoImpl(0x1f506b0); }
    [Rva(0x1f505f0)] public static string GetFifthAnnivExploreEndingIconHub() { throw new NoImpl(0x1f505f0); }
    [Rva(0x1f50770)] public static string GetFifthAnnivExploreQuitDialog() { throw new NoImpl(0x1f50770); }
    [Rva(0x1f533a0)] public static string GetLongTermCheckInDialogPath() { throw new NoImpl(0x1f533a0); }
    [Rva(0x1f53340)] public static string GetLongTermCheckInDetailDialogPath() { throw new NoImpl(0x1f53340); }
    [Rva(0x1f53460)] public static string GetLongTermCheckInReceiveDialogPath() { throw new NoImpl(0x1f53460); }
    [Rva(0x1f53400)] public static string GetLongTermCheckInHubPath() { throw new NoImpl(0x1f53400); }
    [Rva(0x1f57ba0)] public static string GetRecruitProbBtnPath() { throw new NoImpl(0x1f57ba0); }
    [Rva(0x1f52780)] public static string GetHotUpdateAgeTipsPath() { throw new NoImpl(0x1f52780); }
    [Rva(0x1f538b0)] public static string GetMatSpriteBlendRTPath() { throw new NoImpl(0x1f538b0); }
    [Rva(0x1f53850)] public static string GetMatGlassBlurPath() { throw new NoImpl(0x1f53850); }
    [Rva(0x1f5e270)] public static string GetShaderSkeletonZDistortedAlphaSplitLitPath() { throw new NoImpl(0x1f5e270); }
    [Rva(0x1f5e7d0)] public static string GetSiracusaMapChatAvatarHubPath() { throw new NoImpl(0x1f5e7d0); }
    [Rva(0x1f5e710)] public static string GetSiracusaCommentTitleHubPath() { throw new NoImpl(0x1f5e710); }
    [Rva(0x1f5e5f0)] public static string GetSiracusaCharCardItemHubPath() { throw new NoImpl(0x1f5e5f0); }
    [Rva(0x1f5e590)] public static string GetSiracusaCharCardHubPath() { throw new NoImpl(0x1f5e590); }
    [Rva(0x1f5e650)] public static string GetSiracusaCharCardUnlockDialogPath() { throw new NoImpl(0x1f5e650); }
    [Rva(0x1f5e530)] public static string GetSiracusaAreaUnlockDialogPath() { throw new NoImpl(0x1f5e530); }
    [Rva(0x1f5e6b0)] public static string GetSiracusaCharItalyNameHubPath() { throw new NoImpl(0x1f5e6b0); }
    [Rva(0x1f5e770)] public static string GetSiracusaFrameOperaHubPath() { throw new NoImpl(0x1f5e770); }
    [Rva(0x1f5e4d0)] public static string GetSiracusaAreaPointIconHubPath() { throw new NoImpl(0x1f5e4d0); }
    [Rva(0x1f62120)] public static string GetZoneRecordNotePath(string textPath) { throw new NoImpl(0x1f62120); }
    [Rva(0x1f62190)] public static string GetZoneRecordPicHubPath() { throw new NoImpl(0x1f62190); }
    [Rva(0x1f61f30)] public static string GetZoneRecordAllClaimBgAtlasPath() { throw new NoImpl(0x1f61f30); }
    [Rva(0x1f622c0)] public static string GetZoneRecordToughPicPath(string zoneId, string picName) { throw new NoImpl(0x1f622c0); }
    [Rva(0x1f621f0)] public static string GetZoneRecordRewardBuffDialogPath() { throw new NoImpl(0x1f621f0); }
    [Rva(0x1f62000)] public static string GetZoneRecordMissionDialogPath() { throw new NoImpl(0x1f62000); }
    [Rva(0x1f620c0)] public static string GetZoneRecordMissionNotifyPath() { throw new NoImpl(0x1f620c0); }
    [Rva(0x1f62060)] public static string GetZoneRecordMissionNotifyAtlasPath() { throw new NoImpl(0x1f62060); }
    [Rva(0x1f53e70)] public static string GetMissionArchiveBkgSpriteHubPath(string topicId) { throw new NoImpl(0x1f53e70); }
    [Rva(0x1f53f50)] public static string GetMissionArchiveLctSpriteHubPath(string topicId) { throw new NoImpl(0x1f53f50); }
    [Rva(0x1f53ee0)] public static string GetMissionArchiveControllerPath(string topicId) { throw new NoImpl(0x1f53ee0); }
    [Rva(0x1f5f400)] public static string GetStageAdditionalPanelPath(string zoneId) { throw new NoImpl(0x1f5f400); }
    [Rva(0x1f43480)] public static string GetAct4funCommentIconHubPath() { throw new NoImpl(0x1f43480); }
    [Rva(0x1f434e0)] public static string GetAct4funEmojiHubPath() { throw new NoImpl(0x1f434e0); }
    [Rva(0x1f43540)] public static string GetAct4funPhotoHubPath() { throw new NoImpl(0x1f43540); }
    [Rva(0x1f43d70)] public static string GetAct5funUserHeadIconHubPath() { throw new NoImpl(0x1f43d70); }
    [Rva(0x1f43dd0)] public static string GetAct6funCharBigPicHubPath() { throw new NoImpl(0x1f43dd0); }
    [Rva(0x1f43e30)] public static string GetAct6funCharPreviewSmallPicHubPath() { throw new NoImpl(0x1f43e30); }
    [Rva(0x1f43e90)] public static string GetAct7funCharSpinePath(string charId) { throw new NoImpl(0x1f43e90); }
    [Rva(0x1f43f00)] public static string GetAct7funNewsCharIconHubPath() { throw new NoImpl(0x1f43f00); }
    [Rva(0x1f47770)] public static string GetActBlessOnlyRemakeHorizontalItemPath(string actId) { throw new NoImpl(0x1f47770); }
    [Rva(0x1f477e0)] public static string GetActBlessOnlyRemakeVerticalItemPath(string actId) { throw new NoImpl(0x1f477e0); }
    [Rva(0x1f47700)] public static string GetActBlessOnlyRemakeBlessCollectionPath(string actId) { throw new NoImpl(0x1f47700); }
    [Rva(0x1f583b0)] public static string GetRhineProgressIconHubPath() { throw new NoImpl(0x1f583b0); }
    [Rva(0x1f58410)] public static string GetRhineResearchAreaBackPath(string areaId) { throw new NoImpl(0x1f58410); }
    [Rva(0x1f582d0)] public static string GetRhineArchAreaEngPath() { throw new NoImpl(0x1f582d0); }
    [Rva(0x1f5b010)] public static string GetRoguelikeTopicPath(string topicId, string relativePath) { throw new NoImpl(0x1f5b010); }
    [Rva(0x1f5b320)] public static string GetRoguelikeTopicTheme(string topicId) { throw new NoImpl(0x1f5b320); }
    [Rva(0x1f5acc0)] public static string GetRoguelikeTopicKVPath(string topicId, string kvId) { throw new NoImpl(0x1f5acc0); }
    [Rva(0x1f5af80)] public static string GetRoguelikeTopicOuterBuffViewPath(string topicId) { throw new NoImpl(0x1f5af80); }
    [Rva(0x1f5b1b0)] public static string GetRoguelikeTopicShopPluginPath(string topicId) { throw new NoImpl(0x1f5b1b0); }
    [Rva(0x1f589c0)] public static string GetRoguelikeCommonShopControllerPath() { throw new NoImpl(0x1f589c0); }
    [Rva(0x1f5b120)] public static string GetRoguelikeTopicScrollReportPluginPath(string topicId) { throw new NoImpl(0x1f5b120); }
    [Rva(0x1f5af20)] public static string GetRoguelikeTopicOuterBuffIconHubPath() { throw new NoImpl(0x1f5af20); }
    [Rva(0x1f5a6a0)] public static string GetRoguelikeTopicCommonOuterBuffIconHubPath(string topicId) { throw new NoImpl(0x1f5a6a0); }
    [Rva(0x1f5aeb0)] public static string GetRoguelikeTopicOuterBuffHighlightIconHubPath(string topicId) { throw new NoImpl(0x1f5aeb0); }
    [Rva(0x1f5ae40)] public static string GetRoguelikeTopicOuterBuffDecoAtlasPath(string topicId) { throw new NoImpl(0x1f5ae40); }
    [Rva(0x1f5a400)] public static string GetRoguelikeTopicCapsuleIconHubPath(string topicId) { throw new NoImpl(0x1f5a400); }
    [Rva(0x1f5a4e0)] public static string GetRoguelikeTopicChallengeModeInfoViewPath(string topicId) { throw new NoImpl(0x1f5a4e0); }
    [Rva(0x1f5a550)] public static string GetRoguelikeTopicChallengeThumbnailHubPath(string topicId) { throw new NoImpl(0x1f5a550); }
    [Rva(0x1f5a470)] public static string GetRoguelikeTopicChallengeModeDetailViewPath(string topicId) { throw new NoImpl(0x1f5a470); }
    [Rva(0x1f5a390)] public static string GetRoguelikeTopicBpGrandPrizeHubPath(string topicId) { throw new NoImpl(0x1f5a390); }
    [Rva(0x1f5a320)] public static string GetRoguelikeTopicBpGrandPrizeCardHubPath(string topicId) { throw new NoImpl(0x1f5a320); }
    [Rva(0x1f5a9b0)] public static string GetRoguelikeTopicEntryPath(string topicId) { throw new NoImpl(0x1f5a9b0); }
    [Rva(0x1f5ac00)] public static string GetRoguelikeTopicItemHubPath() { throw new NoImpl(0x1f5ac00); }
    [Rva(0x1f5ac60)] public static string GetRoguelikeTopicItemTinyHubPath() { throw new NoImpl(0x1f5ac60); }
    [Rva(0x1f5b560)] public static string GetRoguelikeUnderTex(string topicId) { throw new NoImpl(0x1f5b560); }
    [Rva(0x1f59420)] public static string GetRoguelikeInitGiftTypeTex(string topicId) { throw new NoImpl(0x1f59420); }
    [Rva(0x1f57b40)] public static string GetRecruitGrpHubPath() { throw new NoImpl(0x1f57b40); }
    [Rva(0x1f554f0)] public static string GetOuterRoguelikeEntryResHolder(string topicId, string displayId) { throw new NoImpl(0x1f554f0); }
    [Rva(0x1f5adb0)] public static string GetRoguelikeTopicMiscResHolderPath(string topicId) { throw new NoImpl(0x1f5adb0); }
    [Rva(0x1f59e90)] public static string GetRoguelikeSeedInputDialogPath() { throw new NoImpl(0x1f59e90); }
    [Rva(0x1f58560)] public static string GetRoguelikeActivityPrefabHolderPath(string topicId, string rlActId) { throw new NoImpl(0x1f58560); }
    [Rva(0x1f585e0)] public static string GetRoguelikeActivitySeedModeListDialogPath(string topicId, string rlActId) { throw new NoImpl(0x1f585e0); }
    [Rva(0x1f4c580)] public static string GetBattlePluginPath(string pluginName) { throw new NoImpl(0x1f4c580); }
    [Rva(0x1f4c1e0)] public static string GetBattleCameraPluginPath(string pluginName) { throw new NoImpl(0x1f4c1e0); }
    [Rva(0x1f4d3a0)] public static string GetCardAnimationPrefabPath(string cardId) { throw new NoImpl(0x1f4d3a0); }
    [Rva(0x1f4c4a0)] public static string GetBattleHudPluginPath(string pluginName) { throw new NoImpl(0x1f4c4a0); }
    [Rva(0x1f483c0)] public static string GetActivityDependentBattleHudPluginPath(string activityId) { throw new NoImpl(0x1f483c0); }
    [Rva(0x1f4c510)] public static string GetBattleMetaUIPluginPath(string pluginName) { throw new NoImpl(0x1f4c510); }
    [Rva(0x1f4c250)] public static string GetBattleCardEffectPluginPath(string pluginName) { throw new NoImpl(0x1f4c250); }
    [Rva(0x1f4c3e0)] public static string GetBattleFinishHomePath() { throw new NoImpl(0x1f4c3e0); }
    [Rva(0x1f4c320)] public static string GetBattleFinishCampSavePath() { throw new NoImpl(0x1f4c320); }
    [Rva(0x1f4c2c0)] public static string GetBattleFinishCampDisplayPath() { throw new NoImpl(0x1f4c2c0); }
    [Rva(0x1f4c440)] public static string GetBattleFinishLvlUpPath() { throw new NoImpl(0x1f4c440); }
    [Rva(0x1f4c380)] public static string GetBattleFinishCrisisView() { throw new NoImpl(0x1f4c380); }
    [Rva(0x1f4eb10)] public static string GetCrisisPointObjPath() { throw new NoImpl(0x1f4eb10); }
    [Rva(0x1f53080)] public static string GetLevelsMetaPath() { throw new NoImpl(0x1f53080); }
    [Rva(0x1f4c180)] public static string GetBakeMuzzleDataRootPath() { return "GameData/BakeMuzzleData"; }
    [Rva(0x1f58080)] public static string GetReturnMissionBkgHubPath() { throw new NoImpl(0x1f58080); }
    [Rva(0x1f57ea0)] public static string GetReturnAllOpenBkgHubPath() { throw new NoImpl(0x1f57ea0); }
    [Rva(0x1f57f60)] public static string GetReturnAllOpenIconHubPath() { throw new NoImpl(0x1f57f60); }
    [Rva(0x1f57f00)] public static string GetReturnAllOpenEntryHubPath() { throw new NoImpl(0x1f57f00); }
    [Rva(0x1f58140)] public static string GetReturnNewsItemImgHubPath() { throw new NoImpl(0x1f58140); }
    [Rva(0x1f58200)] public static string GetReturnNewsTypeIconHubPath() { throw new NoImpl(0x1f58200); }
    [Rva(0x1f581a0)] public static string GetReturnNewsTitleHubPath() { throw new NoImpl(0x1f581a0); }
    [Rva(0x1f580e0)] public static string GetReturnNewsBkgHubPath() { throw new NoImpl(0x1f580e0); }
    [Rva(0x1f58020)] public static string GetReturnGiftPackagePicHubPath() { throw new NoImpl(0x1f58020); }
    [Rva(0x1f4dac0)] public static string GetCheckinVideoImageHubPath(string actId) { throw new NoImpl(0x1f4dac0); }
    [Rva(0x1f4da40)] public static string GetCheckinVideoDynImageViewPath(string actId, string id) { throw new NoImpl(0x1f4da40); }
    [Rva(0x1f4db30)] public static string GetCheckinVideoRemakePrefabPath(string actId) { throw new NoImpl(0x1f4db30); }
    [Rva(0x1f58260)] public static string GetRewardOnlyImageHubPath(string actId) { throw new NoImpl(0x1f58260); }
    [Rva(0x1f4f2e0)] public static string GetCutinCharPath(string charName) { throw new NoImpl(0x1f4f2e0); }
    [Rva(0x1f4f270)] public static string GetCutinBackgroundPath(string bg) { throw new NoImpl(0x1f4f270); }
    [Rva(0x1f420a0)] public static string GetAVGMaskTemplatePath(string maskId) { throw new NoImpl(0x1f420a0); }
    [Rva(0x1f4f350)] public static string GetCutinControllerPath() { throw new NoImpl(0x1f4f350); }
    [Rva(0x1f43190)] public static string GetAct42D0AreaUnlockDialogPath(string actId) { throw new NoImpl(0x1f43190); }
    [Rva(0x1f43270)] public static string GetAct42D0EffectIconHubPath(string actId) { throw new NoImpl(0x1f43270); }
    [Rva(0x1f43200)] public static string GetAct42D0DisplayIconHubPath(string actId) { throw new NoImpl(0x1f43200); }
    [Rva(0x1f432e0)] public static string GetAct42D0RatingFlatIconHubPath(string actId) { throw new NoImpl(0x1f432e0); }
    [Rva(0x1f60ae0)] public static string GetTuningProductFormSegmentHubPath() { throw new NoImpl(0x1f60ae0); }
    [Rva(0x1f60a80)] public static string GetTuningProductCommonPicHubPath() { throw new NoImpl(0x1f60a80); }
    [Rva(0x1f60960)] public static string GetTuningChatResultDialogPath() { throw new NoImpl(0x1f60960); }
    [Rva(0x1f609c0)] public static string GetTuningInvestHubPath() { throw new NoImpl(0x1f609c0); }
    [Rva(0x1f60a20)] public static string GetTuningNotifyPath() { throw new NoImpl(0x1f60a20); }
    [Rva(0x1f4f030)] public static string GetCrisisV2StageLogoHubPath() { throw new NoImpl(0x1f4f030); }
    [Rva(0x1f4ed60)] public static string GetCrisisV2EntrySeasonResHolderPath(string seasonId) { throw new NoImpl(0x1f4ed60); }
    [Rva(0x1f4eea0)] public static string GetCrisisV2RuneIconHubPath() { throw new NoImpl(0x1f4eea0); }
    [Rva(0x1f4eca0)] public static string GetCrisisV2AreaBgHubPath() { throw new NoImpl(0x1f4eca0); }
    [Rva(0x1f4ef00)] public static string GetCrisisV2SeasonAtlasPath(string seasonId) { throw new NoImpl(0x1f4ef00); }
    [Rva(0x1f4edd0)] public static string GetCrisisV2LongTermHubPath(string seasonId) { throw new NoImpl(0x1f4edd0); }
    [Rva(0x1f4ee40)] public static string GetCrisisV2RankIconHubPath() { throw new NoImpl(0x1f4ee40); }
    [Rva(0x1f4ed00)] public static string GetCrisisV2BattleFinishViewPath() { throw new NoImpl(0x1f4ed00); }
    [Rva(0x1f4efd0)] public static string GetCrisisV2ShopBackViewPath() { throw new NoImpl(0x1f4efd0); }
    [Rva(0x1f4ef70)] public static string GetCrisisV2SeasonShopBackViewPath() { throw new NoImpl(0x1f4ef70); }
    [Rva(0x1f4abb0)] public static string GetAutoChessBondIconHubPath() { throw new NoImpl(0x1f4abb0); }
    [Rva(0x1f4ac70)] public static string GetAutoChessBuffIconHubPath() { throw new NoImpl(0x1f4ac70); }
    [Rva(0x1f4b550)] public static string GetAutoChessPrepareBkgPath() { throw new NoImpl(0x1f4b550); }
    [Rva(0x1f4ab50)] public static string GetAutoChessBondBoardIconHubPath() { throw new NoImpl(0x1f4ab50); }
    [Rva(0x1f4ac10)] public static string GetAutoChessBondPhaseIconHubPath() { throw new NoImpl(0x1f4ac10); }
    [Rva(0x1f4b0d0)] public static string GetAutoChessEnemyTypeIconHubPath() { throw new NoImpl(0x1f4b0d0); }
    [Rva(0x1f4b130)] public static string GetAutoChessGarrisonTypeIconHubPath() { throw new NoImpl(0x1f4b130); }
    [Rva(0x1f4b730)] public static string GetAutoChessStageInfoDialogPath() { throw new NoImpl(0x1f4b730); }
    [Rva(0x1f4a3d0)] public static string GetAutoChessBandIconHubPath() { throw new NoImpl(0x1f4a3d0); }
    [Rva(0x1f4b250)] public static string GetAutoChessModeIconHubPath() { throw new NoImpl(0x1f4b250); }
    [Rva(0x1f4b1f0)] public static string GetAutoChessMedalIconHubPath() { throw new NoImpl(0x1f4b1f0); }
    [Rva(0x1f4b4f0)] public static string GetAutoChessPlayerTitleIconHubPath() { throw new NoImpl(0x1f4b4f0); }
    [Rva(0x1f4add0)] public static string GetAutoChessCharEliteSpriteHubPath() { throw new NoImpl(0x1f4add0); }
    [Rva(0x1f4ae30)] public static string GetAutoChessCharRaritySpriteHubPath() { throw new NoImpl(0x1f4ae30); }
    [Rva(0x1f4ae90)] public static string GetAutoChessChessLevelSpriteHubPath() { throw new NoImpl(0x1f4ae90); }
    [Rva(0x1f4b670)] public static string GetAutoChessShopLevelSpriteHubPath() { throw new NoImpl(0x1f4b670); }
    [Rva(0x1f4b610)] public static string GetAutoChessShopItemIconHubPath() { throw new NoImpl(0x1f4b610); }
    [Rva(0x1f4b070)] public static string GetAutoChessDiyChooseLevelHubPath() { throw new NoImpl(0x1f4b070); }
    [Rva(0x1f4bf60)] public static string GetAutoChessVariantSkinHubPath() { throw new NoImpl(0x1f4bf60); }
    [Rva(0x1f4b810)] public static string GetAutoChessStylizedBondIconHubPath(string skinId) { throw new NoImpl(0x1f4b810); }
    [Rva(0x1f4b880)] public static string GetAutoChessStylizedBondIconViewItemPath(string skinId) { throw new NoImpl(0x1f4b880); }
    [Rva(0x1f4b960)] public static string GetAutoChessStylizedChessLevelIconHubPath(string skinId) { throw new NoImpl(0x1f4b960); }
    [Rva(0x1f4b8f0)] public static string GetAutoChessStylizedChessFrameHubPath(string skinId) { throw new NoImpl(0x1f4b8f0); }
    [Rva(0x1f4ba40)] public static string GetAutoChessStylizedShopLevelTextHubPath(string skinId) { throw new NoImpl(0x1f4ba40); }
    [Rva(0x1f4b9d0)] public static string GetAutoChessStylizedPlayerDetailShopLevelHubPath(string skinId) { throw new NoImpl(0x1f4b9d0); }
    [Rva(0x1f4be90)] public static string GetAutoChessVariantSkinEffectIconHubPath() { throw new NoImpl(0x1f4be90); }
    [Rva(0x1f4bd50)] public static string GetAutoChessVariantSkinAudioBgHubPath() { throw new NoImpl(0x1f4bd50); }
    [Rva(0x1f4b010)] public static string GetAutoChessConfirmDialogInPagePath() { throw new NoImpl(0x1f4b010); }
    [Rva(0x1f4b370)] public static string GetAutoChessNotifyToastPath() { throw new NoImpl(0x1f4b370); }
    [Rva(0x1f4a310)] public static string GetAutoChessBandChooseSelfDialogPath() { throw new NoImpl(0x1f4a310); }
    [Rva(0x1f4a370)] public static string GetAutoChessBandDetailDialogPath() { throw new NoImpl(0x1f4a370); }
    [Rva(0x1f4a550)] public static string GetAutoChessBattleUIGameStartDialogPath() { throw new NoImpl(0x1f4a550); }
    [Rva(0x1f4a9d0)] public static string GetAutoChessBattleUIRoundStartDialogPath() { throw new NoImpl(0x1f4a9d0); }
    [Rva(0x1f4a970)] public static string GetAutoChessBattleUIRoundResultDialogPath() { throw new NoImpl(0x1f4a970); }
    [Rva(0x1f4a790)] public static string GetAutoChessBattleUIHelpBattleDialogPath() { throw new NoImpl(0x1f4a790); }
    [Rva(0x1f4b5b0)] public static string GetAutoChessRoomMatchingDialogPath() { throw new NoImpl(0x1f4b5b0); }
    [Rva(0x1f4b6d0)] public static string GetAutoChessSoloMatchingDialogPath() { throw new NoImpl(0x1f4b6d0); }
    [Rva(0x1f4ad70)] public static string GetAutoChessCancelMatchDialogPath() { throw new NoImpl(0x1f4ad70); }
    [Rva(0x1f4b490)] public static string GetAutoChessPlayerShowcaseDialogPath() { throw new NoImpl(0x1f4b490); }
    [Rva(0x1f4aa90)] public static string GetAutoChessBattleUISettleEndingDialogPath() { throw new NoImpl(0x1f4aa90); }
    [Rva(0x1f4a490)] public static string GetAutoChessBattleUIBossPrepareWaitingDialogPath() { throw new NoImpl(0x1f4a490); }
    [Rva(0x1f4aa30)] public static string GetAutoChessBattleUISelfDeadDialogPath() { throw new NoImpl(0x1f4aa30); }
    [Rva(0x1f4a5b0)] public static string GetAutoChessBattleUIHUDBondDetailDialogPath() { throw new NoImpl(0x1f4a5b0); }
    [Rva(0x1f4a6d0)] public static string GetAutoChessBattleUIHUDPlayerInfoDialogPath() { throw new NoImpl(0x1f4a6d0); }
    [Rva(0x1f4a610)] public static string GetAutoChessBattleUIHUDBuffDialogPath() { throw new NoImpl(0x1f4a610); }
    [Rva(0x1f4a730)] public static string GetAutoChessBattleUIHUDSkillDetailDialogPath() { throw new NoImpl(0x1f4a730); }
    [Rva(0x1f4a670)] public static string GetAutoChessBattleUIHUDEnemyDialogPath() { throw new NoImpl(0x1f4a670); }
    [Rva(0x1f4afb0)] public static string GetAutoChessCommonReconnectMaskPath() { throw new NoImpl(0x1f4afb0); }
    [Rva(0x1f4af50)] public static string GetAutoChessCommonMissionViewHolderPath() { throw new NoImpl(0x1f4af50); }
    [Rva(0x1f4aef0)] public static string GetAutoChessCommonMissionResHolderPath() { throw new NoImpl(0x1f4aef0); }
    [Rva(0x1f4a4f0)] public static string GetAutoChessBattleUIEquipReplaceDialogPath() { throw new NoImpl(0x1f4a4f0); }
    [Rva(0x1f4a8b0)] public static string GetAutoChessBattleUIMultiSlotEquipReplaceDialogPath() { throw new NoImpl(0x1f4a8b0); }
    [Rva(0x1f4a430)] public static string GetAutoChessBattleUIBattleWaitingDialogPath() { throw new NoImpl(0x1f4a430); }
    [Rva(0x1f4a910)] public static string GetAutoChessBattleUIPlayerDetailDialogPath() { throw new NoImpl(0x1f4a910); }
    [Rva(0x1f4a7f0)] public static string GetAutoChessBattleUIHiddenBossPrepareDialogPath() { throw new NoImpl(0x1f4a7f0); }
    [Rva(0x1f4aaf0)] public static string GetAutoChessBattleUISingleBossPrepareDialogPath() { throw new NoImpl(0x1f4aaf0); }
    [Rva(0x1f4a850)] public static string GetAutoChessBattleUIMultiBossPrepareDialogPath() { throw new NoImpl(0x1f4a850); }
    [Rva(0x1f47620)] public static string GetActAutoChessSeasonLogoHubPath(string actId) { throw new NoImpl(0x1f47620); }
    [Rva(0x1f475a0)] public static string GetActAutoChessPermShopLogoPath(string actId, string logoId) { throw new NoImpl(0x1f475a0); }
    [Rva(0x1f4be20)] public static string GetAutoChessVariantSkinDir(string skinId) { throw new NoImpl(0x1f4be20); }
    [Rva(0x1f4bdb0)] public static string GetAutoChessVariantSkinConfigPath(string skinId) { throw new NoImpl(0x1f4bdb0); }
    [Rva(0x1f4bef0)] public static string GetAutoChessVariantSkinEffectPreviewConfigPath(string skinId) { throw new NoImpl(0x1f4bef0); }
    [Rva(0x1f4bfc0)] public static string GetAutoChessVariantSkinSectionPath(string skinId, string sectionId) { throw new NoImpl(0x1f4bfc0); }
    [Rva(0x1f4c040)] public static string GetAutoChessVariantSkinSpecialTrapDescPath(string skinId) { throw new NoImpl(0x1f4c040); }
    [Rva(0x1f4c0b0)] public static string GetAutoChessVariantSkinVoicePreviewSpinePath(string skinId) { throw new NoImpl(0x1f4c0b0); }
    [Rva(0x1f47690)] public static string GetActAutoChessZoneHomeResHolderPath(string actId) { throw new NoImpl(0x1f47690); }
    [Rva(0x1f4b190)] public static string GetAutoChessJoinRoomLoadingDialogPath() { throw new NoImpl(0x1f4b190); }
    [Rva(0x1f4b310)] public static string GetAutoChessModeSelectIconHubPath() { throw new NoImpl(0x1f4b310); }
    [Rva(0x1f4b2b0)] public static string GetAutoChessModeInfoTitleHubPath() { throw new NoImpl(0x1f4b2b0); }
    [Rva(0x1f4bc30)] public static string GetAutoChessTemplateShopTitlePath(string actId, string shopId) { throw new NoImpl(0x1f4bc30); }
    [Rva(0x1f4b430)] public static string GetAutoChessPermanentShopTitlePath() { throw new NoImpl(0x1f4b430); }
    [Rva(0x1f4bbb0)] public static string GetAutoChessTemplateShopResHolderPath(string actId, string shopId) { throw new NoImpl(0x1f4bbb0); }
    [Rva(0x1f4b3d0)] public static string GetAutoChessPermanentShopResHolderPath() { throw new NoImpl(0x1f4b3d0); }
    [Rva(0x1f4bb30)] public static string GetAutoChessTemplateShopProgressPath(string actId, string shopId) { throw new NoImpl(0x1f4bb30); }
    [Rva(0x1f4bab0)] public static string GetAutoChessTemplateShopGrandPrizePicPath(string actId, string picId) { throw new NoImpl(0x1f4bab0); }
    [Rva(0x1f47f30)] public static string GetActMultiV3SeasonResCollectorPath(string actId) { throw new NoImpl(0x1f47f30); }
    [Rva(0x1f47ec0)] public static string GetActMultiV3SeasonManualPhotoBgHubPath(string actId) { throw new NoImpl(0x1f47ec0); }
    [Rva(0x1f47b40)] public static string GetActMultiV3CharRarityIconHubPath() { throw new NoImpl(0x1f47b40); }
    [Rva(0x1f47da0)] public static string GetActMultiV3MapModeIconHubPath() { throw new NoImpl(0x1f47da0); }
    [Rva(0x1f47e00)] public static string GetActMultiV3MatchPosIconHubPath() { throw new NoImpl(0x1f47e00); }
    [Rva(0x1f47e60)] public static string GetActMultiV3NotifyPath() { throw new NoImpl(0x1f47e60); }
    [Rva(0x1f47c60)] public static string GetActMultiV3EffectIconHubPath() { throw new NoImpl(0x1f47c60); }
    [Rva(0x1f47ae0)] public static string GetActMultiV3BattleFinishViewPath() { throw new NoImpl(0x1f47ae0); }
    [Rva(0x1f48060)] public static string GetActMultiV3StageDetailDialogPath() { throw new NoImpl(0x1f48060); }
    [Rva(0x1f47fa0)] public static string GetActMultiV3SquadEffectInfoDialogPath() { throw new NoImpl(0x1f47fa0); }
    [Rva(0x1f481c0)] public static string GetActMultiV3StagePreviewSpriteHubPath() { throw new NoImpl(0x1f481c0); }
    [Rva(0x1f480c0)] public static string GetActMultiV3StageListInfoDialogPrefabPath() { throw new NoImpl(0x1f480c0); }
    [Rva(0x1f48140)] public static string GetActMultiV3StageListRewardDialogPrefabPath() { throw new NoImpl(0x1f48140); }
    [Rva(0x1f47c00)] public static string GetActMultiV3ConfirmDialogPath() { throw new NoImpl(0x1f47c00); }
    [Rva(0x1f47ba0)] public static string GetActMultiV3ConfirmDialogInPagePath() { throw new NoImpl(0x1f47ba0); }
    [Rva(0x1f47cc0)] public static string GetActMultiV3EntryBottomBarPrefabPath() { throw new NoImpl(0x1f47cc0); }
    [Rva(0x1f48000)] public static string GetActMultiV3StageBigPreviewHubPath() { throw new NoImpl(0x1f48000); }
    [Rva(0x1f47d40)] public static string GetActMultiV3InviteDialogPath() { throw new NoImpl(0x1f47d40); }
    [Rva(0x1f4d660)] public static string GetCarvingMaterialIconHubPath() { throw new NoImpl(0x1f4d660); }
    [Rva(0x1f4d4d0)] public static string GetCarvingDialogueDialogPath() { throw new NoImpl(0x1f4d4d0); }
    [Rva(0x1f4d410)] public static string GetCarvingConfirmDialogPath() { throw new NoImpl(0x1f4d410); }
    [Rva(0x1f4d470)] public static string GetCarvingDialogueCharAvatarHubPath() { throw new NoImpl(0x1f4d470); }
    [Rva(0x1f4d590)] public static string GetCarvingHomeChallengePrefabPath(string prefabId) { throw new NoImpl(0x1f4d590); }
    [Rva(0x1f4d6c0)] public static string GetCarvingNotifyPath() { throw new NoImpl(0x1f4d6c0); }
    [Rva(0x1f4d530)] public static string GetCarvingHandbookDialogPath() { throw new NoImpl(0x1f4d530); }
    [Rva(0x1f4d600)] public static string GetCarvingHomeIconHubPath() { throw new NoImpl(0x1f4d600); }
    [Rva(0x1f4d720)] public static string GetCarvingSettleDialogPath() { throw new NoImpl(0x1f4d720); }
    [Rva(0x1f50bc0)] public static string GetFireworkPlateSlotIconHubPath() { throw new NoImpl(0x1f50bc0); }
    [Rva(0x1f50900)] public static string GetFireworkCraftAnimalIconHubPath() { throw new NoImpl(0x1f50900); }
    [Rva(0x1f50c90)] public static string GetFireworkPlateViewPath() { throw new NoImpl(0x1f50c90); }
    [Rva(0x1f50b60)] public static string GetFireworkPlateSelectionViewPath() { throw new NoImpl(0x1f50b60); }
    [Rva(0x1f50aa0)] public static string GetFireworkPlateListViewPath() { throw new NoImpl(0x1f50aa0); }
    [Rva(0x1f509d0)] public static string GetFireworkFilledPlateListViewPath() { throw new NoImpl(0x1f509d0); }
    [Rva(0x1f50c20)] public static string GetFireworkPlateStylePath(string styleId) { throw new NoImpl(0x1f50c20); }
    [Rva(0x1f50890)] public static string GetFireworkBgPrefabPath(string bgId) { throw new NoImpl(0x1f50890); }
    [Rva(0x1f50a30)] public static string GetFireworkPlateListStylePath(string styleId) { throw new NoImpl(0x1f50a30); }
    [Rva(0x1f50b00)] public static string GetFireworkPlateNotifyViewPath() { throw new NoImpl(0x1f50b00); }
    [Rva(0x1f50830)] public static string GetFireworkAnimalNotifyViewPath() { throw new NoImpl(0x1f50830); }
    [Rva(0x1f50960)] public static string GetFireworkCraftPreviewSpritePath(string stageId) { throw new NoImpl(0x1f50960); }
    [Rva(0x1f51b50)] public static string GetGunTaskRewardDetailDialogPath() { throw new NoImpl(0x1f51b50); }
    [Rva(0x1f51bb0)] public static string GetGunTaskTokenDetailDialogPath() { throw new NoImpl(0x1f51bb0); }
    [Rva(0x1f51af0)] public static string GetGunTaskNumIconHub() { throw new NoImpl(0x1f51af0); }
    [Rva(0x1f51a30)] public static string GetGunTaskGunSmallIconHub() { throw new NoImpl(0x1f51a30); }
    [Rva(0x1f51c10)] public static string GetGunTaskTrustorAvatarLargeHub() { throw new NoImpl(0x1f51c10); }
    [Rva(0x1f51910)] public static string GetGunTaskAvatarPath() { throw new NoImpl(0x1f51910); }
    [Rva(0x1f51a90)] public static string GetGunTaskItemIconPath() { throw new NoImpl(0x1f51a90); }
    [Rva(0x1f51970)] public static string GetGunTaskCharBgPath() { throw new NoImpl(0x1f51970); }
    [Rva(0x1f519d0)] public static string GetGunTaskGunLargeImgPath() { throw new NoImpl(0x1f519d0); }
    [Rva(0x1f43420)] public static string GetAct45SideMailImgPath() { throw new NoImpl(0x1f43420); }
    [Rva(0x1f43350)] public static string GetAct45SideCharImgPath() { throw new NoImpl(0x1f43350); }
    [Rva(0x1f433b0)] public static string GetAct45SideDlgPath(string prefabName) { throw new NoImpl(0x1f433b0); }
    [Rva(0x1f4e9e0)] public static string GetCommonTemplateTrapHubPath(string domainId) { throw new NoImpl(0x1f4e9e0); }
    [Rva(0x1f606f0)] public static string GetTemplateTrapToastPrefabPath(string domainId) { throw new NoImpl(0x1f606f0); }
    [Rva(0x1f57e30)] public static string GetRetroTemplateTrapViewPrefabPath(string retroId) { throw new NoImpl(0x1f57e30); }
    [Rva(0x1f616f0)] public static string GetVecBreakV2SeasonResCollectorPath(string actId) { throw new NoImpl(0x1f616f0); }
    [Rva(0x1f617c0)] public static string GetVecBreakV2SquadBuffPrefabPath() { throw new NoImpl(0x1f617c0); }
    [Rva(0x1f61760)] public static string GetVecBreakV2SquadBuffIconHubPath() { throw new NoImpl(0x1f61760); }
    [Rva(0x1f61820)] public static string GetVecBreakV2StageAlphaOrderHubPath() { throw new NoImpl(0x1f61820); }
    [Rva(0x1f61260)] public static string GetVecBreakV2BossDecoIconHubPath() { throw new NoImpl(0x1f61260); }
    [Rva(0x1f61200)] public static string GetVecBreakV2AchvIconHubPath() { throw new NoImpl(0x1f61200); }
    [Rva(0x1f61620)] public static string GetVecBreakV2OffenseStageTowerNumberHubPath() { throw new NoImpl(0x1f61620); }
    [Rva(0x1f615c0)] public static string GetVecBreakV2OffenseStageTowerBossItemHubPath() { throw new NoImpl(0x1f615c0); }
    [Rva(0x1f61680)] public static string GetVecBreakV2OffenseTowerItemDecoViewPrefab(string levelLayout) { throw new NoImpl(0x1f61680); }
    [Rva(0x1f61500)] public static string GetVecBreakV2OffenseBattleFinishViewPath() { throw new NoImpl(0x1f61500); }
    [Rva(0x1f614a0)] public static string GetVecBreakV2NotifyPath() { throw new NoImpl(0x1f614a0); }
    [Rva(0x1f612c0)] public static string GetVecBreakV2BossIconHubPath() { throw new NoImpl(0x1f612c0); }
    [Rva(0x1f61560)] public static string GetVecBreakV2OffenseBossIconHubPath() { throw new NoImpl(0x1f61560); }
    [Rva(0x1f613e0)] public static string GetVecBreakV2DefenseBattleFinishViewPath() { throw new NoImpl(0x1f613e0); }
    [Rva(0x1f61320)] public static string GetVecBreakV2CharSelectCardViewPath() { throw new NoImpl(0x1f61320); }
    [Rva(0x1f61380)] public static string GetVecBreakV2CharSelectShuffleViewPath() { throw new NoImpl(0x1f61380); }
    [Rva(0x1f61440)] public static string GetVecBreakV2DefenseShareControllerPath() { throw new NoImpl(0x1f61440); }
    [Rva(0x1f48f20)] public static string GetArcadeZoneEntryHubPath() { throw new NoImpl(0x1f48f20); }
    [Rva(0x1f48d20)] public static string GetArcadeHomeZoneEntryHubPath() { throw new NoImpl(0x1f48d20); }
    [Rva(0x1f48df0)] public static string GetArcadeRankHubPath() { throw new NoImpl(0x1f48df0); }
    [Rva(0x1f48d80)] public static string GetArcadeMilestoneRewardPrefabPath(string actId) { throw new NoImpl(0x1f48d80); }
    [Rva(0x1f48f80)] public static string GetArcadeZoneInfoPath(string prefabId) { throw new NoImpl(0x1f48f80); }
    [Rva(0x1f48ec0)] public static string GetArcadeTopMenuPath() { throw new NoImpl(0x1f48ec0); }
    [Rva(0x1f48cb0)] public static string GetArcadeEntryLogoPath(string actId) { throw new NoImpl(0x1f48cb0); }
    [Rva(0x1f48c40)] public static string GetArcadeEntryAnimLogoHubPath(string actId) { throw new NoImpl(0x1f48c40); }
    [Rva(0x1f48e50)] public static string GetArcadeStatusViewPath(string prefabId) { throw new NoImpl(0x1f48e50); }
    [Rva(0x1f44120)] public static string GetActArcadeCommonBadgeBookIconHubPath() { throw new NoImpl(0x1f44120); }
    [Rva(0x1f44320)] public static string GetActArcadeUltimateBadgeBookIconHubPath(string actId) { throw new NoImpl(0x1f44320); }
    [Rva(0x1f44180)] public static string GetActArcadeCommonBadgeBookItemEffectPath(string effectId) { throw new NoImpl(0x1f44180); }
    [Rva(0x1f44390)] public static string GetActArcadeUltimateBadgeBookItemEffectPath(string actId, string effectId) { throw new NoImpl(0x1f44390); }
    [Rva(0x1f44000)] public static string GetActArcadeBadgeBookDetailDialogPath() { throw new NoImpl(0x1f44000); }
    [Rva(0x1f44260)] public static string GetActArcadeStageSelectScoreInfoDialogPath() { throw new NoImpl(0x1f44260); }
    [Rva(0x1f44060)] public static string GetActArcadeBadgeBookShareControllerPath() { throw new NoImpl(0x1f44060); }
    [Rva(0x1f440c0)] public static string GetActArcadeBattleFinishPath() { throw new NoImpl(0x1f440c0); }
    [Rva(0x1f442c0)] public static string GetActArcadeToastPath() { throw new NoImpl(0x1f442c0); }
    [Rva(0x1f441f0)] public static string GetActArcadeGuideBookTriggerPath(string subModeType) { throw new NoImpl(0x1f441f0); }
    [Rva(0x1f50100)] public static string GetEnemyDuelMilestoneRewardPrefab(string actId) { throw new NoImpl(0x1f50100); }
    [Rva(0x1f4fdc0)] public static string GetEnemyDuelEntryBackPrefab(string actId) { throw new NoImpl(0x1f4fdc0); }
    [Rva(0x1f4fe30)] public static string GetEnemyDuelEntryFrontPrefab(string actId) { throw new NoImpl(0x1f4fe30); }
    [Rva(0x1f4fea0)] public static string GetEnemyDuelEntrySpinePrefab(string actId) { throw new NoImpl(0x1f4fea0); }
    [Rva(0x1f4ff10)] public static string GetEnemyDuelEntryVideoPrefab(string actId) { throw new NoImpl(0x1f4ff10); }
    [Rva(0x1f50040)] public static string GetEnemyDuelMilestoneDailyDialog() { throw new NoImpl(0x1f50040); }
    [Rva(0x1f500a0)] public static string GetEnemyDuelMilestoneRewardDialog() { throw new NoImpl(0x1f500a0); }
    [Rva(0x1f4fd60)] public static string GetEnemyDuelEnterRoomDialog() { throw new NoImpl(0x1f4fd60); }
    [Rva(0x1f501e0)] public static string GetEnemyDuelModeBannerHubPath(string actId) { throw new NoImpl(0x1f501e0); }
    [Rva(0x1f50250)] public static string GetEnemyDuelModeBannerPreviewHubPath(string actId) { throw new NoImpl(0x1f50250); }
    [Rva(0x1f50320)] public static string GetEnemyDuelNotifyViewPath() { throw new NoImpl(0x1f50320); }
    [Rva(0x1f502c0)] public static string GetEnemyDuelNotifyBgPath() { throw new NoImpl(0x1f502c0); }
    [Rva(0x1f504b0)] public static string GetEnemyDuelSettlementImgHub(string actId) { throw new NoImpl(0x1f504b0); }
    [Rva(0x1f50380)] public static string GetEnemyDuelNpcAvatarHub(string actId) { throw new NoImpl(0x1f50380); }
    [Rva(0x1f50170)] public static string GetEnemyDuelModeAvatarHubPath(string actId) { throw new NoImpl(0x1f50170); }
    [Rva(0x1f4ffe0)] public static string GetEnemyDuelJudgeDialogPath() { throw new NoImpl(0x1f4ffe0); }
    [Rva(0x1f503f0)] public static string GetEnemyDuelOKDialogPath() { throw new NoImpl(0x1f503f0); }
    [Rva(0x1f4ff80)] public static string GetEnemyDuelGiveUpDialogPath() { throw new NoImpl(0x1f4ff80); }
    [Rva(0x1f50520)] public static string GetEnemyDuelStaffInfoPrefabPath(string tagType) { throw new NoImpl(0x1f50520); }
    [Rva(0x1f4fca0)] public static string GetEnemyDuelBattleFinishViewPath() { throw new NoImpl(0x1f4fca0); }
    [Rva(0x1f4fd00)] public static string GetEnemyDuelBattleFinishWaitDialogPath() { throw new NoImpl(0x1f4fd00); }
    [Rva(0x1f50450)] public static string GetEnemyDuelPrepareShowEntranceDialogPath() { throw new NoImpl(0x1f50450); }
    [Rva(0x1f421e0)] public static string GetAct1VHalfIdleBattleFinishRecover(string actId) { throw new NoImpl(0x1f421e0); }
    [Rva(0x1f42e80)] public static string GetAct1VHalfIdleStageIncomeDialogPath(string actId) { throw new NoImpl(0x1f42e80); }
    [Rva(0x1f42ef0)] public static string GetAct1VHalfIdleStageInfoDialogPath(string actId) { throw new NoImpl(0x1f42ef0); }
    [Rva(0x1f428e0)] public static string GetAct1VHalfIdleItemIconHubPath(string actId) { throw new NoImpl(0x1f428e0); }
    [Rva(0x1f42250)] public static string GetAct1VHalfIdleBattleItemIconHubPath(string actId) { throw new NoImpl(0x1f42250); }
    [Rva(0x1f42720)] public static string GetAct1VHalfIdleEquipIconHubPath(string actId) { throw new NoImpl(0x1f42720); }
    [Rva(0x1f42790)] public static string GetAct1VHalfIdleEquipRankHubPath(string actId) { throw new NoImpl(0x1f42790); }
    [Rva(0x1f42d30)] public static string GetAct1VHalfIdleRecruitPackageGachaDialogPath(string actId) { throw new NoImpl(0x1f42d30); }
    [Rva(0x1f42c50)] public static string GetAct1VHalfIdleRecruitNewbeeGachaDialogPath(string actId) { throw new NoImpl(0x1f42c50); }
    [Rva(0x1f42cc0)] public static string GetAct1VHalfIdleRecruitNormalGachaDialogPath(string actId) { throw new NoImpl(0x1f42cc0); }
    [Rva(0x1f42b70)] public static string GetAct1VHalfIdleRecruitDirectGachaDialogPath(string actId) { throw new NoImpl(0x1f42b70); }
    [Rva(0x1f42da0)] public static string GetAct1VHalfIdleRecruitResultDialogPath(string actId) { throw new NoImpl(0x1f42da0); }
    [Rva(0x1f42640)] public static string GetAct1VHalfIdleDirectGachaSelectDialogPath(string actId) { throw new NoImpl(0x1f42640); }
    [Rva(0x1f42be0)] public static string GetAct1VHalfIdleRecruitGachaPoolIconHubPath(string actId) { throw new NoImpl(0x1f42be0); }
    [Rva(0x1f42560)] public static string GetAct1VHalfIdleDepotStuffDialogPath(string actId) { throw new NoImpl(0x1f42560); }
    [Rva(0x1f425d0)] public static string GetAct1VHalfIdleDepotStuffItemDetailDialogPath(string actId) { throw new NoImpl(0x1f425d0); }
    [Rva(0x1f42410)] public static string GetAct1VHalfIdleDepotCharDialogPath(string actId) { throw new NoImpl(0x1f42410); }
    [Rva(0x1f424f0)] public static string GetAct1VHalfIdleDepotPlotDialogPath(string actId) { throw new NoImpl(0x1f424f0); }
    [Rva(0x1f42480)] public static string GetAct1VHalfIdleDepotPlotDetailDialogPath(string actId) { throw new NoImpl(0x1f42480); }
    [Rva(0x1f42a90)] public static string GetAct1VHalfIdlePlotIconHubPath(string actId) { throw new NoImpl(0x1f42a90); }
    [Rva(0x1f43120)] public static string GetAct1VHalfIdleZoneMapNormalStageButtonPath(string actId) { throw new NoImpl(0x1f43120); }
    [Rva(0x1f430b0)] public static string GetAct1VHalfIdleZoneMapHardStageButtonPath(string actId) { throw new NoImpl(0x1f430b0); }
    [Rva(0x1f42950)] public static string GetAct1VHalfIdleLargeProfessionIconHubPath(string actId) { throw new NoImpl(0x1f42950); }
    [Rva(0x1f42fd0)] public static string GetAct1VHalfIdleTechTreeNodeIconHubPath(string actId) { throw new NoImpl(0x1f42fd0); }
    [Rva(0x1f42f60)] public static string GetAct1VHalfIdleTechTreeDetailIconHubPath(string actId) { throw new NoImpl(0x1f42f60); }
    [Rva(0x1f42a30)] public static string GetAct1VHalfIdlePlotIconHubPath() { throw new NoImpl(0x1f42a30); }
    [Rva(0x1f42b00)] public static string GetAct1VHalfIdleRecruitDetailDialogPath(string actId) { throw new NoImpl(0x1f42b00); }
    [Rva(0x1f423a0)] public static string GetAct1VHalfIdleDepotBuffDetailDialogPath(string actId) { throw new NoImpl(0x1f423a0); }
    [Rva(0x1f43040)] public static string GetAct1VHalfIdleTextToastPath(string actId) { throw new NoImpl(0x1f43040); }
    [Rva(0x1f42870)] public static string GetAct1VHalfIdleItemCardTextToastPath(string actId) { throw new NoImpl(0x1f42870); }
    [Rva(0x1f429c0)] public static string GetAct1VHalfIdleLevelToastPath(string actId) { throw new NoImpl(0x1f429c0); }
    [Rva(0x1f426b0)] public static string GetAct1VHalfIdleEliteToastPath(string actId) { throw new NoImpl(0x1f426b0); }
    [Rva(0x1f42800)] public static string GetAct1VHalfIdleHarvestIncomeDialogPath(string actId) { throw new NoImpl(0x1f42800); }
    [Rva(0x1f42e10)] public static string GetAct1VHalfIdleSquadResHolderPath(string actId) { throw new NoImpl(0x1f42e10); }
    [Rva(0x1f422c0)] public static string GetAct1VHalfIdleCharSelectResHolderPath(string actId) { throw new NoImpl(0x1f422c0); }
    [Rva(0x1f42330)] public static string GetAct1VHalfIdleCommonJudgeDialogViewPath(string actId) { throw new NoImpl(0x1f42330); }
    [Rva(0x1f43610)] public static string GetAct54SideCommonCardItemPath(string actId) { throw new NoImpl(0x1f43610); }
    [Rva(0x1f435a0)] public static string GetAct54SideCardImgHubPath(string actId) { throw new NoImpl(0x1f435a0); }
    [Rva(0x1f43680)] public static string GetAct54SideCommonToastPath(string actId) { throw new NoImpl(0x1f43680); }
    [Rva(0x1f437d0)] public static string GetAct54SideNewCardGetPath(string actId) { throw new NoImpl(0x1f437d0); }
    [Rva(0x1f43840)] public static string GetAct54SideSpreadCardInfoDialogPath(string actId) { throw new NoImpl(0x1f43840); }
    [Rva(0x1f43760)] public static string GetAct54SideDivinationJudgeDialogPath(string actId) { throw new NoImpl(0x1f43760); }
    [Rva(0x1f436f0)] public static string GetAct54SideDivinationDialogPath(string actId) { throw new NoImpl(0x1f436f0); }
    [Rva(0x1f438b0)] public static string GetAct54SideSpreadCardNameItemPath(string actId) { throw new NoImpl(0x1f438b0); }
    [Rva(0x1f4f090)] public static string GetCrossAppShareBottomMenuDialogPath() { throw new NoImpl(0x1f4f090); }
    [Rva(0x1f54c90)] public static string GetNameCardPath() { throw new NoImpl(0x1f54c90); }
    [Rva(0x1f4f150)] public static string GetCrossAppShareNameCard() { throw new NoImpl(0x1f4f150); }
    [Rva(0x1f550d0)] public static string GetNameCardV2Path() { throw new NoImpl(0x1f550d0); }
    [Rva(0x1f54cf0)] public static string GetNameCardSecretarySkinSelectDialogPath() { throw new NoImpl(0x1f54cf0); }
    [Rva(0x1f551f0)] public static string GetNameCardWithQRDialogPath() { throw new NoImpl(0x1f551f0); }
    [Rva(0x1f54c30)] public static string GetNameCardOtherMedalGroupDialogPath() { throw new NoImpl(0x1f54c30); }
    [Rva(0x1f54d50)] public static string GetNameCardSelectMedalGroupItemPath() { throw new NoImpl(0x1f54d50); }
    [Rva(0x1f54db0)] public static string GetNameCardSelectMedalGroupTypeItemPath() { throw new NoImpl(0x1f54db0); }
    [Rva(0x1f55070)] public static string GetNameCardV2ModuleSelectContainerPath() { throw new NoImpl(0x1f55070); }
    [Rva(0x1f55000)] public static string GetNameCardV2ModulePrefabPath(string prefabName) { throw new NoImpl(0x1f55000); }
    [Rva(0x1f4f0f0)] public static string GetCrossAppShareNameCardV2Path() { throw new NoImpl(0x1f4f0f0); }
    [Rva(0x1f4f1b0)] public static string GetCrossAppShareSimpleNameCardV2Path() { throw new NoImpl(0x1f4f1b0); }
    [Rva(0x1f55190)] public static string GetNameCardV2SkinListItemPrefabPath() { throw new NoImpl(0x1f55190); }
    [Rva(0x1f54f40)] public static string GetNameCardV2EditResumeDialogPath() { throw new NoImpl(0x1f54f40); }
    [Rva(0x1f54e80)] public static string GetNameCardV2ArtMagazineDiyItemPath() { throw new NoImpl(0x1f54e80); }
    [Rva(0x1f54ee0)] public static string GetNameCardV2BackgroundImageViewPath() { throw new NoImpl(0x1f54ee0); }
    [Rva(0x1f54fa0)] public static string GetNameCardV2LongBgImageViewPath() { throw new NoImpl(0x1f54fa0); }
    [Rva(0x1f55130)] public static string GetNameCardV2ShortBgImageViewPath() { throw new NoImpl(0x1f55130); }
    [Rva(0x1f4fbd0)] public static string GetEmoticonResHolderPath(string themeId) { throw new NoImpl(0x1f4fbd0); }
    [Rva(0x1f5efb0)] public static string GetSpecialOperatorBoardBgHubPath() { throw new NoImpl(0x1f5efb0); }
    [Rva(0x1f5f1c0)] public static string GetSpecialOperatorTargetTypeIconHubPath() { throw new NoImpl(0x1f5f1c0); }
    [Rva(0x1f5f100)] public static string GetSpecialOperatorTargetBackTypeIconHubPath() { throw new NoImpl(0x1f5f100); }
    [Rva(0x1f5f160)] public static string GetSpecialOperatorTargetIdIconHubPath() { throw new NoImpl(0x1f5f160); }
    [Rva(0x1f5f010)] public static string GetSpecialOperatorBoardEliteIconHubPath() { throw new NoImpl(0x1f5f010); }
    [Rva(0x1f5f090)] public static string GetSpecialOperatorParticleEffectPath(string effectId) { throw new NoImpl(0x1f5f090); }
    [Rva(0x1f605f0)] public static string GetTemplateMissionRetroResPath(string retroId, string resName) { throw new NoImpl(0x1f605f0); }
    [Rva(0x1f60590)] public static string GetTemplateMissionCommonViewControllerPath() { throw new NoImpl(0x1f60590); }
    [Rva(0x1f601d0)] public static string GetTemplateMissionCommonBigRewardIllustCharViewPath() { throw new NoImpl(0x1f601d0); }
    [Rva(0x1f60290)] public static string GetTemplateMissionCommonBigRewardSkinViewPath() { throw new NoImpl(0x1f60290); }
    [Rva(0x1f60230)] public static string GetTemplateMissionCommonBigRewardPicRewardViewPath() { throw new NoImpl(0x1f60230); }
    [Rva(0x1f60530)] public static string GetTemplateMissionCommonTitleViewPath() { throw new NoImpl(0x1f60530); }
    [Rva(0x1f60350)] public static string GetTemplateMissionCommonCoinInfoViewPath() { throw new NoImpl(0x1f60350); }
    [Rva(0x1f602f0)] public static string GetTemplateMissionCommonClaimAllBtnViewPath() { throw new NoImpl(0x1f602f0); }
    [Rva(0x1f603b0)] public static string GetTemplateMissionCommonItemViewPath() { throw new NoImpl(0x1f603b0); }
    [Rva(0x1f60470)] public static string GetTemplateMissionCommonRewardActivityItemViewPath() { throw new NoImpl(0x1f60470); }
    [Rva(0x1f604d0)] public static string GetTemplateMissionCommonRewardBasicItemViewPath() { throw new NoImpl(0x1f604d0); }
    [Rva(0x1f60170)] public static string GetTemplateMissionCommonBgViewPath() { throw new NoImpl(0x1f60170); }
    [Rva(0x1f60410)] public static string GetTemplateMissionCommonListViewPath() { throw new NoImpl(0x1f60410); }
    [Rva(0x1f60900)] public static string GetTrainingCampStageIconHubPath() { throw new NoImpl(0x1f60900); }
    [Rva(0x1f608a0)] public static string GetTrainingCampStageBigIconHubPath() { throw new NoImpl(0x1f608a0); }
    [Rva(0x1f50e40)] public static string GetFoodHandbookItemNamePicHubPath(string actId) { throw new NoImpl(0x1f50e40); }
    [Rva(0x1f50dd0)] public static string GetFoodHandbookItemDescPicHubPath(string actId) { throw new NoImpl(0x1f50dd0); }
    [Rva(0x1f50eb0)] public static string GetFoodHandbookItemSmallIconHubPath(string actId) { throw new NoImpl(0x1f50eb0); }
    [Rva(0x1f50d60)] public static string GetFoodHandbookItemBigIconHubPath(string actId) { throw new NoImpl(0x1f50d60); }
    [Rva(0x1f626e0)] public static string WebWindowDialogOnly_GetWebWindowDialogPath() { throw new NoImpl(0x1f626e0); }
    [Rva(0x1f4bcb0)] public static string GetAutoChessUIPluginPath(string actId) { throw new NoImpl(0x1f4bcb0); }
    [Rva(0x1f4acd0)] public static string GetAutoChessCameraPluginPath(string actId) { throw new NoImpl(0x1f4acd0); }
    [Rva(0x1f4f720)] public static string GetDynAvatarResPath(string avatarId) { throw new NoImpl(0x1f4f720); }
    [Rva(0x1f4f790)] public static string GetDynAvatarSpineResPath(string spineId) { throw new NoImpl(0x1f4f790); }
    [Rva(0x1f4f950)] public static string GetDynLipSyncJPResPath(string path) { throw new NoImpl(0x1f4f950); }
    [Rva(0x1f4f800)] public static string GetDynLipSyncCNResPath(string path) { throw new NoImpl(0x1f4f800); }
    [Rva(0x1f4f8e0)] public static string GetDynLipSyncENResPath(string path) { throw new NoImpl(0x1f4f8e0); }
    [Rva(0x1f4f9c0)] public static string GetDynLipSyncKRResPath(string path) { throw new NoImpl(0x1f4f9c0); }
    [Rva(0x1f4f870)] public static string GetDynLipSyncCustomResPath(string path) { throw new NoImpl(0x1f4f870); }
    [Rva(0x1f53160)] public static string GetLipSyncBakedDataRootPath() { throw new NoImpl(0x1f53160); }
    [Rva(0x1f530e0)] public static string GetLipSyncBakedDataMetaPath() { throw new NoImpl(0x1f530e0); }
    [Rva(0x1f52b50)] public static string GetInformantNewsHubPath() { throw new NoImpl(0x1f52b50); }
    [Rva(0x1f52970)] public static string GetInformantCustomerIconHubPath() { throw new NoImpl(0x1f52970); }
    [Rva(0x1f52910)] public static string GetInformantChoiceTabIconHubPath() { throw new NoImpl(0x1f52910); }
    [Rva(0x1f52a30)] public static string GetInformantEntryDialogPath() { throw new NoImpl(0x1f52a30); }
    [Rva(0x1f52a90)] public static string GetInformantInnerResultDialogPrefabPath() { throw new NoImpl(0x1f52a90); }
    [Rva(0x1f52bb0)] public static string GetInformantSelectChoiceDialogPath() { throw new NoImpl(0x1f52bb0); }
    [Rva(0x1f52850)] public static string GetInformantChoiceEndDialogPath() { throw new NoImpl(0x1f52850); }
    [Rva(0x1f52af0)] public static string GetInformantNewsDialogPath() { throw new NoImpl(0x1f52af0); }
    [Rva(0x1f529d0)] public static string GetInformantCustomerInfoDialogPath() { throw new NoImpl(0x1f529d0); }
    [Rva(0x1f52c10)] public static string GetInformantSingleSettleDialogPath() { throw new NoImpl(0x1f52c10); }
    [Rva(0x1f528b0)] public static string GetInformantChoiceHostDialogPath() { throw new NoImpl(0x1f528b0); }
    [Rva(0x1f54670)] public static string GetMonopolyCardPointHubPath() { throw new NoImpl(0x1f54670); }
    [Rva(0x1f54aa0)] public static string GetMonopolyTopBuffWindowDialogPath() { throw new NoImpl(0x1f54aa0); }
    [Rva(0x1f546d0)] public static string GetMonopolyCommonConfirmDialogPath() { throw new NoImpl(0x1f546d0); }
    [Rva(0x1f54610)] public static string GetMonopolyBuffIconHubPath() { throw new NoImpl(0x1f54610); }
    [Rva(0x1f54980)] public static string GetMonopolySettleCharAvatarHubPath() { throw new NoImpl(0x1f54980); }
    [Rva(0x1f54920)] public static string GetMonopolyResourceIconHubPath() { throw new NoImpl(0x1f54920); }
    [Rva(0x1f54850)] public static string GetMonopolyMapNodePrefabPath() { throw new NoImpl(0x1f54850); }
    [Rva(0x1f54730)] public static string GetMonopolyMapLinePrefabPath() { throw new NoImpl(0x1f54730); }
    [Rva(0x1f548b0)] public static string GetMonopolyMapViewPrefabPath(string mapId) { throw new NoImpl(0x1f548b0); }
    [Rva(0x1f54790)] public static string GetMonopolyMapNodeIconAtlasPath() { throw new NoImpl(0x1f54790); }
    [Rva(0x1f549e0)] public static string GetMonopolySettleDialogPrefabPath() { throw new NoImpl(0x1f549e0); }
    [Rva(0x1f54a40)] public static string GetMonopolyToastPrefabPath() { throw new NoImpl(0x1f54a40); }
    [Rva(0x1f547f0)] public static string GetMonopolyMapNodeImageLayerPrefabPath() { throw new NoImpl(0x1f547f0); }
    [Rva(0x1f556c0)] public static string GetPCKeySettingPanelPath() { throw new NoImpl(0x1f556c0); }
    [Rva(0x1f55720)] public static string GetPCKeySettingSelectedDialogPath() { throw new NoImpl(0x1f55720); }
    [Rva(0x1f55660)] public static string GetPCKeySettingConflictDialogPath() { throw new NoImpl(0x1f55660); }
    [Rva(0x1f55600)] public static string GetPCKeyCardPrefabPath() { throw new NoImpl(0x1f55600); }
    [Rva(0x1f5e210)] public static string GetSettingDialogPath() { throw new NoImpl(0x1f5e210); }
    [Rva(0x1f49a40)] public static string GetArtGalleryCollectSetPicPath() { throw new NoImpl(0x1f49a40); }
    [Rva(0x1f49aa0)] public static string GetArtGalleryCollectTypePicPath() { throw new NoImpl(0x1f49aa0); }
    [Rva(0x1f49910)] public static string GetArtGalleryCollectFilterEnglishNameIconPath() { throw new NoImpl(0x1f49910); }
    [Rva(0x1f49970)] public static string GetArtGalleryCollectFilterIconPath() { throw new NoImpl(0x1f49970); }
    [Rva(0x1f499d0)] public static string GetArtGalleryCollectItemPrefabPath(string prefabName) { throw new NoImpl(0x1f499d0); }
    [Rva(0x1f49c40)] public static string GetArtGalleryDisplayTypeDialogPath(Torappu.UI.ArtGallery.ArtGalleryDisplayType displayType) { throw new NoImpl(0x1f49c40); }
    [Rva(0x1f49b00)] public static string GetArtGalleryDisplayTabDialogPath(Torappu.UI.ArtGallery.ArtGalleryDisplayType displayType, Torappu.UI.ArtGallery.ArtGalleryTabType tabType) { throw new NoImpl(0x1f49b00); }
    [Rva(0x1f49830)] public static string GetArtGalleryBottomDetailViewPath(ItemType itemType) { throw new NoImpl(0x1f49830); }
    [Rva(0x1f49e60)] public static string GetArtMagazineDiyDecorTypeDialogPath(ItemType itemType) { throw new NoImpl(0x1f49e60); }
    [Rva(0x1f4a230)] public static string GetArtMagazineStickerPreviewDialogPath() { throw new NoImpl(0x1f4a230); }
    [Rva(0x1f49e00)] public static string GetArtMagazineDiyDecorIconHubPath() { throw new NoImpl(0x1f49e00); }
    [Rva(0x1f4a0a0)] public static string GetArtMagazineLeafBottomBarPrefabPath() { throw new NoImpl(0x1f4a0a0); }
    [Rva(0x1f4a160)] public static string GetArtMagazineLeafPanelPrefabPath(string leafId) { throw new NoImpl(0x1f4a160); }
    [Rva(0x1f49f40)] public static string GetArtMagazineDiyItemStickerHubPath() { throw new NoImpl(0x1f49f40); }
    [Rva(0x1f4a020)] public static string GetArtMagazineDiySkinCharRarityFilterDialogPath() { throw new NoImpl(0x1f4a020); }
    [Rva(0x1f49fa0)] public static string GetArtMagazineDiySkinCharProfessionFilterDialogPath() { throw new NoImpl(0x1f49fa0); }
    [Rva(0x1f49d80)] public static string GetArtMagazineDiyAvatarGroupFilterDialogPath() { throw new NoImpl(0x1f49d80); }
    [Rva(0x1f49d20)] public static string GetArtMagazineCoverFirstRewardDialogPath() { throw new NoImpl(0x1f49d20); }
    [Rva(0x1f4a100)] public static string GetArtMagazineLeafDefaultThumbnailHubPath() { throw new NoImpl(0x1f4a100); }
    [Rva(0x1f4a1d0)] public static string GetArtMagazineLeafTypeIconHubPath() { throw new NoImpl(0x1f4a1d0); }
    [Rva(0x1f4a290)] public static string GetArtMagazineTemplateFirstSetAnimDialogPath() { throw new NoImpl(0x1f4a290); }
    [Rva(0x1f49050)] public static string GetArkventAdditiveSceneControllerPath() { throw new NoImpl(0x1f49050); }
    [Rva(0x1f49480)] public static string GetArkventSceneAssetPath(string sceneId) { throw new NoImpl(0x1f49480); }
    [Rva(0x1f494f0)] public static string GetArkventSceneShaderVariantCollectionPath(string sceneId) { throw new NoImpl(0x1f494f0); }
    [Rva(0x1f49110)] public static string GetArkventCommonJoystick() { throw new NoImpl(0x1f49110); }
    [Rva(0x1f495c0)] public static string GetArkventSpinePrefabPath(string spineAssetId) { throw new NoImpl(0x1f495c0); }
    [Rva(0x1f49750)] public static string GetArkventTrapPrefabPath(string assetId) { throw new NoImpl(0x1f49750); }
    [Rva(0x1f497c0)] public static string GetArkventTrapResPath(string assetId) { throw new NoImpl(0x1f497c0); }
    [Rva(0x1f49170)] public static string GetArkventEffectPrefabPath(string assetId) { throw new NoImpl(0x1f49170); }
    [Rva(0x1f49240)] public static string GetArkventFallbackSpineShadowPrefabPath() { throw new NoImpl(0x1f49240); }
    [Rva(0x1f49560)] public static string GetArkventSelfCharUnitPrefabPath() { throw new NoImpl(0x1f49560); }
    [Rva(0x1f49420)] public static string GetArkventRemoteCharUnitPrefabPath() { throw new NoImpl(0x1f49420); }
    [Rva(0x1f49360)] public static string GetArkventNpcUnitPrefabPath() { throw new NoImpl(0x1f49360); }
    [Rva(0x1f492a0)] public static string GetArkventFollowUnitPrefabPath() { throw new NoImpl(0x1f492a0); }
    [Rva(0x1f49300)] public static string GetArkventFurniUnitPrefabPath() { throw new NoImpl(0x1f49300); }
    [Rva(0x1f490b0)] public static string GetArkventAreaUnitPrefabPath() { throw new NoImpl(0x1f490b0); }
    [Rva(0x1f496f0)] public static string GetArkventStoryUnitPrefabPath() { throw new NoImpl(0x1f496f0); }
    [Rva(0x1f49690)] public static string GetArkventStoryFurniUnitPrefabPath() { throw new NoImpl(0x1f49690); }
    [Rva(0x1f491e0)] public static string GetArkventEffectUnitPrefabPath() { throw new NoImpl(0x1f491e0); }
    [Rva(0x1f49630)] public static string GetArkventStoryEffectUnitPrefabPath() { throw new NoImpl(0x1f49630); }
    [Rva(0x1f493c0)] public static string GetArkventPlayTestTestCharUnitPrefabPath() { throw new NoImpl(0x1f493c0); }
    [Rva(0x1f45ae0)] public static string GetActArkOdcStoryMachineStoryAssetPath(string topicId, string storyId) { throw new NoImpl(0x1f45ae0); }
    [Rva(0x1f45660)] public static string GetActArkOdcGameplayControllerPath(string topicId) { throw new NoImpl(0x1f45660); }
    [Rva(0x1f45a60)] public static string GetActArkOdcStageMapPreviewDialogPath() { throw new NoImpl(0x1f45a60); }
    [Rva(0x1f45980)] public static string GetActArkOdcMainUIDialogPath(string topicId) { throw new NoImpl(0x1f45980); }
    [Rva(0x1f456d0)] public static string GetActArkOdcHeadUpPluginPath(string topicId, string key) { throw new NoImpl(0x1f456d0); }
    [Rva(0x1f45750)] public static string GetActArkOdcHeadUpViewPath(string topicId) { throw new NoImpl(0x1f45750); }
    [Rva(0x1f45830)] public static string GetActArkOdcJudgeDialogPath() { throw new NoImpl(0x1f45830); }
    [Rva(0x1f45890)] public static string GetActArkOdcJudgeDialogViewPath(string topicId) { throw new NoImpl(0x1f45890); }
    [Rva(0x1f45cb0)] public static string GetActArkOdcTextToastPath(string topicId) { throw new NoImpl(0x1f45cb0); }
    [Rva(0x1f459f0)] public static string GetActArkOdcSceneBannerDialogPath(string topicId) { throw new NoImpl(0x1f459f0); }
    [Rva(0x1f45bd0)] public static string GetActArkOdcTaskBannerDialogPath(string topicId) { throw new NoImpl(0x1f45bd0); }
    [Rva(0x1f45c40)] public static string GetActArkOdcTaskCompletedDialogPath(string topicId) { throw new NoImpl(0x1f45c40); }
    [Rva(0x1f45900)] public static string GetActArkOdcLoadingSubViewPath(string topicId, string loadingId) { throw new NoImpl(0x1f45900); }
    [Rva(0x1f45b60)] public static string GetActArkOdcTaskActorHeadHudPath(string topicId) { throw new NoImpl(0x1f45b60); }
    [Rva(0x1f457c0)] public static string GetActArkOdcInteractBtnIconHubPath(string topicId) { throw new NoImpl(0x1f457c0); }
    [Rva(0x1f474c0)] public static string GetActArkhubStoryMachineStoryAssetPath(string actId, string storyId) { throw new NoImpl(0x1f474c0); }
    [Rva(0x1f46bf0)] public static string GetActArkhubGameplayControllerPath(string actId) { throw new NoImpl(0x1f46bf0); }
    [Rva(0x1f46a50)] public static string GetActArkhubEntryDecoHub(string actId) { throw new NoImpl(0x1f46a50); }
    [Rva(0x1f47400)] public static string GetActArkhubSpineChangeDialog() { throw new NoImpl(0x1f47400); }
    [Rva(0x1f471b0)] public static string GetActArkhubPlayerInfoPluginPath(string pluginId) { throw new NoImpl(0x1f471b0); }
    [Rva(0x1f46b20)] public static string GetActArkhubFuncMenuPluginPath(string pluginId) { throw new NoImpl(0x1f46b20); }
    [Rva(0x1f46cc0)] public static string GetActArkhubHeadUpPluginPath(string pluginId) { throw new NoImpl(0x1f46cc0); }
    [Rva(0x1f47150)] public static string GetActArkhubPlayerHeadUpItemViewPath() { throw new NoImpl(0x1f47150); }
    [Rva(0x1f46d90)] public static string GetActArkhubInteractHeadUpItemViewPath() { throw new NoImpl(0x1f46d90); }
    [Rva(0x1f46b90)] public static string GetActArkhubFurniTagHeadUpItemViewPath() { throw new NoImpl(0x1f46b90); }
    [Rva(0x1f46560)] public static string GetActArkhubCommonUIPluginPath(string pluginId) { throw new NoImpl(0x1f46560); }
    [Rva(0x1f46ac0)] public static string GetActArkhubFuncMenuDialog() { throw new NoImpl(0x1f46ac0); }
    [Rva(0x1f469f0)] public static string GetActArkhubEmojiDialog() { throw new NoImpl(0x1f469f0); }
    [Rva(0x1f47220)] public static string GetActArkhubPlayerNamecardDialog() { throw new NoImpl(0x1f47220); }
    [Rva(0x1f47340)] public static string GetActArkhubSelfPlayerInfoDialog() { throw new NoImpl(0x1f47340); }
    [Rva(0x1f473a0)] public static string GetActArkhubSettingDialog() { throw new NoImpl(0x1f473a0); }
    [Rva(0x1f47280)] public static string GetActArkhubReportDialog() { throw new NoImpl(0x1f47280); }
    [Rva(0x1f472e0)] public static string GetActArkhubSelfInfoRightPinBeanDialog() { throw new NoImpl(0x1f472e0); }
    [Rva(0x1f47090)] public static string GetActArkhubPixelMapEntryDialogPath() { throw new NoImpl(0x1f47090); }
    [Rva(0x1f47030)] public static string GetActArkhubPixelMapCollectDialogPath() { throw new NoImpl(0x1f47030); }
    [Rva(0x1f46f70)] public static string GetActArkhubPixelMapAlbumDialogPath() { throw new NoImpl(0x1f46f70); }
    [Rva(0x1f46fd0)] public static string GetActArkhubPixelMapAlbumSelectDialogPath() { throw new NoImpl(0x1f46fd0); }
    [Rva(0x1f46f10)] public static string GetActArkhubNpcPixelIconHubPath() { throw new NoImpl(0x1f46f10); }
    [Rva(0x1f462c0)] public static string GetActArkhubCommonCreatureCardPath() { throw new NoImpl(0x1f462c0); }
    [Rva(0x1f464a0)] public static string GetActArkhubCommonSceneBannerDialogPath() { throw new NoImpl(0x1f464a0); }
    [Rva(0x1f46380)] public static string GetActArkhubCommonHandbookDetailViewPath() { throw new NoImpl(0x1f46380); }
    [Rva(0x1f46260)] public static string GetActArkhubCommonCreatureBagDetailViewPath() { throw new NoImpl(0x1f46260); }
    [Rva(0x1f46870)] public static string GetActArkhubCreatureIconHubPath() { throw new NoImpl(0x1f46870); }
    [Rva(0x1f46eb0)] public static string GetActArkhubMenuIconHubPath() { throw new NoImpl(0x1f46eb0); }
    [Rva(0x1f47460)] public static string GetActArkhubStateIconHubPath() { throw new NoImpl(0x1f47460); }
    [Rva(0x1f46d30)] public static string GetActArkhubInteractBtnIconPath() { throw new NoImpl(0x1f46d30); }
    [Rva(0x1f46c60)] public static string GetActArkhubHeadUpIconPath() { throw new NoImpl(0x1f46c60); }
    [Rva(0x1f45d20)] public static string GetActArkhubAdvantageTypeIconHubPath() { throw new NoImpl(0x1f45d20); }
    [Rva(0x1f47540)] public static string GetActArkhubTraitIconHubPath() { throw new NoImpl(0x1f47540); }
    [Rva(0x1f46810)] public static string GetActArkhubCreatureHandbookDialogPath() { throw new NoImpl(0x1f46810); }
    [Rva(0x1f46630)] public static string GetActArkhubCreatureBagDialogPath() { throw new NoImpl(0x1f46630); }
    [Rva(0x1f466f0)] public static string GetActArkhubCreatureExchangeSelfPresetDialog() { throw new NoImpl(0x1f466f0); }
    [Rva(0x1f467b0)] public static string GetActArkhubCreatureExchangeSelfSendDialog() { throw new NoImpl(0x1f467b0); }
    [Rva(0x1f46750)] public static string GetActArkhubCreatureExchangeSelfRequestDialog() { throw new NoImpl(0x1f46750); }
    [Rva(0x1f46930)] public static string GetActArkhubCreatureStartExchangeDialog() { throw new NoImpl(0x1f46930); }
    [Rva(0x1f465d0)] public static string GetActArkhubCreatureAgreeExchangeDialog() { throw new NoImpl(0x1f465d0); }
    [Rva(0x1f46690)] public static string GetActArkhubCreatureExchangeListDialog() { throw new NoImpl(0x1f46690); }
    [Rva(0x1f46080)] public static string GetActArkhubArkdexDuelBattleWaitingDialogPath() { throw new NoImpl(0x1f46080); }
    [Rva(0x1f46020)] public static string GetActArkhubArkdexDuelBattleStartDialogPath() { throw new NoImpl(0x1f46020); }
    [Rva(0x1f45f00)] public static string GetActArkhubArkdexBattleRoundStartDialogPath() { throw new NoImpl(0x1f45f00); }
    [Rva(0x1f45de0)] public static string GetActArkhubArkdexBattleBuildStartDialogPath() { throw new NoImpl(0x1f45de0); }
    [Rva(0x1f45ea0)] public static string GetActArkhubArkdexBattleRoundSettleDialogPath() { throw new NoImpl(0x1f45ea0); }
    [Rva(0x1f461a0)] public static string GetActArkhubCommonConfirmDialogPath() { throw new NoImpl(0x1f461a0); }
    [Rva(0x1f46200)] public static string GetActArkhubCommonConfirmViewPath() { throw new NoImpl(0x1f46200); }
    [Rva(0x1f46990)] public static string GetActArkhubDexStageDetailDialogPath() { throw new NoImpl(0x1f46990); }
    [Rva(0x1f45f60)] public static string GetActArkhubArkdexBuffDialogPath() { throw new NoImpl(0x1f45f60); }
    [Rva(0x1f48ff0)] public static string GetArkDexCatchBattleFinishViewPath() { throw new NoImpl(0x1f48ff0); }
    [Rva(0x1f45e40)] public static string GetActArkhubArkdexBattleCreatureIconHubPath() { throw new NoImpl(0x1f45e40); }
    [Rva(0x1f45d80)] public static string GetActArkhubArkdexBattleAdvantageIconHubPath() { throw new NoImpl(0x1f45d80); }
    [Rva(0x1f460e0)] public static string GetActArkhubArkdexItemBagDialogPath() { throw new NoImpl(0x1f460e0); }
    [Rva(0x1f46140)] public static string GetActArkhubArkdexItemShopDialogPath() { throw new NoImpl(0x1f46140); }
    [Rva(0x1f46df0)] public static string GetActArkhubItemIconHubPath() { throw new NoImpl(0x1f46df0); }
    [Rva(0x1f463e0)] public static string GetActArkhubCommonItemCollectionDetailViewPath() { throw new NoImpl(0x1f463e0); }
    [Rva(0x1f46e50)] public static string GetActArkhubJoystickHostPath() { throw new NoImpl(0x1f46e50); }
    [Rva(0x1f470f0)] public static string GetActArkhubPixelMapJudgeDialogPath() { throw new NoImpl(0x1f470f0); }
    [Rva(0x1f468d0)] public static string GetActArkhubCreatureSquadDialogPath() { throw new NoImpl(0x1f468d0); }
    [Rva(0x1f46500)] public static string GetActArkhubCommonToastPath() { throw new NoImpl(0x1f46500); }
    [Rva(0x1f46320)] public static string GetActArkhubCommonGainItemToastPath() { throw new NoImpl(0x1f46320); }
    [Rva(0x1f45fc0)] public static string GetActArkhubArkdexDuelBattleFinishViewPath() { throw new NoImpl(0x1f45fc0); }
    [Rva(0x1f46440)] public static string GetActArkhubCommonReconnectMaskPath() { throw new NoImpl(0x1f46440); }
    [Rva(0x1f55370)] public static string GetOpenServerCheckInCharacterHubPath() { throw new NoImpl(0x1f55370); }
    [Rva(0x1f55430)] public static string GetOpenServerMilestoneRewardHubPath() { throw new NoImpl(0x1f55430); }
    [Rva(0x1f553d0)] public static string GetOpenServerGiftPackageHubPath() { throw new NoImpl(0x1f553d0); }
    [Rva(0x1f48b10)] public static string GetAnniv7thClueRewardDialogPath() { throw new NoImpl(0x1f48b10); }
    [Rva(0x1f48ab0)] public static string GetAnniv7thClueDetailDialogPath() { throw new NoImpl(0x1f48ab0); }
    [Rva(0x1f4e140)] public static string GetClueBoardPageHubPath() { throw new NoImpl(0x1f4e140); }
    [Rva(0x1f4e1a0)] public static string GetClueCharacterPicHubPath() { throw new NoImpl(0x1f4e1a0); }
    [Rva(0x1f4e0e0)] public static string GetClueBoardPageBkgHubPath() { throw new NoImpl(0x1f4e0e0); }
    [Rva(0x1f478b0)] public static string GetActFootballBattleFinishPath(string actId) { throw new NoImpl(0x1f478b0); }
    [Rva(0x1f47920)] public static string GetActFootballCharSelectResHolderPath(string actId) { throw new NoImpl(0x1f47920); }
    [Rva(0x1f47990)] public static string GetActFootballSquadResHolderPath(string actId) { throw new NoImpl(0x1f47990); }
    [Rva(0x1f47a00)] public static string GetActFootballTeamIconHubPath(string actId) { throw new NoImpl(0x1f47a00); }
    [Rva(0x1f47a70)] public static string GetActFootballToastPrefabPath(string actId) { throw new NoImpl(0x1f47a70); }
    [Rva(0x1f4faa0)] public static string GetDynNameCardSpineName(string ncId) { throw new NoImpl(0x1f4faa0); }
    [Rva(0x1f4fa30)] public static string GetDynNameCardBgSpineResPath(string spineId) { throw new NoImpl(0x1f4fa30); }
    [Rva(0x1f4e260)] public static string GetCommonBattleFadeTransToastPath() { throw new NoImpl(0x1f4e260); }
    [Rva(0x1f4e500)] public static string GetCommonFadeTransToastPath() { throw new NoImpl(0x1f4e500); }
    [Rva(0x1f43a50)] public static string GetAct55SideArkNewsEntryDialogPath() { throw new NoImpl(0x1f43a50); }
    [Rva(0x1f43cb0)] public static string GetAct55SideArkNewsStageDialogPath() { throw new NoImpl(0x1f43cb0); }
    [Rva(0x1f43ab0)] public static string GetAct55SideArkNewsFinishDialogPath() { throw new NoImpl(0x1f43ab0); }
    [Rva(0x1f43be0)] public static string GetAct55SideArkNewsPaperShowDialogPath() { throw new NoImpl(0x1f43be0); }
    [Rva(0x1f43920)] public static string GetAct55SideArkNewsBuffDetailDialogPath() { throw new NoImpl(0x1f43920); }
    [Rva(0x1f439f0)] public static string GetAct55SideArkNewsConfirmViewPath() { throw new NoImpl(0x1f439f0); }
    [Rva(0x1f43d10)] public static string GetAct55SideArkNewsStageIconHubPath() { throw new NoImpl(0x1f43d10); }
    [Rva(0x1f43b10)] public static string GetAct55SideArkNewsHandCardBgHubPath() { throw new NoImpl(0x1f43b10); }
    [Rva(0x1f43c40)] public static string GetAct55SideArkNewsStageBackPrefabPath(string picId) { throw new NoImpl(0x1f43c40); }
    [Rva(0x1f43b70)] public static string GetAct55SideArkNewsPaperPrefabPath(string picId) { throw new NoImpl(0x1f43b70); }
    [Rva(0x1f43980)] public static string GetAct55SideArkNewsCardPrefabPath(string picId) { throw new NoImpl(0x1f43980); }
}
