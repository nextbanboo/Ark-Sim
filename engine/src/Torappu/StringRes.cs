using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class StringRes
{
    public static string[] GREEK;

    public static string DIALOG_RELOGIN
    {
        [Rva(0x1d1b1e0)] get { throw new NoImpl(0x1d1b1e0); }
    }
    public static string DIALOG_SERVICE_TIMEOUT
    {
        [Rva(0x1d1b280)] get { throw new NoImpl(0x1d1b280); }
    }
    public static string DIALOG_INTERNAL_ERROR
    {
        [Rva(0x1d1aba0)] get { throw new NoImpl(0x1d1aba0); }
    }
    public static string DIALOG_NETWORK_ERROR
    {
        [Rva(0x1d1b000)] get { throw new NoImpl(0x1d1b000); }
    }
    public static string ALERT_BANNED_USER
    {
        [Rva(0x1cfe680)] get { throw new NoImpl(0x1cfe680); }
    }
    public static string ALERT_INVALID_CLIENT
    {
        [Rva(0x1cffda0)] get { throw new NoImpl(0x1cffda0); }
    }
    public static string ALERT_VERSION_ID_OUT_OF_DATE
    {
        [Rva(0x1d02dc0)] get { throw new NoImpl(0x1d02dc0); }
    }
    public static string ALERT_DOWNLOAD_DATA_FAILED
    {
        [Rva(0x1cff080)] get { throw new NoImpl(0x1cff080); }
    }
    public static string ALERT_LOGIN_DATA_VERSION_ERROR
    {
        [Rva(0x1cffee0)] get { throw new NoImpl(0x1cffee0); }
    }
    public static string ALERT_INVALID_FORMAT
    {
        [Rva(0x1cffe40)] get { throw new NoImpl(0x1cffe40); }
    }
    public static string DIALOG_HOT_UPDATED
    {
        [Rva(0x1d1ab00)] get { throw new NoImpl(0x1d1ab00); }
    }
    public static string ALERT_STORY_COMMIT_FAILED
    {
        [Rva(0x1d019c0)] get { throw new NoImpl(0x1d019c0); }
    }
    public static string ALERT_SHARE_ERROR_BUG
    {
        [Rva(0x1d012e0)] get { throw new NoImpl(0x1d012e0); }
    }
    public static string ALERT_SHARE_SUCC
    {
        [Rva(0x1d01380)] get { throw new NoImpl(0x1d01380); }
    }
    public static string AERLT_SYNC_STATUS_CROSS_DAY_SUCCEED
    {
        [Rva(0x1cfe180)] get { throw new NoImpl(0x1cfe180); }
    }
    public static string ERROR_SYNC_STATUS_CROSS_DAY_FAILED
    {
        [Rva(0x1d212c0)] get { throw new NoImpl(0x1d212c0); }
    }
    public static string ALERT_SYNC_STATUS_NEED_CROSS_DAY
    {
        [Rva(0x1d01b00)] get { throw new NoImpl(0x1d01b00); }
    }
    public static string EQUIP_LOCKED
    {
        [Rva(0x1d1e7a0)] get { throw new NoImpl(0x1d1e7a0); }
    }
    public static string UNIEQUIP_LEVEL
    {
        [Rva(0x1d52280)] get { throw new NoImpl(0x1d52280); }
    }
    public static string UNIEQUIP_DEFAULT_LEVEL
    {
        [Rva(0x1d51ec0)] get { throw new NoImpl(0x1d51ec0); }
    }
    public static string ALERT_SYNC_STATUS_CROSS_DAY_FAILED
    {
        [Rva(0x1d01a60)] get { throw new NoImpl(0x1d01a60); }
    }
    public static string ALERT_EXCEL_VALIDATION_FAILED
    {
        [Rva(0x1cff440)] get { throw new NoImpl(0x1cff440); }
    }
    public static string ALERT_NETWORK_AUTH_TIMEOUT
    {
        [Rva(0x1d00700)] get { throw new NoImpl(0x1d00700); }
    }
    public static string DIALOG_SETTING_RESET
    {
        [Rva(0x1d1b320)] get { throw new NoImpl(0x1d1b320); }
    }
    public static string DOCTOR_NICK_NAME_AND_NUM_TEXT
    {
        [Rva(0x1d1b460)] get { throw new NoImpl(0x1d1b460); }
    }
    public static string DOCTOR_NICK_NAME
    {
        [Rva(0x1d1b500)] get { throw new NoImpl(0x1d1b500); }
    }
    public static string BIRTHDAY_DATE_SHOW_FORMAT
    {
        [Rva(0x1d05340)] get { throw new NoImpl(0x1d05340); }
    }
    public static string BIRTHDAY_DATE_INVALID_PLACEHOLDER
    {
        [Rva(0x1d052a0)] get { throw new NoImpl(0x1d052a0); }
    }
    public static string BIRTHDAY_SETTING_COMPLETE_TOAST
    {
        [Rva(0x1d053e0)] get { throw new NoImpl(0x1d053e0); }
    }
    public static string BIRTHDAY_SET_DATE_TITLE
    {
        [Rva(0x1d05480)] get { throw new NoImpl(0x1d05480); }
    }
    public static string ERROR_HTTP_TIMEOUT
    {
        [Rva(0x1d206e0)] get { throw new NoImpl(0x1d206e0); }
    }
    public static string ERROR_HTTP_NO_RESPONSE
    {
        [Rva(0x1d20640)] get { throw new NoImpl(0x1d20640); }
    }
    public static string ERROR_HTTP_WITH_CODE
    {
        [Rva(0x1d20780)] get { throw new NoImpl(0x1d20780); }
    }
    public static string ERROR_NETWORK_SECURE_INIT_FAILED
    {
        [Rva(0x1d20d20)] get { throw new NoImpl(0x1d20d20); }
    }
    public static string ERROR_FETCH_URLS_TIMEOUT
    {
        [Rva(0x1d1fd80)] get { throw new NoImpl(0x1d1fd80); }
    }
    public static string ERROR_FETCH_URLS_FAILED
    {
        [Rva(0x1d1fc40)] get { throw new NoImpl(0x1d1fc40); }
    }
    public static string ERROR_FETCH_URLS_INVALID_CONTENT
    {
        [Rva(0x1d1fce0)] get { throw new NoImpl(0x1d1fce0); }
    }
    public static string ERROR_FETCH_REMOTE_CONFIG_TIMEOUT
    {
        [Rva(0x1d1fba0)] get { throw new NoImpl(0x1d1fba0); }
    }
    public static string ERROR_FETCH_REMOTE_CONFIG_ERROR
    {
        [Rva(0x1d1fb00)] get { throw new NoImpl(0x1d1fb00); }
    }
    public static string ALERT_U8SDK_INIT_FAILED_CODE
    {
        [Rva(0x1d02500)] get { throw new NoImpl(0x1d02500); }
    }
    public static string ALERT_U8SDK_LOGIN_FAILED
    {
        [Rva(0x1d026e0)] get { throw new NoImpl(0x1d026e0); }
    }
    public static string ALERT_U8SDK_SERVICE_TIMEOUT
    {
        [Rva(0x1d02780)] get { throw new NoImpl(0x1d02780); }
    }
    public static string ALERT_U8SDK_GET_PRODUCT_LIST_ERROR
    {
        [Rva(0x1d021e0)] get { throw new NoImpl(0x1d021e0); }
    }
    public static string ALERT_U8SDK_AUTH_ERROR
    {
        [Rva(0x1d01ce0)] get { throw new NoImpl(0x1d01ce0); }
    }
    public static string ALERT_U8SDK_CAPTCHA_ERROR
    {
        [Rva(0x1d01ec0)] get { throw new NoImpl(0x1d01ec0); }
    }
    public static string ALERT_U8SDK_CAPTCHA_DISABLED_ERROR
    {
        [Rva(0x1d01e20)] get { throw new NoImpl(0x1d01e20); }
    }
    public static string ALERT_U8SDK_AUTH_REJECTED
    {
        [Rva(0x1d01d80)] get { throw new NoImpl(0x1d01d80); }
    }
    public static string ALERT_U8SDK_AUTH_ACCOUNT_FORBIDDEN
    {
        [Rva(0x1d01ba0)] get { throw new NoImpl(0x1d01ba0); }
    }
    public static string ALERT_U8SDK_AUTH_CAPTCHA_FAILED
    {
        [Rva(0x1d01c40)] get { throw new NoImpl(0x1d01c40); }
    }
    public static string ALERT_U8SDK_INTERNAL_ERROR
    {
        [Rva(0x1d025a0)] get { throw new NoImpl(0x1d025a0); }
    }
    public static string ALERT_U8SDK_CREATE_ORDER_ERROR
    {
        [Rva(0x1d020a0)] get { throw new NoImpl(0x1d020a0); }
    }
    public static string ALERT_U8SDK_CONFIRM_ORDER_ERROR
    {
        [Rva(0x1d01f60)] get { throw new NoImpl(0x1d01f60); }
    }
    public static string ALERT_U8SDK_GUEST_UPGRADE_SERVICE_ERROR
    {
        [Rva(0x1d02460)] get { throw new NoImpl(0x1d02460); }
    }
    public static string ALERT_U8SDK_GUEST_UPGRADE_NOT_GUEST
    {
        [Rva(0x1d023c0)] get { throw new NoImpl(0x1d023c0); }
    }
    public static string ALERT_U8SDK_GUEST_UPGRADE_INVALID_UID
    {
        [Rva(0x1d02320)] get { throw new NoImpl(0x1d02320); }
    }
    public static string ALERT_U8SDK_GUEST_UPGRADE_ALREADY_BINDED
    {
        [Rva(0x1d02280)] get { throw new NoImpl(0x1d02280); }
    }
    public static string ALERT_U8SDK_VERIFY_ACCOUNT_FAILED
    {
        [Rva(0x1d028c0)] get { throw new NoImpl(0x1d028c0); }
    }
    public static string ALERT_U8SDK_THIRD_PARTY_PAY_PENDING
    {
        [Rva(0x1d02820)] get { throw new NoImpl(0x1d02820); }
    }
    public static string ALERT_U8SDK_INVALID_ORDER_DURING_PAY
    {
        [Rva(0x1d02640)] get { throw new NoImpl(0x1d02640); }
    }
    public static string ALERT_U8SDK_CONFIRM_ORDER_TIMEOUT
    {
        [Rva(0x1d02000)] get { throw new NoImpl(0x1d02000); }
    }
    public static string ALERT_U8SDK_FETCH_CASH_PRODUCT_FAILED
    {
        [Rva(0x1d02140)] get { throw new NoImpl(0x1d02140); }
    }
    public static string DIALOG_HGSDK_JUDGE_MINOR_POLICY
    {
        [Rva(0x1d1aa60)] get { throw new NoImpl(0x1d1aa60); }
    }
    public static string DIALOG_HGSDK_IDENTITY_VERIFY_POLICY
    {
        [Rva(0x1d1a9c0)] get { throw new NoImpl(0x1d1a9c0); }
    }
    public static string HGSDK_GUEST_DISABLE
    {
        [Rva(0x1d26540)] get { throw new NoImpl(0x1d26540); }
    }
    public static string HGSDK_IDVERIFY_TITLE
    {
        [Rva(0x1d265e0)] get { throw new NoImpl(0x1d265e0); }
    }
    public static string ALERT_SDKLOGIN_ERROR
    {
        [Rva(0x1d01240)] get { throw new NoImpl(0x1d01240); }
    }
    public static string ALERT_LOGIN_SDK_UNKOWN_ERROR
    {
        [Rva(0x1d00200)] get { throw new NoImpl(0x1d00200); }
    }
    public static string ALERT_LOGIN_TOKEN_TIMEOUT
    {
        [Rva(0x1d002a0)] get { throw new NoImpl(0x1d002a0); }
    }
    public static string ERROR_LOGIN_SERVICE_FAILED_ERROR
    {
        [Rva(0x1d20aa0)] get { throw new NoImpl(0x1d20aa0); }
    }
    public static string ERROR_LOGIN_NETWORK_VERSION_ERROR
    {
        [Rva(0x1d20960)] get { throw new NoImpl(0x1d20960); }
    }
    public static string ERROR_LOGIN_SERVER_TIME_BACK_ERROR
    {
        [Rva(0x1d20a00)] get { throw new NoImpl(0x1d20a00); }
    }
    public static string ERROR_LOGIN_SYNC_PLAYER_DATA
    {
        [Rva(0x1d20b40)] get { throw new NoImpl(0x1d20b40); }
    }
    public static string ALERT_NICKNAME_EMPTY
    {
        [Rva(0x1d007a0)] get { throw new NoImpl(0x1d007a0); }
    }
    public static string ALERT_LOGIN_NICKNAME_LENGTH_ERROR
    {
        [Rva(0x1d000c0)] get { throw new NoImpl(0x1d000c0); }
    }
    public static string ALERT_LOGIN_NICKNAME_CHAR_ERROR
    {
        [Rva(0x1cfff80)] get { throw new NoImpl(0x1cfff80); }
    }
    public static string ALERT_LOGIN_NICKNAME_CONTENT_ERROR
    {
        [Rva(0x1d00020)] get { throw new NoImpl(0x1d00020); }
    }
    public static string ALERT_LOGIN_NICKNAME_UNKONW_ERROR
    {
        [Rva(0x1d00160)] get { throw new NoImpl(0x1d00160); }
    }
    public static string LOGIN_HINT_CONNECTING
    {
        [Rva(0x1d29600)] get { throw new NoImpl(0x1d29600); }
    }
    public static string LOGIN_HINT_NICKNAME
    {
        [Rva(0x1d29740)] get { throw new NoImpl(0x1d29740); }
    }
    public static string LOGIN_HINT_NICKNAME_RULE
    {
        [Rva(0x1d296a0)] get { throw new NoImpl(0x1d296a0); }
    }
    public static string LOGIN_HINT_PLACEHOLDER
    {
        [Rva(0x1d297e0)] get { throw new NoImpl(0x1d297e0); }
    }
    public static string LOGIN_HINT_CONFIRM
    {
        [Rva(0x1d29560)] get { throw new NoImpl(0x1d29560); }
    }
    public static string CANNOT_USE_EMPTY_NAME
    {
        [Rva(0x1d10740)] get { throw new NoImpl(0x1d10740); }
    }
    public static string LOGIN_HINT_PREANNOUNCE_CONFIRM
    {
        [Rva(0x1d29880)] get { throw new NoImpl(0x1d29880); }
    }
    public static string ERROR_NATIVE_LICENSE_CHECK_VERSION
    {
        [Rva(0x1d20be0)] get { throw new NoImpl(0x1d20be0); }
    }
    public static string ERROR_NATIVE_LICENSE_SUBMIT_VERSION
    {
        [Rva(0x1d20c80)] get { throw new NoImpl(0x1d20c80); }
    }
    public static string ALERT_NATIVE_LICENSE_CHECK
    {
        [Rva(0x1d00660)] get { throw new NoImpl(0x1d00660); }
    }
    public static string STAGE_SIX_STAR_RUNE_REWARD_TIP_FORMAT
    {
        [Rva(0x1d4d5a0)] get { throw new NoImpl(0x1d4d5a0); }
    }
    public static string STAGE_SIX_STAR_RUNE_CANNOT_SELECT_TIP_FORMAT
    {
        [Rva(0x1d4d500)] get { throw new NoImpl(0x1d4d500); }
    }
    public static string STAGE_SIX_STAR_NORMAL_STAGE_NAME
    {
        [Rva(0x1d4d460)] get { throw new NoImpl(0x1d4d460); }
    }
    public static string STAGE_SIX_STAR_STAGE_NAME
    {
        [Rva(0x1d4d640)] get { throw new NoImpl(0x1d4d640); }
    }
    public static string STAGE_SIX_STAR_ADVANCE_TAG_LOCKED
    {
        [Rva(0x1d4d280)] get { throw new NoImpl(0x1d4d280); }
    }
    public static string STAGE_SIX_STAR_BASE_DROP_JUMP_NAME
    {
        [Rva(0x1d4d320)] get { throw new NoImpl(0x1d4d320); }
    }
    public static string STAGE_SIX_STAR_ADVANCE_DROP_JUMP_NAME
    {
        [Rva(0x1d4d140)] get { throw new NoImpl(0x1d4d140); }
    }
    public static string TOAST_STAGE_SIX_STAR_UNLOCK_FORMAT
    {
        [Rva(0x1d50d40)] get { throw new NoImpl(0x1d50d40); }
    }
    public static string STAGE_SIX_STAR_TAG_EMPTY_TEXT
    {
        [Rva(0x1d4d6e0)] get { throw new NoImpl(0x1d4d6e0); }
    }
    public static string STAGE_SIX_STAR_BASE_START_BATTLE
    {
        [Rva(0x1d4d3c0)] get { throw new NoImpl(0x1d4d3c0); }
    }
    public static string STAGE_SIX_STAR_ADVANCE_START_BATTLE
    {
        [Rva(0x1d4d1e0)] get { throw new NoImpl(0x1d4d1e0); }
    }
    public static string STAGE_DIFF_UNLOCK_TEXT
    {
        [Rva(0x1d4c880)] get { throw new NoImpl(0x1d4c880); }
    }
    public static string STAGE_ALERT_ANTI_SPOLIDER
    {
        [Rva(0x1d4c600)] get { throw new NoImpl(0x1d4c600); }
    }
    public static string STAGE_USE_OVERRIDE_ENSURE
    {
        [Rva(0x1d4d8c0)] get { throw new NoImpl(0x1d4d8c0); }
    }
    public static string USE_ITEM_NOT_ENOUGH_WARNING
    {
        [Rva(0x1d528c0)] get { throw new NoImpl(0x1d528c0); }
    }
    public static string DAILY_STRING_WILL_OPEN
    {
        [Rva(0x1d184e0)] get { throw new NoImpl(0x1d184e0); }
    }
    public static string NAME_WEEKLY_ZONE_IN_DROP_INFO
    {
        [Rva(0x1d2da20)] get { throw new NoImpl(0x1d2da20); }
    }
    public static string ALERT_ZONE_LOCKED
    {
        [Rva(0x1d02f00)] get { throw new NoImpl(0x1d02f00); }
    }
    public static string ALERT_MAINLINE_ZONE_LOCKED
    {
        [Rva(0x1d003e0)] get { throw new NoImpl(0x1d003e0); }
    }
    public static string ALERT_AP_NOT_ENOUGH
    {
        [Rva(0x1cfe5e0)] get { throw new NoImpl(0x1cfe5e0); }
    }
    public static string ALERT_AP_ITEM_USE_COUNT
    {
        [Rva(0x1cfe540)] get { throw new NoImpl(0x1cfe540); }
    }
    public static string ALERT_PT_NOT_ENOUGH
    {
        [Rva(0x1d00b60)] get { throw new NoImpl(0x1d00b60); }
    }
    public static string ERROR_ZONE_NOT_FOUND
    {
        [Rva(0x1d21680)] get { throw new NoImpl(0x1d21680); }
    }
    public static string ERROR_BATTLE_START_FAILED
    {
        [Rva(0x1d1eb60)] get { throw new NoImpl(0x1d1eb60); }
    }
    public static string ERROR_BATTLE_REPLAY_NOT_FOUND
    {
        [Rva(0x1d1eac0)] get { throw new NoImpl(0x1d1eac0); }
    }
    public static string ERROR_GET_BATTLE_LOG_SERVICE_FAILED
    {
        [Rva(0x1d20140)] get { throw new NoImpl(0x1d20140); }
    }
    public static string ERROR_BATTLE_REPLAY_DECOMPRESS_FAILED
    {
        [Rva(0x1d1ea20)] get { throw new NoImpl(0x1d1ea20); }
    }
    public static string ERROR_CANNOT_AUTO_BATTLE
    {
        [Rva(0x1d1f560)] get { throw new NoImpl(0x1d1f560); }
    }
    public static string ERROR_CANNOT_REPLAY_STORY
    {
        [Rva(0x1d1f600)] get { throw new NoImpl(0x1d1f600); }
    }
    public static string STAGE_WEEKLY_ALWAY_UNLOCK
    {
        [Rva(0x1d4d960)] get { throw new NoImpl(0x1d4d960); }
    }
    public static string STAGE_WEEKLY_UNLOCK_DESC_SPTR
    {
        [Rva(0x1d4de60)] get { throw new NoImpl(0x1d4de60); }
    }
    public static string STAGE_WEEKLY_UNLOCK_DESC
    {
        [Rva(0x1d4df00)] get { throw new NoImpl(0x1d4df00); }
    }
    public static string STAGE_WEEKLY_MON
    {
        [Rva(0x1d4db40)] get { throw new NoImpl(0x1d4db40); }
    }
    public static string STAGE_WEEKLY_TUES
    {
        [Rva(0x1d4ddc0)] get { throw new NoImpl(0x1d4ddc0); }
    }
    public static string STAGE_WEEKLY_WED
    {
        [Rva(0x1d4dfa0)] get { throw new NoImpl(0x1d4dfa0); }
    }
    public static string STAGE_WEEKLY_THUR
    {
        [Rva(0x1d4dd20)] get { throw new NoImpl(0x1d4dd20); }
    }
    public static string STAGE_WEEKLY_FRI
    {
        [Rva(0x1d4daa0)] get { throw new NoImpl(0x1d4daa0); }
    }
    public static string STAGE_WEEKLY_SAT
    {
        [Rva(0x1d4dbe0)] get { throw new NoImpl(0x1d4dbe0); }
    }
    public static string STAGE_WEEKLY_SUN
    {
        [Rva(0x1d4dc80)] get { throw new NoImpl(0x1d4dc80); }
    }
    public static string ALERT_WEEKLY_ZONE_NOT_OPEN
    {
        [Rva(0x1d02e60)] get { throw new NoImpl(0x1d02e60); }
    }
    public static string ERROR_STAGE_NOT_AVAILABLE_UNKOWN
    {
        [Rva(0x1d21180)] get { throw new NoImpl(0x1d21180); }
    }
    public static string ALERT_STAGE_VALID_TIME_ERROR
    {
        [Rva(0x1d01740)] get { throw new NoImpl(0x1d01740); }
    }
    public static string STAGE_ACTIVITY_TIME_FORMAT_WITH_DAY
    {
        [Rva(0x1d4c560)] get { throw new NoImpl(0x1d4c560); }
    }
    public static string STAGE_ACTIVITY_TIME_FORMAT_WITHOUT_DAY
    {
        [Rva(0x1d4c4c0)] get { throw new NoImpl(0x1d4c4c0); }
    }
    public static string STAGE_ACTIVITY_REMAIN
    {
        [Rva(0x1d4c420)] get { throw new NoImpl(0x1d4c420); }
    }
    public static string STAGE_RETRO_COIN_HAVE
    {
        [Rva(0x1d4cf60)] get { throw new NoImpl(0x1d4cf60); }
    }
    public static string STAGE_RETRO_COIN_DONT_HAVE
    {
        [Rva(0x1d4cec0)] get { throw new NoImpl(0x1d4cec0); }
    }
    public static string STAGE_RETRO_UNLOCK
    {
        [Rva(0x1d4d0a0)] get { throw new NoImpl(0x1d4d0a0); }
    }
    public static string STAGE_RETRO_UNLOCK_SUCCESS
    {
        [Rva(0x1d4d000)] get { throw new NoImpl(0x1d4d000); }
    }
    public static string STAGE_DETAIL_STATE_CURRENT_SELECT
    {
        [Rva(0x1d4c7e0)] get { throw new NoImpl(0x1d4c7e0); }
    }
    public static string STAGE_DETAIL_STATE_CANNOT_SELECT
    {
        [Rva(0x1d4c740)] get { throw new NoImpl(0x1d4c740); }
    }
    public static string STAGE_DETAIL_STAGE_SELECT
    {
        [Rva(0x1d4c6a0)] get { throw new NoImpl(0x1d4c6a0); }
    }
    public static string TOAST_ZONE_RECORD_STAGE_LOCKED
    {
        [Rva(0x1d511a0)] get { throw new NoImpl(0x1d511a0); }
    }
    public static string TOAST_ZONE_RECORD_STAGE_NEED_GAIN
    {
        [Rva(0x1d51240)] get { throw new NoImpl(0x1d51240); }
    }
    public static string TOAST_ZONE_RECORD_STAGE_NOT_TIME
    {
        [Rva(0x1d512e0)] get { throw new NoImpl(0x1d512e0); }
    }
    public static string ZONE_RECORD_CONTENT_TITLE
    {
        [Rva(0x1d55ca0)] get { throw new NoImpl(0x1d55ca0); }
    }
    public static string ZONE_RECORD_NODE_UNLOCK_TIPS
    {
        [Rva(0x1d55de0)] get { throw new NoImpl(0x1d55de0); }
    }
    public static string ZONE_RECORD_BUFF_OUTDATE_FORMAT
    {
        [Rva(0x1d55c00)] get { throw new NoImpl(0x1d55c00); }
    }
    public static string ZONE_RECORD_MISSION_COMPLETE_TOAST
    {
        [Rva(0x1d55d40)] get { throw new NoImpl(0x1d55d40); }
    }
    public static string CAMPAIGN_BREAK_PROGRESS_FORMAT
    {
        [Rva(0x1d0fe80)] get { throw new NoImpl(0x1d0fe80); }
    }
    public static string CAMPAIGN_BREAK_DESCRIPTION
    {
        [Rva(0x1d0fde0)] get { throw new NoImpl(0x1d0fde0); }
    }
    public static string CAMPAIGN_COMMON_NAME
    {
        [Rva(0x1d0ffc0)] get { throw new NoImpl(0x1d0ffc0); }
    }
    public static string COMMON_SPLIT_HANDBOOK_ICON
    {
        [Rva(0x1d16c80)] get { throw new NoImpl(0x1d16c80); }
    }
    public static string COMMON_SPLIT_ICON
    {
        [Rva(0x1d16d20)] get { throw new NoImpl(0x1d16d20); }
    }
    public static string COMMON_NUMBER_WITH_ADD
    {
        [Rva(0x1d16be0)] get { throw new NoImpl(0x1d16be0); }
    }
    public static string COMMON_TERRANSNS_NONWIFI
    {
        [Rva(0x1d16e60)] get { throw new NoImpl(0x1d16e60); }
    }
    public static string COMMON_TERRANSNS_DONTPUSH
    {
        [Rva(0x1d16dc0)] get { throw new NoImpl(0x1d16dc0); }
    }
    public static string CAMPAIGN_ROTATE
    {
        [Rva(0x1d10240)] get { throw new NoImpl(0x1d10240); }
    }
    public static string CAMPAIGN_COMMON
    {
        [Rva(0x1d10060)] get { throw new NoImpl(0x1d10060); }
    }
    public static string CAMPAIGN_TRAIN
    {
        [Rva(0x1d10420)] get { throw new NoImpl(0x1d10420); }
    }
    public static string CAMPAIGN_BRIEF_SEPARATOR
    {
        [Rva(0x1d0ff20)] get { throw new NoImpl(0x1d0ff20); }
    }
    public static string CAMPAIGN_LOCKED_TEXT
    {
        [Rva(0x1d101a0)] get { throw new NoImpl(0x1d101a0); }
    }
    public static string CAMPAIGN_RULE_TIP_1
    {
        [Rva(0x1d102e0)] get { throw new NoImpl(0x1d102e0); }
    }
    public static string CAMPAIGN_RULE_TIP_2
    {
        [Rva(0x1d10380)] get { throw new NoImpl(0x1d10380); }
    }
    public static string CAMPAIGN_LADDER_TEXT
    {
        [Rva(0x1d10100)] get { throw new NoImpl(0x1d10100); }
    }
    public static string STAGE_PASS_PREV_TRAINING_TO_UNLOCK
    {
        [Rva(0x1d4ce20)] get { throw new NoImpl(0x1d4ce20); }
    }
    public static string MAINLINE_CHAPTER_LOCK
    {
        [Rva(0x1d29ec0)] get { throw new NoImpl(0x1d29ec0); }
    }
    public static string MAINLINE_STAGE_LOCK
    {
        [Rva(0x1d2a0a0)] get { throw new NoImpl(0x1d2a0a0); }
    }
    public static string MAINLINE_PREPOSED_HINT
    {
        [Rva(0x1d29f60)] get { throw new NoImpl(0x1d29f60); }
    }
    public static string MAINLINE_RECAP_SPOILER_ALERT
    {
        [Rva(0x1d2a000)] get { throw new NoImpl(0x1d2a000); }
    }
    public static string MAINLINE_ANTI_SPOILER_FORMAT
    {
        [Rva(0x1d29e20)] get { throw new NoImpl(0x1d29e20); }
    }
    public static string ZONE_HOME_ACTSTAGE_NAME
    {
        [Rva(0x1d557a0)] get { throw new NoImpl(0x1d557a0); }
    }
    public static string ZONE_HOME_MAINLINE_NAME
    {
        [Rva(0x1d55a20)] get { throw new NoImpl(0x1d55a20); }
    }
    public static string ZONE_HOME_CAMPAIGN_NAME
    {
        [Rva(0x1d55840)] get { throw new NoImpl(0x1d55840); }
    }
    public static string ZONE_HOME_DAILY_CRISIS_SEASON
    {
        [Rva(0x1d558e0)] get { throw new NoImpl(0x1d558e0); }
    }
    public static string ZONE_HOME_DAILY_CRISIS_TRAIN
    {
        [Rva(0x1d55980)] get { throw new NoImpl(0x1d55980); }
    }
    public static string STAGE_WEEKLY_COMMON_NAME
    {
        [Rva(0x1d4da00)] get { throw new NoImpl(0x1d4da00); }
    }
    public static string ALERT_ET_NOT_ENOUGH
    {
        [Rva(0x1cff120)] get { throw new NoImpl(0x1cff120); }
    }
    public static string STAGE_MIX_STORY_LOCATION_LOCKED_MSG_FORMAT
    {
        [Rva(0x1d4cb00)] get { throw new NoImpl(0x1d4cb00); }
    }
    public static string STAGE_MIX_STORY_LOCATION_BLOCKED_MSG
    {
        [Rva(0x1d4ca60)] get { throw new NoImpl(0x1d4ca60); }
    }
    public static string STAGE_MIX_STORY_OVERALL_PROGRESS_FORMAT
    {
        [Rva(0x1d4cba0)] get { throw new NoImpl(0x1d4cba0); }
    }
    public static string STAGE_MIX_STORY_RETRO_PROGRESS_FORMAT
    {
        [Rva(0x1d4cce0)] get { throw new NoImpl(0x1d4cce0); }
    }
    public static string STAGE_MIX_STORY_RETRO_COIN_FORMAT
    {
        [Rva(0x1d4cc40)] get { throw new NoImpl(0x1d4cc40); }
    }
    public static string STAGE_MIX_STORY_RETRO_UNLOCK_DESC_FORMAT
    {
        [Rva(0x1d4cd80)] get { throw new NoImpl(0x1d4cd80); }
    }
    public static string STAGE_SYSTEM_UNLOCK_MIX_STORY_OVERALL
    {
        [Rva(0x1d4d780)] get { throw new NoImpl(0x1d4d780); }
    }
    public static string STAGE_SYSTEM_UNLOCK_PERM_MODE
    {
        [Rva(0x1d4d820)] get { throw new NoImpl(0x1d4d820); }
    }
    public static string CHAR_SELECT_DEFAULT_NO_CHAR
    {
        [Rva(0x1d142a0)] get { throw new NoImpl(0x1d142a0); }
    }
    public static string TAG_SKILL_SP_WITH_TIME
    {
        [Rva(0x1d4ea40)] get { throw new NoImpl(0x1d4ea40); }
    }
    public static string NO_SKILL_INFO
    {
        [Rva(0x1d2dfc0)] get { throw new NoImpl(0x1d2dfc0); }
    }
    public static string TAG_SKILL_SP_WITH_ATTACK
    {
        [Rva(0x1d4e9a0)] get { throw new NoImpl(0x1d4e9a0); }
    }
    public static string TAG_SKILL_SP_TAKEN_DAMAGE
    {
        [Rva(0x1d4e900)] get { throw new NoImpl(0x1d4e900); }
    }
    public static string TAG_SKILL_TRIGGER_AUTO
    {
        [Rva(0x1d4eae0)] get { throw new NoImpl(0x1d4eae0); }
    }
    public static string TAG_SKILL_TRIGGER_MANUAL
    {
        [Rva(0x1d4eb80)] get { throw new NoImpl(0x1d4eb80); }
    }
    public static string TAG_SKILL_TRIGGER_PASSIVE
    {
        [Rva(0x1d4ec20)] get { throw new NoImpl(0x1d4ec20); }
    }
    public static string TAG_SKILL_DURATION_FORMAT
    {
        [Rva(0x1d4e860)] get { throw new NoImpl(0x1d4e860); }
    }
    public static string ALERT_SKILL_LOCKED
    {
        [Rva(0x1d01420)] get { throw new NoImpl(0x1d01420); }
    }
    public static string ERROR_SKILL_DATA_INVALID
    {
        [Rva(0x1d21040)] get { throw new NoImpl(0x1d21040); }
    }
    public static string ALERT_BUILD_IN_CHAR_CANNOT_MODIFY_LOCK
    {
        [Rva(0x1cfec20)] get { throw new NoImpl(0x1cfec20); }
    }
    public static string CHAR_LVL_MAX
    {
        [Rva(0x1d136c0)] get { throw new NoImpl(0x1d136c0); }
    }
    public static string CHAR_LVL_MAX_NEED_EVOLVE
    {
        [Rva(0x1d13620)] get { throw new NoImpl(0x1d13620); }
    }
    public static string UNIEQUIP_DEFAULT_LEVEL_SHORT
    {
        [Rva(0x1d51e20)] get { throw new NoImpl(0x1d51e20); }
    }
    public static string CHAR_SHOW_EQUIP_LVL
    {
        [Rva(0x1d14340)] get { throw new NoImpl(0x1d14340); }
    }
    public static string CHAR_NEED_EVOLVE_TO_TRAINING
    {
        [Rva(0x1d13760)] get { throw new NoImpl(0x1d13760); }
    }
    public static string DESC_EVOLVE_ATTR_UP
    {
        [Rva(0x1d19a20)] get { throw new NoImpl(0x1d19a20); }
    }
    public static string DESC_EVOLVE_NEW_SKILL_TITLE
    {
        [Rva(0x1d19ac0)] get { throw new NoImpl(0x1d19ac0); }
    }
    public static string DESC_EVOLVE_NEW_TALENT_TITLE
    {
        [Rva(0x1d19b60)] get { throw new NoImpl(0x1d19b60); }
    }
    public static string DESC_CANNOT_TRANS_SINCE_TRAINING
    {
        [Rva(0x1d193e0)] get { throw new NoImpl(0x1d193e0); }
    }
    public static string NO_TRAINING_ROOM
    {
        [Rva(0x1d2e100)] get { throw new NoImpl(0x1d2e100); }
    }
    public static string DESC_CANNOT_TRANS_SINCE_CURRENT
    {
        [Rva(0x1d19340)] get { throw new NoImpl(0x1d19340); }
    }
    public static string ERROR_EVOLVE_CONFIRM_ERROR
    {
        [Rva(0x1d1f920)] get { throw new NoImpl(0x1d1f920); }
    }
    public static string ALERT_EVOLVE_MAX_LEVEL
    {
        [Rva(0x1cff1c0)] get { throw new NoImpl(0x1cff1c0); }
    }
    public static string ALERT_EVOLVE_NOT_ENOUGH_GOLD
    {
        [Rva(0x1cff260)] get { throw new NoImpl(0x1cff260); }
    }
    public static string ALERT_EVOLVE_NOT_ENOUGH_LEVEL_TEMPLATE
    {
        [Rva(0x1cff3a0)] get { throw new NoImpl(0x1cff3a0); }
    }
    public static string ALERT_EVOLVE_NOT_ENOUGH_ITEM_TEMPLATE
    {
        [Rva(0x1cff300)] get { throw new NoImpl(0x1cff300); }
    }
    public static string ALERT_NOT_ENOUGH
    {
        [Rva(0x1d00840)] get { throw new NoImpl(0x1d00840); }
    }
    public static string EVOLVE_NEW_TALENT_REMAIN
    {
        [Rva(0x1d217c0)] get { throw new NoImpl(0x1d217c0); }
    }
    public static string EVOLVE_NEW_TRAIT
    {
        [Rva(0x1d21900)] get { throw new NoImpl(0x1d21900); }
    }
    public static string EVOLVE_NEW_TALENT
    {
        [Rva(0x1d21860)] get { throw new NoImpl(0x1d21860); }
    }
    public static string EVOLVE_NEW_SKILL
    {
        [Rva(0x1d21720)] get { throw new NoImpl(0x1d21720); }
    }
    public static string ALERT_UPLEVEL_NOT_ENOUGH_GOLD
    {
        [Rva(0x1d02d20)] get { throw new NoImpl(0x1d02d20); }
    }
    public static string DESC_CONDITION_EVOLVED
    {
        [Rva(0x1d19660)] get { throw new NoImpl(0x1d19660); }
    }
    public static string DESC_CONDITION_FIRST_EVOLVED
    {
        [Rva(0x1d19700)] get { throw new NoImpl(0x1d19700); }
    }
    public static string DESC_CONDITION_SECOND_EVOLVED
    {
        [Rva(0x1d198e0)] get { throw new NoImpl(0x1d198e0); }
    }
    public static string DESC_CONDITION_EVOLVED_DETAIL
    {
        [Rva(0x1d195c0)] get { throw new NoImpl(0x1d195c0); }
    }
    public static string LVL_SKILL_NOT_ENOUGH_LEVEL_TEMPLATE
    {
        [Rva(0x1d29ce0)] get { throw new NoImpl(0x1d29ce0); }
    }
    public static string DESC_CONDITION_LEVEL
    {
        [Rva(0x1d19840)] get { throw new NoImpl(0x1d19840); }
    }
    public static string DESC_CONDITION_LEVEL_SHORT
    {
        [Rva(0x1d197a0)] get { throw new NoImpl(0x1d197a0); }
    }
    public static string CANNOT_SPECIALIZED
    {
        [Rva(0x1d106a0)] get { throw new NoImpl(0x1d106a0); }
    }
    public static string SKILL_LEVEL_UP
    {
        [Rva(0x1d4a260)] get { throw new NoImpl(0x1d4a260); }
    }
    public static string SKILL_LVLUP_END
    {
        [Rva(0x1d4a3a0)] get { throw new NoImpl(0x1d4a3a0); }
    }
    public static string SKILL_UNLOCK_COND
    {
        [Rva(0x1d4a440)] get { throw new NoImpl(0x1d4a440); }
    }
    public static string SKILL_LVLUP_CONFIRM
    {
        [Rva(0x1d4a300)] get { throw new NoImpl(0x1d4a300); }
    }
    public static string POTENTIAL_FAIL
    {
        [Rva(0x1d2e2e0)] get { throw new NoImpl(0x1d2e2e0); }
    }
    public static string POTENTIAL_SUCC
    {
        [Rva(0x1d2e600)] get { throw new NoImpl(0x1d2e600); }
    }
    public static string ACTIVITY_POTENTIAL_UP
    {
        [Rva(0x1cfa800)] get { throw new NoImpl(0x1cfa800); }
    }
    public static string ACTIVITY_POTENTIAL_FULL
    {
        [Rva(0x1cfa760)] get { throw new NoImpl(0x1cfa760); }
    }
    public static string FULL_POTENTIAL_TIPS
    {
        [Rva(0x1d244c0)] get { throw new NoImpl(0x1d244c0); }
    }
    public static string POTENTIAL_ITEM_NOT_ENOUGH_TIPS
    {
        [Rva(0x1d2e420)] get { throw new NoImpl(0x1d2e420); }
    }
    public static string POTENTIAL_NO_CLASSIC_HINT_DESC_FORMAT
    {
        [Rva(0x1d2e4c0)] get { throw new NoImpl(0x1d2e4c0); }
    }
    public static string POTENTIAL_NO_CLASSIC_HINT_IGNORE_CHECK
    {
        [Rva(0x1d2e560)] get { throw new NoImpl(0x1d2e560); }
    }
    public static string POTENTIAL_ITEM_DESC_FORMAT
    {
        [Rva(0x1d2e380)] get { throw new NoImpl(0x1d2e380); }
    }
    public static string ACTIVITY_POTENTIAL_DESC
    {
        [Rva(0x1cfa6c0)] get { throw new NoImpl(0x1cfa6c0); }
    }
    public static string FULL_POTENTIAL_CHARACTER_FORMAT
    {
        [Rva(0x1d24420)] get { throw new NoImpl(0x1d24420); }
    }
    public static string TOAST_FULL_POTENTIAL_VOUCHER_DESTORYED
    {
        [Rva(0x1d4fc60)] get { throw new NoImpl(0x1d4fc60); }
    }
    public static string TOAST_SPECIALIZED_START_CONFIRMED
    {
        [Rva(0x1d50ac0)] get { throw new NoImpl(0x1d50ac0); }
    }
    public static string TOAST_SPECIALIZED_OTHER_UPGRADING
    {
        [Rva(0x1d50a20)] get { throw new NoImpl(0x1d50a20); }
    }
    public static string TOAST_SPECIALIZED_NEED_HIGHER_TRAINING_ROOM
    {
        [Rva(0x1d50980)] get { throw new NoImpl(0x1d50980); }
    }
    public static string ATTR_MAX_HP
    {
        [Rva(0x1d03fe0)] get { throw new NoImpl(0x1d03fe0); }
    }
    public static string ATTR_ATK
    {
        [Rva(0x1d03cc0)] get { throw new NoImpl(0x1d03cc0); }
    }
    public static string ATTR_DEF
    {
        [Rva(0x1d03ea0)] get { throw new NoImpl(0x1d03ea0); }
    }
    public static string ATTR_MAGIC_RES
    {
        [Rva(0x1d03f40)] get { throw new NoImpl(0x1d03f40); }
    }
    public static string ATTR_REVIVE_UP
    {
        [Rva(0x1d04080)] get { throw new NoImpl(0x1d04080); }
    }
    public static string ATTR_COST
    {
        [Rva(0x1d03e00)] get { throw new NoImpl(0x1d03e00); }
    }
    public static string ATTR_BLOCK_NUM
    {
        [Rva(0x1d03d60)] get { throw new NoImpl(0x1d03d60); }
    }
    public static string ATTR_ATK_SPEED
    {
        [Rva(0x1d03c20)] get { throw new NoImpl(0x1d03c20); }
    }
    public static string DESC_ATTR_VALUE_ADD
    {
        [Rva(0x1d192a0)] get { throw new NoImpl(0x1d192a0); }
    }
    public static string NOTIFY_CHAR_LEVELUP
    {
        [Rva(0x1d2dca0)] get { throw new NoImpl(0x1d2dca0); }
    }
    public static string NOTIFY_BUILDING_BUFF_UNLOCKED
    {
        [Rva(0x1d2dac0)] get { throw new NoImpl(0x1d2dac0); }
    }
    public static string NOTIFY_BUILDING_BUFF_UPGRADE
    {
        [Rva(0x1d2db60)] get { throw new NoImpl(0x1d2db60); }
    }
    public static string NOTIFY_BUILDING_MANUFACT_SUPPLEMENT
    {
        [Rva(0x1d2dc00)] get { throw new NoImpl(0x1d2dc00); }
    }
    public static string NOTIFY_TALENT_UNLOCKED
    {
        [Rva(0x1d2dde0)] get { throw new NoImpl(0x1d2dde0); }
    }
    public static string NOTIFY_SKILL_UNLOCKED
    {
        [Rva(0x1d2dd40)] get { throw new NoImpl(0x1d2dd40); }
    }
    public static string DESC_UPLEVEL_EXPUP
    {
        [Rva(0x1d19e80)] get { throw new NoImpl(0x1d19e80); }
    }
    public static string DESC_UPLEVEL_LEVELUP
    {
        [Rva(0x1d19f20)] get { throw new NoImpl(0x1d19f20); }
    }
    public static string DESC_UPLEVEL_SKILL_UNLOCK
    {
        [Rva(0x1d19fc0)] get { throw new NoImpl(0x1d19fc0); }
    }
    public static string DESC_UPLEVEL_TALENT_UNLOCK
    {
        [Rva(0x1d1a060)] get { throw new NoImpl(0x1d1a060); }
    }
    public static string DESC_CHAR_TALENT_UNLOCK
    {
        [Rva(0x1d19480)] get { throw new NoImpl(0x1d19480); }
    }
    public static string DESC_CHAR_TALENT_UPDATE
    {
        [Rva(0x1d19520)] get { throw new NoImpl(0x1d19520); }
    }
    public static string CANNOT_OPEN_ENEMY_HANDBOOK
    {
        [Rva(0x1d10600)] get { throw new NoImpl(0x1d10600); }
    }
    public static string ENEMY_ATTACK_TYPE_SPLASH
    {
        [Rva(0x1d1bc80)] get { throw new NoImpl(0x1d1bc80); }
    }
    public static string ENEMY_OTHER
    {
        [Rva(0x1d1e700)] get { throw new NoImpl(0x1d1e700); }
    }
    public static string ENEMY_ATTACK_TYPE_NORMAL
    {
        [Rva(0x1d1bb40)] get { throw new NoImpl(0x1d1bb40); }
    }
    public static string ENEMY_DAMAGE_TYPE_HEAL
    {
        [Rva(0x1d1bd20)] get { throw new NoImpl(0x1d1bd20); }
    }
    public static string ENEMY_DAMAGE_TYPE_MAG
    {
        [Rva(0x1d1bdc0)] get { throw new NoImpl(0x1d1bdc0); }
    }
    public static string ENEMY_DAMAGE_TYPE_PHY
    {
        [Rva(0x1d1be60)] get { throw new NoImpl(0x1d1be60); }
    }
    public static string ENEMY_ATTACK_TYPE_NOT_ATTACK
    {
        [Rva(0x1d1bbe0)] get { throw new NoImpl(0x1d1bbe0); }
    }
    public static string ENEMY_MOTION_TYPE_WALK
    {
        [Rva(0x1d1e5c0)] get { throw new NoImpl(0x1d1e5c0); }
    }
    public static string ENEMY_MOTION_TYPE_FLY
    {
        [Rva(0x1d1e520)] get { throw new NoImpl(0x1d1e520); }
    }
    public static string ENEMY_HIDE_INFO
    {
        [Rva(0x1d1e480)] get { throw new NoImpl(0x1d1e480); }
    }
    public static string ENEMY_NO_DAMAGE
    {
        [Rva(0x1d1e660)] get { throw new NoImpl(0x1d1e660); }
    }
    public static string HANDBOOK_SIMULA
    {
        [Rva(0x1d262c0)] get { throw new NoImpl(0x1d262c0); }
    }
    public static string HANDBOOK_INFO_UNLOCK_LEVEL
    {
        [Rva(0x1d260e0)] get { throw new NoImpl(0x1d260e0); }
    }
    public static string HANDBOOK_INFO_UNLOCK_FAVOR
    {
        [Rva(0x1d26040)] get { throw new NoImpl(0x1d26040); }
    }
    public static string HANDBOOK_MISSION_GET
    {
        [Rva(0x1d26220)] get { throw new NoImpl(0x1d26220); }
    }
    public static string HANDBOOK_MISSION_AVAIL
    {
        [Rva(0x1d26180)] get { throw new NoImpl(0x1d26180); }
    }
    public static string HANDBOOK_UNLOCK_EVOLVE
    {
        [Rva(0x1d26360)] get { throw new NoImpl(0x1d26360); }
    }
    public static string HANDBOOK_UNLOCK_FAVOUR
    {
        [Rva(0x1d26400)] get { throw new NoImpl(0x1d26400); }
    }
    public static string HANDBOOK_UNLOCK_ITEM
    {
        [Rva(0x1d264a0)] get { throw new NoImpl(0x1d264a0); }
    }
    public static string HANDBOOK_FORCE_LOCKED
    {
        [Rva(0x1d25fa0)] get { throw new NoImpl(0x1d25fa0); }
    }
    public static string CHAR_STORY_UNLOCK_TIP
    {
        [Rva(0x1d14520)] get { throw new NoImpl(0x1d14520); }
    }
    public static string UP_CONST_TEXT
    {
        [Rva(0x1d52780)] get { throw new NoImpl(0x1d52780); }
    }
    public static string MIDDLE_CONST_TEXT
    {
        [Rva(0x1d2a6e0)] get { throw new NoImpl(0x1d2a6e0); }
    }
    public static string DOWN_CONST_TEXT
    {
        [Rva(0x1d1b6e0)] get { throw new NoImpl(0x1d1b6e0); }
    }
    public static string CHAR_ATK_SPEED_VERY_FAST
    {
        [Rva(0x1d12a40)] get { throw new NoImpl(0x1d12a40); }
    }
    public static string CHAR_ATK_SPEED_FAST
    {
        [Rva(0x1d12860)] get { throw new NoImpl(0x1d12860); }
    }
    public static string CHAR_ATK_SPEED_MEDI
    {
        [Rva(0x1d12900)] get { throw new NoImpl(0x1d12900); }
    }
    public static string CHAR_ATK_SPEED_SLOW
    {
        [Rva(0x1d129a0)] get { throw new NoImpl(0x1d129a0); }
    }
    public static string CHAR_ATK_SPEED_VERY_SLOW
    {
        [Rva(0x1d12ae0)] get { throw new NoImpl(0x1d12ae0); }
    }
    public static string CHAR_RESPAWNTIME_FAST
    {
        [Rva(0x1d13800)] get { throw new NoImpl(0x1d13800); }
    }
    public static string CHAR_RESPAWNTIME_MEDIUM
    {
        [Rva(0x1d138a0)] get { throw new NoImpl(0x1d138a0); }
    }
    public static string CHAR_RESPAWNTIME_SLOW
    {
        [Rva(0x1d13940)] get { throw new NoImpl(0x1d13940); }
    }
    public static string CHAR_RESPAWNTIME_VERY_SLOW
    {
        [Rva(0x1d139e0)] get { throw new NoImpl(0x1d139e0); }
    }
    public static string UNIEQUIP_COMMON_CHAR
    {
        [Rva(0x1d51d80)] get { throw new NoImpl(0x1d51d80); }
    }
    public static string UNIEQUIP_ATTRIBUTE_CHANGE
    {
        [Rva(0x1d51ce0)] get { throw new NoImpl(0x1d51ce0); }
    }
    public static string UNIEQUIP_SUB_PROFESSION_DESC_CHANGE
    {
        [Rva(0x1d52320)] get { throw new NoImpl(0x1d52320); }
    }
    public static string UNIEQUIP_TALENT_DESC_CHANGE
    {
        [Rva(0x1d523c0)] get { throw new NoImpl(0x1d523c0); }
    }
    public static string TOAST_TMPL_UNLOCK
    {
        [Rva(0x1d50de0)] get { throw new NoImpl(0x1d50de0); }
    }
    public static string TOAST_CHAR_TMPL_UNLOCK_AMIYA
    {
        [Rva(0x1d4f8a0)] get { throw new NoImpl(0x1d4f8a0); }
    }
    public static string TOAST_CHAR_TMPL_REFRESH_AMIYA
    {
        [Rva(0x1d4f800)] get { throw new NoImpl(0x1d4f800); }
    }
    public static string TOAST_CHAR_STAR_MARK_SET_SUCCESS
    {
        [Rva(0x1d4f760)] get { throw new NoImpl(0x1d4f760); }
    }
    public static string TOAST_FAVOR_ADD_ITEM_GET
    {
        [Rva(0x1d4fa80)] get { throw new NoImpl(0x1d4fa80); }
    }
    public static string TOAST_FAVOR_ADD_ITEM_FULL
    {
        [Rva(0x1d4f9e0)] get { throw new NoImpl(0x1d4f9e0); }
    }
    public static string CHAR_EVOLVE_UP_TALENT
    {
        [Rva(0x1d12f40)] get { throw new NoImpl(0x1d12f40); }
    }
    public static string CHAR_EVOLVE_NEW_TALENT
    {
        [Rva(0x1d12cc0)] get { throw new NoImpl(0x1d12cc0); }
    }
    public static string CHAR_EVOLVE_NEW_SKILL
    {
        [Rva(0x1d12c20)] get { throw new NoImpl(0x1d12c20); }
    }
    public static string CHAR_EVOLVE_ADD_COST
    {
        [Rva(0x1d12b80)] get { throw new NoImpl(0x1d12b80); }
    }
    public static string CHAR_EVOLVE_RDC_COST
    {
        [Rva(0x1d12d60)] get { throw new NoImpl(0x1d12d60); }
    }
    public static string CHAR_EVOLVE_UP_RANGE
    {
        [Rva(0x1d12ea0)] get { throw new NoImpl(0x1d12ea0); }
    }
    public static string CHAR_EVOLVE_UP_BLOCK
    {
        [Rva(0x1d12e00)] get { throw new NoImpl(0x1d12e00); }
    }
    public static string CHAR_EVOLVE_UP_TRAIT
    {
        [Rva(0x1d12fe0)] get { throw new NoImpl(0x1d12fe0); }
    }
    public static string CHAR_EVOLVE_UP_UNIEQUIP_UNLOCK
    {
        [Rva(0x1d13120)] get { throw new NoImpl(0x1d13120); }
    }
    public static string CHAR_EVOLVE_UP_UNIEQUIP_UNLOCK_WITH_BLANK
    {
        [Rva(0x1d13080)] get { throw new NoImpl(0x1d13080); }
    }
    public static string NAME_SQUAD
    {
        [Rva(0x1d2d980)] get { throw new NoImpl(0x1d2d980); }
    }
    public static string ALERT_SQUAD_SAME_FRIEND_ASSIST
    {
        [Rva(0x1d01600)] get { throw new NoImpl(0x1d01600); }
    }
    public static string ALERT_SQUAD_SHOULD_HAVE_MEMBER
    {
        [Rva(0x1d016a0)] get { throw new NoImpl(0x1d016a0); }
    }
    public static string ALERT_PREDEFINED_SQUAD_NOT_EDITABLE
    {
        [Rva(0x1d00ac0)] get { throw new NoImpl(0x1d00ac0); }
    }
    public static string TOAST_SQUAD_SERVICE_FAILED
    {
        [Rva(0x1d50b60)] get { throw new NoImpl(0x1d50b60); }
    }
    public static string ERROR_SQUAD_MEMBER_INVALID
    {
        [Rva(0x1d210e0)] get { throw new NoImpl(0x1d210e0); }
    }
    public static string SQUAD_ASSIST_INVALID
    {
        [Rva(0x1d4b980)] get { throw new NoImpl(0x1d4b980); }
    }
    public static string SQUAD_RENAME_EMPTY
    {
        [Rva(0x1d4bf20)] get { throw new NoImpl(0x1d4bf20); }
    }
    public static string SQUAD_RENAME_TO_LONG
    {
        [Rva(0x1d4c060)] get { throw new NoImpl(0x1d4c060); }
    }
    public static string SQUAD_RENAME_INVALID
    {
        [Rva(0x1d4bfc0)] get { throw new NoImpl(0x1d4bfc0); }
    }
    public static string SQUAD_RENAME_EMPTY_NAME
    {
        [Rva(0x1d4be80)] get { throw new NoImpl(0x1d4be80); }
    }
    public static string SQUAD_LEVEL_TEXT
    {
        [Rva(0x1d4bde0)] get { throw new NoImpl(0x1d4bde0); }
    }
    public static string ALERT_SQUAD_HARD_STAGE_LOCKED
    {
        [Rva(0x1d014c0)] get { throw new NoImpl(0x1d014c0); }
    }
    public static string ALERT_SQUAD_PREDEFINE_HARD_STAGE_LOCKED
    {
        [Rva(0x1d01560)] get { throw new NoImpl(0x1d01560); }
    }
    public static string SQUAD_ASSIST_REFRESH
    {
        [Rva(0x1d4bb60)] get { throw new NoImpl(0x1d4bb60); }
    }
    public static string SQUAD_ASSIST_NO_REMAIN_TIMES
    {
        [Rva(0x1d4bac0)] get { throw new NoImpl(0x1d4bac0); }
    }
    public static string SQUAD_CONFIRM_CLEAR_FORMATION
    {
        [Rva(0x1d4bca0)] get { throw new NoImpl(0x1d4bca0); }
    }
    public static string SQUAD_DENIED_SQUAD_NUM_EXCEED
    {
        [Rva(0x1d4bd40)] get { throw new NoImpl(0x1d4bd40); }
    }
    public static string SQUAD_ASSIST_CHAR_ALREADY_EXIST
    {
        [Rva(0x1d4b660)] get { throw new NoImpl(0x1d4b660); }
    }
    public static string SQUAD_ASSIST_EXCLUSIVE_CHAR_ALREADY_EXIST_WITHOUT_CHAR_INFO
    {
        [Rva(0x1d4b840)] get { throw new NoImpl(0x1d4b840); }
    }
    public static string SQUAD_ASSIST_EXCLUSIVE_CHAR_ALREADY_EXIST
    {
        [Rva(0x1d4b8e0)] get { throw new NoImpl(0x1d4b8e0); }
    }
    public static string SQUAD_ASSIST_CHAR_REQUIRED
    {
        [Rva(0x1d4b7a0)] get { throw new NoImpl(0x1d4b7a0); }
    }
    public static string SQUAD_ASSIST_CHAR_BANNED_BY_RUNE
    {
        [Rva(0x1d4b700)] get { throw new NoImpl(0x1d4b700); }
    }
    public static string SQUAD_SELECT_CHAR_BANNED_BY_RUNE
    {
        [Rva(0x1d4c240)] get { throw new NoImpl(0x1d4c240); }
    }
    public static string SQUAD_SELECT_CHAR_PREDEFINED_JUDGE_TIPS
    {
        [Rva(0x1d4c2e0)] get { throw new NoImpl(0x1d4c2e0); }
    }
    public static string SQUAD_REQUIRED_CHAR_NAME
    {
        [Rva(0x1d4c1a0)] get { throw new NoImpl(0x1d4c1a0); }
    }
    public static string SQUAD_REQUIRED_CHAR_EVOLVE
    {
        [Rva(0x1d4c100)] get { throw new NoImpl(0x1d4c100); }
    }
    public static string FRIEND_LOGIN_TIME_TODAY
    {
        [Rva(0x1d24100)] get { throw new NoImpl(0x1d24100); }
    }
    public static string SKIN_MODEL
    {
        [Rva(0x1d4a760)] get { throw new NoImpl(0x1d4a760); }
    }
    public static string SKIN_DRAWER
    {
        [Rva(0x1d4a4e0)] get { throw new NoImpl(0x1d4a4e0); }
    }
    public static string SKIN_ILLUST_0_TEXT_GREEK
    {
        [Rva(0x1d4a580)] get { throw new NoImpl(0x1d4a580); }
    }
    public static string SKIN_ILLUST_1_TEXT_GREEK
    {
        [Rva(0x1d4a620)] get { throw new NoImpl(0x1d4a620); }
    }
    public static string SKIN_ILLUST_2_TEXT_GREEK
    {
        [Rva(0x1d4a6c0)] get { throw new NoImpl(0x1d4a6c0); }
    }
    public static string SKIN_TMPL_ENSURE
    {
        [Rva(0x1d4a800)] get { throw new NoImpl(0x1d4a800); }
    }
    public static string SKIN_TMPL_NO_MATCH
    {
        [Rva(0x1d4a8a0)] get { throw new NoImpl(0x1d4a8a0); }
    }
    public static string SHOP_GP_TICKET_JUDGE_DIALOG_TIP_FORMAT
    {
        [Rva(0x1d48460)] get { throw new NoImpl(0x1d48460); }
    }
    public static string BUY_SUCCESS
    {
        [Rva(0x1d0fd40)] get { throw new NoImpl(0x1d0fd40); }
    }
    public static string SHOP_GP_CHECK_IN_PROGRESS_FORMAT
    {
        [Rva(0x1d483c0)] get { throw new NoImpl(0x1d483c0); }
    }
    public static string SHOP_GP_CHECK_IN_DETAIL_REWARD_TITLE_FORMAT
    {
        [Rva(0x1d48320)] get { throw new NoImpl(0x1d48320); }
    }
    public static string SHOP_BUY_FAIL
    {
        [Rva(0x1d47600)] get { throw new NoImpl(0x1d47600); }
    }
    public static string BUY_SKIN_ENSURE
    {
        [Rva(0x1d0fca0)] get { throw new NoImpl(0x1d0fca0); }
    }
    public static string BUY_SKIN_ENSURE_2
    {
        [Rva(0x1d0fc00)] get { throw new NoImpl(0x1d0fc00); }
    }
    public static string SHOP_TIME_OUT_WARNING
    {
        [Rva(0x1d49040)] get { throw new NoImpl(0x1d49040); }
    }
    public static string SHOP_MONTHLY_SUB_REMAIN_TIME
    {
        [Rva(0x1d486e0)] get { throw new NoImpl(0x1d486e0); }
    }
    public static string SHOP_CHAR_FORMAT
    {
        [Rva(0x1d479c0)] get { throw new NoImpl(0x1d479c0); }
    }
    public static string SHOP_RECOMMEND_TEMPLATE_GIFT_AVAIL_COUNT
    {
        [Rva(0x1d48a00)] get { throw new NoImpl(0x1d48a00); }
    }
    public static string SHOP_RECOMMEND_TEMPLATE_SKIN_NAME_FORMAT
    {
        [Rva(0x1d48aa0)] get { throw new NoImpl(0x1d48aa0); }
    }
    public static string SHOP_RECOMMEND_TEMPLATE_FURN_HINT_FORMAT
    {
        [Rva(0x1d48960)] get { throw new NoImpl(0x1d48960); }
    }
    public static string SHOP_REPLENISH_TEXT
    {
        [Rva(0x1d48dc0)] get { throw new NoImpl(0x1d48dc0); }
    }
    public static string SHOP_WAIT_FOR_REPLENISH
    {
        [Rva(0x1d494a0)] get { throw new NoImpl(0x1d494a0); }
    }
    public static string SHOP_NO_MONTHLY_SUB
    {
        [Rva(0x1d488c0)] get { throw new NoImpl(0x1d488c0); }
    }
    public static string SHOP_SKIN_CHAR_NAME
    {
        [Rva(0x1d48f00)] get { throw new NoImpl(0x1d48f00); }
    }
    public static string SHOP_GROUP_COUNT
    {
        [Rva(0x1d48500)] get { throw new NoImpl(0x1d48500); }
    }
    public static string CASH_SHOP_PLUS_DIAMOND
    {
        [Rva(0x1d113c0)] get { throw new NoImpl(0x1d113c0); }
    }
    public static string CASH_PRICE_CURRENCY
    {
        [Rva(0x1d11320)] get { throw new NoImpl(0x1d11320); }
    }
    public static string SHOP_CONST_COUNT
    {
        [Rva(0x1d47b00)] get { throw new NoImpl(0x1d47b00); }
    }
    public static string SHOP_REMAIN_COUNT
    {
        [Rva(0x1d48be0)] get { throw new NoImpl(0x1d48be0); }
    }
    public static string SHOP_REMAIN_UNLIMIT
    {
        [Rva(0x1d48d20)] get { throw new NoImpl(0x1d48d20); }
    }
    public static string SHOP_CHAR_COMMON
    {
        [Rva(0x1d47920)] get { throw new NoImpl(0x1d47920); }
    }
    public static string SHOP_SKIN_COMMON
    {
        [Rva(0x1d48fa0)] get { throw new NoImpl(0x1d48fa0); }
    }
    public static string SHOP_DETAIL_CHAR_COMMON
    {
        [Rva(0x1d47c40)] get { throw new NoImpl(0x1d47c40); }
    }
    public static string SHOP_AVAIL_COUNT
    {
        [Rva(0x1d474c0)] get { throw new NoImpl(0x1d474c0); }
    }
    public static string SHOP_FURN_AVAIL_COUNT
    {
        [Rva(0x1d481e0)] get { throw new NoImpl(0x1d481e0); }
    }
    public static string SHOP_AVAIL_UNLIMIT
    {
        [Rva(0x1d47560)] get { throw new NoImpl(0x1d47560); }
    }
    public static string SHOP_FURN_AVAIL_UNLIMIT
    {
        [Rva(0x1d48280)] get { throw new NoImpl(0x1d48280); }
    }
    public static string SHOP_CURRENT_COUNT
    {
        [Rva(0x1d47ba0)] get { throw new NoImpl(0x1d47ba0); }
    }
    public static string SHOP_DETAIL_FURN_THEME_COMMON
    {
        [Rva(0x1d47ce0)] get { throw new NoImpl(0x1d47ce0); }
    }
    public static string SHOP_UNLIMIT_SYMBOL
    {
        [Rva(0x1d490e0)] get { throw new NoImpl(0x1d490e0); }
    }
    public static string SHOP_LEVEL_LIMIT
    {
        [Rva(0x1d485a0)] get { throw new NoImpl(0x1d485a0); }
    }
    public static string SHOP_CANNONT_AFFORD
    {
        [Rva(0x1d47880)] get { throw new NoImpl(0x1d47880); }
    }
    public static string SHOP_CANNONT_AFFORD_COMMON
    {
        [Rva(0x1d477e0)] get { throw new NoImpl(0x1d477e0); }
    }
    public static string SHOP_MONTHLY_SUB_START
    {
        [Rva(0x1d48780)] get { throw new NoImpl(0x1d48780); }
    }
    public static string SHOP_MONTHLY_SUB_PERDAY
    {
        [Rva(0x1d48640)] get { throw new NoImpl(0x1d48640); }
    }
    public static string SHOP_NOT_HAVE_MONTHLY_SUB
    {
        [Rva(0x1d48820)] get { throw new NoImpl(0x1d48820); }
    }
    public static string SHOP_REMAIN_DAY
    {
        [Rva(0x1d48c80)] get { throw new NoImpl(0x1d48c80); }
    }
    public static string SHOP_REFRESH_TIME
    {
        [Rva(0x1d48b40)] get { throw new NoImpl(0x1d48b40); }
    }
    public static string SHOP_BUY_SKIN
    {
        [Rva(0x1d47740)] get { throw new NoImpl(0x1d47740); }
    }
    public static string SHOP_BUY_SKIN_WITH_GIFT
    {
        [Rva(0x1d476a0)] get { throw new NoImpl(0x1d476a0); }
    }
    public static string TEXT_BUY_SKIN_WITH_VOUCHER
    {
        [Rva(0x1d4ef40)] get { throw new NoImpl(0x1d4ef40); }
    }
    public static string TEXT_VOUCHER_GET_SKIN_NAME
    {
        [Rva(0x1d4f4e0)] get { throw new NoImpl(0x1d4f4e0); }
    }
    public static string HOME_THEME_LIMIT_DEFAULT_DESC
    {
        [Rva(0x1d26ae0)] get { throw new NoImpl(0x1d26ae0); }
    }
    public static string HOME_THEME_CHANGE_SUCC_DESC_PREVIEW_ONLY
    {
        [Rva(0x1d26a40)] get { throw new NoImpl(0x1d26a40); }
    }
    public static string HOME_BACKGROUND_CHANGE_SUCC_DESC_PREVIEW_ONLY
    {
        [Rva(0x1d26720)] get { throw new NoImpl(0x1d26720); }
    }
    public static string SHOP_CHOOSE_SHOP_NAME
    {
        [Rva(0x1d47a60)] get { throw new NoImpl(0x1d47a60); }
    }
    public static string SHOP_DONT_SELECT
    {
        [Rva(0x1d47d80)] get { throw new NoImpl(0x1d47d80); }
    }
    public static string TOAST_NO_POTENTIAL_ITEM_TO_CONVERT
    {
        [Rva(0x1d505c0)] get { throw new NoImpl(0x1d505c0); }
    }
    public static string TOAST_NO_CLASSIC_POTENTIAL_ITEM_TO_CONVERT
    {
        [Rva(0x1d50520)] get { throw new NoImpl(0x1d50520); }
    }
    public static string TOAST_NO_SOCIAL_RECEIVE
    {
        [Rva(0x1d50660)] get { throw new NoImpl(0x1d50660); }
    }
    public static string SHOP_ERROR_MONTHLY_SUB_TIME_EXCEED
    {
        [Rva(0x1d480a0)] get { throw new NoImpl(0x1d480a0); }
    }
    public static string SHOP_ERROR_INVALID_CASH_PRODUCT
    {
        [Rva(0x1d48000)] get { throw new NoImpl(0x1d48000); }
    }
    public static string SHOP_ERROR_CASH_NOTHING_RECEIVED
    {
        [Rva(0x1d47e20)] get { throw new NoImpl(0x1d47e20); }
    }
    public static string SHOP_ERROR_CREATE_ORDER_TIMEOUT
    {
        [Rva(0x1d47f60)] get { throw new NoImpl(0x1d47f60); }
    }
    public static string SHOP_ERROR_CREATE_ORDER_FAILED
    {
        [Rva(0x1d47ec0)] get { throw new NoImpl(0x1d47ec0); }
    }
    public static string SHOP_ERROR_UNFINISHED_ORDERS_NOT_CONFIRMED
    {
        [Rva(0x1d48140)] get { throw new NoImpl(0x1d48140); }
    }
    public static string SHOP_ROUTE_TO_CASH_SHOP
    {
        [Rva(0x1d48e60)] get { throw new NoImpl(0x1d48e60); }
    }
    public static string SHOP_ALERT_MINOR_USER_PAYMENT
    {
        [Rva(0x1d47420)] get { throw new NoImpl(0x1d47420); }
    }
    public static string TEMPLATE_SHOP_CLOSE
    {
        [Rva(0x1d4ee00)] get { throw new NoImpl(0x1d4ee00); }
    }
    public static string TEMPLATE_SHOP_REPLICATE
    {
        [Rva(0x1d4eea0)] get { throw new NoImpl(0x1d4eea0); }
    }
    public static string SHOP_VOUCHER_PICK_TITLE
    {
        [Rva(0x1d49400)] get { throw new NoImpl(0x1d49400); }
    }
    public static string SHOP_VOUCHER_EVOLVE_TITLE
    {
        [Rva(0x1d49180)] get { throw new NoImpl(0x1d49180); }
    }
    public static string SHOP_VOUCHER_LEVEL_MAX_4_TITLE
    {
        [Rva(0x1d49220)] get { throw new NoImpl(0x1d49220); }
    }
    public static string SHOP_VOUCHER_LEVEL_MAX_5_TITLE
    {
        [Rva(0x1d492c0)] get { throw new NoImpl(0x1d492c0); }
    }
    public static string SHOP_VOUCHER_LEVEL_MAX_6_TITLE
    {
        [Rva(0x1d49360)] get { throw new NoImpl(0x1d49360); }
    }
    public static string VOUCHER_SKILL_SPECIALLEVELMAX_TITLE
    {
        [Rva(0x1d55520)] get { throw new NoImpl(0x1d55520); }
    }
    public static string VOUCHER_SKILL_SPECIALLEVELMAX_6_TITLE
    {
        [Rva(0x1d55480)] get { throw new NoImpl(0x1d55480); }
    }
    public static string VOUCHER_EVOLVE_EMPTY_TEXT
    {
        [Rva(0x1d55340)] get { throw new NoImpl(0x1d55340); }
    }
    public static string VOUCHER_SKILL_EMPTY_TEXT
    {
        [Rva(0x1d553e0)] get { throw new NoImpl(0x1d553e0); }
    }
    public static string NAME_MAIL_SENDER_UNKOWN
    {
        [Rva(0x1d2d8e0)] get { throw new NoImpl(0x1d2d8e0); }
    }
    public static string ALERT_MAIL_RECEIVED
    {
        [Rva(0x1d00340)] get { throw new NoImpl(0x1d00340); }
    }
    public static string ALERT_NO_MAIL_NEED_RECEIVE
    {
        [Rva(0x1d00a20)] get { throw new NoImpl(0x1d00a20); }
    }
    public static string ALERT_NO_MAIL_NEED_DELETE
    {
        [Rva(0x1d00980)] get { throw new NoImpl(0x1d00980); }
    }
    public static string MAIL_ARCHIVE_UNLOCK_TOAST
    {
        [Rva(0x1d29d80)] get { throw new NoImpl(0x1d29d80); }
    }
    public static string DESC_AP_RECOVER_COUNT_DOWN
    {
        [Rva(0x1d19200)] get { throw new NoImpl(0x1d19200); }
    }
    public static string ALERT_CRYSTAL_NOT_ENOUGH_TO_BUY_AP
    {
        [Rva(0x1cfed60)] get { throw new NoImpl(0x1cfed60); }
    }
    public static string ALERT_AP_ALREADY_FULL
    {
        [Rva(0x1cfe400)] get { throw new NoImpl(0x1cfe400); }
    }
    public static string AP_BUY_TEXT
    {
        [Rva(0x1d035e0)] get { throw new NoImpl(0x1d035e0); }
    }
    public static string AP_BUY_TEXT_WITHOUT_REMAINTIMES
    {
        [Rva(0x1d03540)] get { throw new NoImpl(0x1d03540); }
    }
    public static string AP_BUY_REMAIN_TIMES
    {
        [Rva(0x1d034a0)] get { throw new NoImpl(0x1d034a0); }
    }
    public static string AP_BUY_COST_DESC
    {
        [Rva(0x1d03400)] get { throw new NoImpl(0x1d03400); }
    }
    public static string AP_LIMIT_OUT_NOTIFACTY
    {
        [Rva(0x1d03680)] get { throw new NoImpl(0x1d03680); }
    }
    public static string ALERT_AP_BUY_SUCCESS
    {
        [Rva(0x1cfe4a0)] get { throw new NoImpl(0x1cfe4a0); }
    }
    public static string DESC_HOME_ALL_STAGE_COMPELTE
    {
        [Rva(0x1d19c00)] get { throw new NoImpl(0x1d19c00); }
    }
    public static string DESC_CUR_CHAPTER_COMPLETE
    {
        [Rva(0x1d19980)] get { throw new NoImpl(0x1d19980); }
    }
    public static string ALERT_DAILY_REAUTH_FAILED
    {
        [Rva(0x1cfee00)] get { throw new NoImpl(0x1cfee00); }
    }
    public static string EXCHANGE_DIAMOND_TEXT
    {
        [Rva(0x1d21c20)] get { throw new NoImpl(0x1d21c20); }
    }
    public static string EXCHANGE_DIAMOND_SUCC
    {
        [Rva(0x1d21b80)] get { throw new NoImpl(0x1d21b80); }
    }
    public static string CHECK_IN_DATE
    {
        [Rva(0x1d145c0)] get { throw new NoImpl(0x1d145c0); }
    }
    public static string ALERT_HOME_SETTING_APPLIED
    {
        [Rva(0x1cffd00)] get { throw new NoImpl(0x1cffd00); }
    }
    public static string CHECK_IN_REMAIN_DATE
    {
        [Rva(0x1d14660)] get { throw new NoImpl(0x1d14660); }
    }
    public static string ALERT_NO_ANNOUNCE
    {
        [Rva(0x1d008e0)] get { throw new NoImpl(0x1d008e0); }
    }
    public static string ALERT_ANNOUNE_ACTIVITY_NOT_OPEN
    {
        [Rva(0x1cfe2c0)] get { throw new NoImpl(0x1cfe2c0); }
    }
    public static string ALERT_ANNOUNE_SHOP_NOT_OPEN
    {
        [Rva(0x1cfe360)] get { throw new NoImpl(0x1cfe360); }
    }
    public static string ALERT_START_BATTLE_STAGE_IS_LOCKED
    {
        [Rva(0x1d01880)] get { throw new NoImpl(0x1d01880); }
    }
    public static string ALERT_START_BATTLE_COST_NOT_ENOUGH
    {
        [Rva(0x1d017e0)] get { throw new NoImpl(0x1d017e0); }
    }
    public static string ALERT_START_BATTLE_UNKNOWN_ERROR
    {
        [Rva(0x1d01920)] get { throw new NoImpl(0x1d01920); }
    }
    public static string ALERT_BATTLE_RES_CORRUPTED_ERROR
    {
        [Rva(0x1cfe720)] get { throw new NoImpl(0x1cfe720); }
    }
    public static string DIALOG_BATTLE_SERVICE_RETRY
    {
        [Rva(0x1d1a2e0)] get { throw new NoImpl(0x1d1a2e0); }
    }
    public static string ALERT_FINISH_BATTLE_SERVICE_FAILED
    {
        [Rva(0x1cff4e0)] get { throw new NoImpl(0x1cff4e0); }
    }
    public static string ALERT_BLOCK_ANY_ROUTES
    {
        [Rva(0x1cfe7c0)] get { throw new NoImpl(0x1cfe7c0); }
    }
    public static string ALERT_CANCEL_DIRECTION_SELECTION_IN_TUTORIAL
    {
        [Rva(0x1cfecc0)] get { throw new NoImpl(0x1cfecc0); }
    }
    public static string ERROR_BATTLE_JOURNAL_SAVE_FAILED
    {
        [Rva(0x1d1e8e0)] get { throw new NoImpl(0x1d1e8e0); }
    }
    public static string ERROR_BATTLE_RECORD_SAVE_FAILED
    {
        [Rva(0x1d1e980)] get { throw new NoImpl(0x1d1e980); }
    }
    public static string ERROR_BATTLE_JOURNAL_INVALID
    {
        [Rva(0x1d1e840)] get { throw new NoImpl(0x1d1e840); }
    }
    public static string DIALOG_CONFIRM_EXIT_AUTO_BATTLE
    {
        [Rva(0x1d1a7e0)] get { throw new NoImpl(0x1d1a7e0); }
    }
    public static string DIALOG_JUDGE_TWOSTAR_AUTO_BATTLE
    {
        [Rva(0x1d1aec0)] get { throw new NoImpl(0x1d1aec0); }
    }
    public static string DIALOG_COMBO_CARD_AUTO_BATTLE_TOP
    {
        [Rva(0x1d1a6a0)] get { throw new NoImpl(0x1d1a6a0); }
    }
    public static string DIALOG_AUTO_BATTLE_GIVE_UP
    {
        [Rva(0x1d1a240)] get { throw new NoImpl(0x1d1a240); }
    }
    public static string DIALOG_AUTO_BATTLE_GIVE_UP_COMBO_CARD
    {
        [Rva(0x1d1a1a0)] get { throw new NoImpl(0x1d1a1a0); }
    }
    public static string DIALOG_JUDGE_TWOSTAR_AUTO_BATTLE_COMBO_CARD
    {
        [Rva(0x1d1ae20)] get { throw new NoImpl(0x1d1ae20); }
    }
    public static string DIALOG_CONFIRM_EXIT_AUTO_BATTLE_COMBO_CARD
    {
        [Rva(0x1d1a740)] get { throw new NoImpl(0x1d1a740); }
    }
    public static string ADD_FRIEND_STRING
    {
        [Rva(0x1cfe0e0)] get { throw new NoImpl(0x1cfe0e0); }
    }
    public static string JUDGE_DELETE_FRIEND
    {
        [Rva(0x1d28480)] get { throw new NoImpl(0x1d28480); }
    }
    public static string APPLY_ASSIST_STRING
    {
        [Rva(0x1d03040)] get { throw new NoImpl(0x1d03040); }
    }
    public static string FRIEND_SEND
    {
        [Rva(0x1d24380)] get { throw new NoImpl(0x1d24380); }
    }
    public static string FRIEND_ADDED
    {
        [Rva(0x1d23d40)] get { throw new NoImpl(0x1d23d40); }
    }
    public static string FRIEND_ALREADY_SEND
    {
        [Rva(0x1d23de0)] get { throw new NoImpl(0x1d23de0); }
    }
    public static string FRIEND_ASSIST_DESCREPTION_UP
    {
        [Rva(0x1d23f20)] get { throw new NoImpl(0x1d23f20); }
    }
    public static string FRIEND_ASSIST_DESCREPTION_DOWN
    {
        [Rva(0x1d23e80)] get { throw new NoImpl(0x1d23e80); }
    }
    public static string SQUAD_ASSIST_LEVEL_TIP
    {
        [Rva(0x1d4ba20)] get { throw new NoImpl(0x1d4ba20); }
    }
    public static string TOAST_FRIEND_SEARCH_RESULT_EMPTY
    {
        [Rva(0x1d4fbc0)] get { throw new NoImpl(0x1d4fbc0); }
    }
    public static string TOAST_FRIEND_SEARCH_INPUT_EMPTY
    {
        [Rva(0x1d4fb20)] get { throw new NoImpl(0x1d4fb20); }
    }
    public static string BATTLE_BTNTEXT_GIVEUP
    {
        [Rva(0x1d04620)] get { throw new NoImpl(0x1d04620); }
    }
    public static string BATTLE_BTNTEXT_CONT_SETTLE
    {
        [Rva(0x1d04580)] get { throw new NoImpl(0x1d04580); }
    }
    public static string BATTLE_BTNTEXT_RETURN
    {
        [Rva(0x1d046c0)] get { throw new NoImpl(0x1d046c0); }
    }
    public static string CANNOT_AUTO_BATTLE_DEFAULT
    {
        [Rva(0x1d10560)] get { throw new NoImpl(0x1d10560); }
    }
    public static string CANNOT_AUTO_BATTLE_CAMPAIGN
    {
        [Rva(0x1d104c0)] get { throw new NoImpl(0x1d104c0); }
    }
    public static string BEFORE_BATTLE_TRIGGER
    {
        [Rva(0x1d05200)] get { throw new NoImpl(0x1d05200); }
    }
    public static string AFTER_BATTLE_TRIGGER
    {
        [Rva(0x1cfe220)] get { throw new NoImpl(0x1cfe220); }
    }
    public static string BATTLE_FINISH_REWARD
    {
        [Rva(0x1d04c60)] get { throw new NoImpl(0x1d04c60); }
    }
    public static string BATTLE_FINISH_AP_UP
    {
        [Rva(0x1d04800)] get { throw new NoImpl(0x1d04800); }
    }
    public static string BATTLE_FINISH_AP_RECOVER
    {
        [Rva(0x1d04760)] get { throw new NoImpl(0x1d04760); }
    }
    public static string BATTLE_FINISH_PRY
    {
        [Rva(0x1d04bc0)] get { throw new NoImpl(0x1d04bc0); }
    }
    public static string BATTLE_FINISH_PRY_DIFFICULTY_FORMAT
    {
        [Rva(0x1d04b20)] get { throw new NoImpl(0x1d04b20); }
    }
    public static string BATTLE_FINISH_MULTIPLE_STAT_SUCC
    {
        [Rva(0x1d04a80)] get { throw new NoImpl(0x1d04a80); }
    }
    public static string BATTLE_FINISH_MULTIPLE_STAT_FAIL
    {
        [Rva(0x1d049e0)] get { throw new NoImpl(0x1d049e0); }
    }
    public static string BATTLE_FINISH_MULTIPLE_REWARD
    {
        [Rva(0x1d04940)] get { throw new NoImpl(0x1d04940); }
    }
    public static string BUY_AP_OUT_OF_LIMIT
    {
        [Rva(0x1d0fb60)] get { throw new NoImpl(0x1d0fb60); }
    }
    public static string INVENTORY_BUY_AP_OUT_OF_LIMIT
    {
        [Rva(0x1d27940)] get { throw new NoImpl(0x1d27940); }
    }
    public static string BATTLE_FINISH_FAIL_REWARD
    {
        [Rva(0x1d048a0)] get { throw new NoImpl(0x1d048a0); }
    }
    public static string FAST_CAMP_CONFIRM_DESC
    {
        [Rva(0x1d21e00)] get { throw new NoImpl(0x1d21e00); }
    }
    public static string FAST_CAMP_LOCK_NOTKT
    {
        [Rva(0x1d21fe0)] get { throw new NoImpl(0x1d21fe0); }
    }
    public static string FAST_CAMP_LOCK_TRAIN
    {
        [Rva(0x1d22080)] get { throw new NoImpl(0x1d22080); }
    }
    public static string FAST_CAMP_LOCK_NORCD
    {
        [Rva(0x1d21ea0)] get { throw new NoImpl(0x1d21ea0); }
    }
    public static string FAST_CAMP_LOCK_NOREWARD
    {
        [Rva(0x1d21f40)] get { throw new NoImpl(0x1d21f40); }
    }
    public static string ALERT_FRIEND_VISIT_BUILDING_LOCKED
    {
        [Rva(0x1cffa80)] get { throw new NoImpl(0x1cffa80); }
    }
    public static string ALERT_FRIEND_FULL_CANNOT_SEND
    {
        [Rva(0x1cff760)] get { throw new NoImpl(0x1cff760); }
    }
    public static string ALERT_FRIEND_FULL_CANNOT_DEAL
    {
        [Rva(0x1cff6c0)] get { throw new NoImpl(0x1cff6c0); }
    }
    public static string ALERT_FRIEND_REQUESTED_FULL_CANNOT_DEAL
    {
        [Rva(0x1cff940)] get { throw new NoImpl(0x1cff940); }
    }
    public static string ALERT_FRIEND_REUQEST_DEAL_SUC
    {
        [Rva(0x1cff9e0)] get { throw new NoImpl(0x1cff9e0); }
    }
    public static string ALERT_FRIEND_OUT_OF_DATE_CANNOT_DEAL
    {
        [Rva(0x1cff8a0)] get { throw new NoImpl(0x1cff8a0); }
    }
    public static string ALERT_FRIEND_EMPTY_ALIAS
    {
        [Rva(0x1cff620)] get { throw new NoImpl(0x1cff620); }
    }
    public static string ALERT_FRIEND_INVALID_ALIAS
    {
        [Rva(0x1cff800)] get { throw new NoImpl(0x1cff800); }
    }
    public static string FRIEND_EMPTY_TEXT
    {
        [Rva(0x1d24060)] get { throw new NoImpl(0x1d24060); }
    }
    public static string FRIEND_DIY_TEXT
    {
        [Rva(0x1d23fc0)] get { throw new NoImpl(0x1d23fc0); }
    }
    public static string ALERT_RESUME_TOO_LONG
    {
        [Rva(0x1d011a0)] get { throw new NoImpl(0x1d011a0); }
    }
    public static string ALERT_RESUME_ILLEGAL_CHAR
    {
        [Rva(0x1d01060)] get { throw new NoImpl(0x1d01060); }
    }
    public static string ALERT_RESUME_ILLEGAL_WORD
    {
        [Rva(0x1d01100)] get { throw new NoImpl(0x1d01100); }
    }
    public static string ALERT_NAME_CARD_RESUME_TOO_LONG
    {
        [Rva(0x1d005c0)] get { throw new NoImpl(0x1d005c0); }
    }
    public static string ALERT_NAME_CARD_RESUME_ILLEGAL_CHAR
    {
        [Rva(0x1d00480)] get { throw new NoImpl(0x1d00480); }
    }
    public static string ALERT_NAME_CARD_RESUME_ILLEGAL_WORD
    {
        [Rva(0x1d00520)] get { throw new NoImpl(0x1d00520); }
    }
    public static string NO_RESUME_SELF
    {
        [Rva(0x1d2df20)] get { throw new NoImpl(0x1d2df20); }
    }
    public static string NO_RESUME_NOT_SELF
    {
        [Rva(0x1d2de80)] get { throw new NoImpl(0x1d2de80); }
    }
    public static string FRIEND_RARITY_LEVEL_LIMIT
    {
        [Rva(0x1d241a0)] get { throw new NoImpl(0x1d241a0); }
    }
    public static string FRIEND_RARITY_TOAST
    {
        [Rva(0x1d242e0)] get { throw new NoImpl(0x1d242e0); }
    }
    public static string FRIEND_RARITY_LEVEL_NO_LIMIT
    {
        [Rva(0x1d24240)] get { throw new NoImpl(0x1d24240); }
    }
    public static string ALERT_FRIEND_ALREADY_REQUEST
    {
        [Rva(0x1cff580)] get { throw new NoImpl(0x1cff580); }
    }
    public static string NAME_CARD_COPY_UID
    {
        [Rva(0x1d2d7a0)] get { throw new NoImpl(0x1d2d7a0); }
    }
    public static string NAME_CARD_CANNOT_SELECT_MODULE
    {
        [Rva(0x1d2d700)] get { throw new NoImpl(0x1d2d700); }
    }
    public static string NAME_CARD_EQUIPMENT_COLLECTION_ITEM_INFO_FORMAT
    {
        [Rva(0x1d2d840)] get { throw new NoImpl(0x1d2d840); }
    }
    public static string BUILDING_LEVEL_INFO_POWER_PROVIDE
    {
        [Rva(0x1d0b740)] get { throw new NoImpl(0x1d0b740); }
    }
    public static string BUILDING_LEVEL_INFO_POWER_COST
    {
        [Rva(0x1d0b6a0)] get { throw new NoImpl(0x1d0b6a0); }
    }
    public static string BUILDING_LEVEL_INFO_PRODUCT_SPEED
    {
        [Rva(0x1d0b880)] get { throw new NoImpl(0x1d0b880); }
    }
    public static string BUILDING_LEVEL_INFO_PRODUCT_CAPACITY
    {
        [Rva(0x1d0b7e0)] get { throw new NoImpl(0x1d0b7e0); }
    }
    public static string BUILDING_LEVEL_INFO_SHOP_COUNT
    {
        [Rva(0x1d0ba60)] get { throw new NoImpl(0x1d0ba60); }
    }
    public static string BUILDING_LEVEL_INFO_SHOP_SPEED
    {
        [Rva(0x1d0bb00)] get { throw new NoImpl(0x1d0bb00); }
    }
    public static string BUILDING_LEVEL_INFO_SHOP_CAPACITY
    {
        [Rva(0x1d0b9c0)] get { throw new NoImpl(0x1d0b9c0); }
    }
    public static string BUILDING_LEVEL_INFO_HIRE_ECON_RATE
    {
        [Rva(0x1d0b100)] get { throw new NoImpl(0x1d0b100); }
    }
    public static string BUILDING_LEVEL_INFO_HIRE_SLOT_PVD
    {
        [Rva(0x1d0b1a0)] get { throw new NoImpl(0x1d0b1a0); }
    }
    public static string BUILDING_LEVEL_INFO_DORM_MP_REC
    {
        [Rva(0x1d0af20)] get { throw new NoImpl(0x1d0af20); }
    }
    public static string BUILDING_LEVEL_INFO_DORM_WEIGHT_LIM
    {
        [Rva(0x1d0afc0)] get { throw new NoImpl(0x1d0afc0); }
    }
    public static string BUILDING_LEVEL_INFO_MEETING_FRD_SLOT
    {
        [Rva(0x1d0b380)] get { throw new NoImpl(0x1d0b380); }
    }
    public static string BUILDING_LEVEL_INFO_MEETING_VISITOR_NUM
    {
        [Rva(0x1d0b420)] get { throw new NoImpl(0x1d0b420); }
    }
    public static string BUILDING_LEVEL_INFO_LVL_UP_TIME
    {
        [Rva(0x1d0b2e0)] get { throw new NoImpl(0x1d0b2e0); }
    }
    public static string BUILDING_LEVEL_INFO_ROOM_MAX_LVL
    {
        [Rva(0x1d0b920)] get { throw new NoImpl(0x1d0b920); }
    }
    public static string BUILDING_LEVEL_INFO_DIY_LVL
    {
        [Rva(0x1d0ae80)] get { throw new NoImpl(0x1d0ae80); }
    }
    public static string BUILDING_LEVEL_INFO_COMFORT
    {
        [Rva(0x1d0ade0)] get { throw new NoImpl(0x1d0ade0); }
    }
    public static string BUILDING_LEVEL_INFO_FURNI_COUNT
    {
        [Rva(0x1d0b060)] get { throw new NoImpl(0x1d0b060); }
    }
    public static string BUILDING_LEVEL_INFO_CHAR_STATION
    {
        [Rva(0x1d0aca0)] get { throw new NoImpl(0x1d0aca0); }
    }
    public static string BUILDING_LEVEL_INFO_ORDER_NUM
    {
        [Rva(0x1d0b560)] get { throw new NoImpl(0x1d0b560); }
    }
    public static string BUILDING_LEVEL_INFO_ORDER_QUALITY
    {
        [Rva(0x1d0b600)] get { throw new NoImpl(0x1d0b600); }
    }
    public static string BUILDING_LEVEL_INFO_WS_MP_COST_RATE
    {
        [Rva(0x1d0bc40)] get { throw new NoImpl(0x1d0bc40); }
    }
    public static string BUILDING_LEVEL_INFO_SPEC_LVL
    {
        [Rva(0x1d0bba0)] get { throw new NoImpl(0x1d0bba0); }
    }
    public static string BUILDING_LEVEL_INFO_HIRE_SPEED
    {
        [Rva(0x1d0b240)] get { throw new NoImpl(0x1d0b240); }
    }
    public static string BUILDING_LEVEL_INFO_NEW_FORMULA_COUNT
    {
        [Rva(0x1d0b4c0)] get { throw new NoImpl(0x1d0b4c0); }
    }
    public static string BUILDING_LEVEL_INFO_COMFORT_LIMIT
    {
        [Rva(0x1d0ad40)] get { throw new NoImpl(0x1d0ad40); }
    }
    public static string BUILDING_BROOM_CATEGORY_CUSTOM
    {
        [Rva(0x1d066a0)] get { throw new NoImpl(0x1d066a0); }
    }
    public static string BUILDING_BROOM_CATEGORY_OUTPUT
    {
        [Rva(0x1d067e0)] get { throw new NoImpl(0x1d067e0); }
    }
    public static string BUILDING_BROOM_CATEGORY_FUNC
    {
        [Rva(0x1d06740)] get { throw new NoImpl(0x1d06740); }
    }
    public static string BUILDING_FUNCTIONAL_ROOM_NAME
    {
        [Rva(0x1d0a160)] get { throw new NoImpl(0x1d0a160); }
    }
    public static string BUILDING_BROOM_HIRE_IDLE_STATE
    {
        [Rva(0x1d06e20)] get { throw new NoImpl(0x1d06e20); }
    }
    public static string BUILDING_BROOM_HIRE_STOP_STATE
    {
        [Rva(0x1d06ec0)] get { throw new NoImpl(0x1d06ec0); }
    }
    public static string BUILDING_BROOM_HIRE_WORK_STATE
    {
        [Rva(0x1d06f60)] get { throw new NoImpl(0x1d06f60); }
    }
    public static string BUILDING_BROOM_HIRE_FINISH_STATE
    {
        [Rva(0x1d06d80)] get { throw new NoImpl(0x1d06d80); }
    }
    public static string BUILDING_BROOM_DORM_IDLE_STATE
    {
        [Rva(0x1d06c40)] get { throw new NoImpl(0x1d06c40); }
    }
    public static string BUILDING_BROOM_DORM_REST_STATE
    {
        [Rva(0x1d06ce0)] get { throw new NoImpl(0x1d06ce0); }
    }
    public static string BUILDING_BROOM_POWER_STATE
    {
        [Rva(0x1d071e0)] get { throw new NoImpl(0x1d071e0); }
    }
    public static string BUILDING_BROOM_MANUF_WORK
    {
        [Rva(0x1d07140)] get { throw new NoImpl(0x1d07140); }
    }
    public static string BUILDING_BROOM_MANUF_IDLE
    {
        [Rva(0x1d07000)] get { throw new NoImpl(0x1d07000); }
    }
    public static string BUILDING_BROOM_MANUF_STOP
    {
        [Rva(0x1d070a0)] get { throw new NoImpl(0x1d070a0); }
    }
    public static string BUILDING_BROOM_SHOP_WORK
    {
        [Rva(0x1d07500)] get { throw new NoImpl(0x1d07500); }
    }
    public static string BUILDING_BROOM_SHOP_IDLE
    {
        [Rva(0x1d073c0)] get { throw new NoImpl(0x1d073c0); }
    }
    public static string BUILDING_BROOM_SHOP_STOP
    {
        [Rva(0x1d07460)] get { throw new NoImpl(0x1d07460); }
    }
    public static string BUILDING_BROOM_TRADING_WORK
    {
        [Rva(0x1d076e0)] get { throw new NoImpl(0x1d076e0); }
    }
    public static string BUILDING_BROOM_TRADING_IDEL
    {
        [Rva(0x1d07640)] get { throw new NoImpl(0x1d07640); }
    }
    public static string BUILDING_BROOM_TRADING_FULL
    {
        [Rva(0x1d075a0)] get { throw new NoImpl(0x1d075a0); }
    }
    public static string BUILDING_BROOM_TRAINING_WORK
    {
        [Rva(0x1d07960)] get { throw new NoImpl(0x1d07960); }
    }
    public static string BUILDING_BROOM_TRAINING_IDLE
    {
        [Rva(0x1d07820)] get { throw new NoImpl(0x1d07820); }
    }
    public static string BUILDING_BROOM_TRAINING_FINISH
    {
        [Rva(0x1d07780)] get { throw new NoImpl(0x1d07780); }
    }
    public static string BUILDING_BROOM_TRAINING_STATE
    {
        [Rva(0x1d078c0)] get { throw new NoImpl(0x1d078c0); }
    }
    public static string BUILDING_BROOM_DIY_RESET
    {
        [Rva(0x1d06a60)] get { throw new NoImpl(0x1d06a60); }
    }
    public static string BUILDING_BROOM_DIY_CLEAR
    {
        [Rva(0x1d06880)] get { throw new NoImpl(0x1d06880); }
    }
    public static string BUILDING_BROOM_DIY_FURNITURE_INTERSECT
    {
        [Rva(0x1d06920)] get { throw new NoImpl(0x1d06920); }
    }
    public static string BUILDING_BROOM_DIY_QUIT_NOT_SAVED
    {
        [Rva(0x1d069c0)] get { throw new NoImpl(0x1d069c0); }
    }
    public static string BUILDING_BROOM_DIY_SAVE
    {
        [Rva(0x1d06ba0)] get { throw new NoImpl(0x1d06ba0); }
    }
    public static string BUILDING_BROOM_DIY_SAVED
    {
        [Rva(0x1d06b00)] get { throw new NoImpl(0x1d06b00); }
    }
    public static string BUILDING_BROOM_PRIVATE_IDLE_STATE
    {
        [Rva(0x1d07280)] get { throw new NoImpl(0x1d07280); }
    }
    public static string BUILDING_BROOM_PRIVATE_USE_STATE
    {
        [Rva(0x1d07320)] get { throw new NoImpl(0x1d07320); }
    }
    public static string BUILDING_COMFORT_RULE_HINT_FORMAT
    {
        [Rva(0x1d087c0)] get { throw new NoImpl(0x1d087c0); }
    }
    public static string BUILDING_FURNI_LIMIT_MEETING
    {
        [Rva(0x1d0a2a0)] get { throw new NoImpl(0x1d0a2a0); }
    }
    public static string BUILDING_FURNI_NO_LIMIT_MEETING
    {
        [Rva(0x1d0a340)] get { throw new NoImpl(0x1d0a340); }
    }
    public static string BUILDING_FURNI_EXCEED_LIMIT
    {
        [Rva(0x1d0a200)] get { throw new NoImpl(0x1d0a200); }
    }
    public static string BUILDING_OVERVIEW_STOREY_LVL
    {
        [Rva(0x1d0d4a0)] get { throw new NoImpl(0x1d0d4a0); }
    }
    public static string BUILDING_OVERVIEW_STOREY_LOCKED
    {
        [Rva(0x1d0d400)] get { throw new NoImpl(0x1d0d400); }
    }
    public static string BUILDING_CHAR_IDLE_DESC
    {
        [Rva(0x1d08220)] get { throw new NoImpl(0x1d08220); }
    }
    public static string BUILDING_CHAR_WORK_DESC
    {
        [Rva(0x1d08680)] get { throw new NoImpl(0x1d08680); }
    }
    public static string BUILDING_CHAR_REST_DESC
    {
        [Rva(0x1d084a0)] get { throw new NoImpl(0x1d084a0); }
    }
    public static string BUILDING_CHAR_TIRED_DESC
    {
        [Rva(0x1d08540)] get { throw new NoImpl(0x1d08540); }
    }
    public static string BUILDING_CHAR_TRAINING_DESC
    {
        [Rva(0x1d085e0)] get { throw new NoImpl(0x1d085e0); }
    }
    public static string BUILDING_CHAR_MP_FULL
    {
        [Rva(0x1d08360)] get { throw new NoImpl(0x1d08360); }
    }
    public static string BUILDING_CHAR_MP_HALF
    {
        [Rva(0x1d08400)] get { throw new NoImpl(0x1d08400); }
    }
    public static string BUILDING_CHAR_MP_EMPTY
    {
        [Rva(0x1d082c0)] get { throw new NoImpl(0x1d082c0); }
    }
    public static string BUILDING_FORMULA_UNLOCK_ROOM_AND_STAGE
    {
        [Rva(0x1d09ee0)] get { throw new NoImpl(0x1d09ee0); }
    }
    public static string BUILDING_FORMULA_UNLOCK_ROOM
    {
        [Rva(0x1d09f80)] get { throw new NoImpl(0x1d09f80); }
    }
    public static string BUILDING_FORMULA_UNLOCK_STAGE
    {
        [Rva(0x1d0a020)] get { throw new NoImpl(0x1d0a020); }
    }
    public static string BUILDING_WORKSHOP_UPGRADING
    {
        [Rva(0x1d0f8e0)] get { throw new NoImpl(0x1d0f8e0); }
    }
    public static string ERROR_BUILDING_WORKSHOP_FORMULA_COST_NOT_ENOUGH
    {
        [Rva(0x1d1f380)] get { throw new NoImpl(0x1d1f380); }
    }
    public static string ERROR_BUILDING_MANUFACT_FORMULA_COST_NOT_ENOUGH
    {
        [Rva(0x1d1ee80)] get { throw new NoImpl(0x1d1ee80); }
    }
    public static string ERROR_BUILDING_WORKSHOP_FORMULA_GOLD_LIMIT
    {
        [Rva(0x1d1f420)] get { throw new NoImpl(0x1d1f420); }
    }
    public static string ERROR_BUILDING_WORKSHOP_FORMULA_INGREDIENT_LIMIT
    {
        [Rva(0x1d1f4c0)] get { throw new NoImpl(0x1d1f4c0); }
    }
    public static string ERROR_BUILDING_SHOP_FORMULA_COST_NOT_ENOUGH
    {
        [Rva(0x1d1efc0)] get { throw new NoImpl(0x1d1efc0); }
    }
    public static string ERROR_BUILDING_MANUFACT_OUTPUT_FULL
    {
        [Rva(0x1d1ef20)] get { throw new NoImpl(0x1d1ef20); }
    }
    public static string ERROR_BUILDING_MANUFACT_ALL_EMPTY
    {
        [Rva(0x1d1ede0)] get { throw new NoImpl(0x1d1ede0); }
    }
    public static string DIALOG_BUILDING_MANUFACT_EDIT_NOT_APPLY
    {
        [Rva(0x1d1a4c0)] get { throw new NoImpl(0x1d1a4c0); }
    }
    public static string DIALOG_BUILDING_MANUFACT_EDIT_CONFIRM
    {
        [Rva(0x1d1a420)] get { throw new NoImpl(0x1d1a420); }
    }
    public static string BUILDING_ARCHITECTURE_BUILD_CONDITION_FAILED
    {
        [Rva(0x1d062e0)] get { throw new NoImpl(0x1d062e0); }
    }
    public static string BUILDING_ARCHITECTURE_LACK_OF_POWER_BUILD
    {
        [Rva(0x1d06380)] get { throw new NoImpl(0x1d06380); }
    }
    public static string BUILDING_ARCHITECTURE_LACK_OF_POWER_LEVELUP
    {
        [Rva(0x1d06420)] get { throw new NoImpl(0x1d06420); }
    }
    public static string BUILDING_ARCHITECTURE_LEVELUP_CONDITION_FAILED
    {
        [Rva(0x1d064c0)] get { throw new NoImpl(0x1d064c0); }
    }
    public static string BUILDING_EMPTY_ROOM
    {
        [Rva(0x1d09b20)] get { throw new NoImpl(0x1d09b20); }
    }
    public static string BUILDING_EMPTY_ROOM_CANNOT_BUILD
    {
        [Rva(0x1d09a80)] get { throw new NoImpl(0x1d09a80); }
    }
    public static string BUILDING_UNCLEANED_ROOM
    {
        [Rva(0x1d0f3e0)] get { throw new NoImpl(0x1d0f3e0); }
    }
    public static string BUILDING_UNCLEANED_ROOM_CANNOT_CLEAN
    {
        [Rva(0x1d0f340)] get { throw new NoImpl(0x1d0f340); }
    }
    public static string ERROR_BUILDING_SHOP_OUTPUT_FULL
    {
        [Rva(0x1d1f060)] get { throw new NoImpl(0x1d1f060); }
    }
    public static string ERROR_BUILDING_SHOP_STOCK_CHAR_EMPTY
    {
        [Rva(0x1d1f100)] get { throw new NoImpl(0x1d1f100); }
    }
    public static string ERROR_BUILDING_SHOP_STOCK_CHAR_TIRED
    {
        [Rva(0x1d1f1a0)] get { throw new NoImpl(0x1d1f1a0); }
    }
    public static string DIALOG_BUILDING_SHOP_EDIT_CONFIRM
    {
        [Rva(0x1d1a600)] get { throw new NoImpl(0x1d1a600); }
    }
    public static string DIALOG_BUILDING_CHAR_BUSY
    {
        [Rva(0x1d1a380)] get { throw new NoImpl(0x1d1a380); }
    }
    public static string BUILDING_LEVELUP_START
    {
        [Rva(0x1d0ac00)] get { throw new NoImpl(0x1d0ac00); }
    }
    public static string BUILDING_LEVELUP_COMPLETE
    {
        [Rva(0x1d0ab60)] get { throw new NoImpl(0x1d0ab60); }
    }
    public static string ERROR_BUILDING_LEVELUP_UNCOMPLETE
    {
        [Rva(0x1d1ed40)] get { throw new NoImpl(0x1d1ed40); }
    }
    public static string BUILDING_LEVELDOWN_COMPLETE
    {
        [Rva(0x1d0aa20)] get { throw new NoImpl(0x1d0aa20); }
    }
    public static string BUILDING_CLEAN_COMPLETE
    {
        [Rva(0x1d08720)] get { throw new NoImpl(0x1d08720); }
    }
    public static string BUILDING_COST_NOT_ENOUGH
    {
        [Rva(0x1d08a40)] get { throw new NoImpl(0x1d08a40); }
    }
    public static string BUILDING_LABOR_NOT_ENOUGH
    {
        [Rva(0x1d0a8e0)] get { throw new NoImpl(0x1d0a8e0); }
    }
    public static string BUILDING_LABOR_SYNC_FAILED
    {
        [Rva(0x1d0a980)] get { throw new NoImpl(0x1d0a980); }
    }
    public static string BUILDING_BUILD_COMPLETE
    {
        [Rva(0x1d07c80)] get { throw new NoImpl(0x1d07c80); }
    }
    public static string BUILDING_MAX_LEVEL_ALREADY
    {
        [Rva(0x1d0c1e0)] get { throw new NoImpl(0x1d0c1e0); }
    }
    public static string BUILDING_CANNOT_LEVELDOWN
    {
        [Rva(0x1d08180)] get { throw new NoImpl(0x1d08180); }
    }
    public static string BUILDING_LEVELDOWN_ELECT_EXCEED
    {
        [Rva(0x1d0aac0)] get { throw new NoImpl(0x1d0aac0); }
    }
    public static string BUILDING_DIY_CANNOT_LEVELUP
    {
        [Rva(0x1d08ae0)] get { throw new NoImpl(0x1d08ae0); }
    }
    public static string BUILDING_DIY_NO_MODIFIER
    {
        [Rva(0x1d093a0)] get { throw new NoImpl(0x1d093a0); }
    }
    public static string BUILDING_DIY_LEVELUP_COMPLETE
    {
        [Rva(0x1d09080)] get { throw new NoImpl(0x1d09080); }
    }
    public static string BUILDING_DIY_FURNITURE_BUY_OUT_OF_LIMIT
    {
        [Rva(0x1d08c20)] get { throw new NoImpl(0x1d08c20); }
    }
    public static string BUILDING_DIY_FURNITURE_BUY_ZERO
    {
        [Rva(0x1d08cc0)] get { throw new NoImpl(0x1d08cc0); }
    }
    public static string BUILDING_DIY_FURNITURE_MULTI_BUY
    {
        [Rva(0x1d08f40)] get { throw new NoImpl(0x1d08f40); }
    }
    public static string BUILDING_DIY_FURNITURE_OUT_OF_TIME_RANGE
    {
        [Rva(0x1d08fe0)] get { throw new NoImpl(0x1d08fe0); }
    }
    public static string BUILDING_ROOM_COUNT_LIMIT
    {
        [Rva(0x1d0dae0)] get { throw new NoImpl(0x1d0dae0); }
    }
    public static string BUILDING_DIY_MAX_LEVEL
    {
        [Rva(0x1d09260)] get { throw new NoImpl(0x1d09260); }
    }
    public static string BUILDING_DIY_SHOP_FURNITURE_COUNT_FORMAT
    {
        [Rva(0x1d098a0)] get { throw new NoImpl(0x1d098a0); }
    }
    public static string BUILDING_DIY_NEED_APPLY_PRESET
    {
        [Rva(0x1d09300)] get { throw new NoImpl(0x1d09300); }
    }
    public static string BUILDING_DIY_PRESET_LOAD_FAILED_INSUFFICIENT
    {
        [Rva(0x1d09580)] get { throw new NoImpl(0x1d09580); }
    }
    public static string BUILDING_DIY_PRESET_LOAD_FAILED_NOT_EXIST
    {
        [Rva(0x1d09620)] get { throw new NoImpl(0x1d09620); }
    }
    public static string BUILDING_DIY_PRESET_SAVE
    {
        [Rva(0x1d09760)] get { throw new NoImpl(0x1d09760); }
    }
    public static string BUILDING_DIY_NO_PRESET
    {
        [Rva(0x1d09440)] get { throw new NoImpl(0x1d09440); }
    }
    public static string BUILDING_DIY_PRESET_SAVED
    {
        [Rva(0x1d096c0)] get { throw new NoImpl(0x1d096c0); }
    }
    public static string BUILDING_DIY_PRESET_APPLIED
    {
        [Rva(0x1d094e0)] get { throw new NoImpl(0x1d094e0); }
    }
    public static string BUILDING_PRESET_RENAME_INVALID
    {
        [Rva(0x1d0d540)] get { throw new NoImpl(0x1d0d540); }
    }
    public static string BUILDING_PRESET_RENAME_TOOLONG
    {
        [Rva(0x1d0d5e0)] get { throw new NoImpl(0x1d0d5e0); }
    }
    public static string BUILDING_DIY_DEFAULT_PRESET_NAME_PREFIX
    {
        [Rva(0x1d08b80)] get { throw new NoImpl(0x1d08b80); }
    }
    public static string BUILDING_DIY_THEME_APPLIED
    {
        [Rva(0x1d09940)] get { throw new NoImpl(0x1d09940); }
    }
    public static string BUILDING_DIY_FURNITURE_INVALID_ALREADY_ADDED
    {
        [Rva(0x1d08d60)] get { throw new NoImpl(0x1d08d60); }
    }
    public static string BUILDING_DIY_FURNITURE_INVALID_ALREADY_OCCUPIED
    {
        [Rva(0x1d08e00)] get { throw new NoImpl(0x1d08e00); }
    }
    public static string BUILDING_DIY_LISTVIEW_EMPTY_THEME
    {
        [Rva(0x1d091c0)] get { throw new NoImpl(0x1d091c0); }
    }
    public static string BUILDING_DIY_LISTVIEW_EMPTY_FURNITURE
    {
        [Rva(0x1d09120)] get { throw new NoImpl(0x1d09120); }
    }
    public static string BUILDING_DIY_ROOMTYPE_THEME
    {
        [Rva(0x1d09800)] get { throw new NoImpl(0x1d09800); }
    }
    public static string BUILDING_DIY_FURNITURE_INVALID_NO_STORAGE
    {
        [Rva(0x1d08ea0)] get { throw new NoImpl(0x1d08ea0); }
    }
    public static string BUILDING_CANNOT_LEVELDOWN_SINCE_DEPENDENCY
    {
        [Rva(0x1d08040)] get { throw new NoImpl(0x1d08040); }
    }
    public static string BUILDING_CANNOT_LEVELDOWN_SINCE_UNABLE_TO_REBUILD
    {
        [Rva(0x1d080e0)] get { throw new NoImpl(0x1d080e0); }
    }
    public static string BUILDING_MANUFACT_WORK_DESC
    {
        [Rva(0x1d0c140)] get { throw new NoImpl(0x1d0c140); }
    }
    public static string BUILDING_MANUFACT_IDLE_DESC
    {
        [Rva(0x1d0bd80)] get { throw new NoImpl(0x1d0bd80); }
    }
    public static string BUILDING_MANUFACT_STOP_DESC
    {
        [Rva(0x1d0c0a0)] get { throw new NoImpl(0x1d0c0a0); }
    }
    public static string BUILDING_MANUFACT_OUTPUT_OVERLOADED
    {
        [Rva(0x1d0bf60)] get { throw new NoImpl(0x1d0bf60); }
    }
    public static string BUILDING_MANUFACT_CAN_NOT_EXECUTE_LABOR_ACCEL
    {
        [Rva(0x1d0bce0)] get { throw new NoImpl(0x1d0bce0); }
    }
    public static string ERROR_BUILDING_TEARDOWN_BUSY
    {
        [Rva(0x1d1f2e0)] get { throw new NoImpl(0x1d1f2e0); }
    }
    public static string ERROR_BUILDING_HIRE_RECRUIT_SLOT_BUSY
    {
        [Rva(0x1d1ec00)] get { throw new NoImpl(0x1d1ec00); }
    }
    public static string ERROR_BUILDING_LEVELUP_BUSY
    {
        [Rva(0x1d1eca0)] get { throw new NoImpl(0x1d1eca0); }
    }
    public static string ERROR_BUILDING_STATION_WHILE_LEVELUP
    {
        [Rva(0x1d1f240)] get { throw new NoImpl(0x1d1f240); }
    }
    public static string BUILDING_CONFIRM_EXIT
    {
        [Rva(0x1d089a0)] get { throw new NoImpl(0x1d089a0); }
    }
    public static string BUILDING_CONFIRM_BACK_TO_SELF
    {
        [Rva(0x1d08900)] get { throw new NoImpl(0x1d08900); }
    }
    public static string BUILDING_CONFIRM_BACK_TO_FRIEND_LIST
    {
        [Rva(0x1d08860)] get { throw new NoImpl(0x1d08860); }
    }
    public static string BUILDING_VCHAR_PATH_INVALID
    {
        [Rva(0x1d0f480)] get { throw new NoImpl(0x1d0f480); }
    }
    public static string BUILDING_VISIT_SOCIAL_PT_ADDED
    {
        [Rva(0x1d0f520)] get { throw new NoImpl(0x1d0f520); }
    }
    public static string BUILDING_VISIT_SOCIAL_PT_DUPLICATE
    {
        [Rva(0x1d0f5c0)] get { throw new NoImpl(0x1d0f5c0); }
    }
    public static string BUILDING_VISIT_SOCIAL_PT_FULL
    {
        [Rva(0x1d0f660)] get { throw new NoImpl(0x1d0f660); }
    }
    public static string BUILDING_RECEIVE_SOCIAL_PT_ALREADY
    {
        [Rva(0x1d0d860)] get { throw new NoImpl(0x1d0d860); }
    }
    public static string BUILDING_RECEIVE_SOCIAL_PT_ZERO
    {
        [Rva(0x1d0d900)] get { throw new NoImpl(0x1d0d900); }
    }
    public static string BUILDING_TRADING_LABOR_ACCEL_TITLE
    {
        [Rva(0x1d0ea80)] get { throw new NoImpl(0x1d0ea80); }
    }
    public static string BUILDING_MANUFACT_LABOR_ACCEL_TITLE
    {
        [Rva(0x1d0bec0)] get { throw new NoImpl(0x1d0bec0); }
    }
    public static string BUILDING_MANUFACT_INVALID_LABOR_ACCEL
    {
        [Rva(0x1d0be20)] get { throw new NoImpl(0x1d0be20); }
    }
    public static string BUILDING_MANUFACT_REMAIN_TIME_LABOR_ACCEL
    {
        [Rva(0x1d0c000)] get { throw new NoImpl(0x1d0c000); }
    }
    public static string BUILDING_HIRE_WORK_LIMIT
    {
        [Rva(0x1d0a520)] get { throw new NoImpl(0x1d0a520); }
    }
    public static string BUILDING_HIRE_REQUIRE_ROOM
    {
        [Rva(0x1d0a480)] get { throw new NoImpl(0x1d0a480); }
    }
    public static string BUILDING_REST_TIME_FORMAT_WITH_DAY
    {
        [Rva(0x1d0da40)] get { throw new NoImpl(0x1d0da40); }
    }
    public static string BUILDING_REST_TIME_FORMAT_WITHOUT_DAY
    {
        [Rva(0x1d0d9a0)] get { throw new NoImpl(0x1d0d9a0); }
    }
    public static string BUILDING_NO_CLUE_HINT_ALL
    {
        [Rva(0x1d0d220)] get { throw new NoImpl(0x1d0d220); }
    }
    public static string BUILDING_NO_CLUE_HINT_RECEIVED
    {
        [Rva(0x1d0d360)] get { throw new NoImpl(0x1d0d360); }
    }
    public static string BUILDING_NO_CLUE_HINT_OWN
    {
        [Rva(0x1d0d2c0)] get { throw new NoImpl(0x1d0d2c0); }
    }
    public static string BUILDING_TRAIN_FINISH_CONST
    {
        [Rva(0x1d0eda0)] get { throw new NoImpl(0x1d0eda0); }
    }
    public static string BUILDING_TRAIN_FINISH
    {
        [Rva(0x1d0eee0)] get { throw new NoImpl(0x1d0eee0); }
    }
    public static string BUILDING_TRAIN_FINISH_FULL
    {
        [Rva(0x1d0ee40)] get { throw new NoImpl(0x1d0ee40); }
    }
    public static string BUILDING_TRAIN_SELECT_NO_CHAR
    {
        [Rva(0x1d0ef80)] get { throw new NoImpl(0x1d0ef80); }
    }
    public static string BUILDING_TRAIN_SELECT_SKILL_LEVEL_MAX
    {
        [Rva(0x1d0f0c0)] get { throw new NoImpl(0x1d0f0c0); }
    }
    public static string BUILDING_TRAIN_SELECT_SKILL_LEVEL_LOW_LEVEL_ROOM_LEVEL
    {
        [Rva(0x1d0f020)] get { throw new NoImpl(0x1d0f020); }
    }
    public static string BUILDING_TRAIN_TRAINEE_SLOT_LABEL
    {
        [Rva(0x1d0f200)] get { throw new NoImpl(0x1d0f200); }
    }
    public static string BUILDING_TRAIN_TRAINER_SLOT_LABEL
    {
        [Rva(0x1d0f2a0)] get { throw new NoImpl(0x1d0f2a0); }
    }
    public static string BUILDING_TRAIN_TRAINEE_BUSY_TO_CHANGE
    {
        [Rva(0x1d0f160)] get { throw new NoImpl(0x1d0f160); }
    }
    public static string BUILDING_FLOAT_STATION_TEXT_NORMAL
    {
        [Rva(0x1d09d00)] get { throw new NoImpl(0x1d09d00); }
    }
    public static string BUILDING_FLOAT_STATION_TEXT_TRAINER
    {
        [Rva(0x1d09e40)] get { throw new NoImpl(0x1d09e40); }
    }
    public static string BUILDING_FLOAT_STATION_TEXT_TRAINEE
    {
        [Rva(0x1d09da0)] get { throw new NoImpl(0x1d09da0); }
    }
    public static string BUILDING_HIRING_NO_HIRING
    {
        [Rva(0x1d0a660)] get { throw new NoImpl(0x1d0a660); }
    }
    public static string BUILDING_HIRING_HIRING_NOT_ENOUGH
    {
        [Rva(0x1d0a5c0)] get { throw new NoImpl(0x1d0a5c0); }
    }
    public static string BUILDING_TRADING_ORDER_TYPE_COMPOUND
    {
        [Rva(0x1d0eb20)] get { throw new NoImpl(0x1d0eb20); }
    }
    public static string BUILDING_TRADING_ORDER_TYPE_GOLD
    {
        [Rva(0x1d0ec60)] get { throw new NoImpl(0x1d0ec60); }
    }
    public static string BUILDING_TRADING_ORDER_TYPE_DIAMOND
    {
        [Rva(0x1d0ebc0)] get { throw new NoImpl(0x1d0ebc0); }
    }
    public static string BUILDING_TRADING_STRATEGY_LOCKED
    {
        [Rva(0x1d0ed00)] get { throw new NoImpl(0x1d0ed00); }
    }
    public static string BUILDING_BUY_LABOR
    {
        [Rva(0x1d07fa0)] get { throw new NoImpl(0x1d07fa0); }
    }
    public static string BUILDING_LABOR_DETAIL_RECOVER_BUFF
    {
        [Rva(0x1d0a840)] get { throw new NoImpl(0x1d0a840); }
    }
    public static string JUDGE_BUILDING_TRADING_DELETE_COMPLETE_ORDER
    {
        [Rva(0x1d28340)] get { throw new NoImpl(0x1d28340); }
    }
    public static string ALERT_BUILDING_LABOR_ACCEL_WASTE_TIME
    {
        [Rva(0x1cfe9a0)] get { throw new NoImpl(0x1cfe9a0); }
    }
    public static string ALERT_BUILDING_TRADING_ACCEL_INVALID_ORDER
    {
        [Rva(0x1cfeae0)] get { throw new NoImpl(0x1cfeae0); }
    }
    public static string ALERT_BUILDING_TRADING_ACCEL_SUC
    {
        [Rva(0x1cfeb80)] get { throw new NoImpl(0x1cfeb80); }
    }
    public static string ALERT_BUILDING_MANUFACT_ACCEL_SUC
    {
        [Rva(0x1cfea40)] get { throw new NoImpl(0x1cfea40); }
    }
    public static string ALERT_BUILDING_LABOR_ACCEL_LOCKED
    {
        [Rva(0x1cfe900)] get { throw new NoImpl(0x1cfe900); }
    }
    public static string BUILDING_LABOR_ACCEL_RESULT_MANUF_NAME
    {
        [Rva(0x1d0a700)] get { throw new NoImpl(0x1d0a700); }
    }
    public static string BUILDING_LABOR_ACCEL_RESULT_MANUF_UNIT
    {
        [Rva(0x1d0a7a0)] get { throw new NoImpl(0x1d0a7a0); }
    }
    public static string BUILDING_BUFF_UNLOCK_EVOLVE_PHASE
    {
        [Rva(0x1d07b40)] get { throw new NoImpl(0x1d07b40); }
    }
    public static string BUILDING_BUFF_UNLOCK_LEVEL
    {
        [Rva(0x1d07be0)] get { throw new NoImpl(0x1d07be0); }
    }
    public static string BUILDING_BUFF_UNLOCK_DESC
    {
        [Rva(0x1d07aa0)] get { throw new NoImpl(0x1d07aa0); }
    }
    public static string BUILDING_BUFF_IMPROVE_DESC
    {
        [Rva(0x1d07a00)] get { throw new NoImpl(0x1d07a00); }
    }
    public static string BUILDING_ENTRY_LOCKED_TOAST
    {
        [Rva(0x1d09c60)] get { throw new NoImpl(0x1d09c60); }
    }
    public static string BUILDING_STATION_SLOT_UNLOCK_COND
    {
        [Rva(0x1d0de00)] get { throw new NoImpl(0x1d0de00); }
    }
    public static string BUILDING_STATION_SELECT_NO_CHAR
    {
        [Rva(0x1d0dcc0)] get { throw new NoImpl(0x1d0dcc0); }
    }
    public static string BUILDING_STATION_SELECT_PASSIVE_CHANGED_ROOM_DESC
    {
        [Rva(0x1d0dd60)] get { throw new NoImpl(0x1d0dd60); }
    }
    public static string BUILDING_WORKSHOP_GAIN_EXTRA_ITEM
    {
        [Rva(0x1d0f700)] get { throw new NoImpl(0x1d0f700); }
    }
    public static string BUILDING_WORKSHOP_RECOVER_MOOD
    {
        [Rva(0x1d0f7a0)] get { throw new NoImpl(0x1d0f7a0); }
    }
    public static string BUILDING_ROOM_LEVELDOWN_RETURN
    {
        [Rva(0x1d0db80)] get { throw new NoImpl(0x1d0db80); }
    }
    public static string BUILDING_BUY_LABOR_LOCKED
    {
        [Rva(0x1d07dc0)] get { throw new NoImpl(0x1d07dc0); }
    }
    public static string BUILDING_BUY_LABOR_FULL
    {
        [Rva(0x1d07d20)] get { throw new NoImpl(0x1d07d20); }
    }
    public static string BUILDING_ASSIST_UNLOCK
    {
        [Rva(0x1d06600)] get { throw new NoImpl(0x1d06600); }
    }
    public static string BUILDING_ASSIST_ROOM_NAME
    {
        [Rva(0x1d06560)] get { throw new NoImpl(0x1d06560); }
    }
    public static string BUILDING_BUY_LABOR_NO_AP
    {
        [Rva(0x1d07e60)] get { throw new NoImpl(0x1d07e60); }
    }
    public static string BUILDING_BUY_LABOR_SUCCESS
    {
        [Rva(0x1d07f00)] get { throw new NoImpl(0x1d07f00); }
    }
    public static string BUILDING_AP_LABOR_UNLOCK
    {
        [Rva(0x1d06240)] get { throw new NoImpl(0x1d06240); }
    }
    public static string BUILDING_MEETING_CLUE_NOT_SELECTED
    {
        [Rva(0x1d0c3c0)] get { throw new NoImpl(0x1d0c3c0); }
    }
    public static string BUILDING_MEETING_CLUE_SEND_CLUE_BONUS
    {
        [Rva(0x1d0c500)] get { throw new NoImpl(0x1d0c500); }
    }
    public static string BUILDING_MEETING_CLUE_GAIN_GOLD_BONUS
    {
        [Rva(0x1d0c280)] get { throw new NoImpl(0x1d0c280); }
    }
    public static string BUILDING_MEETING_CLUE_LOCAL_STORAGE_FULL
    {
        [Rva(0x1d0c320)] get { throw new NoImpl(0x1d0c320); }
    }
    public static string BUILDING_MEETING_CLUE_OBTAINED
    {
        [Rva(0x1d0c460)] get { throw new NoImpl(0x1d0c460); }
    }
    public static string BUILDING_MEETING_SEND_CLUE_HINT
    {
        [Rva(0x1d0ca00)] get { throw new NoImpl(0x1d0ca00); }
    }
    public static string BUILDING_MEETING_COLLECT_CLUE_HINT
    {
        [Rva(0x1d0c5a0)] get { throw new NoImpl(0x1d0c5a0); }
    }
    public static string BUILDING_MEETING_RECEIVE_CLUE_HINT
    {
        [Rva(0x1d0c960)] get { throw new NoImpl(0x1d0c960); }
    }
    public static string BUILDING_MEETING_COMMUNICATE_CLUE_HINT
    {
        [Rva(0x1d0c640)] get { throw new NoImpl(0x1d0c640); }
    }
    public static string BUILDING_MEETING_EXPIRE_CLUE_HINT
    {
        [Rva(0x1d0c6e0)] get { throw new NoImpl(0x1d0c6e0); }
    }
    public static string BUILDING_MEETING_NO_DUPLICATE_REWARD_HINT
    {
        [Rva(0x1d0c780)] get { throw new NoImpl(0x1d0c780); }
    }
    public static string BUILDING_MEETING_OVER_LIMIT_REWARD_HINT
    {
        [Rva(0x1d0c8c0)] get { throw new NoImpl(0x1d0c8c0); }
    }
    public static string BUILDING_MEETING_OVER_LIMIT_REWARD_HINT_SUB
    {
        [Rva(0x1d0c820)] get { throw new NoImpl(0x1d0c820); }
    }
    public static string BUILDING_GET_RECENT_VISITOR_FAILED
    {
        [Rva(0x1d0a3e0)] get { throw new NoImpl(0x1d0a3e0); }
    }
    public static string BUILDING_FRIENDS_MEETING_TITLE
    {
        [Rva(0x1d0a0c0)] get { throw new NoImpl(0x1d0a0c0); }
    }
    public static string ALERT_BUILDING_CANT_SELECT_TRAINING_CHAR
    {
        [Rva(0x1cfe860)] get { throw new NoImpl(0x1cfe860); }
    }
    public static string BUILDING_WORKSHOP_TARGET_AMOUNT
    {
        [Rva(0x1d0f840)] get { throw new NoImpl(0x1d0f840); }
    }
    public static string BUILDING_QUEUE_EDIT_ROOM_INDEX_FORMAT
    {
        [Rva(0x1d0d680)] get { throw new NoImpl(0x1d0d680); }
    }
    public static string BUILDING_QUEUE_EDIT_ROOM_QUEUE_INDEX_FORMAT
    {
        [Rva(0x1d0d7c0)] get { throw new NoImpl(0x1d0d7c0); }
    }
    public static string BUILDING_QUEUE_EDIT_ROOM_QUEUE_COUNT_FORMAT
    {
        [Rva(0x1d0d720)] get { throw new NoImpl(0x1d0d720); }
    }
    public static string DIALOG_BUILDING_QUEUE_DELETE_ROOM_CONFIRM
    {
        [Rva(0x1d1a560)] get { throw new NoImpl(0x1d1a560); }
    }
    public static string BUILDING_ROOM_STOP_CNT
    {
        [Rva(0x1d0dc20)] get { throw new NoImpl(0x1d0dc20); }
    }
    public static string BUILDING_WORK_ROOM_CNT
    {
        [Rva(0x1d0f980)] get { throw new NoImpl(0x1d0f980); }
    }
    public static string BUILDING_DORM_ROOM_CNT
    {
        [Rva(0x1d099e0)] get { throw new NoImpl(0x1d099e0); }
    }
    public static string BUILDING_EMPTY_TIME_TEXT
    {
        [Rva(0x1d09bc0)] get { throw new NoImpl(0x1d09bc0); }
    }
    public static string TOAST_GET_BUILDING_MUSIC_TIP
    {
        [Rva(0x1d4fda0)] get { throw new NoImpl(0x1d4fda0); }
    }
    public static string TOAST_GET_BUILDING_MUSICS_TIP
    {
        [Rva(0x1d4fd00)] get { throw new NoImpl(0x1d4fd00); }
    }
    public static string BUILDING_TODO_MANUFACT_STOP
    {
        [Rva(0x1d0e4e0)] get { throw new NoImpl(0x1d0e4e0); }
    }
    public static string BUILDING_TODO_TRADING_STOP
    {
        [Rva(0x1d0e940)] get { throw new NoImpl(0x1d0e940); }
    }
    public static string BUILDING_TODO_MEETING_EMPTY
    {
        [Rva(0x1d0e580)] get { throw new NoImpl(0x1d0e580); }
    }
    public static string BUILDING_TODO_HIRE_EMPTY
    {
        [Rva(0x1d0e3a0)] get { throw new NoImpl(0x1d0e3a0); }
    }
    public static string BUILDING_TODO_NEW_PRODUCT
    {
        [Rva(0x1d0e8a0)] get { throw new NoImpl(0x1d0e8a0); }
    }
    public static string BUILDING_TODO_HAS_ORDERS
    {
        [Rva(0x1d0e300)] get { throw new NoImpl(0x1d0e300); }
    }
    public static string BUILDING_TODO_CHAR_TIRED
    {
        [Rva(0x1d0e080)] get { throw new NoImpl(0x1d0e080); }
    }
    public static string BUILDINT_TODO_NEW_FAVOR_MAX
    {
        [Rva(0x1d0fa20)] get { throw new NoImpl(0x1d0fa20); }
    }
    public static string BUILDING_TODO_NEW_FAVOR
    {
        [Rva(0x1d0e800)] get { throw new NoImpl(0x1d0e800); }
    }
    public static string BUILDING_TODO_TRAIN_FINISH
    {
        [Rva(0x1d0e9e0)] get { throw new NoImpl(0x1d0e9e0); }
    }
    public static string BUILDING_TODO_HIRE_REFRESH
    {
        [Rva(0x1d0e440)] get { throw new NoImpl(0x1d0e440); }
    }
    public static string BUILDING_TODO_MESSAGE_BOARD
    {
        [Rva(0x1d0e6c0)] get { throw new NoImpl(0x1d0e6c0); }
    }
    public static string BUILDING_TODO_MESSAGE_BOARD_CLICK
    {
        [Rva(0x1d0e620)] get { throw new NoImpl(0x1d0e620); }
    }
    public static string BUILDING_TODO_NEW_CLUES
    {
        [Rva(0x1d0e760)] get { throw new NoImpl(0x1d0e760); }
    }
    public static string BUILDING_TODO_CLICK_MANUFACT
    {
        [Rva(0x1d0e1c0)] get { throw new NoImpl(0x1d0e1c0); }
    }
    public static string BUILDING_TODO_CLICK_FAVOR
    {
        [Rva(0x1d0e120)] get { throw new NoImpl(0x1d0e120); }
    }
    public static string BUILDING_TODO_CLICK_ORDERS
    {
        [Rva(0x1d0e260)] get { throw new NoImpl(0x1d0e260); }
    }
    public static string BUILDING_TODO_BATCH_REST
    {
        [Rva(0x1d0df40)] get { throw new NoImpl(0x1d0df40); }
    }
    public static string BUILDING_TODO_BATCH_REST_DESC
    {
        [Rva(0x1d0dea0)] get { throw new NoImpl(0x1d0dea0); }
    }
    public static string BUILDING_TODO_BATCH_WORK_DESC
    {
        [Rva(0x1d0dfe0)] get { throw new NoImpl(0x1d0dfe0); }
    }
    public static string BUILDING_MOVE_PREQUE_TO_DORM_LOCK
    {
        [Rva(0x1d0cdc0)] get { throw new NoImpl(0x1d0cdc0); }
    }
    public static string BUILDING_MOVE_FROM_DORM_LOCK
    {
        [Rva(0x1d0cd20)] get { throw new NoImpl(0x1d0cd20); }
    }
    public static string BUILDING_NOTIFY_MANUF_PRODUCT
    {
        [Rva(0x1d0cfa0)] get { throw new NoImpl(0x1d0cfa0); }
    }
    public static string BUILDING_NOTIFY_NON_ASSIST_FAVOR
    {
        [Rva(0x1d0d040)] get { throw new NoImpl(0x1d0d040); }
    }
    public static string BUILDING_NOTIFY_ASSIST_FAVOR
    {
        [Rva(0x1d0ce60)] get { throw new NoImpl(0x1d0ce60); }
    }
    public static string BUILDING_NOTIFY_TRADING_DELIVERY
    {
        [Rva(0x1d0d180)] get { throw new NoImpl(0x1d0d180); }
    }
    public static string BUILDING_NOTIFY_PRIVATE_FAVOR
    {
        [Rva(0x1d0d0e0)] get { throw new NoImpl(0x1d0d0e0); }
    }
    public static string BUILDING_NOTIFY_FAVOR_UP
    {
        [Rva(0x1d0cf00)] get { throw new NoImpl(0x1d0cf00); }
    }
    public static string MUSIC_PLAYER_TYPE_TITLE
    {
        [Rva(0x1d2d160)] get { throw new NoImpl(0x1d2d160); }
    }
    public static string MUSIC_PLAYER_UNLOCK_DESC
    {
        [Rva(0x1d2d200)] get { throw new NoImpl(0x1d2d200); }
    }
    public static string MUSIC_PLAYER_TOAST
    {
        [Rva(0x1d2d0c0)] get { throw new NoImpl(0x1d2d0c0); }
    }
    public static string HOT_UPDATE_STATE
    {
        [Rva(0x1d27260)] get { throw new NoImpl(0x1d27260); }
    }
    public static string HOT_UPDATE_PERCENT
    {
        [Rva(0x1d26fe0)] get { throw new NoImpl(0x1d26fe0); }
    }
    public static string MIGRATE_DESC
    {
        [Rva(0x1d2a780)] get { throw new NoImpl(0x1d2a780); }
    }
    public static string TEXT_RECOVER_PERSIST_INFO
    {
        [Rva(0x1d4f1c0)] get { throw new NoImpl(0x1d4f1c0); }
    }
    public static string JUDGE_DELETE_CACHED_FILES
    {
        [Rva(0x1d283e0)] get { throw new NoImpl(0x1d283e0); }
    }
    public static string JUDGE_TRY_FIX_LOCAL_RES
    {
        [Rva(0x1d28980)] get { throw new NoImpl(0x1d28980); }
    }
    public static string ALERT_DELETE_CACHED_FILES_OK
    {
        [Rva(0x1cfefe0)] get { throw new NoImpl(0x1cfefe0); }
    }
    public static string ALERT_DELETE_CACHED_FILES_FAILED
    {
        [Rva(0x1cfef40)] get { throw new NoImpl(0x1cfef40); }
    }
    public static string ALERT_DELETE_CACHED_FILED_IO_EXCEPTION
    {
        [Rva(0x1cfeea0)] get { throw new NoImpl(0x1cfeea0); }
    }
    public static string GAINITEM_TITLE_DEFAULT
    {
        [Rva(0x1d24ec0)] get { throw new NoImpl(0x1d24ec0); }
    }
    public static string GAINITEM_TITLE_DAILY_SUPPLY
    {
        [Rva(0x1d24e20)] get { throw new NoImpl(0x1d24e20); }
    }
    public static string CHAR_ITEM_NAME
    {
        [Rva(0x1d131c0)] get { throw new NoImpl(0x1d131c0); }
    }
    public static string BUILDING_MESSAGE_LEAVE_TIME_SPAN_DAY_FORMAT
    {
        [Rva(0x1d0cbe0)] get { throw new NoImpl(0x1d0cbe0); }
    }
    public static string BUILDING_MESSAGE_LEAVE_TIME_SPAN_HOUR_FORMAT
    {
        [Rva(0x1d0cc80)] get { throw new NoImpl(0x1d0cc80); }
    }
    public static string BUILDING_MESSAGE_LEAVE_TIME_LAST_WEEK_FORMAT
    {
        [Rva(0x1d0caa0)] get { throw new NoImpl(0x1d0caa0); }
    }
    public static string BUILDING_MESSAGE_LEAVE_TIME_LAST_WEEK_TIME_FORMAT
    {
        [Rva(0x1d0cb40)] get { throw new NoImpl(0x1d0cb40); }
    }
    public static string ITEM_REPO_CHOOSE_CHAR_ENSURE
    {
        [Rva(0x1d279e0)] get { throw new NoImpl(0x1d279e0); }
    }
    public static string ITEM_REPO_OPTIONAL_VOUCHER_ITEM_HAS
    {
        [Rva(0x1d27e40)] get { throw new NoImpl(0x1d27e40); }
    }
    public static string ITEM_REPO_OPTIONAL_VOUCHER_OUTPUT_TIPS
    {
        [Rva(0x1d27f80)] get { throw new NoImpl(0x1d27f80); }
    }
    public static string ITEM_REPO_OPTIONAL_VOUCHER_CHOOSE_NOT_COMPLETE_TIPS
    {
        [Rva(0x1d27da0)] get { throw new NoImpl(0x1d27da0); }
    }
    public static string ITEM_REPO_OPTIONAL_VOUCHER_CHOOSE_MAX_PICK_TIPS
    {
        [Rva(0x1d27d00)] get { throw new NoImpl(0x1d27d00); }
    }
    public static string ITEM_REPO_OPTIONAL_VOUCHER_MAX_PICK_TIPS
    {
        [Rva(0x1d27ee0)] get { throw new NoImpl(0x1d27ee0); }
    }
    public static string ITEM_REPO_ISSUE_VOUCHER_CONSUME_0_FORMAT
    {
        [Rva(0x1d27a80)] get { throw new NoImpl(0x1d27a80); }
    }
    public static string ITEM_REPO_ISSUE_VOUCHER_POSSESS_FORMAT
    {
        [Rva(0x1d27c60)] get { throw new NoImpl(0x1d27c60); }
    }
    public static string ITEM_REPO_ISSUE_VOUCHER_CONSUME_1_FORMAT
    {
        [Rva(0x1d27b20)] get { throw new NoImpl(0x1d27b20); }
    }
    public static string ITEM_REPO_ISSUE_VOUCHER_MAX_PICK_TIPS
    {
        [Rva(0x1d27bc0)] get { throw new NoImpl(0x1d27bc0); }
    }
    public static string ERROR_RENAMING_CARD_BANNED
    {
        [Rva(0x1d20f00)] get { throw new NoImpl(0x1d20f00); }
    }
    public static string ITEM_VOUCHER_USE_ENSURE
    {
        [Rva(0x1d282a0)] get { throw new NoImpl(0x1d282a0); }
    }
    public static string ITEM_VOUCHER_CURRENT_COUNT
    {
        [Rva(0x1d28020)] get { throw new NoImpl(0x1d28020); }
    }
    public static string ITEM_VOUCHER_PICK_TITLE
    {
        [Rva(0x1d28200)] get { throw new NoImpl(0x1d28200); }
    }
    public static string ITEM_VOUCHER_EVOLVE_TITLE
    {
        [Rva(0x1d28160)] get { throw new NoImpl(0x1d28160); }
    }
    public static string ITEM_VOUCHER_EVOLVE_6_TITLE
    {
        [Rva(0x1d280c0)] get { throw new NoImpl(0x1d280c0); }
    }
    public static string COMMON_LOCK_BY_STAGE_COLORED
    {
        [Rva(0x1d16aa0)] get { throw new NoImpl(0x1d16aa0); }
    }
    public static string COMMON_LOCK_BY_STAGE
    {
        [Rva(0x1d16b40)] get { throw new NoImpl(0x1d16b40); }
    }
    public static string ACTIVITY_NOT_OPEN_REASON_UNKNOW
    {
        [Rva(0x1cfa580)] get { throw new NoImpl(0x1cfa580); }
    }
    public static string ACTIVITY_ZONE_TIME_LOCKED
    {
        [Rva(0x1cfac60)] get { throw new NoImpl(0x1cfac60); }
    }
    public static string ACTIVITY_ZONE_TIME_OUT
    {
        [Rva(0x1cfad00)] get { throw new NoImpl(0x1cfad00); }
    }
    public static string ACTIVITY_SHOP_BUY_FAIL_SOLD_OUT
    {
        [Rva(0x1cfabc0)] get { throw new NoImpl(0x1cfabc0); }
    }
    public static string ACTIVITY_SHOP_BUY_FAIL_ACTIVITY
    {
        [Rva(0x1cfab20)] get { throw new NoImpl(0x1cfab20); }
    }
    public static string ACTIVITY_REMAIN_TEXT_NO_STAGE
    {
        [Rva(0x1cfa8a0)] get { throw new NoImpl(0x1cfa8a0); }
    }
    public static string ACTIVITY_REMAIN_TEXT_STAGE
    {
        [Rva(0x1cfa940)] get { throw new NoImpl(0x1cfa940); }
    }
    public static string ACTIVITY_REMAIN_TIME_TEXT_SHOP
    {
        [Rva(0x1cfa9e0)] get { throw new NoImpl(0x1cfa9e0); }
    }
    public static string ACTIVITY_REMAIN_TIME_TEXT_STAGE
    {
        [Rva(0x1cfaa80)] get { throw new NoImpl(0x1cfaa80); }
    }
    public static string INFO_WARDROBE_UNLOCK
    {
        [Rva(0x1d278a0)] get { throw new NoImpl(0x1d278a0); }
    }
    public static string TRAINING_CAMP_STAGE_PROGRESS
    {
        [Rva(0x1d51380)] get { throw new NoImpl(0x1d51380); }
    }
    public static string ACTIVITY_OPEN_TIME
    {
        [Rva(0x1cfa620)] get { throw new NoImpl(0x1cfa620); }
    }
    public static string ACTIVITY_MISSION_STATE
    {
        [Rva(0x1cfa4e0)] get { throw new NoImpl(0x1cfa4e0); }
    }
    public static string ACTIVITY_DAY_PAST
    {
        [Rva(0x1cfa1c0)] get { throw new NoImpl(0x1cfa1c0); }
    }
    public static string ACTIVITY_ACT_STAGE_LOCKED
    {
        [Rva(0x1cfa120)] get { throw new NoImpl(0x1cfa120); }
    }
    public static string ACTIVITY_3D5_DESC
    {
        [Rva(0x1cf9ae0)] get { throw new NoImpl(0x1cf9ae0); }
    }
    public static string ACTIVITY_3D5_NEED_DESC
    {
        [Rva(0x1cf9ea0)] get { throw new NoImpl(0x1cf9ea0); }
    }
    public static string ACTIVITY_3D5_POINT_TITLE
    {
        [Rva(0x1cf9fe0)] get { throw new NoImpl(0x1cf9fe0); }
    }
    public static string ACTIVITY_3D5_HELP_BTN_DESC
    {
        [Rva(0x1cf9b80)] get { throw new NoImpl(0x1cf9b80); }
    }
    public static string ACTIVITY_3D5_TIME_DESC
    {
        [Rva(0x1cfa080)] get { throw new NoImpl(0x1cfa080); }
    }
    public static string ACTIVITY_3D5_HELP_DAILY_DESC
    {
        [Rva(0x1cf9c20)] get { throw new NoImpl(0x1cf9c20); }
    }
    public static string ACTIVITY_3D5_HELP_DAILY_ITEM_DESC
    {
        [Rva(0x1cf9cc0)] get { throw new NoImpl(0x1cf9cc0); }
    }
    public static string ACTIVITY_3D5_HELP_STATUS_DESC0
    {
        [Rva(0x1cf9d60)] get { throw new NoImpl(0x1cf9d60); }
    }
    public static string ACTIVITY_3D5_HELP_STATUS_DESC1
    {
        [Rva(0x1cf9e00)] get { throw new NoImpl(0x1cf9e00); }
    }
    public static string ACTIVITY_3D5_POINT_SIMPLE_NAME
    {
        [Rva(0x1cf9f40)] get { throw new NoImpl(0x1cf9f40); }
    }
    public static string ACTIVITY_3D0_ZONE_TIMEOUT
    {
        [Rva(0x1cf99a0)] get { throw new NoImpl(0x1cf99a0); }
    }
    public static string ACTIVITY_3D0_ZONE_TIME_LOCK_TEXT
    {
        [Rva(0x1cf9a40)] get { throw new NoImpl(0x1cf9a40); }
    }
    public static string ACT_ROGUELIKE_REOPEN_COOLDOWN
    {
        [Rva(0x1cfdf00)] get { throw new NoImpl(0x1cfdf00); }
    }
    public static string ACT_SIGN_REST_DAYS_MAY_CALM
    {
        [Rva(0x1cfe040)] get { throw new NoImpl(0x1cfe040); }
    }
    public static string ACT_SIGN_ALL_CALM
    {
        [Rva(0x1cfdfa0)] get { throw new NoImpl(0x1cfdfa0); }
    }
    public static string ACTIVITY_FLIPONLY_RAMAIN_TIP
    {
        [Rva(0x1cfa3a0)] get { throw new NoImpl(0x1cfa3a0); }
    }
    public static string ACTIVITY_FLIPONLY_REFRESH_TIP
    {
        [Rva(0x1cfa440)] get { throw new NoImpl(0x1cfa440); }
    }
    public static string CRISIS_CONTRACT_NO_SEASON_NAME
    {
        [Rva(0x1d16fa0)] get { throw new NoImpl(0x1d16fa0); }
    }
    public static string CRISIS_TAB_TIME_FORMAT_WITH_DAY
    {
        [Rva(0x1d179a0)] get { throw new NoImpl(0x1d179a0); }
    }
    public static string CRISIS_TAB_TIME_FORMAT_WITHOUT_DAY
    {
        [Rva(0x1d17900)] get { throw new NoImpl(0x1d17900); }
    }
    public static string CRISIS_TRAIN_SEASON_TITLE
    {
        [Rva(0x1d17ae0)] get { throw new NoImpl(0x1d17ae0); }
    }
    public static string CRISIS_REFRESH_INFO
    {
        [Rva(0x1d175e0)] get { throw new NoImpl(0x1d175e0); }
    }
    public static string CRISIS_STAGE_EASY_MODE_ALERT
    {
        [Rva(0x1d177c0)] get { throw new NoImpl(0x1d177c0); }
    }
    public static string CRISIS_STAGE_HARD_MODE_ALERT
    {
        [Rva(0x1d17860)] get { throw new NoImpl(0x1d17860); }
    }
    public static string CRISIS_RUNE_DETAIL_LEVEL
    {
        [Rva(0x1d17680)] get { throw new NoImpl(0x1d17680); }
    }
    public static string CRISIS_CHALLENGE_LEVEL_DESC
    {
        [Rva(0x1d16f00)] get { throw new NoImpl(0x1d16f00); }
    }
    public static string CRISIS_MAP_RANK_NOT_ABLE_TO_GET
    {
        [Rva(0x1d174a0)] get { throw new NoImpl(0x1d174a0); }
    }
    public static string CRISIS_DATA_NEED_RESYNC_ALERT
    {
        [Rva(0x1d17040)] get { throw new NoImpl(0x1d17040); }
    }
    public static string CRISIS_DATA_RESYNC_SUC
    {
        [Rva(0x1d170e0)] get { throw new NoImpl(0x1d170e0); }
    }
    public static string CRISIS_TRAINING_MAP_NAME
    {
        [Rva(0x1d17a40)] get { throw new NoImpl(0x1d17a40); }
    }
    public static string CRISIS_ITEM_NOT_ENOUGH
    {
        [Rva(0x1d17180)] get { throw new NoImpl(0x1d17180); }
    }
    public static string CRISIS_MAP_RANK
    {
        [Rva(0x1d17540)] get { throw new NoImpl(0x1d17540); }
    }
    public static string CRISIS_SEASON_END_TIME
    {
        [Rva(0x1d17720)] get { throw new NoImpl(0x1d17720); }
    }
    public static string CRISIS_UNLOCK_TITLE
    {
        [Rva(0x1d17b80)] get { throw new NoImpl(0x1d17b80); }
    }
    public static string CRISIS_UNLOCK_TOTAL_GET
    {
        [Rva(0x1d17c20)] get { throw new NoImpl(0x1d17c20); }
    }
    public static string CRISIS_MAPRANK_INFO_0
    {
        [Rva(0x1d172c0)] get { throw new NoImpl(0x1d172c0); }
    }
    public static string CRISIS_MAPRANK_INFO
    {
        [Rva(0x1d17360)] get { throw new NoImpl(0x1d17360); }
    }
    public static string CRISIS_MAPRANK_DETAIL
    {
        [Rva(0x1d17220)] get { throw new NoImpl(0x1d17220); }
    }
    public static string CRISIS_MAPRANK_UNLOCK
    {
        [Rva(0x1d17400)] get { throw new NoImpl(0x1d17400); }
    }
    public static string CRISIS_V2_ALL_UNLOCK
    {
        [Rva(0x1d17cc0)] get { throw new NoImpl(0x1d17cc0); }
    }
    public static string CRISIS_V2_ENTRY_DAILY_TEXT
    {
        [Rva(0x1d18080)] get { throw new NoImpl(0x1d18080); }
    }
    public static string CRISIS_V2_STAGE_UNLOCK
    {
        [Rva(0x1d18260)] get { throw new NoImpl(0x1d18260); }
    }
    public static string CRISIS_V2_BAG_UNREACH_TOAST
    {
        [Rva(0x1d17e00)] get { throw new NoImpl(0x1d17e00); }
    }
    public static string CRISIS_V2_BAG_DISABLE_TOAST
    {
        [Rva(0x1d17d60)] get { throw new NoImpl(0x1d17d60); }
    }
    public static string CRISIS_V2_DAILY_NODE_UNKNOWN_TOAST
    {
        [Rva(0x1d17f40)] get { throw new NoImpl(0x1d17f40); }
    }
    public static string CRISIS_V2_DAILY_NODE_LOCKED_TOAST
    {
        [Rva(0x1d17ea0)] get { throw new NoImpl(0x1d17ea0); }
    }
    public static string CRISIS_V2_MISSION_PROGRESS_TEXT
    {
        [Rva(0x1d18120)] get { throw new NoImpl(0x1d18120); }
    }
    public static string CRISIS_V2_DAILY_RUNE_UNLOCK_TOAST
    {
        [Rva(0x1d17fe0)] get { throw new NoImpl(0x1d17fe0); }
    }
    public static string CRISIS_V2_TEMP_MAP_HINT
    {
        [Rva(0x1d18300)] get { throw new NoImpl(0x1d18300); }
    }
    public static string CRISIS_V2_PREVIEW_SELECTED_COUNT_TEXT
    {
        [Rva(0x1d181c0)] get { throw new NoImpl(0x1d181c0); }
    }
    public static string RECAL_RUNE_ACT_NAME
    {
        [Rva(0x1d2e6a0)] get { throw new NoImpl(0x1d2e6a0); }
    }
    public static string RECAL_RUNE_STAGE_TIPS_FORMAT
    {
        [Rva(0x1d2e740)] get { throw new NoImpl(0x1d2e740); }
    }
    public static string GUIDE_UNLOCK_TOAST_TEMPLATE
    {
        [Rva(0x1d25c80)] get { throw new NoImpl(0x1d25c80); }
    }
    public static string LUA_SCRIPTS_VALIDATION_FAILED
    {
        [Rva(0x1d29c40)] get { throw new NoImpl(0x1d29c40); }
    }
    public static string LUA_INIT_ERROR_TIPS
    {
        [Rva(0x1d29ba0)] get { throw new NoImpl(0x1d29ba0); }
    }
    public static string NO_TIME_HH_MM_SS
    {
        [Rva(0x1d2e060)] get { throw new NoImpl(0x1d2e060); }
    }
    public static string TIME_MAIL_PASS_AND_EXPIRE
    {
        [Rva(0x1d4f580)] get { throw new NoImpl(0x1d4f580); }
    }
    public static string TIME_MAIL_PASS
    {
        [Rva(0x1d4f620)] get { throw new NoImpl(0x1d4f620); }
    }
    public static string EXPIRE_TIME
    {
        [Rva(0x1d21cc0)] get { throw new NoImpl(0x1d21cc0); }
    }
    public static string DATE_YESTERDAY
    {
        [Rva(0x1d18bc0)] get { throw new NoImpl(0x1d18bc0); }
    }
    public static string DATE_DAYBEFOREYES
    {
        [Rva(0x1d18580)] get { throw new NoImpl(0x1d18580); }
    }
    public static string WEEK_TEXT
    {
        [Rva(0x1d555c0)] get { throw new NoImpl(0x1d555c0); }
    }
    public static string DAY_TEXT
    {
        [Rva(0x1d18d00)] get { throw new NoImpl(0x1d18d00); }
    }
    public static string HOUR_TEXT
    {
        [Rva(0x1d273a0)] get { throw new NoImpl(0x1d273a0); }
    }
    public static string MIN_TEXT
    {
        [Rva(0x1d2abe0)] get { throw new NoImpl(0x1d2abe0); }
    }
    public static string DAY_CONST_TEXT
    {
        [Rva(0x1d18c60)] get { throw new NoImpl(0x1d18c60); }
    }
    public static string HOUR_CONST_TEXT
    {
        [Rva(0x1d27300)] get { throw new NoImpl(0x1d27300); }
    }
    public static string MIN_CONST_TEXT
    {
        [Rva(0x1d2ab40)] get { throw new NoImpl(0x1d2ab40); }
    }
    public static string COLOR_DAY_TEXT
    {
        [Rva(0x1d165a0)] get { throw new NoImpl(0x1d165a0); }
    }
    public static string COLOR_HOUR_TEXT
    {
        [Rva(0x1d16640)] get { throw new NoImpl(0x1d16640); }
    }
    public static string COLOR_MIN_TEXT
    {
        [Rva(0x1d166e0)] get { throw new NoImpl(0x1d166e0); }
    }
    public static string USE_CHANGE_NAME_CARD
    {
        [Rva(0x1d52820)] get { throw new NoImpl(0x1d52820); }
    }
    public static string DATE_FORMAT_MM
    {
        [Rva(0x1d189e0)] get { throw new NoImpl(0x1d189e0); }
    }
    public static string DATE_FORMAT_MM_DD
    {
        [Rva(0x1d18940)] get { throw new NoImpl(0x1d18940); }
    }
    public static string DATE_FORMAT_DD_HH_MM
    {
        [Rva(0x1d186c0)] get { throw new NoImpl(0x1d186c0); }
    }
    public static string DATE_FORMAT_HH_MM_SS
    {
        [Rva(0x1d18760)] get { throw new NoImpl(0x1d18760); }
    }
    public static string DATE_FORMAT_DD_HH_MM_SS
    {
        [Rva(0x1d18620)] get { throw new NoImpl(0x1d18620); }
    }
    public static string DATE_FORMAT_MM_DD_HH_TT
    {
        [Rva(0x1d18800)] get { throw new NoImpl(0x1d18800); }
    }
    public static string DATE_FORMAT_MM_DD_TINY
    {
        [Rva(0x1d188a0)] get { throw new NoImpl(0x1d188a0); }
    }
    public static string DATE_FORMAT_YYYY_MM_DD_HH_MM
    {
        [Rva(0x1d18a80)] get { throw new NoImpl(0x1d18a80); }
    }
    public static string DATE_FORMAT_YYYY_MM_DD
    {
        [Rva(0x1d18b20)] get { throw new NoImpl(0x1d18b20); }
    }
    public static string ACT3D0_GACHA_TIMES
    {
        [Rva(0x1cf79c0)] get { throw new NoImpl(0x1cf79c0); }
    }
    public static string ACT3D0_MILE_STONE_GET_INFO
    {
        [Rva(0x1cf7b00)] get { throw new NoImpl(0x1cf7b00); }
    }
    public static string ACT3D0_GET_NEW_INFO
    {
        [Rva(0x1cf7a60)] get { throw new NoImpl(0x1cf7a60); }
    }
    public static string ACT3D0_UNLOCK_CLUE_COUNT
    {
        [Rva(0x1cf7d80)] get { throw new NoImpl(0x1cf7d80); }
    }
    public static string ACT3D0_TEXT_IN_TIME
    {
        [Rva(0x1cf7c40)] get { throw new NoImpl(0x1cf7c40); }
    }
    public static string ACT3D0_TEXT_OUT_TIME
    {
        [Rva(0x1cf7ce0)] get { throw new NoImpl(0x1cf7ce0); }
    }
    public static string ACT3D0_REMAIN_TIME
    {
        [Rva(0x1cf7ba0)] get { throw new NoImpl(0x1cf7ba0); }
    }
    public static string ACT3D0_WITH_PERCENT
    {
        [Rva(0x1cf7ec0)] get { throw new NoImpl(0x1cf7ec0); }
    }
    public static string ACT3D0_UNLOCK_NEW_GACHABOX
    {
        [Rva(0x1cf7e20)] get { throw new NoImpl(0x1cf7e20); }
    }
    public static string ACT4D0_END_TIME
    {
        [Rva(0x1cf8f00)] get { throw new NoImpl(0x1cf8f00); }
    }
    public static string ACT4D0_START_TIME
    {
        [Rva(0x1cf9180)] get { throw new NoImpl(0x1cf9180); }
    }
    public static string ACT4D0_MILE_STONE_GET_CHAR
    {
        [Rva(0x1cf8fa0)] get { throw new NoImpl(0x1cf8fa0); }
    }
    public static string ACT4D0_MILE_STONE_GET_SKIN
    {
        [Rva(0x1cf9040)] get { throw new NoImpl(0x1cf9040); }
    }
    public static string ACT4D0_DETAIL_INFO
    {
        [Rva(0x1cf8e60)] get { throw new NoImpl(0x1cf8e60); }
    }
    public static string ACT4D0_AP_REMAIN
    {
        [Rva(0x1cf8dc0)] get { throw new NoImpl(0x1cf8dc0); }
    }
    public static string ACT4D0_MILE_STONE_GET
    {
        [Rva(0x1cf90e0)] get { throw new NoImpl(0x1cf90e0); }
    }
    public static string ACT4D0_ABLE_TO_UNLOCK
    {
        [Rva(0x1cf8d20)] get { throw new NoImpl(0x1cf8d20); }
    }
    public static string ACT4D0_ABLE_TO_GET
    {
        [Rva(0x1cf8c80)] get { throw new NoImpl(0x1cf8c80); }
    }
    public static string ACT5D0_MISSION_PASS_RATE
    {
        [Rva(0x1cf9540)] get { throw new NoImpl(0x1cf9540); }
    }
    public static string COMMON_ACT_TIME_WITH_START_TIME
    {
        [Rva(0x1d16780)] get { throw new NoImpl(0x1d16780); }
    }
    public static string COMMON_LEFT_TIME
    {
        [Rva(0x1d16a00)] get { throw new NoImpl(0x1d16a00); }
    }
    public static string ACT5D0_DETAIL_INFO
    {
        [Rva(0x1cf9360)] get { throw new NoImpl(0x1cf9360); }
    }
    public static string ACT5D0_MILESTONE_GAP
    {
        [Rva(0x1cf9400)] get { throw new NoImpl(0x1cf9400); }
    }
    public static string ACT5D0_MILESTONE_GET
    {
        [Rva(0x1cf94a0)] get { throw new NoImpl(0x1cf94a0); }
    }
    public static string ACT5D0_ZONE_TIME_LOCK_TEXT
    {
        [Rva(0x1cf95e0)] get { throw new NoImpl(0x1cf95e0); }
    }
    public static string ACT5D0_BONUS_AWARD_COND
    {
        [Rva(0x1cf92c0)] get { throw new NoImpl(0x1cf92c0); }
    }
    public static string ACT5D1_REFRESH_INFO
    {
        [Rva(0x1cf9680)] get { throw new NoImpl(0x1cf9680); }
    }
    public static string ACT5D1_RUNE_UNLOCK
    {
        [Rva(0x1cf9720)] get { throw new NoImpl(0x1cf9720); }
    }
    public static string MEDAL_ITEM_REWARD
    {
        [Rva(0x1d2a500)] get { throw new NoImpl(0x1d2a500); }
    }
    public static string MEDAL_NEED_PRE
    {
        [Rva(0x1d2a5a0)] get { throw new NoImpl(0x1d2a5a0); }
    }
    public static string DESC_MEDAL_TOAST_COUNT
    {
        [Rva(0x1d19d40)] get { throw new NoImpl(0x1d19d40); }
    }
    public static string TOAST_MEDAL_DIY_SAVE_SUC
    {
        [Rva(0x1d502a0)] get { throw new NoImpl(0x1d502a0); }
    }
    public static string TOAST_MEDAL_DIY_UPDATE_TO_DATE
    {
        [Rva(0x1d50340)] get { throw new NoImpl(0x1d50340); }
    }
    public static string JUDGE_MEDAL_DIY_RESET
    {
        [Rva(0x1d287a0)] get { throw new NoImpl(0x1d287a0); }
    }
    public static string TOAST_MEDAL_SELECT_MAX_COUNT
    {
        [Rva(0x1d503e0)] get { throw new NoImpl(0x1d503e0); }
    }
    public static string JUDGE_MEDAL_DIY_NOT_SAVE_EXIT
    {
        [Rva(0x1d28700)] get { throw new NoImpl(0x1d28700); }
    }
    public static string MEDAL_DIY_SELECTED_COUNT
    {
        [Rva(0x1d2a460)] get { throw new NoImpl(0x1d2a460); }
    }
    public static string MEDAL_PROGRESS_IN_DESC
    {
        [Rva(0x1d2a640)] get { throw new NoImpl(0x1d2a640); }
    }
    public static string MEDAL_DESC_TEMP_EXPIRED
    {
        [Rva(0x1d2a3c0)] get { throw new NoImpl(0x1d2a3c0); }
    }
    public static string MEDAL_DESC_ADV_TEMP_EXPIRED
    {
        [Rva(0x1d2a280)] get { throw new NoImpl(0x1d2a280); }
    }
    public static string MEDAL_DESC_PERM_EXPIRED
    {
        [Rva(0x1d2a320)] get { throw new NoImpl(0x1d2a320); }
    }
    public static string STAGE_ACTIVITY_AP_ITEM
    {
        [Rva(0x1d4c380)] get { throw new NoImpl(0x1d4c380); }
    }
    public static string ZONE_EASY
    {
        [Rva(0x1d55700)] get { throw new NoImpl(0x1d55700); }
    }
    public static string ZONE_EASY_SHORT
    {
        [Rva(0x1d55660)] get { throw new NoImpl(0x1d55660); }
    }
    public static string ZONE_NORMAL
    {
        [Rva(0x1d55b60)] get { throw new NoImpl(0x1d55b60); }
    }
    public static string ZONE_NORMAL_SHORT
    {
        [Rva(0x1d55ac0)] get { throw new NoImpl(0x1d55ac0); }
    }
    public static string ZONE_TOUGH
    {
        [Rva(0x1d55f20)] get { throw new NoImpl(0x1d55f20); }
    }
    public static string ZONE_TOUGH_SHORT
    {
        [Rva(0x1d55e80)] get { throw new NoImpl(0x1d55e80); }
    }
    public static string UNLIMIT_TIMES
    {
        [Rva(0x1d526e0)] get { throw new NoImpl(0x1d526e0); }
    }
    public static string STR_ERROR_CODE_DESC
    {
        [Rva(0x1d4e7c0)] get { throw new NoImpl(0x1d4e7c0); }
    }
    public static string DIALOG_CONFIRM_SKIPSTORY
    {
        [Rva(0x1d1a880)] get { throw new NoImpl(0x1d1a880); }
    }
    public static string ACT12D6_UPGRADE_BUFF_CONFIRM
    {
        [Rva(0x1cf04e0)] get { throw new NoImpl(0x1cf04e0); }
    }
    public static string ACT12D6_INSUFFICIENT_BUFF_TOKEN
    {
        [Rva(0x1ceff40)] get { throw new NoImpl(0x1ceff40); }
    }
    public static string ACT12D6_BUFF_MAX_LEVEL
    {
        [Rva(0x1cefe00)] get { throw new NoImpl(0x1cefe00); }
    }
    public static string ACT12D6_UNLOCK_RELIC_COUNT
    {
        [Rva(0x1cf03a0)] get { throw new NoImpl(0x1cf03a0); }
    }
    public static string ACT12D6_UNLOCK
    {
        [Rva(0x1cf0440)] get { throw new NoImpl(0x1cf0440); }
    }
    public static string ACT12D6_NO_NODE
    {
        [Rva(0x1cf0120)] get { throw new NoImpl(0x1cf0120); }
    }
    public static string ACT12D6_RELIC_PROGRESS
    {
        [Rva(0x1cf0300)] get { throw new NoImpl(0x1cf0300); }
    }
    public static string ACT12D6_CHOOSE_RELIC
    {
        [Rva(0x1cefea0)] get { throw new NoImpl(0x1cefea0); }
    }
    public static string ACT12D6_RELIC_NOT_GOT
    {
        [Rva(0x1cf0260)] get { throw new NoImpl(0x1cf0260); }
    }
    public static string ACT12D6_MILE_STONE_GET
    {
        [Rva(0x1ceffe0)] get { throw new NoImpl(0x1ceffe0); }
    }
    public static string ACT12D6_MODE_LOCKED
    {
        [Rva(0x1cf0080)] get { throw new NoImpl(0x1cf0080); }
    }
    public static string ACT12D6_RELIC_COUNT
    {
        [Rva(0x1cf01c0)] get { throw new NoImpl(0x1cf01c0); }
    }
    public static string ACT17D1_CREATE_ROOM_TIPS
    {
        [Rva(0x1cf2740)] get { throw new NoImpl(0x1cf2740); }
    }
    public static string ACT17D1_CREATE_ROOM_TIP_MAP
    {
        [Rva(0x1cf2880)] get { throw new NoImpl(0x1cf2880); }
    }
    public static string ACT17D1_CREATE_ROOM_TIP_DIFFICULTY
    {
        [Rva(0x1cf27e0)] get { throw new NoImpl(0x1cf27e0); }
    }
    public static string ACT17D1_CREATE_ROOM_TIP_POS
    {
        [Rva(0x1cf2920)] get { throw new NoImpl(0x1cf2920); }
    }
    public static string ACT17D1_STAGE_ENTRY_SQUAD_NOT_SET
    {
        [Rva(0x1cf2ba0)] get { throw new NoImpl(0x1cf2ba0); }
    }
    public static string ACT17D1_STAGE_ENTRY_BANNED
    {
        [Rva(0x1cf29c0)] get { throw new NoImpl(0x1cf29c0); }
    }
    public static string ACT17D1_STAGE_ENTRY_MATCH_FROZEN
    {
        [Rva(0x1cf2a60)] get { throw new NoImpl(0x1cf2a60); }
    }
    public static string ACT17D1_STAGE_ENTRY_SERVICE_CLOSED
    {
        [Rva(0x1cf2b00)] get { throw new NoImpl(0x1cf2b00); }
    }
    public static string ACT17D1_CREATE_ROOM_SQUAD_NOT_SET
    {
        [Rva(0x1cf26a0)] get { throw new NoImpl(0x1cf26a0); }
    }
    public static string CHECK_IN_V2_SHOW_ITEM_NOT_GOT
    {
        [Rva(0x1d147a0)] get { throw new NoImpl(0x1d147a0); }
    }
    public static string CHECK_IN_V2_SHOW_ITEM_VALID
    {
        [Rva(0x1d14840)] get { throw new NoImpl(0x1d14840); }
    }
    public static string CHECK_IN_V2_SHOW_ITEM_GOT
    {
        [Rva(0x1d14700)] get { throw new NoImpl(0x1d14700); }
    }
    public static string BATTLE_SYSMENU_DESCRIPTION_AP_FORMAT
    {
        [Rva(0x1d04e40)] get { throw new NoImpl(0x1d04e40); }
    }
    public static string BATTLE_SYSMENU_IN_AP_PROTECT_PERIOD
    {
        [Rva(0x1d05160)] get { throw new NoImpl(0x1d05160); }
    }
    public static string BATTLE_SYSMENU_DESCRIPTION_AP_RETURNALL_FORMAT
    {
        [Rva(0x1d04ee0)] get { throw new NoImpl(0x1d04ee0); }
    }
    public static string BATTLE_SYSMENU_AP_RETURN_PROTECTED
    {
        [Rva(0x1d04da0)] get { throw new NoImpl(0x1d04da0); }
    }
    public static string BATTLE_SYSMENU_AP_RETURN_NO_PROTECTION
    {
        [Rva(0x1d04d00)] get { throw new NoImpl(0x1d04d00); }
    }
    public static string BATTLE_SYSMENU_ET_RETURN
    {
        [Rva(0x1d050c0)] get { throw new NoImpl(0x1d050c0); }
    }
    public static string BATTLE_SYSMENU_DESCRIPTION_ET_FORMAT
    {
        [Rva(0x1d04f80)] get { throw new NoImpl(0x1d04f80); }
    }
    public static string BATTLE_SYSMENU_DESCRIPTION_ET_RETURNALL_FORMAT
    {
        [Rva(0x1d05020)] get { throw new NoImpl(0x1d05020); }
    }
    public static string HOT_UPDATE_CHECK_COMPLETE
    {
        [Rva(0x1d26c20)] get { throw new NoImpl(0x1d26c20); }
    }
    public static string HOT_UPDATE_EXTRACTING_FILE
    {
        [Rva(0x1d26d60)] get { throw new NoImpl(0x1d26d60); }
    }
    public static string HOT_UPDATE_FETCHING_PATCH
    {
        [Rva(0x1d26e00)] get { throw new NoImpl(0x1d26e00); }
    }
    public static string HOT_UPDATE_LOADING_NETWORK_SETTING
    {
        [Rva(0x1d26f40)] get { throw new NoImpl(0x1d26f40); }
    }
    public static string HOT_UPDATE_DOWNLOADING_PATCH
    {
        [Rva(0x1d26cc0)] get { throw new NoImpl(0x1d26cc0); }
    }
    public static string CHARACTER_DEPLOY_POSITION_MELEE
    {
        [Rva(0x1d11500)] get { throw new NoImpl(0x1d11500); }
    }
    public static string CHARACTER_DEPLOY_POSITION_RANGE
    {
        [Rva(0x1d115a0)] get { throw new NoImpl(0x1d115a0); }
    }
    public static string CHARACTER_DEPLOY_POSITION_ALL
    {
        [Rva(0x1d11460)] get { throw new NoImpl(0x1d11460); }
    }
    public static string RECRUIT_RATE_UP_6_CAPTION
    {
        [Rva(0x1d2ece0)] get { throw new NoImpl(0x1d2ece0); }
    }
    public static string RECRUIT_NOT_OPEN
    {
        [Rva(0x1d2ec40)] get { throw new NoImpl(0x1d2ec40); }
    }
    public static string RECRUIT_ATTAIN_SUM
    {
        [Rva(0x1d2e7e0)] get { throw new NoImpl(0x1d2e7e0); }
    }
    public static string GOOD_RARITY1
    {
        [Rva(0x1d24f60)] get { throw new NoImpl(0x1d24f60); }
    }
    public static string GOOD_RARITY2
    {
        [Rva(0x1d25000)] get { throw new NoImpl(0x1d25000); }
    }
    public static string GOOD_RARITY3
    {
        [Rva(0x1d250a0)] get { throw new NoImpl(0x1d250a0); }
    }
    public static string AVG_PLAYBACK_OPTION_NORMAL
    {
        [Rva(0x1d044e0)] get { throw new NoImpl(0x1d044e0); }
    }
    public static string AVG_PLAYBACK_OPTION_HIGHLIGHT
    {
        [Rva(0x1d04440)] get { throw new NoImpl(0x1d04440); }
    }
    public static string DIALOG_JUDGE_EXIT_GAME
    {
        [Rva(0x1d1ace0)] get { throw new NoImpl(0x1d1ace0); }
    }
    public static string TIP_CHAR_SKILL_LOCK
    {
        [Rva(0x1d4f6c0)] get { throw new NoImpl(0x1d4f6c0); }
    }
    public static string NO_VIDEO_MESSAGE
    {
        [Rva(0x1d2e1a0)] get { throw new NoImpl(0x1d2e1a0); }
    }
    public static string TOAST_QUICK_PLAY_GUIDE
    {
        [Rva(0x1d507a0)] get { throw new NoImpl(0x1d507a0); }
    }
    public static string TOAST_QUICK_PLAY_GUIDE_BTN
    {
        [Rva(0x1d50700)] get { throw new NoImpl(0x1d50700); }
    }
    public static string GRID_GACHA_NO_REWARD
    {
        [Rva(0x1d25140)] get { throw new NoImpl(0x1d25140); }
    }
    public static string DAILY_MISSION_CONFIRM_ALL_DESCRIPTION
    {
        [Rva(0x1d18440)] get { throw new NoImpl(0x1d18440); }
    }
    public static string DAILY_MISSION_CONFIRM_ALL_BUTTON_TEXT
    {
        [Rva(0x1d183a0)] get { throw new NoImpl(0x1d183a0); }
    }
    public static string MAIN_MISSION_CONFIRM_ALL_DESCRIPTION
    {
        [Rva(0x1d2a1e0)] get { throw new NoImpl(0x1d2a1e0); }
    }
    public static string MAIN_MISSION_CONFIRM_ALL_BUTTON_TEXT
    {
        [Rva(0x1d2a140)] get { throw new NoImpl(0x1d2a140); }
    }
    public static string CHAR_LEVELUP_LACK_EXP
    {
        [Rva(0x1d13440)] get { throw new NoImpl(0x1d13440); }
    }
    public static string CHAR_LEVELUP_LACK_GOLD
    {
        [Rva(0x1d134e0)] get { throw new NoImpl(0x1d134e0); }
    }
    public static string CHAR_LEVELUP_WASTE_EXP_TIPS
    {
        [Rva(0x1d13580)] get { throw new NoImpl(0x1d13580); }
    }
    public static string CHAR_LEVELUP_ALERT_LACK_EXP
    {
        [Rva(0x1d13260)] get { throw new NoImpl(0x1d13260); }
    }
    public static string CHAR_LEVELUP_ALERT_LACK_GOLD
    {
        [Rva(0x1d13300)] get { throw new NoImpl(0x1d13300); }
    }
    public static string CHAR_LEVELUP_ALERT_LACK_RES
    {
        [Rva(0x1d133a0)] get { throw new NoImpl(0x1d133a0); }
    }
    public static string UNIEQUIP_UNLOCK_INFO_ATTR
    {
        [Rva(0x1d52500)] get { throw new NoImpl(0x1d52500); }
    }
    public static string UNIEQUIP_UNLOCK_INFO_SUB_PROFESSION
    {
        [Rva(0x1d525a0)] get { throw new NoImpl(0x1d525a0); }
    }
    public static string UNIEQUIP_UNLOCK_INFO_TALENT
    {
        [Rva(0x1d52640)] get { throw new NoImpl(0x1d52640); }
    }
    public static string UNIEQUIP_UNLOCK_CONFIRM_INFO
    {
        [Rva(0x1d52460)] get { throw new NoImpl(0x1d52460); }
    }
    public static string ALERT_UNIEQUIP_UNLOCK_MISSION_UNFINISHED
    {
        [Rva(0x1d02c80)] get { throw new NoImpl(0x1d02c80); }
    }
    public static string ALERT_UNIEQUIP_UNLOCK_LEVEL_NOT_ENOUGH
    {
        [Rva(0x1d02be0)] get { throw new NoImpl(0x1d02be0); }
    }
    public static string ALERT_UNIEQUIP_UNLOCK_FAVOR_NOT_ENOUGH
    {
        [Rva(0x1d02aa0)] get { throw new NoImpl(0x1d02aa0); }
    }
    public static string ALERT_UNIEQUIP_UNLOCK_ITEM_TEMPLATE_NOT_ENOUGH
    {
        [Rva(0x1d02b40)] get { throw new NoImpl(0x1d02b40); }
    }
    public static string CHAR_SHOW_UNIEQUIP_INFO
    {
        [Rva(0x1d143e0)] get { throw new NoImpl(0x1d143e0); }
    }
    public static string CHAR_SHOW_UNIEQUIP_UNLOCK_HINT
    {
        [Rva(0x1d14480)] get { throw new NoImpl(0x1d14480); }
    }
    public static string TOAST_UNIEQUIP_MISSION_UPDATE
    {
        [Rva(0x1d51060)] get { throw new NoImpl(0x1d51060); }
    }
    public static string UNIEQUIP_LEVELUP_CONFIRM_INFO
    {
        [Rva(0x1d52000)] get { throw new NoImpl(0x1d52000); }
    }
    public static string ALERT_UNIEQUIP_LEVELUP_ITEM_TEMPLATE_NOT_ENOUGH
    {
        [Rva(0x1d02960)] get { throw new NoImpl(0x1d02960); }
    }
    public static string ALERT_UNIEQUIP_LEVELUP_UNLOCK_FAVOR_NOT_ENOUGH
    {
        [Rva(0x1d02a00)] get { throw new NoImpl(0x1d02a00); }
    }
    public static string UNIEQUIP_LEVELUP_BASIC_INFO
    {
        [Rva(0x1d51f60)] get { throw new NoImpl(0x1d51f60); }
    }
    public static string UNIEQUIP_LEVELUP_PROFESSION
    {
        [Rva(0x1d52140)] get { throw new NoImpl(0x1d52140); }
    }
    public static string UNIEQUIP_LEVELUP_TALENT
    {
        [Rva(0x1d521e0)] get { throw new NoImpl(0x1d521e0); }
    }
    public static string UNIEQUIP_LEVELUP_NEW_TALENT
    {
        [Rva(0x1d520a0)] get { throw new NoImpl(0x1d520a0); }
    }
    public static string TOAST_UNIEQUIP_MISSION_STAGE_LOCKED
    {
        [Rva(0x1d50fc0)] get { throw new NoImpl(0x1d50fc0); }
    }
    public static string TOAST_UNIEQUIP_MISSION_STAGE_LOCKED_IN_RETRO
    {
        [Rva(0x1d50f20)] get { throw new NoImpl(0x1d50f20); }
    }
    public static string TOAST_UNIEQUIP_LEVELUP_SUC
    {
        [Rva(0x1d50e80)] get { throw new NoImpl(0x1d50e80); }
    }
    public static string STORY_REVIEW_UNLOCK_COIN_CONDITION
    {
        [Rva(0x1d4e360)] get { throw new NoImpl(0x1d4e360); }
    }
    public static string STORY_REVIEW_UNLOCK_STAGE_CONDITION
    {
        [Rva(0x1d4e680)] get { throw new NoImpl(0x1d4e680); }
    }
    public static string STORY_REVIEW_ITEM_NOT_ENOUGH
    {
        [Rva(0x1d4e180)] get { throw new NoImpl(0x1d4e180); }
    }
    public static string STORY_REVIEW_UNLOCK_STORY
    {
        [Rva(0x1d4e720)] get { throw new NoImpl(0x1d4e720); }
    }
    public static string STORY_REVIEW_UNLOCK_STAGE_CONDITION_PLAYED
    {
        [Rva(0x1d4e540)] get { throw new NoImpl(0x1d4e540); }
    }
    public static string STORY_REVIEW_UNLOCK_STAGE_CONDITION_UNLOCKED
    {
        [Rva(0x1d4e5e0)] get { throw new NoImpl(0x1d4e5e0); }
    }
    public static string STORY_REVIEW_UNLOCK_STAGE_CONDITION_PASS
    {
        [Rva(0x1d4e4a0)] get { throw new NoImpl(0x1d4e4a0); }
    }
    public static string STORY_REVIEW_UNLOCK_STAGE_CONDITION_DEFAULT
    {
        [Rva(0x1d4e400)] get { throw new NoImpl(0x1d4e400); }
    }
    public static string STORY_REVIEW_NON_UNLOCK_DESC_INTIME
    {
        [Rva(0x1d4e220)] get { throw new NoImpl(0x1d4e220); }
    }
    public static string STORY_REVIEW_NON_UNLOCK_DESC_OUT_OF_TIME
    {
        [Rva(0x1d4e2c0)] get { throw new NoImpl(0x1d4e2c0); }
    }
    public static string STORY_BRIEF_CHAPTER_TITLE
    {
        [Rva(0x1d4e040)] get { throw new NoImpl(0x1d4e040); }
    }
    public static string STORY_REVIEW_CHAR_STORY_CHAPTER_NAME
    {
        [Rva(0x1d4e0e0)] get { throw new NoImpl(0x1d4e0e0); }
    }
    public static string MINI_ACT_TRIAL_NAV_UNLOCK_STORY
    {
        [Rva(0x1d2aaa0)] get { throw new NoImpl(0x1d2aaa0); }
    }
    public static string MINI_ACT_TRIAL_NAV_READ_STORY
    {
        [Rva(0x1d2a960)] get { throw new NoImpl(0x1d2a960); }
    }
    public static string MINI_ACT_TRIAL_NAV_TRIAL
    {
        [Rva(0x1d2aa00)] get { throw new NoImpl(0x1d2aa00); }
    }
    public static string MINI_ACT_TRIAL_COLLECT_ALL
    {
        [Rva(0x1d2a820)] get { throw new NoImpl(0x1d2a820); }
    }
    public static string MINI_ACT_TRIAL_COMMING_TIP
    {
        [Rva(0x1d2a8c0)] get { throw new NoImpl(0x1d2a8c0); }
    }
    public static string ACT11D0_ZONE_FOG_UNLOCK_TIP
    {
        [Rva(0x1cefd60)] get { throw new NoImpl(0x1cefd60); }
    }
    public static string ACT11D0_ZONE_FOG_UNLOCK_ITEM
    {
        [Rva(0x1cefcc0)] get { throw new NoImpl(0x1cefcc0); }
    }
    public static string ACT11D0_STAGE_FOG_UNLOCK_ITEM
    {
        [Rva(0x1cefc20)] get { throw new NoImpl(0x1cefc20); }
    }
    public static string ACT11D0_FOG_UNLOCK_ITEM_USE
    {
        [Rva(0x1cefa40)] get { throw new NoImpl(0x1cefa40); }
    }
    public static string ACT11D0_FOG_UNLOCK_STAGE_PASS
    {
        [Rva(0x1cefae0)] get { throw new NoImpl(0x1cefae0); }
    }
    public static string ACT11D0_FOG_ZONE_UNLOCK_DESC
    {
        [Rva(0x1cefb80)] get { throw new NoImpl(0x1cefb80); }
    }
    public static string ACT11D0_FOG_STAGE_UNLOCK_DESC
    {
        [Rva(0x1cef9a0)] get { throw new NoImpl(0x1cef9a0); }
    }
    public static string ACT11D0_FOG_ITEM_NOT_ENOUGH
    {
        [Rva(0x1cef900)] get { throw new NoImpl(0x1cef900); }
    }
    public static string STAGE_FOG_ZONE_UNLOCK_DESC
    {
        [Rva(0x1d4c9c0)] get { throw new NoImpl(0x1d4c9c0); }
    }
    public static string STAGE_FOG_STAGE_UNLOCK_DESC
    {
        [Rva(0x1d4c920)] get { throw new NoImpl(0x1d4c920); }
    }
    public static string SP_CHAR_NAME_SEPARATOR
    {
        [Rva(0x1d4b5c0)] get { throw new NoImpl(0x1d4b5c0); }
    }
    public static string SP_CHAR_MISSION_COMMON_DESC
    {
        [Rva(0x1d4b3e0)] get { throw new NoImpl(0x1d4b3e0); }
    }
    public static string SP_CHAR_MISSION_LOCKED_DESC
    {
        [Rva(0x1d4b520)] get { throw new NoImpl(0x1d4b520); }
    }
    public static string SP_CHAR_MISSION_COND_EVOLVE_PHASE
    {
        [Rva(0x1d4b480)] get { throw new NoImpl(0x1d4b480); }
    }
    public static string JUDGE_HOME_ILLUST_EDIT_EXIT
    {
        [Rva(0x1d285c0)] get { throw new NoImpl(0x1d285c0); }
    }
    public static string TEXT_TITLE_STARTMISSION
    {
        [Rva(0x1d4f3a0)] get { throw new NoImpl(0x1d4f3a0); }
    }
    public static string TEXT_TITLE_DAILYMISSION
    {
        [Rva(0x1d4f260)] get { throw new NoImpl(0x1d4f260); }
    }
    public static string TEXT_TITLE_WEEKLYMISSION
    {
        [Rva(0x1d4f440)] get { throw new NoImpl(0x1d4f440); }
    }
    public static string TEXT_TITLE_MAINMISSION
    {
        [Rva(0x1d4f300)] get { throw new NoImpl(0x1d4f300); }
    }
    public static string GUIDE_MISSION_CHAR_REWARD_HINT
    {
        [Rva(0x1d25aa0)] get { throw new NoImpl(0x1d25aa0); }
    }
    public static string GUIDE_MISSION_ITEM_COUNT_STR
    {
        [Rva(0x1d25b40)] get { throw new NoImpl(0x1d25b40); }
    }
    public static string GUIDE_MISSION_UNLOCK_TITLE_STR
    {
        [Rva(0x1d25be0)] get { throw new NoImpl(0x1d25be0); }
    }
    public static string RES_FULL_OPEN_REMAIN_DAY_TEXT
    {
        [Rva(0x1d2f320)] get { throw new NoImpl(0x1d2f320); }
    }
    public static string RES_FULL_OPEN_REAMIN_DAY_STR
    {
        [Rva(0x1d2f280)] get { throw new NoImpl(0x1d2f280); }
    }
    public static string MULTI_FIND_ROOM_ID_ERROR
    {
        [Rva(0x1d2bc20)] get { throw new NoImpl(0x1d2bc20); }
    }
    public static string MULTI_FIND_ROOM_NONE
    {
        [Rva(0x1d2bcc0)] get { throw new NoImpl(0x1d2bcc0); }
    }
    public static string MULTI_READY
    {
        [Rva(0x1d2c9e0)] get { throw new NoImpl(0x1d2c9e0); }
    }
    public static string MULTI_READY_CANCEL
    {
        [Rva(0x1d2c940)] get { throw new NoImpl(0x1d2c940); }
    }
    public static string MULTI_COPY_SUCCESS
    {
        [Rva(0x1d2b720)] get { throw new NoImpl(0x1d2b720); }
    }
    public static string MULTI_ROOM_PING
    {
        [Rva(0x1d2cda0)] get { throw new NoImpl(0x1d2cda0); }
    }
    public static string MULTI_ROOM_CD
    {
        [Rva(0x1d2cb20)] get { throw new NoImpl(0x1d2cb20); }
    }
    public static string MULTI_ROOM_CD_IN_BATTLE
    {
        [Rva(0x1d2ca80)] get { throw new NoImpl(0x1d2ca80); }
    }
    public static string MULTI_ROOM_LEAVE_JUDGE
    {
        [Rva(0x1d2cc60)] get { throw new NoImpl(0x1d2cc60); }
    }
    public static string MULTI_ROOM_MASTER_LEAVE_JUDGE
    {
        [Rva(0x1d2cd00)] get { throw new NoImpl(0x1d2cd00); }
    }
    public static string MULTI_ROOM_KICK_JUDGE
    {
        [Rva(0x1d2cbc0)] get { throw new NoImpl(0x1d2cbc0); }
    }
    public static string MULTI_BATTLE_START_FAILED
    {
        [Rva(0x1d2b400)] get { throw new NoImpl(0x1d2b400); }
    }
    public static string MULTI_BATTLE_JOIN_FAILED
    {
        [Rva(0x1d2b2c0)] get { throw new NoImpl(0x1d2b2c0); }
    }
    public static string MULTI_DIFFICULTY_EASY
    {
        [Rva(0x1d2b900)] get { throw new NoImpl(0x1d2b900); }
    }
    public static string MULTI_DIFFICULTY_NORMAL
    {
        [Rva(0x1d2ba40)] get { throw new NoImpl(0x1d2ba40); }
    }
    public static string MULTI_DIFFICULTY_HARD
    {
        [Rva(0x1d2b9a0)] get { throw new NoImpl(0x1d2b9a0); }
    }
    public static string MULTI_MATCHING_COUNTDOWN
    {
        [Rva(0x1d2bfe0)] get { throw new NoImpl(0x1d2bfe0); }
    }
    public static string MULTI_NO_HARD_AVAIL
    {
        [Rva(0x1d2c620)] get { throw new NoImpl(0x1d2c620); }
    }
    public static string MULTI_MATCHING_NO_SELECT
    {
        [Rva(0x1d2c080)] get { throw new NoImpl(0x1d2c080); }
    }
    public static string MULTI_ABLE_TO_MATCH
    {
        [Rva(0x1d2ac80)] get { throw new NoImpl(0x1d2ac80); }
    }
    public static string MULTI_NOT_ABLE_TO_HARD
    {
        [Rva(0x1d2c4e0)] get { throw new NoImpl(0x1d2c4e0); }
    }
    public static string MULTI_POS_UP
    {
        [Rva(0x1d2c8a0)] get { throw new NoImpl(0x1d2c8a0); }
    }
    public static string MULTI_POS_DOWN
    {
        [Rva(0x1d2c760)] get { throw new NoImpl(0x1d2c760); }
    }
    public static string MULTI_COMMON_TEAM_NAME
    {
        [Rva(0x1d2b680)] get { throw new NoImpl(0x1d2b680); }
    }
    public static string MULTI_CHANGE_TEAM_NAME
    {
        [Rva(0x1d2b540)] get { throw new NoImpl(0x1d2b540); }
    }
    public static string MULTI_JOIN_ROOM_FULL
    {
        [Rva(0x1d2be00)] get { throw new NoImpl(0x1d2be00); }
    }
    public static string MULTI_JOIN_ROOM_ON_BATTLE
    {
        [Rva(0x1d2bea0)] get { throw new NoImpl(0x1d2bea0); }
    }
    public static string MULTI_NO_FRIEND_ROOM_FOUND
    {
        [Rva(0x1d2c580)] get { throw new NoImpl(0x1d2c580); }
    }
    public static string MULTI_CREATE_TOO_MANY_PEOPLE
    {
        [Rva(0x1d2b860)] get { throw new NoImpl(0x1d2b860); }
    }
    public static string MULTI_CANNOT_KICK_IN_BATTLE_PLAYER
    {
        [Rva(0x1d2b4a0)] get { throw new NoImpl(0x1d2b4a0); }
    }
    public static string MULTI_CLICK_TOO_FAST
    {
        [Rva(0x1d2b5e0)] get { throw new NoImpl(0x1d2b5e0); }
    }
    public static string MULTI_BATTLE_LAG
    {
        [Rva(0x1d2b360)] get { throw new NoImpl(0x1d2b360); }
    }
    public static string MULTI_BATTLE_HINT_PAUSE
    {
        [Rva(0x1d2ae60)] get { throw new NoImpl(0x1d2ae60); }
    }
    public static string MULTI_BATTLE_HINT_RESUME
    {
        [Rva(0x1d2b220)] get { throw new NoImpl(0x1d2b220); }
    }
    public static string MULTI_BATTLE_HINT_REQUEST_PAUSE
    {
        [Rva(0x1d2b180)] get { throw new NoImpl(0x1d2b180); }
    }
    public static string MULTI_BATTLE_HINT_REFUSE_PAUSE
    {
        [Rva(0x1d2b0e0)] get { throw new NoImpl(0x1d2b0e0); }
    }
    public static string MULTI_BATTLE_HINT_IGNORE_PAUSE
    {
        [Rva(0x1d2ad20)] get { throw new NoImpl(0x1d2ad20); }
    }
    public static string MULTI_BATTLE_HINT_PLAYER_OFFLINE
    {
        [Rva(0x1d2afa0)] get { throw new NoImpl(0x1d2afa0); }
    }
    public static string MULTI_BATTLE_HINT_PLAYER_RECOVER
    {
        [Rva(0x1d2b040)] get { throw new NoImpl(0x1d2b040); }
    }
    public static string MULTI_BATTLE_HINT_PLAYER_CANCEL
    {
        [Rva(0x1d2af00)] get { throw new NoImpl(0x1d2af00); }
    }
    public static string MULTI_BATTLE_HINT_MARK_MAX
    {
        [Rva(0x1d2adc0)] get { throw new NoImpl(0x1d2adc0); }
    }
    public static string MULTI_WAIT_FOR_ENTRY
    {
        [Rva(0x1d2d020)] get { throw new NoImpl(0x1d2d020); }
    }
    public static string MULTI_WAIT_FOR_ENTRY_DETAIL
    {
        [Rva(0x1d2cf80)] get { throw new NoImpl(0x1d2cf80); }
    }
    public static string MULTI_MATCH_WAIT
    {
        [Rva(0x1d2c300)] get { throw new NoImpl(0x1d2c300); }
    }
    public static string MULTI_MATCH_WAIT_DETAIL
    {
        [Rva(0x1d2c260)] get { throw new NoImpl(0x1d2c260); }
    }
    public static string MULTI_CREATE_ROOM_BACK_TO_OUT
    {
        [Rva(0x1d2b7c0)] get { throw new NoImpl(0x1d2b7c0); }
    }
    public static string MULTI_JOIN_ROOM_BACK_TO_OUT
    {
        [Rva(0x1d2bd60)] get { throw new NoImpl(0x1d2bd60); }
    }
    public static string MULTI_JOIN_ROOM_WORD
    {
        [Rva(0x1d2bf40)] get { throw new NoImpl(0x1d2bf40); }
    }
    public static string MULTI_MATCH_BACK_TO_OUT
    {
        [Rva(0x1d2c120)] get { throw new NoImpl(0x1d2c120); }
    }
    public static string MULTI_FIND_ROOM_BACK_TO_OUT
    {
        [Rva(0x1d2bb80)] get { throw new NoImpl(0x1d2bb80); }
    }
    public static string MULTI_ENTER_ROOM_BACK_TO_OUT
    {
        [Rva(0x1d2bae0)] get { throw new NoImpl(0x1d2bae0); }
    }
    public static string MULTI_TOO_MANY_PEOPLE
    {
        [Rva(0x1d2ce40)] get { throw new NoImpl(0x1d2ce40); }
    }
    public static string MULTI_UNKNOWN_WRONG
    {
        [Rva(0x1d2cee0)] get { throw new NoImpl(0x1d2cee0); }
    }
    public static string MULTI_MATCH_NO_TEAM
    {
        [Rva(0x1d2c1c0)] get { throw new NoImpl(0x1d2c1c0); }
    }
    public static string MULTI_NEED_TEAM
    {
        [Rva(0x1d2c440)] get { throw new NoImpl(0x1d2c440); }
    }
    public static string MULTI_NEED_HARD
    {
        [Rva(0x1d2c3a0)] get { throw new NoImpl(0x1d2c3a0); }
    }
    public static string MULTI_POS_UP_TEAM
    {
        [Rva(0x1d2c800)] get { throw new NoImpl(0x1d2c800); }
    }
    public static string MULTI_POS_DOWN_TEAM
    {
        [Rva(0x1d2c6c0)] get { throw new NoImpl(0x1d2c6c0); }
    }
    public static string ACT1LOCK_STAGE_TYPE_NORMAL
    {
        [Rva(0x1cf3d20)] get { throw new NoImpl(0x1cf3d20); }
    }
    public static string ACT1LOCK_STAGE_TYPE_INTERLOCK
    {
        [Rva(0x1cf3c80)] get { throw new NoImpl(0x1cf3c80); }
    }
    public static string ACT1LOCK_STAGE_TYPE_FINAL
    {
        [Rva(0x1cf3be0)] get { throw new NoImpl(0x1cf3be0); }
    }
    public static string ACT1LOCK_FINAL_STAGE_HINT
    {
        [Rva(0x1cf3820)] get { throw new NoImpl(0x1cf3820); }
    }
    public static string ACT1LOCK_BATTLE_FINISH_INTERLOCK_STAGE_DEFEND
    {
        [Rva(0x1cf36e0)] get { throw new NoImpl(0x1cf36e0); }
    }
    public static string ACT1LOCK_BATTLE_FINISH_INTERLOCK_STAGE_DEFEND_REPLACE
    {
        [Rva(0x1cf3640)] get { throw new NoImpl(0x1cf3640); }
    }
    public static string ACT1LOCK_UNLOCK_CAPTION
    {
        [Rva(0x1cf3dc0)] get { throw new NoImpl(0x1cf3dc0); }
    }
    public static string ACT1LOCK_CANCEL_LOCK_HINT
    {
        [Rva(0x1cf3780)] get { throw new NoImpl(0x1cf3780); }
    }
    public static string ACT1LOCK_MILESTONE_NEED_DESC
    {
        [Rva(0x1cf3a00)] get { throw new NoImpl(0x1cf3a00); }
    }
    public static string ACT1LOCK_BATTLE_END
    {
        [Rva(0x1cf35a0)] get { throw new NoImpl(0x1cf35a0); }
    }
    public static string ACT1LOCK_ACTIVITY_END
    {
        [Rva(0x1cf3500)] get { throw new NoImpl(0x1cf3500); }
    }
    public static string ACT1LOCK_SQUAD_RESTRICT
    {
        [Rva(0x1cf3b40)] get { throw new NoImpl(0x1cf3b40); }
    }
    public static string ACT1LOCK_SQUAD_ASSIST_ALREADY_EXIST
    {
        [Rva(0x1cf3aa0)] get { throw new NoImpl(0x1cf3aa0); }
    }
    public static string ACT1LOCK_FINAL_STAGE_UNLOCKED
    {
        [Rva(0x1cf38c0)] get { throw new NoImpl(0x1cf38c0); }
    }
    public static string ACT1LOCK_INTERLOCK_STAGE_UNLOCKED
    {
        [Rva(0x1cf3960)] get { throw new NoImpl(0x1cf3960); }
    }
    public static string TOAST_COMMON_SET_SUC
    {
        [Rva(0x1d4f940)] get { throw new NoImpl(0x1d4f940); }
    }
    public static string TOAST_VOICE_LANG_NO_RES
    {
        [Rva(0x1d51100)] get { throw new NoImpl(0x1d51100); }
    }
    public static string ERROR_VOICE_LANG_INIT_FAIL
    {
        [Rva(0x1d21540)] get { throw new NoImpl(0x1d21540); }
    }
    public static string VOICELANG_POWER_ALL
    {
        [Rva(0x1d54080)] get { throw new NoImpl(0x1d54080); }
    }
    public static string VOICELANG_GROUPTYPE_ALL
    {
        [Rva(0x1d53fe0)] get { throw new NoImpl(0x1d53fe0); }
    }
    public static string VOICELANG_SETTING_LACKVOICE
    {
        [Rva(0x1d54260)] get { throw new NoImpl(0x1d54260); }
    }
    public static string VOICELANG_SETTING_SINGLE_SWITCH
    {
        [Rva(0x1d54300)] get { throw new NoImpl(0x1d54300); }
    }
    public static string VOICELANG_SETTING_ALREADY_SELECT
    {
        [Rva(0x1d54120)] get { throw new NoImpl(0x1d54120); }
    }
    public static string VOICELANG_SETTING_BATCH_SWITCH
    {
        [Rva(0x1d541c0)] get { throw new NoImpl(0x1d541c0); }
    }
    public static string DIALOG_VOICE_LANG_BATCH
    {
        [Rva(0x1d1b3c0)] get { throw new NoImpl(0x1d1b3c0); }
    }
    public static string VOICE_PACK_CN_TITLE
    {
        [Rva(0x1d54a80)] get { throw new NoImpl(0x1d54a80); }
    }
    public static string VOICE_PACK_CN_DESC
    {
        [Rva(0x1d549e0)] get { throw new NoImpl(0x1d549e0); }
    }
    public static string VOICE_PACK_JP_TITLE
    {
        [Rva(0x1d54ee0)] get { throw new NoImpl(0x1d54ee0); }
    }
    public static string VOICE_PACK_JP_DESC
    {
        [Rva(0x1d54e40)] get { throw new NoImpl(0x1d54e40); }
    }
    public static string VOICE_PACK_EN_TITLE
    {
        [Rva(0x1d54da0)] get { throw new NoImpl(0x1d54da0); }
    }
    public static string VOICE_PACK_EN_DESC
    {
        [Rva(0x1d54d00)] get { throw new NoImpl(0x1d54d00); }
    }
    public static string VOICE_PACK_KR_TITLE
    {
        [Rva(0x1d55020)] get { throw new NoImpl(0x1d55020); }
    }
    public static string VOICE_PACK_KR_DESC
    {
        [Rva(0x1d54f80)] get { throw new NoImpl(0x1d54f80); }
    }
    public static string VOICE_PACK_CUSTOM_TITLE
    {
        [Rva(0x1d54bc0)] get { throw new NoImpl(0x1d54bc0); }
    }
    public static string VOICE_PACK_CUSTOM_DESC
    {
        [Rva(0x1d54b20)] get { throw new NoImpl(0x1d54b20); }
    }
    public static string VOICE_PACK_DEPENDENT_PACK_NOTICE
    {
        [Rva(0x1d54c60)] get { throw new NoImpl(0x1d54c60); }
    }
    public static string VOICE_PACK_NORMAL_CONFIRM
    {
        [Rva(0x1d550c0)] get { throw new NoImpl(0x1d550c0); }
    }
    public static string VOICE_PACK_NOTICE_CONFIRM
    {
        [Rva(0x1d55160)] get { throw new NoImpl(0x1d55160); }
    }
    public static string VOICE_PACK_SETTING_CONFIRM
    {
        [Rva(0x1d552a0)] get { throw new NoImpl(0x1d552a0); }
    }
    public static string VOICE_PACK_NO_PACK_SELECT
    {
        [Rva(0x1d55200)] get { throw new NoImpl(0x1d55200); }
    }
    public static string VOICE_CHOICE_CN_TITLE
    {
        [Rva(0x1d54440)] get { throw new NoImpl(0x1d54440); }
    }
    public static string VOICE_CHOICE_CN_DESC
    {
        [Rva(0x1d543a0)] get { throw new NoImpl(0x1d543a0); }
    }
    public static string VOICE_CHOICE_JP_TITLE
    {
        [Rva(0x1d546c0)] get { throw new NoImpl(0x1d546c0); }
    }
    public static string VOICE_CHOICE_JP_DESC
    {
        [Rva(0x1d54620)] get { throw new NoImpl(0x1d54620); }
    }
    public static string VOICE_CHOICE_EN_DESC
    {
        [Rva(0x1d544e0)] get { throw new NoImpl(0x1d544e0); }
    }
    public static string VOICE_CHOICE_EN_TITLE
    {
        [Rva(0x1d54580)] get { throw new NoImpl(0x1d54580); }
    }
    public static string VOICE_CHOICE_KR_DESC
    {
        [Rva(0x1d54760)] get { throw new NoImpl(0x1d54760); }
    }
    public static string VOICE_CHOICE_KR_TITLE
    {
        [Rva(0x1d54800)] get { throw new NoImpl(0x1d54800); }
    }
    public static string VOICE_CHOICE_NOOP_TITLE
    {
        [Rva(0x1d54940)] get { throw new NoImpl(0x1d54940); }
    }
    public static string VOICE_CHOICE_NOOP_DESC
    {
        [Rva(0x1d548a0)] get { throw new NoImpl(0x1d548a0); }
    }
    public static string ACT12SIDE_REPO_NOT_OWN
    {
        [Rva(0x1cf0bc0)] get { throw new NoImpl(0x1cf0bc0); }
    }
    public static string ACT12SIDE_STAGE_LOCKED
    {
        [Rva(0x1cf0ee0)] get { throw new NoImpl(0x1cf0ee0); }
    }
    public static string ACT12SIDE_STAGE_TIMEOUT
    {
        [Rva(0x1cf0f80)] get { throw new NoImpl(0x1cf0f80); }
    }
    public static string ACT12SIDE_RECYCLE_RANDOM
    {
        [Rva(0x1cf0b20)] get { throw new NoImpl(0x1cf0b20); }
    }
    public static string ACT12SIDE_RECYCLE_NEW
    {
        [Rva(0x1cf0a80)] get { throw new NoImpl(0x1cf0a80); }
    }
    public static string ACT12SIDE_REWARDS_INTRO
    {
        [Rva(0x1cf0c60)] get { throw new NoImpl(0x1cf0c60); }
    }
    public static string ACT12SIDE_REWARDS_TITLE_NEW
    {
        [Rva(0x1cf0da0)] get { throw new NoImpl(0x1cf0da0); }
    }
    public static string ACT12SIDE_REWARDS_TITLE_RANDOM
    {
        [Rva(0x1cf0e40)] get { throw new NoImpl(0x1cf0e40); }
    }
    public static string ACT12SIDE_REWARDS_TITLE_CNT
    {
        [Rva(0x1cf0d00)] get { throw new NoImpl(0x1cf0d00); }
    }
    public static string ACT12SIDE_EDITOR_LEAVE_TIP
    {
        [Rva(0x1cf0620)] get { throw new NoImpl(0x1cf0620); }
    }
    public static string ACT12SIDE_PHOTO_JUMP_TIP
    {
        [Rva(0x1cf0940)] get { throw new NoImpl(0x1cf0940); }
    }
    public static string ACT12SIDE_CHARM_UNLOCK_HINT
    {
        [Rva(0x1cf0580)] get { throw new NoImpl(0x1cf0580); }
    }
    public static string ACT12SIDE_MIST_UNLOCK_TIME
    {
        [Rva(0x1cf08a0)] get { throw new NoImpl(0x1cf08a0); }
    }
    public static string ACT12SIDE_FOG_UNLOCK_DESC
    {
        [Rva(0x1cf0800)] get { throw new NoImpl(0x1cf0800); }
    }
    public static string ACT12SIDE_FOG_ITEM_TOAST
    {
        [Rva(0x1cf06c0)] get { throw new NoImpl(0x1cf06c0); }
    }
    public static string ACT12SIDE_FOG_STAGE_LOCKED_TOAST
    {
        [Rva(0x1cf0760)] get { throw new NoImpl(0x1cf0760); }
    }
    public static string ACT12SIDE_PHOTO_LOCKED_TOAST
    {
        [Rva(0x1cf09e0)] get { throw new NoImpl(0x1cf09e0); }
    }
    public static string ACT13SIDE_PRESTIGE_RANK_UNLOCK_HINT
    {
        [Rva(0x1cf22e0)] get { throw new NoImpl(0x1cf22e0); }
    }
    public static string ACT13SIDE_CLOSE_PARAM
    {
        [Rva(0x1cf18e0)] get { throw new NoImpl(0x1cf18e0); }
    }
    public static string ACT13SIDE_NEXT_PARAM
    {
        [Rva(0x1cf1f20)] get { throw new NoImpl(0x1cf1f20); }
    }
    public static string ACT13SIDE_PRESTIGE_PROMOTE_REWARD_HINT
    {
        [Rva(0x1cf2240)] get { throw new NoImpl(0x1cf2240); }
    }
    public static string ACT13SIDE_PRESTIGE_PROMOTE_NEW_ITEM
    {
        [Rva(0x1cf21a0)] get { throw new NoImpl(0x1cf21a0); }
    }
    public static string ACT13SIDE_ARCHIVE_DOC_NAME
    {
        [Rva(0x1cf13e0)] get { throw new NoImpl(0x1cf13e0); }
    }
    public static string ACT13SIDE_ARCHIVE_NEWS_NAME
    {
        [Rva(0x1cf1520)] get { throw new NoImpl(0x1cf1520); }
    }
    public static string ACT13SIDE_ARCHIVE_AVG_NAME
    {
        [Rva(0x1cf1340)] get { throw new NoImpl(0x1cf1340); }
    }
    public static string ACT13SIDE_RANDOM_ORG
    {
        [Rva(0x1cf24c0)] get { throw new NoImpl(0x1cf24c0); }
    }
    public static string ACT13SIDE_RANDOM_MAT
    {
        [Rva(0x1cf2420)] get { throw new NoImpl(0x1cf2420); }
    }
    public static string ACT13SIDE_MAT_SELECTION
    {
        [Rva(0x1cf1e80)] get { throw new NoImpl(0x1cf1e80); }
    }
    public static string ACT13SIDE_FROM_TEXT
    {
        [Rva(0x1cf1ca0)] get { throw new NoImpl(0x1cf1ca0); }
    }
    public static string ACT13SIDE_ORG_ADD_TEXT
    {
        [Rva(0x1cf1fc0)] get { throw new NoImpl(0x1cf1fc0); }
    }
    public static string ACT13SIDE_ARCHIVE_PRESTIGE_LOCKED_TOAST
    {
        [Rva(0x1cf15c0)] get { throw new NoImpl(0x1cf15c0); }
    }
    public static string ACT13SIDE_ARCHIVE_STAGE_PLAYED_LOCKED_TOAST
    {
        [Rva(0x1cf1700)] get { throw new NoImpl(0x1cf1700); }
    }
    public static string ACT13SIDE_ARCHIVE_STAGE_PASSED_LOCKED_TOAST
    {
        [Rva(0x1cf1660)] get { throw new NoImpl(0x1cf1660); }
    }
    public static string ACT13SIDE_ARCHIVE_LOCKED_ORG
    {
        [Rva(0x1cf1480)] get { throw new NoImpl(0x1cf1480); }
    }
    public static string ACT13SIDE_FOG_ITEM_TOAST
    {
        [Rva(0x1cf1c00)] get { throw new NoImpl(0x1cf1c00); }
    }
    public static string ACT13SIDE_HIDDEN_AREA_STAGE_TEXT
    {
        [Rva(0x1cf1d40)] get { throw new NoImpl(0x1cf1d40); }
    }
    public static string ACT13SIDE_HIDDEN_AREA_UNLOCK_TIME
    {
        [Rva(0x1cf1de0)] get { throw new NoImpl(0x1cf1de0); }
    }
    public static string ACT13SIDE_DAILY_POOL_MISSION_DESC
    {
        [Rva(0x1cf1980)] get { throw new NoImpl(0x1cf1980); }
    }
    public static string ACT13SIDE_CANCEL_MISSION_DESC
    {
        [Rva(0x1cf1840)] get { throw new NoImpl(0x1cf1840); }
    }
    public static string ACT13SIDE_CANCEL_AGENDA_MAX
    {
        [Rva(0x1cf17a0)] get { throw new NoImpl(0x1cf17a0); }
    }
    public static string ACT13SIDE_DAILY_SEARCH_HINT
    {
        [Rva(0x1cf1b60)] get { throw new NoImpl(0x1cf1b60); }
    }
    public static string ACT13SIDE_DAILY_REPLACE_EMPTY_HINT
    {
        [Rva(0x1cf1ac0)] get { throw new NoImpl(0x1cf1ac0); }
    }
    public static string ACT13SIDE_DAILY_REPLACE_COMPLETED_HINT
    {
        [Rva(0x1cf1a20)] get { throw new NoImpl(0x1cf1a20); }
    }
    public static string ACT13SIDE_PRESTIGE_MAX
    {
        [Rva(0x1cf2100)] get { throw new NoImpl(0x1cf2100); }
    }
    public static string ACT13SIDE_PRESTIGE_UP_TOAST
    {
        [Rva(0x1cf2380)] get { throw new NoImpl(0x1cf2380); }
    }
    public static string ACT13SIDE_PRESTIGE_MAX_TOAST
    {
        [Rva(0x1cf2060)] get { throw new NoImpl(0x1cf2060); }
    }
    public static string ACT13SIDE_RANDOM_UP_TOAST
    {
        [Rva(0x1cf2560)] get { throw new NoImpl(0x1cf2560); }
    }
    public static string ACT13SIDE_ACCEPT_DAILY_MISSION_TOAST
    {
        [Rva(0x1cf1020)] get { throw new NoImpl(0x1cf1020); }
    }
    public static string ACT13SIDE_REPLACE_DAILY_MISSION_TOAST
    {
        [Rva(0x1cf2600)] get { throw new NoImpl(0x1cf2600); }
    }
    public static string ACT13SIDE_AGENDA_RECOVER
    {
        [Rva(0x1cf1200)] get { throw new NoImpl(0x1cf1200); }
    }
    public static string ACT13SIDE_AGENDA_NEAR_MAX
    {
        [Rva(0x1cf1160)] get { throw new NoImpl(0x1cf1160); }
    }
    public static string ACT13SIDE_AGENDA_MAX
    {
        [Rva(0x1cf10c0)] get { throw new NoImpl(0x1cf10c0); }
    }
    public static string ACT13SIDE_AGENDA_SUMMARY
    {
        [Rva(0x1cf12a0)] get { throw new NoImpl(0x1cf12a0); }
    }
    public static string CHARM_EDITOR_SAVE_SUC
    {
        [Rva(0x1d127c0)] get { throw new NoImpl(0x1d127c0); }
    }
    public static string CHARM_DROP_TIP
    {
        [Rva(0x1d12720)] get { throw new NoImpl(0x1d12720); }
    }
    public static string SQUAD_CHARM_CAN_NOT_EDIT
    {
        [Rva(0x1d4bc00)] get { throw new NoImpl(0x1d4bc00); }
    }
    public static string ACT20SIDE_ACT_CLOSED
    {
        [Rva(0x1cf62a0)] get { throw new NoImpl(0x1cf62a0); }
    }
    public static string ACT20SIDE_ENSURE_CHANGE_CAR
    {
        [Rva(0x1cf63e0)] get { throw new NoImpl(0x1cf63e0); }
    }
    public static string ACT20SIDE_ENSURE_CHANGE_EXHIBITION_CAR
    {
        [Rva(0x1cf6480)] get { throw new NoImpl(0x1cf6480); }
    }
    public static string ACT20SIDE_LOCK_SP_DETAIL
    {
        [Rva(0x1cf6700)] get { throw new NoImpl(0x1cf6700); }
    }
    public static string ACT20SIDE_SP_STAGE_UNLOCK
    {
        [Rva(0x1cf6980)] get { throw new NoImpl(0x1cf6980); }
    }
    public static string ACT20SIDE_TOAST_AUTO_BATTLE
    {
        [Rva(0x1cf6a20)] get { throw new NoImpl(0x1cf6a20); }
    }
    public static string ACT20SIDE_RECYCLE_CHECK
    {
        [Rva(0x1cf68e0)] get { throw new NoImpl(0x1cf68e0); }
    }
    public static string ACT20SIDE_ITEM_RANGE_TIP
    {
        [Rva(0x1cf6660)] get { throw new NoImpl(0x1cf6660); }
    }
    public static string ACT20SIDE_NO_ITEM_TO_CLAIM
    {
        [Rva(0x1cf67a0)] get { throw new NoImpl(0x1cf67a0); }
    }
    public static string ACT20SIDE_TOAST_UNLOCK_CART
    {
        [Rva(0x1cf6ac0)] get { throw new NoImpl(0x1cf6ac0); }
    }
    public static string ACT20SIDE_EXHIBT_FINISH
    {
        [Rva(0x1cf65c0)] get { throw new NoImpl(0x1cf65c0); }
    }
    public static string ACT20SIDE_EQUIP_FINISH
    {
        [Rva(0x1cf6520)] get { throw new NoImpl(0x1cf6520); }
    }
    public static string ACT20SIDE_NO_JUDE_TIMES
    {
        [Rva(0x1cf6840)] get { throw new NoImpl(0x1cf6840); }
    }
    public static string ACT20SIDE_COMPETITION_INVALID
    {
        [Rva(0x1cf6340)] get { throw new NoImpl(0x1cf6340); }
    }
    public static string SIRACUSA_MAP_AVG_BEFORE
    {
        [Rva(0x1d49b80)] get { throw new NoImpl(0x1d49b80); }
    }
    public static string SIRACUSA_MAP_AVG_MID
    {
        [Rva(0x1d49c20)] get { throw new NoImpl(0x1d49c20); }
    }
    public static string SIRACUSA_MAP_AVG_AFTER
    {
        [Rva(0x1d49ae0)] get { throw new NoImpl(0x1d49ae0); }
    }
    public static string SIRACUSA_BAG_EMPTY_TOAST
    {
        [Rva(0x1d49540)] get { throw new NoImpl(0x1d49540); }
    }
    public static string SIRACUSA_COMMON_CLOSE_TIP
    {
        [Rva(0x1d499a0)] get { throw new NoImpl(0x1d499a0); }
    }
    public static string SIRACUSA_TASK_RING_UNLOCK_HINT
    {
        [Rva(0x1d4a1c0)] get { throw new NoImpl(0x1d4a1c0); }
    }
    public static string SIRACUSA_BATTLE_TASK_COMPLETE_TOAST
    {
        [Rva(0x1d49680)] get { throw new NoImpl(0x1d49680); }
    }
    public static string SIRACUSA_BATTLE_TASK_CLOSED_TOAST
    {
        [Rva(0x1d495e0)] get { throw new NoImpl(0x1d495e0); }
    }
    public static string SIRACUSA_MAP_OPERA_UNKNOWN_CHAR
    {
        [Rva(0x1d49fe0)] get { throw new NoImpl(0x1d49fe0); }
    }
    public static string SIRACUSA_MAP_OPERA_COMMENT_BOTTOM
    {
        [Rva(0x1d49e00)] get { throw new NoImpl(0x1d49e00); }
    }
    public static string SIRACUSA_TASK_RING_BUBBLE_TEXT
    {
        [Rva(0x1d4a120)] get { throw new NoImpl(0x1d4a120); }
    }
    public static string SIRACUSA_MAP_OPERA_COMMENT_TOAST
    {
        [Rva(0x1d49ea0)] get { throw new NoImpl(0x1d49ea0); }
    }
    public static string SIRACUSA_MAP_CHAT_OBTAIN_ITEM_FORMAT
    {
        [Rva(0x1d49cc0)] get { throw new NoImpl(0x1d49cc0); }
    }
    public static string SIRACUSA_CHAR_CARD_UNLOCK_CAPTION_1
    {
        [Rva(0x1d49860)] get { throw new NoImpl(0x1d49860); }
    }
    public static string SIRACUSA_CHAR_CARD_UNLOCK_CAPTION_2
    {
        [Rva(0x1d49900)] get { throw new NoImpl(0x1d49900); }
    }
    public static string SIRACUSA_CHAR_CARD_COMPLETE_CAPTION_1
    {
        [Rva(0x1d49720)] get { throw new NoImpl(0x1d49720); }
    }
    public static string SIRACUSA_CHAR_CARD_COMPLETE_CAPTION_2
    {
        [Rva(0x1d497c0)] get { throw new NoImpl(0x1d497c0); }
    }
    public static string SIRACUSA_MAP_ENTRY_TRACKPOINT_NEW_TEXT
    {
        [Rva(0x1d49d60)] get { throw new NoImpl(0x1d49d60); }
    }
    public static string SIRACUSA_MAP_OPERA_ENTRY_TIMEOUT
    {
        [Rva(0x1d49f40)] get { throw new NoImpl(0x1d49f40); }
    }
    public static string SIRACUSA_MAP_AREA_LOCKED
    {
        [Rva(0x1d49a40)] get { throw new NoImpl(0x1d49a40); }
    }
    public static string SIRACUSA_OPERA_COMMENT_ALL_RELEASED_BOTTOM
    {
        [Rva(0x1d4a080)] get { throw new NoImpl(0x1d4a080); }
    }
    public static string DIALOG_JUDGE_NO_MORE_CHECK
    {
        [Rva(0x1d1ad80)] get { throw new NoImpl(0x1d1ad80); }
    }
    public static string TOAST_MAINLINE_UNLOCK_NEW_STAGE_FORMAT
    {
        [Rva(0x1d500c0)] get { throw new NoImpl(0x1d500c0); }
    }
    public static string TOAST_MAINLINE_UNLOCK_NEW_STAGE_ITEM_FORMAT
    {
        [Rva(0x1d50160)] get { throw new NoImpl(0x1d50160); }
    }
    public static string TOAST_MAINLINE_UNLOCK_NEW_STAGE_ITEM_SPLITTER
    {
        [Rva(0x1d50200)] get { throw new NoImpl(0x1d50200); }
    }
    public static string TOAST_STAGE_HARD_MODE_UNLOCKED
    {
        [Rva(0x1d50c00)] get { throw new NoImpl(0x1d50c00); }
    }
    public static string TOAST_STAGE_PREDEFINED_HARD_MODE_UNLOCKED
    {
        [Rva(0x1d50ca0)] get { throw new NoImpl(0x1d50ca0); }
    }
    public static string TOAST_GET_NEW_BACK_GROUND_TIP
    {
        [Rva(0x1d4fee0)] get { throw new NoImpl(0x1d4fee0); }
    }
    public static string TOAST_GET_NEW_BACK_GROUNDS_TIP
    {
        [Rva(0x1d4fe40)] get { throw new NoImpl(0x1d4fe40); }
    }
    public static string TOAST_GET_NEW_THEME_TIP
    {
        [Rva(0x1d50020)] get { throw new NoImpl(0x1d50020); }
    }
    public static string TOAST_GET_NEW_THEMES_TIP
    {
        [Rva(0x1d4ff80)] get { throw new NoImpl(0x1d4ff80); }
    }
    public static string HOME_BACKGROUND_UNLOCK_CONDITION_PRE
    {
        [Rva(0x1d267c0)] get { throw new NoImpl(0x1d267c0); }
    }
    public static string AVATAR_UNLOCK_CONDITION_PRE
    {
        [Rva(0x1d043a0)] get { throw new NoImpl(0x1d043a0); }
    }
    public static string HOME_BACKGROUND_BGM_NAME_TYPE
    {
        [Rva(0x1d26680)] get { throw new NoImpl(0x1d26680); }
    }
    public static string HOME_BACKGROUND_UNLOCK_CONDITION_TYPE
    {
        [Rva(0x1d26860)] get { throw new NoImpl(0x1d26860); }
    }
    public static string NAMECARD_SKIN_UNLOCK_CONDITION_PRE
    {
        [Rva(0x1d2d660)] get { throw new NoImpl(0x1d2d660); }
    }
    public static string NAMECARD_DISPLAY_BIRTHDAY
    {
        [Rva(0x1d2d480)] get { throw new NoImpl(0x1d2d480); }
    }
    public static string NAMECARD_DISPLAY_EMPLOY_DATE
    {
        [Rva(0x1d2d520)] get { throw new NoImpl(0x1d2d520); }
    }
    public static string NAMECARD_DETAIL_SHOW
    {
        [Rva(0x1d2d3e0)] get { throw new NoImpl(0x1d2d3e0); }
    }
    public static string NAMECARD_DETAIL_HIDE
    {
        [Rva(0x1d2d340)] get { throw new NoImpl(0x1d2d340); }
    }
    public static string NAMECARD_SKIN_TMPL_TIPS
    {
        [Rva(0x1d2d5c0)] get { throw new NoImpl(0x1d2d5c0); }
    }
    public static string NAMECARD_CHANGE_SKIN_TMPL_TOAST
    {
        [Rva(0x1d2d2a0)] get { throw new NoImpl(0x1d2d2a0); }
    }
    public static string CHOOSE_SECRETARY_SKIN_ENSURE
    {
        [Rva(0x1d148e0)] get { throw new NoImpl(0x1d148e0); }
    }
    public static string ACTIVITY_ENTRY_MEDAL_PROGRESS_FORMAT
    {
        [Rva(0x1cfa300)] get { throw new NoImpl(0x1cfa300); }
    }
    public static string ACTIVITY_ENTRY_MEDAL_PROGRESS_CAN_SET_COLOR_FORMAT
    {
        [Rva(0x1cfa260)] get { throw new NoImpl(0x1cfa260); }
    }
    public static string ACT24SIDE_EAT_MEAL_NOT_DIGESTED
    {
        [Rva(0x1cf6fc0)] get { throw new NoImpl(0x1cf6fc0); }
    }
    public static string ACT24SIDE_EAT_COUNTDOWN
    {
        [Rva(0x1cf6e80)] get { throw new NoImpl(0x1cf6e80); }
    }
    public static string ACT24SIDE_EAT_WELCOME_EATEN
    {
        [Rva(0x1cf71a0)] get { throw new NoImpl(0x1cf71a0); }
    }
    public static string ACT24SIDE_EAT_WELCOME_EATEN_LAST_DAY
    {
        [Rva(0x1cf7100)] get { throw new NoImpl(0x1cf7100); }
    }
    public static string ACT24SIDE_EAT_LACK_COST
    {
        [Rva(0x1cf6f20)] get { throw new NoImpl(0x1cf6f20); }
    }
    public static string ACT24SIDE_EAT_AP_FULL
    {
        [Rva(0x1cf6de0)] get { throw new NoImpl(0x1cf6de0); }
    }
    public static string ACT24SIDE_EAT_SUCCESS
    {
        [Rva(0x1cf7060)] get { throw new NoImpl(0x1cf7060); }
    }
    public static string ACT24SIDE_MISSION_NUM_OVER_ZERO
    {
        [Rva(0x1cf74c0)] get { throw new NoImpl(0x1cf74c0); }
    }
    public static string ACT24SIDE_MISSION_NUM_ZERO
    {
        [Rva(0x1cf7560)] get { throw new NoImpl(0x1cf7560); }
    }
    public static string ACT24SIDE_BATTLE_TRAP_ITEM_LOCK_TOAST
    {
        [Rva(0x1cf6b60)] get { throw new NoImpl(0x1cf6b60); }
    }
    public static string ACT24SIDE_BATTLE_TRAP_ITEM_TAKE_MAX_TOAST
    {
        [Rva(0x1cf6ca0)] get { throw new NoImpl(0x1cf6ca0); }
    }
    public static string ACT24SIDE_HARD_STAGE_NAME
    {
        [Rva(0x1cf7240)] get { throw new NoImpl(0x1cf7240); }
    }
    public static string ACT24SIDE_BATTLE_TRAP_ITEM_SQUAD_CAN_NOT_EDIT
    {
        [Rva(0x1cf6c00)] get { throw new NoImpl(0x1cf6c00); }
    }
    public static string ACT24SIDE_BATTLE_TRAP_ITEM_UNLOCK_TOAST
    {
        [Rva(0x1cf6d40)] get { throw new NoImpl(0x1cf6d40); }
    }
    public static string ACT24SIDE_MELDING_COUNT_UP_TO_MAX_TOAST
    {
        [Rva(0x1cf72e0)] get { throw new NoImpl(0x1cf72e0); }
    }
    public static string ACT24SIDE_MELDING_REWARD_NOT_ENOUGH_TOAST
    {
        [Rva(0x1cf7420)] get { throw new NoImpl(0x1cf7420); }
    }
    public static string ACT24SIDE_MELDING_ITEM_NOT_ENOUGH_TOAST
    {
        [Rva(0x1cf7380)] get { throw new NoImpl(0x1cf7380); }
    }
    public static string ACT1CHECK_TIMES
    {
        [Rva(0x1cf3460)] get { throw new NoImpl(0x1cf3460); }
    }
    public static string ACT1CHECK_PASS
    {
        [Rva(0x1cf33c0)] get { throw new NoImpl(0x1cf33c0); }
    }
    public static string ACT1CHECK_NOPASS
    {
        [Rva(0x1cf3320)] get { throw new NoImpl(0x1cf3320); }
    }
    public static string ACT25SIDE_FOG_ITEM_TOAST
    {
        [Rva(0x1cf7600)] get { throw new NoImpl(0x1cf7600); }
    }
    public static string ACT25SIDE_FOG_STAGE_LOCKED_TOAST
    {
        [Rva(0x1cf76a0)] get { throw new NoImpl(0x1cf76a0); }
    }
    public static string RHINE_HARVEST_ZERO_BOOST
    {
        [Rva(0x1d2fbe0)] get { throw new NoImpl(0x1d2fbe0); }
    }
    public static string RHINE_HARVEST_NORMAL
    {
        [Rva(0x1d2fb40)] get { throw new NoImpl(0x1d2fb40); }
    }
    public static string RHINE_HARVEST_END
    {
        [Rva(0x1d2faa0)] get { throw new NoImpl(0x1d2faa0); }
    }
    public static string RHINE_HARVEST_BOOST_RATIO
    {
        [Rva(0x1d2fa00)] get { throw new NoImpl(0x1d2fa00); }
    }
    public static string RHINE_RESEARCH_TOKEN_DETAIL_TITLE
    {
        [Rva(0x1d30360)] get { throw new NoImpl(0x1d30360); }
    }
    public static string RHINE_RESEARCH_HARVEST_RULE_TITLE
    {
        [Rva(0x1d2fe60)] get { throw new NoImpl(0x1d2fe60); }
    }
    public static string EXTEND_MONTHLY_SUB_TOAST_TEXT
    {
        [Rva(0x1d21d60)] get { throw new NoImpl(0x1d21d60); }
    }
    public static string OPEN_SERVER_ITEM_COUNT_FORMAT
    {
        [Rva(0x1d2e240)] get { throw new NoImpl(0x1d2e240); }
    }
    public static string FIFTH_ANNIV_EXPLORE_LOCK_ZONE_TEXT
    {
        [Rva(0x1d228a0)] get { throw new NoImpl(0x1d228a0); }
    }
    public static string FIFTH_ANNIV_EXPLORE_LOCK_TEXT
    {
        [Rva(0x1d22800)] get { throw new NoImpl(0x1d22800); }
    }
    public static string FIFTH_ANNIV_EXPLORE_UNLOCK
    {
        [Rva(0x1d22b20)] get { throw new NoImpl(0x1d22b20); }
    }
    public static string FIFTH_ANNIV_EXPLORE_STAGE_UNLOCK
    {
        [Rva(0x1d22a80)] get { throw new NoImpl(0x1d22a80); }
    }
    public static string FIFTH_ANNIV_TARGET_INFO_NO_REQUIRE
    {
        [Rva(0x1d22ee0)] get { throw new NoImpl(0x1d22ee0); }
    }
    public static string FIFTH_ANNIV_TARGET_INFO_COMPLETE_REQUIRE
    {
        [Rva(0x1d22e40)] get { throw new NoImpl(0x1d22e40); }
    }
    public static string FIFTH_ANNIV_EXPLORE_LOG_SUCCESS_TITLE
    {
        [Rva(0x1d229e0)] get { throw new NoImpl(0x1d229e0); }
    }
    public static string FIFTH_ANNIV_EXPLORE_LOG_FAIL_TITLE
    {
        [Rva(0x1d22940)] get { throw new NoImpl(0x1d22940); }
    }
    public static string FIFTH_ANNIV_TARGET_INFO_UNCOMPLETE_REQUIRE
    {
        [Rva(0x1d22f80)] get { throw new NoImpl(0x1d22f80); }
    }
    public static string FIFTH_ANNIV_PASS_NORMAL_TARGET_SUBTITLE
    {
        [Rva(0x1d22d00)] get { throw new NoImpl(0x1d22d00); }
    }
    public static string FIFTH_ANNIV_FAIL_ENDING_TITLE
    {
        [Rva(0x1d22bc0)] get { throw new NoImpl(0x1d22bc0); }
    }
    public static string FIFTH_ANNIV_PASS_ENDING_TITLE
    {
        [Rva(0x1d22c60)] get { throw new NoImpl(0x1d22c60); }
    }
    public static string FIFTH_ANNIV_EVENT_INFO_DESC
    {
        [Rva(0x1d22760)] get { throw new NoImpl(0x1d22760); }
    }
    public static string FIFTH_ANNIV_TARGET_CAPTION
    {
        [Rva(0x1d22da0)] get { throw new NoImpl(0x1d22da0); }
    }
    public static string FIFTH_ANNIV_CHECKPOINT_RESTART_HINT
    {
        [Rva(0x1d226c0)] get { throw new NoImpl(0x1d226c0); }
    }
    public static string FIFTH_ANNIV_TARGET_SELECT_HINT
    {
        [Rva(0x1d230c0)] get { throw new NoImpl(0x1d230c0); }
    }
    public static string FIFTH_ANNIV_TARGET_NOT_SELECT_HINT
    {
        [Rva(0x1d23020)] get { throw new NoImpl(0x1d23020); }
    }
    public static string FIFTH_ANNIV_CHECKPOINT_CONTINUE_HINT
    {
        [Rva(0x1d22620)] get { throw new NoImpl(0x1d22620); }
    }
    public static string FIFTH_ANNIV_VALUE_GE_FORMAT
    {
        [Rva(0x1d23160)] get { throw new NoImpl(0x1d23160); }
    }
    public static string ACT27SIDE_GROCERY_UNLOCK_DESC_FORMAT
    {
        [Rva(0x1cf7740)] get { throw new NoImpl(0x1cf7740); }
    }
    public static string ACT27SIDE_GROCERY_UNLOCK_TOAST_DESC_FORMAT
    {
        [Rva(0x1cf7920)] get { throw new NoImpl(0x1cf7920); }
    }
    public static string ACT27SIDE_GROCERY_UNLOCK_SALE_TOAST
    {
        [Rva(0x1cf7880)] get { throw new NoImpl(0x1cf7880); }
    }
    public static string ACT27SIDE_GROCERY_UNLOCK_LAUNCH_TOAST
    {
        [Rva(0x1cf77e0)] get { throw new NoImpl(0x1cf77e0); }
    }
    public static string GROCERY_HOME_START_SALE_TIP
    {
        [Rva(0x1d253c0)] get { throw new NoImpl(0x1d253c0); }
    }
    public static string GROCERY_HOME_GOOD_GROUP_NAME_FORMAT
    {
        [Rva(0x1d25280)] get { throw new NoImpl(0x1d25280); }
    }
    public static string GROCERY_HOME_SALE_START_REMAIN_DESC_FORMAT
    {
        [Rva(0x1d25320)] get { throw new NoImpl(0x1d25320); }
    }
    public static string GROCERY_ORDER_CUSTOMER_COUNT
    {
        [Rva(0x1d256e0)] get { throw new NoImpl(0x1d256e0); }
    }
    public static string GROCERY_SELL_CUSTOMER_PASS
    {
        [Rva(0x1d25820)] get { throw new NoImpl(0x1d25820); }
    }
    public static string GROCERY_SELL_CUSTOMER_FUTURE
    {
        [Rva(0x1d25780)] get { throw new NoImpl(0x1d25780); }
    }
    public static string GROCERY_SELL_INQUIRE_DESC
    {
        [Rva(0x1d258c0)] get { throw new NoImpl(0x1d258c0); }
    }
    public static string GROCERY_SELL_NORMAL_DESC
    {
        [Rva(0x1d25960)] get { throw new NoImpl(0x1d25960); }
    }
    public static string GROCERY_SELL_PERMANENT_DESC
    {
        [Rva(0x1d25a00)] get { throw new NoImpl(0x1d25a00); }
    }
    public static string GROCERY_CUR_DAY_NO_REMAIN_INQUIRE_TIME
    {
        [Rva(0x1d251e0)] get { throw new NoImpl(0x1d251e0); }
    }
    public static string GROCERY_INQUIRE_CONFIRM_ORDER_INFO
    {
        [Rva(0x1d25460)] get { throw new NoImpl(0x1d25460); }
    }
    public static string GROCERY_INQUIRE_CONFIRM_ORDER_TIPS
    {
        [Rva(0x1d25500)] get { throw new NoImpl(0x1d25500); }
    }
    public static string GROCERY_INQUIRE_CONFIRM_SELL_INFO
    {
        [Rva(0x1d255a0)] get { throw new NoImpl(0x1d255a0); }
    }
    public static string GROCERY_INQUIRE_CONFIRM_SELL_TIPS
    {
        [Rva(0x1d25640)] get { throw new NoImpl(0x1d25640); }
    }
    public static string TUNING_HOME_REMAIN_TIME_DESC
    {
        [Rva(0x1d51880)] get { throw new NoImpl(0x1d51880); }
    }
    public static string TUNING_CHAT_ASK_FORMAT
    {
        [Rva(0x1d51600)] get { throw new NoImpl(0x1d51600); }
    }
    public static string TUNING_CHAT_ANSWER_FORMAT
    {
        [Rva(0x1d51560)] get { throw new NoImpl(0x1d51560); }
    }
    public static string TUNING_ARCHIVE_LOCK_TOAST
    {
        [Rva(0x1d51420)] get { throw new NoImpl(0x1d51420); }
    }
    public static string TUNING_ENTRY_UNLOCK_TOAST
    {
        [Rva(0x1d51740)] get { throw new NoImpl(0x1d51740); }
    }
    public static string TUNING_HANDBOOK_GROUPLOCK_TOAST
    {
        [Rva(0x1d517e0)] get { throw new NoImpl(0x1d517e0); }
    }
    public static string TUNING_CHAT_GAIN_INVEST_COUNT
    {
        [Rva(0x1d516a0)] get { throw new NoImpl(0x1d516a0); }
    }
    public static string TUNING_BAG_LOCK
    {
        [Rva(0x1d514c0)] get { throw new NoImpl(0x1d514c0); }
    }
    public static string TUNING_TIME_END
    {
        [Rva(0x1d51920)] get { throw new NoImpl(0x1d51920); }
    }
    public static string CHARACTER_SHOW_ATTR_VALUE_ADD
    {
        [Rva(0x1d11dc0)] get { throw new NoImpl(0x1d11dc0); }
    }
    public static string CHARACTER_SHOW_EQUIP_TALENT_UNLOCK_HINT
    {
        [Rva(0x1d11e60)] get { throw new NoImpl(0x1d11e60); }
    }
    public static string CHARACTER_SHOW_FULL_CULTI_INFO_HINT
    {
        [Rva(0x1d11f00)] get { throw new NoImpl(0x1d11f00); }
    }
    public static string CHARACTER_SHOW_ROGUELIKE_INFO_HINT
    {
        [Rva(0x1d11fa0)] get { throw new NoImpl(0x1d11fa0); }
    }
    public static string DEFAULT_TEAM_FULL
    {
        [Rva(0x1d19160)] get { throw new NoImpl(0x1d19160); }
    }
    public static string ACT42D0_BATTLE_FINISH_TIME
    {
        [Rva(0x1cf8140)] get { throw new NoImpl(0x1cf8140); }
    }
    public static string ACT42D0_MISSION_COMPLETED_TEXT
    {
        [Rva(0x1cf85a0)] get { throw new NoImpl(0x1cf85a0); }
    }
    public static string ACT42D0_TIPS_SELECT_STAGE
    {
        [Rva(0x1cf8780)] get { throw new NoImpl(0x1cf8780); }
    }
    public static string ACT42D0_REWARD_HINT_FORMAT
    {
        [Rva(0x1cf86e0)] get { throw new NoImpl(0x1cf86e0); }
    }
    public static string ACT42D0_REWARD_DESC
    {
        [Rva(0x1cf8640)] get { throw new NoImpl(0x1cf8640); }
    }
    public static string ACT42D0_EFFECT_NO_ENERGY_TOAST
    {
        [Rva(0x1cf8280)] get { throw new NoImpl(0x1cf8280); }
    }
    public static string ACT42D0_BATTLE_FINISH_REWARD_CAPTION
    {
        [Rva(0x1cf80a0)] get { throw new NoImpl(0x1cf80a0); }
    }
    public static string ACT42D0_AREA_UNLOCK_FORMAT
    {
        [Rva(0x1cf8000)] get { throw new NoImpl(0x1cf8000); }
    }
    public static string ACT42D0_CHALLENGE_STAGE_OPEN_TIME
    {
        [Rva(0x1cf81e0)] get { throw new NoImpl(0x1cf81e0); }
    }
    public static string ACT42D0_MILESTONE_ITEM_DESC
    {
        [Rva(0x1cf8320)] get { throw new NoImpl(0x1cf8320); }
    }
    public static string ACT42D0_MILESTONE_SKIN_NEED_DESC
    {
        [Rva(0x1cf8500)] get { throw new NoImpl(0x1cf8500); }
    }
    public static string ACT42D0_MILESTONE_PROGRESS
    {
        [Rva(0x1cf8460)] get { throw new NoImpl(0x1cf8460); }
    }
    public static string ACT42D0_AREA_LOCKED_TOAST_TEXT
    {
        [Rva(0x1cf7f60)] get { throw new NoImpl(0x1cf7f60); }
    }
    public static string ACT42D0_MILESTONE_PROGRESS_ALL_FINISHED
    {
        [Rva(0x1cf83c0)] get { throw new NoImpl(0x1cf83c0); }
    }
    public static string CARVING_MAIN_CHALLENGE_INFO_TITLE
    {
        [Rva(0x1d10e20)] get { throw new NoImpl(0x1d10e20); }
    }
    public static string CARVING_MAIN_CHALLENGE_INFO_ROUND_ITEM_TITLE
    {
        [Rva(0x1d10d80)] get { throw new NoImpl(0x1d10d80); }
    }
    public static string CARVING_MAIN_SHOP_TITLE
    {
        [Rva(0x1d11280)] get { throw new NoImpl(0x1d11280); }
    }
    public static string CARVING_MAIN_SHOP_SLOT_CNT_TXT
    {
        [Rva(0x1d111e0)] get { throw new NoImpl(0x1d111e0); }
    }
    public static string CARVING_HOME_TIME_LOCKED_FORMAT
    {
        [Rva(0x1d10ba0)] get { throw new NoImpl(0x1d10ba0); }
    }
    public static string CARVING_MAIN_ENTER_UNLIMITED_DESC
    {
        [Rva(0x1d11000)] get { throw new NoImpl(0x1d11000); }
    }
    public static string CARVING_MAIN_ENTER_UNLIMITED_CONFIRM
    {
        [Rva(0x1d10f60)] get { throw new NoImpl(0x1d10f60); }
    }
    public static string CARVING_MAIN_ENTER_UNLIMITED_CANCEL
    {
        [Rva(0x1d10ec0)] get { throw new NoImpl(0x1d10ec0); }
    }
    public static string CARVING_HOME_SETTLE_JUDGE_DESC
    {
        [Rva(0x1d10b00)] get { throw new NoImpl(0x1d10b00); }
    }
    public static string CARVING_HOME_SETTLE_JUDGE_CONFIRM_BTN
    {
        [Rva(0x1d10a60)] get { throw new NoImpl(0x1d10a60); }
    }
    public static string CARVING_HOME_SETTLE_JUDGE_CANCEL_BTN
    {
        [Rva(0x1d109c0)] get { throw new NoImpl(0x1d109c0); }
    }
    public static string CARVING_MAIN_BOARD_HAND_AREA_TIP
    {
        [Rva(0x1d10ce0)] get { throw new NoImpl(0x1d10ce0); }
    }
    public static string CARVING_MAIN_BOARD_HAND_AREA_HOVERING_TIP
    {
        [Rva(0x1d10c40)] get { throw new NoImpl(0x1d10c40); }
    }
    public static string CARVING_ENTRY_UNLOCK_CONDITION_DESC
    {
        [Rva(0x1d10880)] get { throw new NoImpl(0x1d10880); }
    }
    public static string CARVING_ENTRY_TIMEOUT_DESC
    {
        [Rva(0x1d107e0)] get { throw new NoImpl(0x1d107e0); }
    }
    public static string CARVING_ENTRY_UNLOCK_CONDITION_TOAST_DESC
    {
        [Rva(0x1d10920)] get { throw new NoImpl(0x1d10920); }
    }
    public static string CARVING_MAIN_PAGE_TOP_BACK_BTN_CLOSE_PAGE
    {
        [Rva(0x1d110a0)] get { throw new NoImpl(0x1d110a0); }
    }
    public static string CARVING_MAIN_PAGE_TOP_BACK_BTN_INFO_STATE
    {
        [Rva(0x1d11140)] get { throw new NoImpl(0x1d11140); }
    }
    public static string ACT1ARCADE_SCORE_FORMAT
    {
        [Rva(0x1cf31e0)] get { throw new NoImpl(0x1cf31e0); }
    }
    public static string ACT1ARCADE_SCORE_INFO_FORMAT
    {
        [Rva(0x1cf3280)] get { throw new NoImpl(0x1cf3280); }
    }
    public static string ACT1ARCADE_REWARD_FORMAT
    {
        [Rva(0x1cf3140)] get { throw new NoImpl(0x1cf3140); }
    }
    public static string ACT1ARCADE_BATTLE_SCORE_TITLE
    {
        [Rva(0x1cf2e20)] get { throw new NoImpl(0x1cf2e20); }
    }
    public static string ACT1ARCADE_BATTLE_SCORE_TITLE_MAX
    {
        [Rva(0x1cf2d80)] get { throw new NoImpl(0x1cf2d80); }
    }
    public static string ACT1ARCADE_BATTLE_SKIP_INFO
    {
        [Rva(0x1cf3000)] get { throw new NoImpl(0x1cf3000); }
    }
    public static string ACT1ARCADE_BATTLE_SKIP_TITLE
    {
        [Rva(0x1cf30a0)] get { throw new NoImpl(0x1cf30a0); }
    }
    public static string ACT1ARCADE_BATTLE_GIVE_UP
    {
        [Rva(0x1cf2ce0)] get { throw new NoImpl(0x1cf2ce0); }
    }
    public static string ACT1ARCADE_BATTLE_SELECT_CARD_GIVE_UP_CONFIRM
    {
        [Rva(0x1cf2f60)] get { throw new NoImpl(0x1cf2f60); }
    }
    public static string ACT1ARCADE_BATTLE_SELECT_CARD_GIVE_UP_CANCEL
    {
        [Rva(0x1cf2ec0)] get { throw new NoImpl(0x1cf2ec0); }
    }
    public static string ACT1ARCADE_BADGE_UNLOCK_DESC_FORMAT
    {
        [Rva(0x1cf2c40)] get { throw new NoImpl(0x1cf2c40); }
    }
    public static string DEEP_SEA_MISSION_DESC
    {
        [Rva(0x1d18da0)] get { throw new NoImpl(0x1d18da0); }
    }
    public static string DEEP_SEA_STAGE_LOCKED_TOAST
    {
        [Rva(0x1d190c0)] get { throw new NoImpl(0x1d190c0); }
    }
    public static string ACT_ARCHIVE_ACTIVITY_ENTRY_LOCKED
    {
        [Rva(0x1cfd8c0)] get { throw new NoImpl(0x1cfd8c0); }
    }
    public static string ACT_ARCHIVE_ITEM_LOCKED
    {
        [Rva(0x1cfd960)] get { throw new NoImpl(0x1cfd960); }
    }
    public static string ACT_ARCHIVE_NEWS_READ_COUNT_BOUND2
    {
        [Rva(0x1cfdaa0)] get { throw new NoImpl(0x1cfdaa0); }
    }
    public static string ACT_ARCHIVE_NEWS_READ_COUNT_BOUND1
    {
        [Rva(0x1cfda00)] get { throw new NoImpl(0x1cfda00); }
    }
    public static string ACT_ARCHIVE_NEWS_READ_COUNT
    {
        [Rva(0x1cfdb40)] get { throw new NoImpl(0x1cfdb40); }
    }
    public static string CHARACTER_SORT_TYPE_FAVOR
    {
        [Rva(0x1d12360)] get { throw new NoImpl(0x1d12360); }
    }
    public static string CHARACTER_SORT_TYPE_GAIN_TIME
    {
        [Rva(0x1d12400)] get { throw new NoImpl(0x1d12400); }
    }
    public static string CHARACTER_SORT_TYPE_HP
    {
        [Rva(0x1d12540)] get { throw new NoImpl(0x1d12540); }
    }
    public static string CHARACTER_SORT_TYPE_ATK
    {
        [Rva(0x1d120e0)] get { throw new NoImpl(0x1d120e0); }
    }
    public static string CHARACTER_SORT_TYPE_DEF
    {
        [Rva(0x1d122c0)] get { throw new NoImpl(0x1d122c0); }
    }
    public static string CHARACTER_SORT_TYPE_RES
    {
        [Rva(0x1d12680)] get { throw new NoImpl(0x1d12680); }
    }
    public static string CHARACTER_SORT_TYPE_RESPAWN
    {
        [Rva(0x1d125e0)] get { throw new NoImpl(0x1d125e0); }
    }
    public static string CHARACTER_SORT_TYPE_COST
    {
        [Rva(0x1d12220)] get { throw new NoImpl(0x1d12220); }
    }
    public static string CHARACTER_SORT_TYPE_BLOCKNUM
    {
        [Rva(0x1d12180)] get { throw new NoImpl(0x1d12180); }
    }
    public static string CHARACTER_SORT_TYPE_ATKSPEED
    {
        [Rva(0x1d12040)] get { throw new NoImpl(0x1d12040); }
    }
    public static string CHARACTER_SORT_TYPE_HANDBOOKSTAGE
    {
        [Rva(0x1d124a0)] get { throw new NoImpl(0x1d124a0); }
    }
    public static string CHARACTER_HANDBOOKSTAGE_NONE
    {
        [Rva(0x1d116e0)] get { throw new NoImpl(0x1d116e0); }
    }
    public static string CHARACTER_HANDBOOKSTAGE_LOCKED
    {
        [Rva(0x1d11640)] get { throw new NoImpl(0x1d11640); }
    }
    public static string CHARACTER_HANDBOOKSTAGE_UNLOCK
    {
        [Rva(0x1d11820)] get { throw new NoImpl(0x1d11820); }
    }
    public static string CHARACTER_HANDBOOKSTAGE_PASS
    {
        [Rva(0x1d11780)] get { throw new NoImpl(0x1d11780); }
    }
    public static string CHARACTER_PROFESSION_WARRIOR
    {
        [Rva(0x1d11d20)] get { throw new NoImpl(0x1d11d20); }
    }
    public static string CHARACTER_PROFESSION_PIONEER
    {
        [Rva(0x1d11a00)] get { throw new NoImpl(0x1d11a00); }
    }
    public static string CHARACTER_PROFESSION_TANK
    {
        [Rva(0x1d11c80)] get { throw new NoImpl(0x1d11c80); }
    }
    public static string CHARACTER_PROFESSION_CASTER
    {
        [Rva(0x1d118c0)] get { throw new NoImpl(0x1d118c0); }
    }
    public static string CHARACTER_PROFESSION_MEDIC
    {
        [Rva(0x1d11960)] get { throw new NoImpl(0x1d11960); }
    }
    public static string CHARACTER_PROFESSION_SNIPER
    {
        [Rva(0x1d11aa0)] get { throw new NoImpl(0x1d11aa0); }
    }
    public static string CHARACTER_PROFESSION_SUPPORT
    {
        [Rva(0x1d11be0)] get { throw new NoImpl(0x1d11be0); }
    }
    public static string CHARACTER_PROFESSION_SPECIAL
    {
        [Rva(0x1d11b40)] get { throw new NoImpl(0x1d11b40); }
    }
    public static string RETURN_ONCE_REWARDS_TITLE
    {
        [Rva(0x1d2f460)] get { throw new NoImpl(0x1d2f460); }
    }
    public static string RETURN_CREDITS_REWARDS_TITLE
    {
        [Rva(0x1d2f3c0)] get { throw new NoImpl(0x1d2f3c0); }
    }
    public static string RETURN_REFRESH_INFO
    {
        [Rva(0x1d2f500)] get { throw new NoImpl(0x1d2f500); }
    }
    public static string DEEP_SEA_RP_TECH_STATE_EXIT_CONFIRM
    {
        [Rva(0x1d18f80)] get { throw new NoImpl(0x1d18f80); }
    }
    public static string DEEP_SEA_RP_TECH_UNLOCK
    {
        [Rva(0x1d19020)] get { throw new NoImpl(0x1d19020); }
    }
    public static string DEEP_SEA_RP_TECH_NODE_NEW_GET
    {
        [Rva(0x1d18e40)] get { throw new NoImpl(0x1d18e40); }
    }
    public static string DEEP_SEA_RP_TECH_SQUAD_CANT_EDIT
    {
        [Rva(0x1d18ee0)] get { throw new NoImpl(0x1d18ee0); }
    }
    public static string DYN_ENTRANCE_SETTING_DESC_NORMAL
    {
        [Rva(0x1d1baa0)] get { throw new NoImpl(0x1d1baa0); }
    }
    public static string DYN_ENTRANCE_SETTING_DESC_DISABLED
    {
        [Rva(0x1d1ba00)] get { throw new NoImpl(0x1d1ba00); }
    }
    public static string DYN_ENTRANCE_LOGIN_SETTING_DESC_NORMAL
    {
        [Rva(0x1d1b960)] get { throw new NoImpl(0x1d1b960); }
    }
    public static string DYN_ENTRANCE_LOGIN_SETTING_DESC_DISABLED
    {
        [Rva(0x1d1b8c0)] get { throw new NoImpl(0x1d1b8c0); }
    }
    public static string DYN_ENTRANCE_INVALID_NO_RES
    {
        [Rva(0x1d1b820)] get { throw new NoImpl(0x1d1b820); }
    }
    public static string DYN_ENTRANCE_DISABLED_BY_PARENT
    {
        [Rva(0x1d1b780)] get { throw new NoImpl(0x1d1b780); }
    }
    public static string CLIMB_TOWER_UNLOCK_TOAST
    {
        [Rva(0x1d16460)] get { throw new NoImpl(0x1d16460); }
    }
    public static string CLIMB_TOWER_REMAIN_TIME_FORMAT
    {
        [Rva(0x1d15b00)] get { throw new NoImpl(0x1d15b00); }
    }
    public static string CLIMB_TOWER_ENTRY_PROGRESS_FORMAT
    {
        [Rva(0x1d14d40)] get { throw new NoImpl(0x1d14d40); }
    }
    public static string CLIMB_TOWER_TODO_PANEL_CURRENT_ITEM_NAME_FORMAT
    {
        [Rva(0x1d16320)] get { throw new NoImpl(0x1d16320); }
    }
    public static string CLIMB_TOWER_REWARD_ITEM_NAME_FORMAT
    {
        [Rva(0x1d15ba0)] get { throw new NoImpl(0x1d15ba0); }
    }
    public static string CLIMB_TOWER_COMMON_NAME
    {
        [Rva(0x1d14ca0)] get { throw new NoImpl(0x1d14ca0); }
    }
    public static string CLIMB_TOWER_HARD_MODE_LOCKED_TIPS_TOAST
    {
        [Rva(0x1d15060)] get { throw new NoImpl(0x1d15060); }
    }
    public static string CLIMB_TOWER_HARD_MODE_UNLOCK_TIPS_TOAST
    {
        [Rva(0x1d15100)] get { throw new NoImpl(0x1d15100); }
    }
    public static string CLIMB_TOWER_WEEKLY_REWARD_TITLE_TEXT
    {
        [Rva(0x1d16500)] get { throw new NoImpl(0x1d16500); }
    }
    public static string CLIMB_TOWER_LAYER_TASK_INCOMPLETED
    {
        [Rva(0x1d15740)] get { throw new NoImpl(0x1d15740); }
    }
    public static string CLIMB_TOWER_LAYER_TASK_ALREADY_RECEIVED
    {
        [Rva(0x1d156a0)] get { throw new NoImpl(0x1d156a0); }
    }
    public static string CLIMB_TOWER_OFFER_DESC
    {
        [Rva(0x1d157e0)] get { throw new NoImpl(0x1d157e0); }
    }
    public static string CLIMB_TOWER_SQUAD_FULL_TOAST
    {
        [Rva(0x1d15f60)] get { throw new NoImpl(0x1d15f60); }
    }
    public static string CLIMB_TOWER_ASSIST_MAX_TOAST
    {
        [Rva(0x1d14980)] get { throw new NoImpl(0x1d14980); }
    }
    public static string CLIMB_TOWER_INIT_SQUAD_HINT
    {
        [Rva(0x1d152e0)] get { throw new NoImpl(0x1d152e0); }
    }
    public static string CLIMB_TOWER_BUFF_NAME
    {
        [Rva(0x1d14ac0)] get { throw new NoImpl(0x1d14ac0); }
    }
    public static string CLIMB_TOWER_BUFF_LOCK_TOAST
    {
        [Rva(0x1d14a20)] get { throw new NoImpl(0x1d14a20); }
    }
    public static string CLIMB_TOWER_SQUAD_ASSIST_TIP
    {
        [Rva(0x1d15ec0)] get { throw new NoImpl(0x1d15ec0); }
    }
    public static string CLIMB_TOWER_PREFERRED_PLAN_NAME
    {
        [Rva(0x1d15920)] get { throw new NoImpl(0x1d15920); }
    }
    public static string CLIMB_TOWER_FREE_PLAN_NAME
    {
        [Rva(0x1d14fc0)] get { throw new NoImpl(0x1d14fc0); }
    }
    public static string CLIMB_TOWER_PREFERRED_PLAN_DES
    {
        [Rva(0x1d15880)] get { throw new NoImpl(0x1d15880); }
    }
    public static string CLIMB_TOWER_EXPANSION_POS_DES
    {
        [Rva(0x1d14e80)] get { throw new NoImpl(0x1d14e80); }
    }
    public static string CLIMB_TOWER_RECRUIT_SUB_GOD_DES_1
    {
        [Rva(0x1d159c0)] get { throw new NoImpl(0x1d159c0); }
    }
    public static string CLIMB_TOWER_RECRUIT_SUB_GOD_DES_2
    {
        [Rva(0x1d15a60)] get { throw new NoImpl(0x1d15a60); }
    }
    public static string CLIMB_TOWER_FREE_PLAN_DES
    {
        [Rva(0x1d14f20)] get { throw new NoImpl(0x1d14f20); }
    }
    public static string CLIMB_TOWER_TRAIN_INCOMPLETE_TOAST
    {
        [Rva(0x1d163c0)] get { throw new NoImpl(0x1d163c0); }
    }
    public static string CLIMB_TOWER_IN_BATTLE
    {
        [Rva(0x1d15420)] get { throw new NoImpl(0x1d15420); }
    }
    public static string CLIMB_TOWER_INIT_SQUAD_NOT_FULL_TOAST
    {
        [Rva(0x1d15380)] get { throw new NoImpl(0x1d15380); }
    }
    public static string CLIMB_TOWER_EQUIP_LOCK_TOAST
    {
        [Rva(0x1d14de0)] get { throw new NoImpl(0x1d14de0); }
    }
    public static string CLIMB_TOWER_LAYER_CHALLENGE_START
    {
        [Rva(0x1d15560)] get { throw new NoImpl(0x1d15560); }
    }
    public static string CLIMB_TOWER_LAYER_CHALLENGE_AGAIN
    {
        [Rva(0x1d154c0)] get { throw new NoImpl(0x1d154c0); }
    }
    public static string CLIMB_TOWER_LAYER_COUNTDOWN
    {
        [Rva(0x1d15600)] get { throw new NoImpl(0x1d15600); }
    }
    public static string CLIMB_TOWER_SETTLE_DESC
    {
        [Rva(0x1d15e20)] get { throw new NoImpl(0x1d15e20); }
    }
    public static string CLIMB_TOWER_INIT_SETTLE_DESC
    {
        [Rva(0x1d15240)] get { throw new NoImpl(0x1d15240); }
    }
    public static string CLIMB_TOWER_INIT_GOD_CARD_UNSELECT_TOAST
    {
        [Rva(0x1d151a0)] get { throw new NoImpl(0x1d151a0); }
    }
    public static string CLIMB_TOWER_SETTLE_DESC_TRAINING
    {
        [Rva(0x1d15d80)] get { throw new NoImpl(0x1d15d80); }
    }
    public static string CLIMB_TOWER_SETTLE_BUTTON_DESC
    {
        [Rva(0x1d15ce0)] get { throw new NoImpl(0x1d15ce0); }
    }
    public static string CLIMB_TOWER_SETTLE_BUTTON_DESC_TRAINING
    {
        [Rva(0x1d15c40)] get { throw new NoImpl(0x1d15c40); }
    }
    public static string CLIMB_TOWER_CANT_START_TOAST
    {
        [Rva(0x1d14b60)] get { throw new NoImpl(0x1d14b60); }
    }
    public static string CLIMB_TOWER_SWEEP_UNLOCK_TIPS_TOAST
    {
        [Rva(0x1d16280)] get { throw new NoImpl(0x1d16280); }
    }
    public static string CLIMB_TOWER_CANT_SWEEP_TOAST
    {
        [Rva(0x1d14c00)] get { throw new NoImpl(0x1d14c00); }
    }
    public static string CLIMB_TOWER_SWEEP_COST_NOT_ENOUGH_TOAST
    {
        [Rva(0x1d16140)] get { throw new NoImpl(0x1d16140); }
    }
    public static string CLIMB_TOWER_SWEEP_CONFIRM_DESC
    {
        [Rva(0x1d160a0)] get { throw new NoImpl(0x1d160a0); }
    }
    public static string CLIMB_TOWER_SWEEP_REWARD_EMPTY_TOAST
    {
        [Rva(0x1d161e0)] get { throw new NoImpl(0x1d161e0); }
    }
    public static string CLIMB_TOWER_SQUAD_USE_RECORD_DESC
    {
        [Rva(0x1d16000)] get { throw new NoImpl(0x1d16000); }
    }
    public static string LEGION_BATTLE_SELECT_BEYOND_OUT_PENDING
    {
        [Rva(0x1d28a20)] get { throw new NoImpl(0x1d28a20); }
    }
    public static string LEGION_BATTLE_SELECT_BEYOND_OUT_USED
    {
        [Rva(0x1d28ac0)] get { throw new NoImpl(0x1d28ac0); }
    }
    public static string LEGION_BATTLE_SELECT_TIPS_CHAR
    {
        [Rva(0x1d28f20)] get { throw new NoImpl(0x1d28f20); }
    }
    public static string LEGION_BATTLE_SELECT_TIPS_CHAR_NO
    {
        [Rva(0x1d28e80)] get { throw new NoImpl(0x1d28e80); }
    }
    public static string LEGION_BATTLE_SELECT_TIPS_TRAP
    {
        [Rva(0x1d29100)] get { throw new NoImpl(0x1d29100); }
    }
    public static string LEGION_BATTLE_SELECT_TIPS_TRAP_NO
    {
        [Rva(0x1d29060)] get { throw new NoImpl(0x1d29060); }
    }
    public static string LEGION_BATTLE_SELECT_TIPS_ALL
    {
        [Rva(0x1d28de0)] get { throw new NoImpl(0x1d28de0); }
    }
    public static string LEGION_BATTLE_SELECT_TIPS_ALL_NO
    {
        [Rva(0x1d28d40)] get { throw new NoImpl(0x1d28d40); }
    }
    public static string LEGION_BATTLE_SELECT_TIPS_NEED
    {
        [Rva(0x1d28fc0)] get { throw new NoImpl(0x1d28fc0); }
    }
    public static string LEGION_BATTLE_SELECT_TIPS_UNNEED
    {
        [Rva(0x1d291a0)] get { throw new NoImpl(0x1d291a0); }
    }
    public static string LEGION_BATTLE_SELECT_TIPS_USE_DIRECT
    {
        [Rva(0x1d29240)] get { throw new NoImpl(0x1d29240); }
    }
    public static string LEGION_BATTLE_SELECT_CARD_GIVE_UP_TIPS
    {
        [Rva(0x1d28ca0)] get { throw new NoImpl(0x1d28ca0); }
    }
    public static string LEGION_BATTLE_SELECT_CARD_GIVE_UP_CONFIRM
    {
        [Rva(0x1d28c00)] get { throw new NoImpl(0x1d28c00); }
    }
    public static string LEGION_BATTLE_SELECT_CARD_GIVE_UP_CANCEL
    {
        [Rva(0x1d28b60)] get { throw new NoImpl(0x1d28b60); }
    }
    public static string LEGION_BATTLE_TOAST_BLAST_CARD
    {
        [Rva(0x1d292e0)] get { throw new NoImpl(0x1d292e0); }
    }
    public static string LEGION_BATTLE_TOAST_BLAST_TRAP_TRIGGER
    {
        [Rva(0x1d29380)] get { throw new NoImpl(0x1d29380); }
    }
    public static string BOSS_RUSH_BATTLE_SUCCESS_CAPTION
    {
        [Rva(0x1d055c0)] get { throw new NoImpl(0x1d055c0); }
    }
    public static string BOSS_RUSH_BATTLE_FAILED_CAPTION
    {
        [Rva(0x1d05520)] get { throw new NoImpl(0x1d05520); }
    }
    public static string BOSS_RUSH_STAGE_UNLOCK_TIP
    {
        [Rva(0x1d05de0)] get { throw new NoImpl(0x1d05de0); }
    }
    public static string BOSS_RUSH_NORMAL_STAGE_NAME
    {
        [Rva(0x1d05840)] get { throw new NoImpl(0x1d05840); }
    }
    public static string BOSS_RUSH_TEAM_STAGE_NAME
    {
        [Rva(0x1d05f20)] get { throw new NoImpl(0x1d05f20); }
    }
    public static string BOSS_RUSH_EX_STAGE_NAME
    {
        [Rva(0x1d057a0)] get { throw new NoImpl(0x1d057a0); }
    }
    public static string BOSS_RUSH_SP_STAGE_NAME
    {
        [Rva(0x1d05d40)] get { throw new NoImpl(0x1d05d40); }
    }
    public static string BOSS_RUSH_SUCCESS_WAVE_DES
    {
        [Rva(0x1d05e80)] get { throw new NoImpl(0x1d05e80); }
    }
    public static string BOSS_RUSH_RELIC_CAN_USE_TOAST
    {
        [Rva(0x1d05c00)] get { throw new NoImpl(0x1d05c00); }
    }
    public static string BOSS_RUSH_RELICS_CAN_USE_TOAST
    {
        [Rva(0x1d058e0)] get { throw new NoImpl(0x1d058e0); }
    }
    public static string BOSS_RUSH_ENTRY_RELIC_NEW_TIP
    {
        [Rva(0x1d05700)] get { throw new NoImpl(0x1d05700); }
    }
    public static string BOSS_RUSH_ENTRY_RELIC_CAN_UPGRADE_TIP
    {
        [Rva(0x1d05660)] get { throw new NoImpl(0x1d05660); }
    }
    public static string BOSS_RUSH_RELICS_UPGRADE_SUCCESS_TOAST
    {
        [Rva(0x1d05b60)] get { throw new NoImpl(0x1d05b60); }
    }
    public static string BOSS_RUSH_RELICS_UPGRADE_FAIL_TOAST
    {
        [Rva(0x1d05980)] get { throw new NoImpl(0x1d05980); }
    }
    public static string BOSS_RUSH_RELICS_UPGRADE_NEED_TIP
    {
        [Rva(0x1d05ac0)] get { throw new NoImpl(0x1d05ac0); }
    }
    public static string BOSS_RUSH_RELICS_UPGRADE_LACK_TIP
    {
        [Rva(0x1d05a20)] get { throw new NoImpl(0x1d05a20); }
    }
    public static string BOSS_RUSH_RELIC_LOCK_DES
    {
        [Rva(0x1d05ca0)] get { throw new NoImpl(0x1d05ca0); }
    }
    public static string HOME_COMMON_CHECK_IN_TITLE
    {
        [Rva(0x1d26900)] get { throw new NoImpl(0x1d26900); }
    }
    public static string HOME_DAILY_BONUS_CHECK_IN_TITLE
    {
        [Rva(0x1d269a0)] get { throw new NoImpl(0x1d269a0); }
    }
    public static string RHINE_RESEARCH_PROGRESS_FORMAT
    {
        [Rva(0x1d30220)] get { throw new NoImpl(0x1d30220); }
    }
    public static string RHINE_RESEARCH_CONFIRM_DESC_UP
    {
        [Rva(0x1d2fd20)] get { throw new NoImpl(0x1d2fd20); }
    }
    public static string RHINE_RESEARCH_CONFIRM_DESC_DOWN
    {
        [Rva(0x1d2fc80)] get { throw new NoImpl(0x1d2fc80); }
    }
    public static string RHINE_RESEARCH_NOT_OPEN_DESC_UP
    {
        [Rva(0x1d30040)] get { throw new NoImpl(0x1d30040); }
    }
    public static string RHINE_RESEARCH_NOT_OPEN_DESC_DOWN
    {
        [Rva(0x1d2ffa0)] get { throw new NoImpl(0x1d2ffa0); }
    }
    public static string RHINE_RESEARCH_NO_COUNT_DESC_UP
    {
        [Rva(0x1d30180)] get { throw new NoImpl(0x1d30180); }
    }
    public static string RHINE_RESEARCH_NO_COUNT_DESC_DOWN
    {
        [Rva(0x1d300e0)] get { throw new NoImpl(0x1d300e0); }
    }
    public static string RHINE_RESEARCH_LOCK_AREA_TOAST
    {
        [Rva(0x1d2ff00)] get { throw new NoImpl(0x1d2ff00); }
    }
    public static string RHINE_BATTLE_PERFORMANCE_LOCK_NAME
    {
        [Rva(0x1d2f8c0)] get { throw new NoImpl(0x1d2f8c0); }
    }
    public static string RHINE_BATTLE_PERFORMANCE_LOCK_DESC
    {
        [Rva(0x1d2f820)] get { throw new NoImpl(0x1d2f820); }
    }
    public static string RHINE_RESEARCH_EXCHANGE_ADD
    {
        [Rva(0x1d2fdc0)] get { throw new NoImpl(0x1d2fdc0); }
    }
    public static string RHINE_BATTLE_PERFORMANCE_TOAST_AUTO_BATTLE
    {
        [Rva(0x1d2f960)] get { throw new NoImpl(0x1d2f960); }
    }
    public static string RHINE_AREA_UNLOCK_TOAST
    {
        [Rva(0x1d2f780)] get { throw new NoImpl(0x1d2f780); }
    }
    public static string RHINE_AREA_UNLOCK_RECEIVE_ITEM_TOAST
    {
        [Rva(0x1d2f6e0)] get { throw new NoImpl(0x1d2f6e0); }
    }
    public static string RHINE_ARCH_ENTRY_LOCK_ITEM_NAME
    {
        [Rva(0x1d2f640)] get { throw new NoImpl(0x1d2f640); }
    }
    public static string RHINE_ARCH_ENTRY_ENTER_ARCH_PAGE_LOCK_TOAST
    {
        [Rva(0x1d2f5a0)] get { throw new NoImpl(0x1d2f5a0); }
    }
    public static string RHINE_RESEARCH_STAGE_LOCK
    {
        [Rva(0x1d302c0)] get { throw new NoImpl(0x1d302c0); }
    }
    public static string ACT1VAUTOCHESS_MAIN_QUIT_GAME_JUDGE_DESC
    {
        [Rva(0x1cf49a0)] get { throw new NoImpl(0x1cf49a0); }
    }
    public static string ACT1VAUTOCHESS_MAIN_QUIT_GAME_JUDGE_POSITIVE
    {
        [Rva(0x1cf4ae0)] get { throw new NoImpl(0x1cf4ae0); }
    }
    public static string ACT1VAUTOCHESS_MAIN_QUIT_GAME_JUDGE_NEGATIVE
    {
        [Rva(0x1cf4a40)] get { throw new NoImpl(0x1cf4a40); }
    }
    public static string ACT1VAUTOCHESS_START_GAME_BAND_EMPTY
    {
        [Rva(0x1cf4fe0)] get { throw new NoImpl(0x1cf4fe0); }
    }
    public static string ACT1VAUTOCHESS_START_GAME_BAND_SELECTED
    {
        [Rva(0x1cf5080)] get { throw new NoImpl(0x1cf5080); }
    }
    public static string ACT1VAUTOCHESS_SETTLE_GAME_PLAYER_IDENTITY_FORMAT
    {
        [Rva(0x1cf4c20)] get { throw new NoImpl(0x1cf4c20); }
    }
    public static string ACT1VAUTOCHESS_SETTLE_GAME_ENGAGING_COUNT_FORMAT
    {
        [Rva(0x1cf4b80)] get { throw new NoImpl(0x1cf4b80); }
    }
    public static string ACT1VAUTOCHESS_SETTLE_GAME_REWARD_GAIN_FORMAT
    {
        [Rva(0x1cf4d60)] get { throw new NoImpl(0x1cf4d60); }
    }
    public static string ACT1VAUTOCHESS_SETTLE_GAME_REWARD_COUNT_FORMAT
    {
        [Rva(0x1cf4cc0)] get { throw new NoImpl(0x1cf4cc0); }
    }
    public static string ACT1VAUTOCHESS_BATTLE_CAMP_FEATURE_COUNTER_FORMAT
    {
        [Rva(0x1cf3e60)] get { throw new NoImpl(0x1cf3e60); }
    }
    public static string ACT1VAUTOCHESS_DIY_CHAR_CHESS_ITEM_COUNT_FORMAT
    {
        [Rva(0x1cf4860)] get { throw new NoImpl(0x1cf4860); }
    }
    public static string ACT1VAUTOCHESS_CHESS_POOL_CHANGED_DESC_MORE_THAN_THREE
    {
        [Rva(0x1cf4360)] get { throw new NoImpl(0x1cf4360); }
    }
    public static string ACT1VAUTOCHESS_CHESS_POOL_CHANGED_SEPARATOR
    {
        [Rva(0x1cf44a0)] get { throw new NoImpl(0x1cf44a0); }
    }
    public static string ACT1VAUTOCHESS_CHESS_POOL_CHANGED_DESC
    {
        [Rva(0x1cf4400)] get { throw new NoImpl(0x1cf4400); }
    }
    public static string ACT1VAUTOCHESS_CHESS_POOL_CHANGED_CONFIRM
    {
        [Rva(0x1cf42c0)] get { throw new NoImpl(0x1cf42c0); }
    }
    public static string ACT1VAUTOCHESS_CHESS_POOL_MENU_LEVEL_ITEM_NAME
    {
        [Rva(0x1cf4540)] get { throw new NoImpl(0x1cf4540); }
    }
    public static string ACT1VAUTOCHESS_SHOP_LIST_TOP_ASSIST_INFO_COUNT_FORMAT
    {
        [Rva(0x1cf4ea0)] get { throw new NoImpl(0x1cf4ea0); }
    }
    public static string ACT1VAUTOCHESS_SHOP_LIST_TOP_ASSIST_ALL_NOT_TOPIC_INFO_COUNT_FORMAT
    {
        [Rva(0x1cf4e00)] get { throw new NoImpl(0x1cf4e00); }
    }
    public static string ACT1VAUTOCHESS_CHESS_SHOP_CANT_ASSIST_TIPS
    {
        [Rva(0x1cf4680)] get { throw new NoImpl(0x1cf4680); }
    }
    public static string ACT1VAUTOCHESS_CHESS_SHOP_CANT_ASSIST_MAX_TOAST
    {
        [Rva(0x1cf45e0)] get { throw new NoImpl(0x1cf45e0); }
    }
    public static string ACT1VAUTOCHESS_CHESS_SHOP_QUICK_ASSIST_LIST_VIEW_TIPS
    {
        [Rva(0x1cf47c0)] get { throw new NoImpl(0x1cf47c0); }
    }
    public static string ACT1VAUTOCHESS_CHESS_SHOP_ENTRY_LOCK_HINT
    {
        [Rva(0x1cf4720)] get { throw new NoImpl(0x1cf4720); }
    }
    public static string ACT1VAUTOCHESS_CHAR_SELECT_DETAIL_LEVEL
    {
        [Rva(0x1cf3fa0)] get { throw new NoImpl(0x1cf3fa0); }
    }
    public static string ACT1VAUTOCHESS_CHAR_SELECT_DETAIL_CHESS_LEVEL
    {
        [Rva(0x1cf3f00)] get { throw new NoImpl(0x1cf3f00); }
    }
    public static string ACT1VAUTOCHESS_CHAR_SELECT_DETAIL_SKILL_UNLOCK
    {
        [Rva(0x1cf4040)] get { throw new NoImpl(0x1cf4040); }
    }
    public static string ACT1VAUTOCHESS_FRIEND_ASSIST_TIPS
    {
        [Rva(0x1cf4900)] get { throw new NoImpl(0x1cf4900); }
    }
    public static string ACT1VAUTOCHESS_CHESS_BATTLE_QUIT_DESC
    {
        [Rva(0x1cf4220)] get { throw new NoImpl(0x1cf4220); }
    }
    public static string ACT1VAUTOCHESS_CHESS_BATTLE_QUIT_CONFIRM_DESC
    {
        [Rva(0x1cf4180)] get { throw new NoImpl(0x1cf4180); }
    }
    public static string ACT1VAUTOCHESS_CHESS_BATTLE_QUIT_CANCEL_DESC
    {
        [Rva(0x1cf40e0)] get { throw new NoImpl(0x1cf40e0); }
    }
    public static string ACT1VAUTOCHESS_SPECIAL_ENEMY_NOTICE
    {
        [Rva(0x1cf4f40)] get { throw new NoImpl(0x1cf4f40); }
    }
    public static string ACTMULTIV3_MANUAL_DOCTOR_NAME_FORMAT
    {
        [Rva(0x1cfbc00)] get { throw new NoImpl(0x1cfbc00); }
    }
    public static string ACTMULTIV3_MANUAL_TITLE_FORMAT
    {
        [Rva(0x1cfbca0)] get { throw new NoImpl(0x1cfbca0); }
    }
    public static string ACTMULTIV3_MISSION_UNCOMPLETE_PROGRESS_FORMAT
    {
        [Rva(0x1cfc1a0)] get { throw new NoImpl(0x1cfc1a0); }
    }
    public static string ACTMULTIV3_MISSION_COMPLETED_PROGRESS_FORMAT
    {
        [Rva(0x1cfc060)] get { throw new NoImpl(0x1cfc060); }
    }
    public static string ACTMULTIV3_MISSION_REWARD_COUNT_FORMAT
    {
        [Rva(0x1cfc100)] get { throw new NoImpl(0x1cfc100); }
    }
    public static string ACTMULTIV3_ALBUM_ORDER_NUMBER_FORMAT
    {
        [Rva(0x1cfada0)] get { throw new NoImpl(0x1cfada0); }
    }
    public static string ACTMULTIV3_ALBUM_TIME_FORMAT
    {
        [Rva(0x1cfae40)] get { throw new NoImpl(0x1cfae40); }
    }
    public static string ACTMULTIV3_COLLECT_STAR_HINT
    {
        [Rva(0x1cfb660)] get { throw new NoImpl(0x1cfb660); }
    }
    public static string ACTMULTIV3_COLLECT_STAR_PROGRESS
    {
        [Rva(0x1cfb700)] get { throw new NoImpl(0x1cfb700); }
    }
    public static string ACTMULTIV3_MATCH_UNSELECT_STAR_FORMAT
    {
        [Rva(0x1cfbde0)] get { throw new NoImpl(0x1cfbde0); }
    }
    public static string ACTMULTIV3_MATCH_SELECT_STAR_FORMAT
    {
        [Rva(0x1cfbd40)] get { throw new NoImpl(0x1cfbd40); }
    }
    public static string ACTMULTIV3_STAGE_UNLOCK_TIME_STR
    {
        [Rva(0x1cfd780)] get { throw new NoImpl(0x1cfd780); }
    }
    public static string ACTMULTIV3_MODE_UNLOCK_TIME_STR
    {
        [Rva(0x1cfc240)] get { throw new NoImpl(0x1cfc240); }
    }
    public static string ACTMULTIV3_MATCH_WAIT_SEC_STR
    {
        [Rva(0x1cfbe80)] get { throw new NoImpl(0x1cfbe80); }
    }
    public static string ACTMULTIV3_STAGE_CHOOSE_RANDOM_STAGE_NAME
    {
        [Rva(0x1cfd1e0)] get { throw new NoImpl(0x1cfd1e0); }
    }
    public static string ACTMULTIV3_ENTRY_REMAIN_TIME
    {
        [Rva(0x1cfbac0)] get { throw new NoImpl(0x1cfbac0); }
    }
    public static string ACTMULTIV3_ENTRY_BANNED_UNTIL_TIME
    {
        [Rva(0x1cfb8e0)] get { throw new NoImpl(0x1cfb8e0); }
    }
    public static string ACTMULTIV3_ENTRY_TUTORIAL_INCOMPLETED_TOAST
    {
        [Rva(0x1cfbb60)] get { throw new NoImpl(0x1cfbb60); }
    }
    public static string ACTMULTIV3_MILESTONE_MAX_DESC
    {
        [Rva(0x1cfbf20)] get { throw new NoImpl(0x1cfbf20); }
    }
    public static string ACTMULTIV3_STAGE_RECORD_SCORE_EMPTY_PLACE_HOLDER
    {
        [Rva(0x1cfd6e0)] get { throw new NoImpl(0x1cfd6e0); }
    }
    public static string ACTMULTIV3_STAGE_CHOOSE_WATING_GUEST_JOIN
    {
        [Rva(0x1cfd280)] get { throw new NoImpl(0x1cfd280); }
    }
    public static string ACTMULTIV3_STAGE_CHOOSE_WATING_GUEST_READY
    {
        [Rva(0x1cfd320)] get { throw new NoImpl(0x1cfd320); }
    }
    public static string ACTMULTIV3_STAGE_CHOOSE_GUEST_IS_READY
    {
        [Rva(0x1cfd000)] get { throw new NoImpl(0x1cfd000); }
    }
    public static string ACTMULTIV3_STAGE_CHOOSE_WATING_HOST_CHOOSE
    {
        [Rva(0x1cfd3c0)] get { throw new NoImpl(0x1cfd3c0); }
    }
    public static string ACTMULTIV3_STAGE_CHOOSE_WATING_SELF_READY
    {
        [Rva(0x1cfd500)] get { throw new NoImpl(0x1cfd500); }
    }
    public static string ACTMULTIV3_STAGE_CHOOSE_WATING_HOST_START
    {
        [Rva(0x1cfd460)] get { throw new NoImpl(0x1cfd460); }
    }
    public static string ACTMULTIV3_STAGE_CHOOSE_GUEST_OFFLINE_DESC
    {
        [Rva(0x1cfd140)] get { throw new NoImpl(0x1cfd140); }
    }
    public static string ACTMULTIV3_STAGE_CHOOSE_GUEST_OFFLINE_CONFIRM
    {
        [Rva(0x1cfd0a0)] get { throw new NoImpl(0x1cfd0a0); }
    }
    public static string ACTMULTIV3_STAGE_LIST_ITEM_OPEN_TIME_REMAIN
    {
        [Rva(0x1cfd5a0)] get { throw new NoImpl(0x1cfd5a0); }
    }
    public static string ACTMULTIV3_STAGE_LIST_RANDOM_LOCKED
    {
        [Rva(0x1cfd640)] get { throw new NoImpl(0x1cfd640); }
    }
    public static string ACTMULTIV3_ROOM_KICK_PARTNER_DESC
    {
        [Rva(0x1cfcd80)] get { throw new NoImpl(0x1cfcd80); }
    }
    public static string ACTMULTIV3_ROOM_KICK_PARTNER_CONFIRM
    {
        [Rva(0x1cfcce0)] get { throw new NoImpl(0x1cfcce0); }
    }
    public static string ACTMULTIV3_CONFIRM_DIALOG_CANCEL
    {
        [Rva(0x1cfb7a0)] get { throw new NoImpl(0x1cfb7a0); }
    }
    public static string ACTMULTIV3_CONFIRM_DIALOG_CONFIRM_ONLY
    {
        [Rva(0x1cfb840)] get { throw new NoImpl(0x1cfb840); }
    }
    public static string ACTMULTIV3_TRAINING_MODE_REMAIN_BY_TIME_DESC
    {
        [Rva(0x1cfd820)] get { throw new NoImpl(0x1cfd820); }
    }
    public static string ACTMULTIV3_ENTRY_MATCH_BTN_SQUAD_NOT_ENOUGH
    {
        [Rva(0x1cfba20)] get { throw new NoImpl(0x1cfba20); }
    }
    public static string ACTMULTIV3_ENTRY_MATCH_BTN_SQUAD_NOT_ENOUGH_CONFIRM
    {
        [Rva(0x1cfb980)] get { throw new NoImpl(0x1cfb980); }
    }
    public static string ACTMULTIV3_ROOM_EXIT_BTN_CONFIRM_SC
    {
        [Rva(0x1cfc4c0)] get { throw new NoImpl(0x1cfc4c0); }
    }
    public static string ACTMULTIV3_ROOM_EXIT_BTN_CONFIRM_SC_MASTER
    {
        [Rva(0x1cfc420)] get { throw new NoImpl(0x1cfc420); }
    }
    public static string ACTMULTIV3_ROOM_EXIT_BTN_CONFIRM_PICK
    {
        [Rva(0x1cfc380)] get { throw new NoImpl(0x1cfc380); }
    }
    public static string ACTMULTIV3_ROOM_EXIT_SC_TIPS
    {
        [Rva(0x1cfc740)] get { throw new NoImpl(0x1cfc740); }
    }
    public static string ACTMULTIV3_ROOM_EXIT_SC_TIPS_MASTER
    {
        [Rva(0x1cfc6a0)] get { throw new NoImpl(0x1cfc6a0); }
    }
    public static string ACTMULTIV3_ROOM_EXIT_PICK_TIPS_TM
    {
        [Rva(0x1cfc600)] get { throw new NoImpl(0x1cfc600); }
    }
    public static string ACTMULTIV3_ROOM_EXIT_PICK_TIPS_MATCH
    {
        [Rva(0x1cfc560)] get { throw new NoImpl(0x1cfc560); }
    }
    public static string ACTMULTIV3_ROOM_CHAR_PICK_SKIP_CONFIRM
    {
        [Rva(0x1cfc2e0)] get { throw new NoImpl(0x1cfc2e0); }
    }
    public static string ACTMULTIV3_SQUAD_MIN_CNT_TIPS
    {
        [Rva(0x1cfcf60)] get { throw new NoImpl(0x1cfcf60); }
    }
    public static string ACTMULTIV3_ROOM_JOINFAILED_COMMON
    {
        [Rva(0x1cfc7e0)] get { throw new NoImpl(0x1cfc7e0); }
    }
    public static string ACTMULTIV3_ROOM_JOINFAILED_TM_SC
    {
        [Rva(0x1cfc9c0)] get { throw new NoImpl(0x1cfc9c0); }
    }
    public static string ACTMULTIV3_ROOM_JOINFAILED_TM_PICK
    {
        [Rva(0x1cfc920)] get { throw new NoImpl(0x1cfc920); }
    }
    public static string ACTMULTIV3_ROOM_JOINFAILED_MATCH_PICK
    {
        [Rva(0x1cfc880)] get { throw new NoImpl(0x1cfc880); }
    }
    public static string ACTMULTIV3_ROOM_KICK_DISBAND_TM_SC
    {
        [Rva(0x1cfcba0)] get { throw new NoImpl(0x1cfcba0); }
    }
    public static string ACTMULTIV3_ROOM_KICK_DISBAND_TM_PICK
    {
        [Rva(0x1cfcb00)] get { throw new NoImpl(0x1cfcb00); }
    }
    public static string ACTMULTIV3_ROOM_KICK_DISBAND_MATCH_PICK
    {
        [Rva(0x1cfca60)] get { throw new NoImpl(0x1cfca60); }
    }
    public static string ACTMULTIV3_ROOM_KICK_DISLIKE
    {
        [Rva(0x1cfcc40)] get { throw new NoImpl(0x1cfcc40); }
    }
    public static string ACTMULTIV3_ROOM_KICK_TIMEOUT
    {
        [Rva(0x1cfce20)] get { throw new NoImpl(0x1cfce20); }
    }
    public static string ACTMULTIV3_ROOM_SQUAD_BACK_TIP
    {
        [Rva(0x1cfcec0)] get { throw new NoImpl(0x1cfcec0); }
    }
    public static string ACTMULTIV3_MILESTONE_UNLOCK
    {
        [Rva(0x1cfbfc0)] get { throw new NoImpl(0x1cfbfc0); }
    }
    public static string ACTMULTIV3_BATTLE_ABNORNAL_EXIT
    {
        [Rva(0x1cfaee0)] get { throw new NoImpl(0x1cfaee0); }
    }
    public static string ACTMULTIV3_BATTLE_OFFLINE_SHOW
    {
        [Rva(0x1cfb200)] get { throw new NoImpl(0x1cfb200); }
    }
    public static string ACTMULTIV3_BATTLE_OFFLINE_CONNECT_SHOW
    {
        [Rva(0x1cfb160)] get { throw new NoImpl(0x1cfb160); }
    }
    public static string ACTMULTIV3_BATTLE_TIME_OUT_SHOW
    {
        [Rva(0x1cfb5c0)] get { throw new NoImpl(0x1cfb5c0); }
    }
    public static string ACTMULTIV3_BATTLE_TIME_OUT_INFO
    {
        [Rva(0x1cfb520)] get { throw new NoImpl(0x1cfb520); }
    }
    public static string ACTMULTIV3_BATTLE_EXIT_SHOW
    {
        [Rva(0x1cfb020)] get { throw new NoImpl(0x1cfb020); }
    }
    public static string ACTMULTIV3_BATTLE_PAUSE_SHOW
    {
        [Rva(0x1cfb480)] get { throw new NoImpl(0x1cfb480); }
    }
    public static string ACTMULTIV3_BATTLE_PAUSE_REFUSE_SHOW
    {
        [Rva(0x1cfb340)] get { throw new NoImpl(0x1cfb340); }
    }
    public static string ACTMULTIV3_BATTLE_PAUSE_IGNORE_SHOW
    {
        [Rva(0x1cfb2a0)] get { throw new NoImpl(0x1cfb2a0); }
    }
    public static string ACTMULTIV3_BATTLE_PAUSE_REQUEST_SHOW
    {
        [Rva(0x1cfb3e0)] get { throw new NoImpl(0x1cfb3e0); }
    }
    public static string ACTMULTIV3_BATTLE_MATE_DIE_INFO
    {
        [Rva(0x1cfb0c0)] get { throw new NoImpl(0x1cfb0c0); }
    }
    public static string ACTMULTIV3_BATTLE_DEFENCE_LAST_WAVE
    {
        [Rva(0x1cfaf80)] get { throw new NoImpl(0x1cfaf80); }
    }
    public static string ATTMULTIV3_BATTLE_TASK_TOWER_A
    {
        [Rva(0x1d03ae0)] get { throw new NoImpl(0x1d03ae0); }
    }
    public static string ATTMULTIV3_BATTLE_TASK_TOWER_B
    {
        [Rva(0x1d03b80)] get { throw new NoImpl(0x1d03b80); }
    }
    public static string TEMPLATE_MISSION_CLAIM_ALL_COMMON_TIPS
    {
        [Rva(0x1d4ecc0)] get { throw new NoImpl(0x1d4ecc0); }
    }
    public static string TEMPLATE_MISSION_SKIN_REWARD_NAME_FORMAT
    {
        [Rva(0x1d4ed60)] get { throw new NoImpl(0x1d4ed60); }
    }
    public static string CHAR_ROTATION_SELECT_CHAR_NUM_SAFE_FORMAT
    {
        [Rva(0x1d13f80)] get { throw new NoImpl(0x1d13f80); }
    }
    public static string CHAR_ROTATION_SELECT_SKIN_NUM_SAFE_FORMAT
    {
        [Rva(0x1d140c0)] get { throw new NoImpl(0x1d140c0); }
    }
    public static string CHAR_ROTATION_SELECT_SKIN_NUM_DANGER_FORMAT
    {
        [Rva(0x1d14020)] get { throw new NoImpl(0x1d14020); }
    }
    public static string CHAR_ROTATION_CHAR_EXCEED_TOAST
    {
        [Rva(0x1d13a80)] get { throw new NoImpl(0x1d13a80); }
    }
    public static string CHAR_ROTATION_PRESET_RENAME_EMPTY_TOAST
    {
        [Rva(0x1d13da0)] get { throw new NoImpl(0x1d13da0); }
    }
    public static string CHAR_ROTATION_PRESET_RENAME_DEFAULT_PLACEHOLDER
    {
        [Rva(0x1d13d00)] get { throw new NoImpl(0x1d13d00); }
    }
    public static string CHAR_ROTATION_PRESET_SET_CURRENT_SUCCESS_TOAST
    {
        [Rva(0x1d13e40)] get { throw new NoImpl(0x1d13e40); }
    }
    public static string CHAR_ROTATION_PRESET_DELETE_JUDGE_DIALOG
    {
        [Rva(0x1d13c60)] get { throw new NoImpl(0x1d13c60); }
    }
    public static string CHAR_ROTATION_TOTAL_SELECT_CHAR_NUM_FORMAT
    {
        [Rva(0x1d14200)] get { throw new NoImpl(0x1d14200); }
    }
    public static string CHAR_ROTATION_NOT_SELECT_CHAR_TOAST
    {
        [Rva(0x1d13b20)] get { throw new NoImpl(0x1d13b20); }
    }
    public static string CHAR_ROTATION_NOT_SELECT_SKIN_TOAST
    {
        [Rva(0x1d13bc0)] get { throw new NoImpl(0x1d13bc0); }
    }
    public static string CHAR_ROTATION_SKIN_EXCEED_TOAST
    {
        [Rva(0x1d14160)] get { throw new NoImpl(0x1d14160); }
    }
    public static string CHAR_ROTATION_PRESET_SET_SECRETARY_SUCCESS_TOAST
    {
        [Rva(0x1d13ee0)] get { throw new NoImpl(0x1d13ee0); }
    }
    public static string ACT_COLLECTION_CANT_JUMP_TO_ROGUELIKE_TOAST
    {
        [Rva(0x1cfdd20)] get { throw new NoImpl(0x1cfdd20); }
    }
    public static string ACT_COLLECTION_BIG_BONUS_POINT_DESC
    {
        [Rva(0x1cfdc80)] get { throw new NoImpl(0x1cfdc80); }
    }
    public static string ACT_COLLECTION_TIME_DESC
    {
        [Rva(0x1cfde60)] get { throw new NoImpl(0x1cfde60); }
    }
    public static string ACT_COLLECTION_DAILY_TASK_ITEM_TIME_OPEN_DESC
    {
        [Rva(0x1cfddc0)] get { throw new NoImpl(0x1cfddc0); }
    }
    public static string UNIEQUIP_ARCHIVE_ENTRY_COLLECTION_INFO_TOTAL
    {
        [Rva(0x1d51b00)] get { throw new NoImpl(0x1d51b00); }
    }
    public static string UNIEQUIP_ARCHIVE_ENTRY_COLLECTION_INFO_STAGE_3
    {
        [Rva(0x1d51a60)] get { throw new NoImpl(0x1d51a60); }
    }
    public static string UNIEQUIP_ARCHIVE_ENTRY_COLLECTION_INFO_CHAR
    {
        [Rva(0x1d519c0)] get { throw new NoImpl(0x1d519c0); }
    }
    public static string UNIEQUIP_ARCHIVE_MODULE_TYPE_FILTER_ALL_BRIEF
    {
        [Rva(0x1d51c40)] get { throw new NoImpl(0x1d51c40); }
    }
    public static string UNIEQUIP_ARCHIVE_MODULE_ITEM_TMPL_CLICK_TOAST
    {
        [Rva(0x1d51ba0)] get { throw new NoImpl(0x1d51ba0); }
    }
    public static string LONG_TERM_CHECK_IN_LEVEL_PROGRESS_FORMAT
    {
        [Rva(0x1d29a60)] get { throw new NoImpl(0x1d29a60); }
    }
    public static string LONG_TERM_CHECK_IN_DAY_PROGRESS_FORMAT
    {
        [Rva(0x1d299c0)] get { throw new NoImpl(0x1d299c0); }
    }
    public static string LONG_TERM_CHECK_IN_COMPLETE_PROGRESS_FORMAT
    {
        [Rva(0x1d29920)] get { throw new NoImpl(0x1d29920); }
    }
    public static string LONG_TERM_CHECK_IN_UNCOMPLETE_PROGRESS_FORMAT
    {
        [Rva(0x1d29b00)] get { throw new NoImpl(0x1d29b00); }
    }
    public static string APRIL_FOOL_FUN_6_STAGE_HAS_NO_PASS_TIME_FORMAT
    {
        [Rva(0x1d03180)] get { throw new NoImpl(0x1d03180); }
    }
    public static string APRIL_FOOL_FUN_6_BATTLE_FINISH_ARCHIEVEMENT_TOTAL_FORMAT
    {
        [Rva(0x1d030e0)] get { throw new NoImpl(0x1d030e0); }
    }
    public static string APRIL_FOOL_FUN_6_ZONE_MAP_ARCHIEVEMENT_TOTAL_FORMAT
    {
        [Rva(0x1d032c0)] get { throw new NoImpl(0x1d032c0); }
    }
    public static string APRIL_FOOL_FUN_6_ZONE_MAP_PREVIEW_CHAR_ITEM_CLICK_TOAST
    {
        [Rva(0x1d03360)] get { throw new NoImpl(0x1d03360); }
    }
    public static string APRIL_FOOL_FUN_6_STAGE_LOCKED
    {
        [Rva(0x1d03220)] get { throw new NoImpl(0x1d03220); }
    }
    public static string ENEMY_DUEL_DAILY_PROGRESS
    {
        [Rva(0x1d1c400)] get { throw new NoImpl(0x1d1c400); }
    }
    public static string ENEMY_DUEL_ENTER_ROOM_EMPTY_TOAST
    {
        [Rva(0x1d1c4a0)] get { throw new NoImpl(0x1d1c4a0); }
    }
    public static string ENEMY_DUEL_ENTRY_REWARD_STAND_BASIC_FORMAT
    {
        [Rva(0x1d1c680)] get { throw new NoImpl(0x1d1c680); }
    }
    public static string ENEMY_DUEL_ENTRY_ACT_END_ANNOUNCE
    {
        [Rva(0x1d1c540)] get { throw new NoImpl(0x1d1c540); }
    }
    public static string ENEMY_DUEL_ENTRY_NOT_UNLOCK_CLICK_TOAST
    {
        [Rva(0x1d1c5e0)] get { throw new NoImpl(0x1d1c5e0); }
    }
    public static string ENEMY_DUEL_ROUND_RANK_TITLE_OPERATION
    {
        [Rva(0x1d1e160)] get { throw new NoImpl(0x1d1e160); }
    }
    public static string ENEMY_DUEL_ROUND_RANK_TITLE_STAND
    {
        [Rva(0x1d1e200)] get { throw new NoImpl(0x1d1e200); }
    }
    public static string ENEMY_DUEL_ROUND_RANK_QUIT
    {
        [Rva(0x1d1e0c0)] get { throw new NoImpl(0x1d1e0c0); }
    }
    public static string ENEMY_DUEL_ROUND_RANK_BOTTOM_NORMAL
    {
        [Rva(0x1d1dee0)] get { throw new NoImpl(0x1d1dee0); }
    }
    public static string ENEMY_DUEL_ROUND_RANK_BOTTOM_OUT
    {
        [Rva(0x1d1df80)] get { throw new NoImpl(0x1d1df80); }
    }
    public static string ENEMY_DUEL_ROUND_RANK_BOTTOM_END
    {
        [Rva(0x1d1de40)] get { throw new NoImpl(0x1d1de40); }
    }
    public static string ENEMY_DUEL_ROUND_RANK_QUIT_ROOM_OWNER
    {
        [Rva(0x1d1e020)] get { throw new NoImpl(0x1d1e020); }
    }
    public static string ENEMY_DUEL_ROOM_LACK_OF_PLAYER
    {
        [Rva(0x1d1d760)] get { throw new NoImpl(0x1d1d760); }
    }
    public static string ENEMY_DUEL_ROOM_OPTION_ADD_FRIEND
    {
        [Rva(0x1d1d940)] get { throw new NoImpl(0x1d1d940); }
    }
    public static string ENEMY_DUEL_ROOM_OPTION_SENT_REQUEST
    {
        [Rva(0x1d1da80)] get { throw new NoImpl(0x1d1da80); }
    }
    public static string ENEMY_DUEL_ROOM_OPTION_IS_FRIEND
    {
        [Rva(0x1d1d9e0)] get { throw new NoImpl(0x1d1d9e0); }
    }
    public static string ENEMY_DUEL_ROOM_END_COUNT_DOWN
    {
        [Rva(0x1d1d260)] get { throw new NoImpl(0x1d1d260); }
    }
    public static string ENEMY_DUEL_ROUND_BET_DESC
    {
        [Rva(0x1d1dd00)] get { throw new NoImpl(0x1d1dd00); }
    }
    public static string ENEMY_DUEL_ROUND_BET_DESC_PRIVATE
    {
        [Rva(0x1d1dbc0)] get { throw new NoImpl(0x1d1dbc0); }
    }
    public static string ENEMY_DUEL_ROUND_BET_DESC_WATCHING
    {
        [Rva(0x1d1dc60)] get { throw new NoImpl(0x1d1dc60); }
    }
    public static string ENEMY_DUEL_ROUND_BET_COUNTDOWN
    {
        [Rva(0x1d1db20)] get { throw new NoImpl(0x1d1db20); }
    }
    public static string ENEMY_DUEL_ROUND_BET_ENEMY_DETAIL
    {
        [Rva(0x1d1dda0)] get { throw new NoImpl(0x1d1dda0); }
    }
    public static string ENEMY_DUEL_BATTLE_CHOOSE_LEFT_SUMMARY
    {
        [Rva(0x1d1c040)] get { throw new NoImpl(0x1d1c040); }
    }
    public static string ENEMY_DUEL_BATTLE_CHOOSE_RIGHT_SUMMARY
    {
        [Rva(0x1d1c0e0)] get { throw new NoImpl(0x1d1c0e0); }
    }
    public static string ENEMY_DUEL_BATTLE_SUPPORT_TIP
    {
        [Rva(0x1d1c180)] get { throw new NoImpl(0x1d1c180); }
    }
    public static string ENEMY_DUEL_BATTLE_AUTO_CHOOSE_SUPPORT_TIP
    {
        [Rva(0x1d1bfa0)] get { throw new NoImpl(0x1d1bfa0); }
    }
    public static string ENEMY_DUEL_SETTLEMENT_ROOM_OWNER
    {
        [Rva(0x1d1e340)] get { throw new NoImpl(0x1d1e340); }
    }
    public static string ENEMY_DUEL_SETTLEMENT_ROOM_END
    {
        [Rva(0x1d1e2a0)] get { throw new NoImpl(0x1d1e2a0); }
    }
    public static string ENEMY_DUEL_BACK_TO_ENTRY
    {
        [Rva(0x1d1bf00)] get { throw new NoImpl(0x1d1bf00); }
    }
    public static string ENEMY_DUEL_STAND_MODE_PROTECTION_DESC
    {
        [Rva(0x1d1e3e0)] get { throw new NoImpl(0x1d1e3e0); }
    }
    public static string ENEMY_DUEL_BET_CURR_MONEY_FORMAT
    {
        [Rva(0x1d1c220)] get { throw new NoImpl(0x1d1c220); }
    }
    public static string ENEMY_DUEL_CHAT_COOLDOWN_FORMAT
    {
        [Rva(0x1d1c2c0)] get { throw new NoImpl(0x1d1c2c0); }
    }
    public static string ENEMY_DUEL_ROOM_KICK_CONFIRM
    {
        [Rva(0x1d1d6c0)] get { throw new NoImpl(0x1d1d6c0); }
    }
    public static string ENEMY_DUEL_ROOM_LEAVE_CONFIRM_HOST
    {
        [Rva(0x1d1d800)] get { throw new NoImpl(0x1d1d800); }
    }
    public static string ENEMY_DUEL_ROOM_LEAVE_CONFIRM
    {
        [Rva(0x1d1d8a0)] get { throw new NoImpl(0x1d1d8a0); }
    }
    public static string ENEMY_DUEL_ROOM_DISCONNECT
    {
        [Rva(0x1d1d1c0)] get { throw new NoImpl(0x1d1d1c0); }
    }
    public static string ENEMY_DUEL_ROOM_DISCONNECT_DISBAND
    {
        [Rva(0x1d1cfe0)] get { throw new NoImpl(0x1d1cfe0); }
    }
    public static string ENEMY_DUEL_ROOM_DISCONNECT_KICK
    {
        [Rva(0x1d1d080)] get { throw new NoImpl(0x1d1d080); }
    }
    public static string ENEMY_DUEL_ROOM_DISCONNECT_TIME_OUT
    {
        [Rva(0x1d1d120)] get { throw new NoImpl(0x1d1d120); }
    }
    public static string ENEMY_DUEL_CONFIRM_DIALOG_CONFIRM_ONLY
    {
        [Rva(0x1d1c360)] get { throw new NoImpl(0x1d1c360); }
    }
    public static string ENEMY_DUEL_ROOM_JOIN_FAIL
    {
        [Rva(0x1d1d4e0)] get { throw new NoImpl(0x1d1d4e0); }
    }
    public static string ENEMY_DUEL_ROOM_JOIN_NO_ROOM
    {
        [Rva(0x1d1d580)] get { throw new NoImpl(0x1d1d580); }
    }
    public static string ENEMY_DUEL_ROOM_JOIN_TOO_FAST
    {
        [Rva(0x1d1d620)] get { throw new NoImpl(0x1d1d620); }
    }
    public static string ENEMY_DUEL_PREPARE_ENTRANCE_SHOW_FORMAT
    {
        [Rva(0x1d1cea0)] get { throw new NoImpl(0x1d1cea0); }
    }
    public static string ENEMY_DUEL_PREPARE_PING_FORMAT
    {
        [Rva(0x1d1cf40)] get { throw new NoImpl(0x1d1cf40); }
    }
    public static string ENEMY_DUEL_GIVE_UP_ROOM_HOST_SURVIVE
    {
        [Rva(0x1d1ca40)] get { throw new NoImpl(0x1d1ca40); }
    }
    public static string ENEMY_DUEL_GIVE_UP_ROOM_HOST_OUT
    {
        [Rva(0x1d1c9a0)] get { throw new NoImpl(0x1d1c9a0); }
    }
    public static string ENEMY_DUEL_GIVE_UP_ROOM_GUEST_SURVIVE
    {
        [Rva(0x1d1c900)] get { throw new NoImpl(0x1d1c900); }
    }
    public static string ENEMY_DUEL_GIVE_UP_ROOM_GUEST_OUT
    {
        [Rva(0x1d1c860)] get { throw new NoImpl(0x1d1c860); }
    }
    public static string ENEMY_DUEL_GIVE_UP_MATCH_SURVIVE
    {
        [Rva(0x1d1c7c0)] get { throw new NoImpl(0x1d1c7c0); }
    }
    public static string ENEMY_DUEL_GIVE_UP_MATCH_OUT
    {
        [Rva(0x1d1c720)] get { throw new NoImpl(0x1d1c720); }
    }
    public static string ENEMY_DUEL_MODE_PREFIX_ROOM
    {
        [Rva(0x1d1cd60)] get { throw new NoImpl(0x1d1cd60); }
    }
    public static string ENEMY_DUEL_MODE_PREFIX_MATCH
    {
        [Rva(0x1d1ccc0)] get { throw new NoImpl(0x1d1ccc0); }
    }
    public static string ENEMY_DUEL_MODE_PREFIX_SINGLE
    {
        [Rva(0x1d1ce00)] get { throw new NoImpl(0x1d1ce00); }
    }
    public static string ENEMY_DUEL_ROOM_INVITE_FORMAT
    {
        [Rva(0x1d1d3a0)] get { throw new NoImpl(0x1d1d3a0); }
    }
    public static string ENEMY_DUEL_ROOM_INVITE_TOAST
    {
        [Rva(0x1d1d440)] get { throw new NoImpl(0x1d1d440); }
    }
    public static string ENEMY_DUEL_MILESTONE_PROGRESS_FORMAT
    {
        [Rva(0x1d1cc20)] get { throw new NoImpl(0x1d1cc20); }
    }
    public static string ENEMY_DUEL_MILESTONE_ITEM_LOCK_TEXT
    {
        [Rva(0x1d1cae0)] get { throw new NoImpl(0x1d1cae0); }
    }
    public static string ENEMY_DUEL_ROOM_END_DIALOG_TEXT
    {
        [Rva(0x1d1d300)] get { throw new NoImpl(0x1d1d300); }
    }
    public static string ENEMY_DUEL_MILESTONE_ITEM_NAME_FORMAT
    {
        [Rva(0x1d1cb80)] get { throw new NoImpl(0x1d1cb80); }
    }
    public static string GUN_TASK_REWARD_TITLE_FORMAT
    {
        [Rva(0x1d25f00)] get { throw new NoImpl(0x1d25f00); }
    }
    public static string GUN_TASK_ARCHIVE_LOCK_TOAST
    {
        [Rva(0x1d25d20)] get { throw new NoImpl(0x1d25d20); }
    }
    public static string GUN_TASK_REWARD_DETAIL_SUBTITLE
    {
        [Rva(0x1d25e60)] get { throw new NoImpl(0x1d25e60); }
    }
    public static string GUN_TASK_DETAIL_TITLE_FORMAT
    {
        [Rva(0x1d25dc0)] get { throw new NoImpl(0x1d25dc0); }
    }
    public static string SPECIAL_OPERATOR_EVOLVE_PHASE_COND_FORMAT
    {
        [Rva(0x1d4b0c0)] get { throw new NoImpl(0x1d4b0c0); }
    }
    public static string SPECIAL_OPERATOR_EVOLVE_LEVEL_COND_FORMAT
    {
        [Rva(0x1d4b020)] get { throw new NoImpl(0x1d4b020); }
    }
    public static string SPECIAL_OPERATOR_EVOLVE_TIP_PRE_LEVEL_COND_FORMAT
    {
        [Rva(0x1d4b160)] get { throw new NoImpl(0x1d4b160); }
    }
    public static string SPECIAL_OPERATOR_EVOLVE_CURSOR_PANEL_EXP_FORMAT
    {
        [Rva(0x1d4ad00)] get { throw new NoImpl(0x1d4ad00); }
    }
    public static string SPECIAL_OPERATOR_EVOLVE_DETAIL_TASK_FORMAT
    {
        [Rva(0x1d4af80)] get { throw new NoImpl(0x1d4af80); }
    }
    public static string SPECIAL_OPERATOR_EVOLVE_CURSOR_PANEL_LEVEL_MAX_FORMAT
    {
        [Rva(0x1d4ada0)] get { throw new NoImpl(0x1d4ada0); }
    }
    public static string SPECIAL_OPERATOR_EVOLVE_DETAIL_EVOLVE_TITLE_FORMAT
    {
        [Rva(0x1d4aee0)] get { throw new NoImpl(0x1d4aee0); }
    }
    public static string SPECIAL_OPERATOR_EVOLVE_DETAIL_EVOLVE_PRE_BTN
    {
        [Rva(0x1d4ae40)] get { throw new NoImpl(0x1d4ae40); }
    }
    public static string SPECIAL_OPERATOR_TO_TARGET
    {
        [Rva(0x1d4b340)] get { throw new NoImpl(0x1d4b340); }
    }
    public static string SPECIAL_OPERATOR_TO_TARGET_ROGUE
    {
        [Rva(0x1d4b2a0)] get { throw new NoImpl(0x1d4b2a0); }
    }
    public static string SPECIAL_OPERATOR_TO_FORMAT
    {
        [Rva(0x1d4b200)] get { throw new NoImpl(0x1d4b200); }
    }
    public static string ACT45SIDE_MAIL_FROM
    {
        [Rva(0x1cf8960)] get { throw new NoImpl(0x1cf8960); }
    }
    public static string ACT45SIDE_CHAR_UNLOCK
    {
        [Rva(0x1cf88c0)] get { throw new NoImpl(0x1cf88c0); }
    }
    public static string ACT45SIDE_CHAR_NAME
    {
        [Rva(0x1cf8820)] get { throw new NoImpl(0x1cf8820); }
    }
    public static string ACT1VHALFIDLE_ENTRY_LOCK_TEXT
    {
        [Rva(0x1cf5800)] get { throw new NoImpl(0x1cf5800); }
    }
    public static string ACT1VHALFIDLE_STAGE_LOCK_TEXT
    {
        [Rva(0x1cf6200)] get { throw new NoImpl(0x1cf6200); }
    }
    public static string ACT1VHALFIDLE_GACHA_ITEM_NOT_ENOUGH
    {
        [Rva(0x1cf58a0)] get { throw new NoImpl(0x1cf58a0); }
    }
    public static string ACT1VHALFIDLE_HARD_STAGE_PRODUCT_TOAST
    {
        [Rva(0x1cf5940)] get { throw new NoImpl(0x1cf5940); }
    }
    public static string ACT1VHALFIDLE_COMMON_TOAST_PLOT_LOCKED
    {
        [Rva(0x1cf5620)] get { throw new NoImpl(0x1cf5620); }
    }
    public static string ACT1VHALFIDLE_PLOT_FILTER_ALL
    {
        [Rva(0x1cf5d00)] get { throw new NoImpl(0x1cf5d00); }
    }
    public static string ACT1VHALFIDLE_DEPOT_BUFF_LEVEL
    {
        [Rva(0x1cf56c0)] get { throw new NoImpl(0x1cf56c0); }
    }
    public static string ACT1VHALFIDLE_HARVEST_ITEM_TOAST
    {
        [Rva(0x1cf5a80)] get { throw new NoImpl(0x1cf5a80); }
    }
    public static string ACT1VHALFIDLE_HARVEST_ITEM_TOAST_MULTI
    {
        [Rva(0x1cf59e0)] get { throw new NoImpl(0x1cf59e0); }
    }
    public static string ACT1VHALFIDLE_ELITE_UPGRADE_ITEM_TOAST
    {
        [Rva(0x1cf5760)] get { throw new NoImpl(0x1cf5760); }
    }
    public static string ACT1VHALFIDLE_SKILL_UPGRADE_LOCKED_TOAST
    {
        [Rva(0x1cf60c0)] get { throw new NoImpl(0x1cf60c0); }
    }
    public static string ACT1VHALFIDLE_CHAR_UPGRADE_ITEM_NOT_ENOUGH
    {
        [Rva(0x1cf5580)] get { throw new NoImpl(0x1cf5580); }
    }
    public static string ACT1VHALFIDLE_MILESTONE_BIG_PRICE_NEED_DESC
    {
        [Rva(0x1cf5b20)] get { throw new NoImpl(0x1cf5b20); }
    }
    public static string ACT1VHALFIDLE_MILESTONE_LOCKED_DESC
    {
        [Rva(0x1cf5bc0)] get { throw new NoImpl(0x1cf5bc0); }
    }
    public static string ACT1VHALFIDLE_ASSIST_STATE_TITLE_RECRUITED_ONLY
    {
        [Rva(0x1cf53a0)] get { throw new NoImpl(0x1cf53a0); }
    }
    public static string ACT1VHALFIDLE_ASSIST_STATE_TITLE_WITH_NOT_RECRUITED
    {
        [Rva(0x1cf5440)] get { throw new NoImpl(0x1cf5440); }
    }
    public static string ACT1VHALFIDLE_ASSIST_ADD_SUCC_TOAST
    {
        [Rva(0x1cf5120)] get { throw new NoImpl(0x1cf5120); }
    }
    public static string ACT1VHALFIDLE_ASSIST_LOCK_TOAST
    {
        [Rva(0x1cf5260)] get { throw new NoImpl(0x1cf5260); }
    }
    public static string ACT1VHALFIDLE_ASSIST_CLEAR_SUCC_TOAST
    {
        [Rva(0x1cf51c0)] get { throw new NoImpl(0x1cf51c0); }
    }
    public static string ACT1VHALFIDLE_CHAR_BUFF_COUNT
    {
        [Rva(0x1cf54e0)] get { throw new NoImpl(0x1cf54e0); }
    }
    public static string ACT1VHALFIDLE_ASSIST_MAX_NUM_FORMAT
    {
        [Rva(0x1cf5300)] get { throw new NoImpl(0x1cf5300); }
    }
    public static string ACT1VHALFIDLE_MILESTONE_NEED_DESC
    {
        [Rva(0x1cf5c60)] get { throw new NoImpl(0x1cf5c60); }
    }
    public static string ACT1VHALFIDLE_PLOT_SELECT_TIP
    {
        [Rva(0x1cf5f80)] get { throw new NoImpl(0x1cf5f80); }
    }
    public static string ACT1VHALFIDLE_PLOT_SELECT_TIP_EQUAL
    {
        [Rva(0x1cf5ee0)] get { throw new NoImpl(0x1cf5ee0); }
    }
    public static string ACT1VHALFIDLE_PLOT_SELECT_MAX_TOAST
    {
        [Rva(0x1cf5e40)] get { throw new NoImpl(0x1cf5e40); }
    }
    public static string ACT1VHALFIDLE_PLOT_SELECT_INVALID_TOAST
    {
        [Rva(0x1cf5da0)] get { throw new NoImpl(0x1cf5da0); }
    }
    public static string ACT1VHALFIDLE_SQUAD_EMPTY_TOAST
    {
        [Rva(0x1cf6160)] get { throw new NoImpl(0x1cf6160); }
    }
    public static string ACT1VHALFIDLE_RECRUIT_REFUND_FORMAT
    {
        [Rva(0x1cf6020)] get { throw new NoImpl(0x1cf6020); }
    }
    public static string COMMON_ASSIST_COUNT_DOWN_FORMAT
    {
        [Rva(0x1d16820)] get { throw new NoImpl(0x1d16820); }
    }
    public static string COMMON_INVITE_DIALOG_INVITE_SEND
    {
        [Rva(0x1d16960)] get { throw new NoImpl(0x1d16960); }
    }
    public static string COMMON_INVITE_DIALOG_AFTER_INVITE_SEND
    {
        [Rva(0x1d168c0)] get { throw new NoImpl(0x1d168c0); }
    }
    public static string ACT46SIDE_MONOPOLY_LOCK_TOAST
    {
        [Rva(0x1cf8aa0)] get { throw new NoImpl(0x1cf8aa0); }
    }
    public static string ACT46SIDE_MONOPOLY_LOCK_DESC
    {
        [Rva(0x1cf8a00)] get { throw new NoImpl(0x1cf8a00); }
    }
    public static string ACT46SIDE_MONOPOLY_TIMEOUT_DESC
    {
        [Rva(0x1cf8b40)] get { throw new NoImpl(0x1cf8b40); }
    }
    public static string ACT46SIDE_TRAP_DETAIL_AUTO_MODE
    {
        [Rva(0x1cf8be0)] get { throw new NoImpl(0x1cf8be0); }
    }
    public static string AUTO_CHESS_COUNT_DOWN_DIGIT_TYPE
    {
        [Rva(0x1d04120)] get { throw new NoImpl(0x1d04120); }
    }
    public static string ACT_AUTO_CHESS_ROOM_PLAYER_NAME_FORMAT
    {
        [Rva(0x1cfdbe0)] get { throw new NoImpl(0x1cfdbe0); }
    }
    public static string AUTO_CHESS_MATCH_COUNT_DOWN_TIME
    {
        [Rva(0x1d041c0)] get { throw new NoImpl(0x1d041c0); }
    }
    public static string AUTO_CHESS_MENU_BTN_SELL_NORMAL
    {
        [Rva(0x1d04300)] get { throw new NoImpl(0x1d04300); }
    }
    public static string AUTO_CHESS_MENU_BTN_DESTORY_NORMAL
    {
        [Rva(0x1d04260)] get { throw new NoImpl(0x1d04260); }
    }
    public static string ACT7FUN_BATTLE_MENU_DESC
    {
        [Rva(0x1cf97c0)] get { throw new NoImpl(0x1cf97c0); }
    }
    public static string ACT7FUN_BATTLE_MENU_RESULT_FAIL
    {
        [Rva(0x1cf9860)] get { throw new NoImpl(0x1cf9860); }
    }
    public static string ACT7FUN_BATTLE_MENU_RESULT_WIN
    {
        [Rva(0x1cf9900)] get { throw new NoImpl(0x1cf9900); }
    }
    public static string ANNIV7TH_MAINLINE_CLUE_GROUP_COMPLETE_TOAST
    {
        [Rva(0x1d02fa0)] get { throw new NoImpl(0x1d02fa0); }
    }
    public static string ACT53SIDE_ARK_ODC_UNLOCK_TOAST
    {
        [Rva(0x1cf9220)] get { throw new NoImpl(0x1cf9220); }
    }
    public static string VIRTUAL_TOP_JUMP_SCENE_BLOCK_TOAST
    {
        [Rva(0x1d53f40)] get { throw new NoImpl(0x1d53f40); }
    }
    public static string ART_GALLERY_COLLECT_PROGRESS
    {
        [Rva(0x1d037c0)] get { throw new NoImpl(0x1d037c0); }
    }
    public static string ART_GALLERY_UNLOCK_CONDITION_FORMAT
    {
        [Rva(0x1d039a0)] get { throw new NoImpl(0x1d039a0); }
    }
    public static string ART_GALLERY_LIMIT_DEFAULT_DESC
    {
        [Rva(0x1d03860)] get { throw new NoImpl(0x1d03860); }
    }
    public static string ART_GALLERY_UNLOCK_CONDITION_PRE
    {
        [Rva(0x1d03a40)] get { throw new NoImpl(0x1d03a40); }
    }
    public static string ART_GALLERY_MUSIC_NAME_TEXT_SPLIT
    {
        [Rva(0x1d03900)] get { throw new NoImpl(0x1d03900); }
    }
    public static string ART_GALLERY_COLLECT_JUMP_FAIL_TOAST
    {
        [Rva(0x1d03720)] get { throw new NoImpl(0x1d03720); }
    }
    public static string FIREWORK_CANNOT_EDIT_TOAST
    {
        [Rva(0x1d232a0)] get { throw new NoImpl(0x1d232a0); }
    }
    public static string FIREWORK_PUZZLE_PLATE_UNFINISH_TOAST
    {
        [Rva(0x1d23980)] get { throw new NoImpl(0x1d23980); }
    }
    public static string FIREWORK_PUZZLE_QUIT_CLEAR_STR
    {
        [Rva(0x1d23a20)] get { throw new NoImpl(0x1d23a20); }
    }
    public static string FIREWORK_ANIMAL_LOCKED_TOAST
    {
        [Rva(0x1d23200)] get { throw new NoImpl(0x1d23200); }
    }
    public static string FIREWORK_UNLOCK_DESC_FORMAT
    {
        [Rva(0x1d23c00)] get { throw new NoImpl(0x1d23c00); }
    }
    public static string FIREWORK_UNLOCK_TOAST_FORMAT
    {
        [Rva(0x1d23ca0)] get { throw new NoImpl(0x1d23ca0); }
    }
    public static string FIREWORK_CLOSE_TOAST
    {
        [Rva(0x1d23340)] get { throw new NoImpl(0x1d23340); }
    }
    public static string FIREWORK_CRAFT_UNLOCK_TOAST
    {
        [Rva(0x1d23660)] get { throw new NoImpl(0x1d23660); }
    }
    public static string FIREWORK_PUZZLE_UNLOCK_TOAST
    {
        [Rva(0x1d23b60)] get { throw new NoImpl(0x1d23b60); }
    }
    public static string FIREWORK_PLATE_UNLOCK_TOAST
    {
        [Rva(0x1d237a0)] get { throw new NoImpl(0x1d237a0); }
    }
    public static string FIREWORK_FILL_PLATE_FULL_TOAST
    {
        [Rva(0x1d23700)] get { throw new NoImpl(0x1d23700); }
    }
    public static string FIREWORK_PUZZLE_HINT_COUNT_TEXT
    {
        [Rva(0x1d23840)] get { throw new NoImpl(0x1d23840); }
    }
    public static string FIREWORK_CRAFT_PLATE_SAVE_SUCCESS
    {
        [Rva(0x1d23520)] get { throw new NoImpl(0x1d23520); }
    }
    public static string FIREWORK_CRAFT_DISCARD_CHANGES_DESC
    {
        [Rva(0x1d23480)] get { throw new NoImpl(0x1d23480); }
    }
    public static string FIREWORK_CRAFT_ANIMAL_SELECT_LOCKED_DESC
    {
        [Rva(0x1d233e0)] get { throw new NoImpl(0x1d233e0); }
    }
    public static string FIREWORK_CRAFT_SWITCH_ZONE_LOCKED_TOAST
    {
        [Rva(0x1d235c0)] get { throw new NoImpl(0x1d235c0); }
    }
    public static string FIREWORK_PUZZLE_UNLOCK_TIME_FORMAT
    {
        [Rva(0x1d23ac0)] get { throw new NoImpl(0x1d23ac0); }
    }
    public static string FIREWORK_PUZZLE_LOCKED_TOAST
    {
        [Rva(0x1d238e0)] get { throw new NoImpl(0x1d238e0); }
    }
    public static string DIALOG_JUDGE_DOWNLOAD_NOT_CONNECT_WIFI
    {
        [Rva(0x1d1ac40)] get { throw new NoImpl(0x1d1ac40); }
    }
    public static string ERROR_CLIENT_VERSION_OUT_UP_DATE
    {
        [Rva(0x1d1f6a0)] get { throw new NoImpl(0x1d1f6a0); }
    }
    public static string ERROR_HOTUPDATE_FETCH_VERSION_FAILED
    {
        [Rva(0x1d205a0)] get { throw new NoImpl(0x1d205a0); }
    }
    public static string ERROR_DOWNLOAD_HOTUPDATE_INFO_FAILED
    {
        [Rva(0x1d1f7e0)] get { throw new NoImpl(0x1d1f7e0); }
    }
    public static string ERROR_LOAD_HOTUPDATE_INFO_FAILED
    {
        [Rva(0x1d208c0)] get { throw new NoImpl(0x1d208c0); }
    }
    public static string ERROR_DOWNLOAD_HOTUPDATE_RES_FAILED
    {
        [Rva(0x1d1f880)] get { throw new NoImpl(0x1d1f880); }
    }
    public static string ERROR_UNZIP_RES_FAILED
    {
        [Rva(0x1d21400)] get { throw new NoImpl(0x1d21400); }
    }
    public static string ERROR_UNZIP_RES_CODE
    {
        [Rva(0x1d21360)] get { throw new NoImpl(0x1d21360); }
    }
    public static string ERROR_UPDATE_RES_INFO_FAILED
    {
        [Rva(0x1d214a0)] get { throw new NoImpl(0x1d214a0); }
    }
    public static string ERROR_RELOAD_RES_FAILED
    {
        [Rva(0x1d20e60)] get { throw new NoImpl(0x1d20e60); }
    }
    public static string ERROR_SILENT_MAX_RETRY_EXCEEDED
    {
        [Rva(0x1d20fa0)] get { throw new NoImpl(0x1d20fa0); }
    }
    public static string ERROR_EXCEPTION_DURING_REWRITE_UPDATELIST
    {
        [Rva(0x1d1f9c0)] get { throw new NoImpl(0x1d1f9c0); }
    }
    public static string ERROR_IO_EXCEPTION_DURING_HOT_UPDATE
    {
        [Rva(0x1d20820)] get { throw new NoImpl(0x1d20820); }
    }
    public static string ERROR_DELETE_HOTUPDATE_INFO_ERROR
    {
        [Rva(0x1d1f740)] get { throw new NoImpl(0x1d1f740); }
    }
    public static string ERROR_FAILED_CALC_UPDATE_RES_LIST
    {
        [Rva(0x1d1fa60)] get { throw new NoImpl(0x1d1fa60); }
    }
    public static string ERROR_FOUND_HOTUPDATE_INCONSISTENCY
    {
        [Rva(0x1d1fe20)] get { throw new NoImpl(0x1d1fe20); }
    }
    public static string ERROR_WEB_WINDOW_FAILED
    {
        [Rva(0x1d215e0)] get { throw new NoImpl(0x1d215e0); }
    }
    public static string ERROR_HG_DOWNLOAD_DISKFULL
    {
        [Rva(0x1d20280)] get { throw new NoImpl(0x1d20280); }
    }
    public static string ERROR_HG_UNZIP_DISKFULL
    {
        [Rva(0x1d20460)] get { throw new NoImpl(0x1d20460); }
    }
    public static string ERROR_HG_DOWNLOAD_FAIL_CODE
    {
        [Rva(0x1d20320)] get { throw new NoImpl(0x1d20320); }
    }
    public static string ERROR_HG_UNZIP_FAIL_CODE
    {
        [Rva(0x1d20500)] get { throw new NoImpl(0x1d20500); }
    }
    public static string TEXT_HG_DOWNLOAD_TITLE_WORK
    {
        [Rva(0x1d4f080)] get { throw new NoImpl(0x1d4f080); }
    }
    public static string TEXT_HG_DOWNLOAD_TITLE_STOP
    {
        [Rva(0x1d4efe0)] get { throw new NoImpl(0x1d4efe0); }
    }
    public static string ERROR_HG_DOWNLOAD_VITAL_CODE
    {
        [Rva(0x1d203c0)] get { throw new NoImpl(0x1d203c0); }
    }
    public static string ERROR_START_BATTLE_INVALID_SIGN
    {
        [Rva(0x1d21220)] get { throw new NoImpl(0x1d21220); }
    }
    public static string ERROR_HAS_INVALID_DB
    {
        [Rva(0x1d201e0)] get { throw new NoImpl(0x1d201e0); }
    }
    public static string HOT_UPDATE_FULL_RES_OPTION
    {
        [Rva(0x1d26ea0)] get { throw new NoImpl(0x1d26ea0); }
    }
    public static string HOT_UPDATE_BASE_RES_OPTION
    {
        [Rva(0x1d26b80)] get { throw new NoImpl(0x1d26b80); }
    }
    public static string DIALOG_DOWNLOAD_RESOURCE
    {
        [Rva(0x1d1a920)] get { throw new NoImpl(0x1d1a920); }
    }
    public static string DOWNLOAD_RESOURCE_CONFIRM
    {
        [Rva(0x1d1b5a0)] get { throw new NoImpl(0x1d1b5a0); }
    }
    public static string DOWNLOAD_RESOURCE_RETURN
    {
        [Rva(0x1d1b640)] get { throw new NoImpl(0x1d1b640); }
    }
    public static string DIALOG_MISSING_RESOURCE
    {
        [Rva(0x1d1af60)] get { throw new NoImpl(0x1d1af60); }
    }
    public static string DIALOG_ADDITIONAL_RES
    {
        [Rva(0x1d1a100)] get { throw new NoImpl(0x1d1a100); }
    }
    public static string JUDGE_HOTUPDATE_NETCHECK
    {
        [Rva(0x1d28660)] get { throw new NoImpl(0x1d28660); }
    }
    public static string TOAST_NETCHECK_UID_COPY
    {
        [Rva(0x1d50480)] get { throw new NoImpl(0x1d50480); }
    }
    public static string TEXT_HOTUPDATE_NETCHECK
    {
        [Rva(0x1d4f120)] get { throw new NoImpl(0x1d4f120); }
    }
    public static string EXAMINE_INVALID_LENGTH
    {
        [Rva(0x1d21ae0)] get { throw new NoImpl(0x1d21ae0); }
    }
    public static string EXAMINE_INVALID_CHAR
    {
        [Rva(0x1d21a40)] get { throw new NoImpl(0x1d21a40); }
    }
    public static string EXAMINE_INVALID_CHANGE
    {
        [Rva(0x1d219a0)] get { throw new NoImpl(0x1d219a0); }
    }
    public static string DESC_HOTUPDATE_NETCHECK
    {
        [Rva(0x1d19ca0)] get { throw new NoImpl(0x1d19ca0); }
    }
    public static string HOT_UPDATE_RES_TYPE_VOICE
    {
        [Rva(0x1d271c0)] get { throw new NoImpl(0x1d271c0); }
    }
    public static string HOT_UPDATE_RES_TYPE_VIDEO
    {
        [Rva(0x1d27120)] get { throw new NoImpl(0x1d27120); }
    }
    public static string HOT_UPDATE_RES_TYPE_DYN_ILLUST
    {
        [Rva(0x1d27080)] get { throw new NoImpl(0x1d27080); }
    }
    public static string JUDGE_GAMEUPDATE_NOT_WIFI
    {
        [Rva(0x1d28520)] get { throw new NoImpl(0x1d28520); }
    }
    public static string ERROR_GAMEUPDATE_COMMON
    {
        [Rva(0x1d20000)] get { throw new NoImpl(0x1d20000); }
    }
    public static string ERROR_GAMEUPDATE_DISKFULL
    {
        [Rva(0x1d200a0)] get { throw new NoImpl(0x1d200a0); }
    }
    public static string ALERT_GAMEUPDATE_NEWVER
    {
        [Rva(0x1cffbc0)] get { throw new NoImpl(0x1cffbc0); }
    }
    public static string ALERT_GAMEUPDATE_SUC
    {
        [Rva(0x1cffc60)] get { throw new NoImpl(0x1cffc60); }
    }
    public static string INFORMANT_ENTRY_LOCKED_TOAST
    {
        [Rva(0x1d27580)] get { throw new NoImpl(0x1d27580); }
    }
    public static string INFORMANT_ENTRY_LOCKED_TIP
    {
        [Rva(0x1d274e0)] get { throw new NoImpl(0x1d274e0); }
    }
    public static string INFORMANT_TAG_LOCKED_DESC
    {
        [Rva(0x1d27800)] get { throw new NoImpl(0x1d27800); }
    }
    public static string INFORMANT_CUSTOMER_LOCKED_DESC
    {
        [Rva(0x1d27440)] get { throw new NoImpl(0x1d27440); }
    }
    public static string INFORMANT_INNER_RESULT_CUSTOMER_GET_COUNT
    {
        [Rva(0x1d27620)] get { throw new NoImpl(0x1d27620); }
    }
    public static string INFORMANT_ITEM_NOT_ENOUGH_TOAST
    {
        [Rva(0x1d276c0)] get { throw new NoImpl(0x1d276c0); }
    }
    public static string INFORMANT_NO_INSIGHT_TIME_TOAST
    {
        [Rva(0x1d27760)] get { throw new NoImpl(0x1d27760); }
    }
    public static string ALERT_RECRUIT_BUILD_TIME_NOT_SYNC
    {
        [Rva(0x1d00e80)] get { throw new NoImpl(0x1d00e80); }
    }
    public static string ALERT_RECRUIT_FAST_FINISH_NO_GOLD
    {
        [Rva(0x1d00f20)] get { throw new NoImpl(0x1d00f20); }
    }
    public static string ALERT_RECRUIT_BUILD_SLOT_LOCKED
    {
        [Rva(0x1d00de0)] get { throw new NoImpl(0x1d00de0); }
    }
    public static string DIALOG_RECRUIT_CONFIRM_FAST_BUILD
    {
        [Rva(0x1d1b0a0)] get { throw new NoImpl(0x1d1b0a0); }
    }
    public static string BTN_RECRUIT_CONFIRM_FAST_BUILD
    {
        [Rva(0x1d06060)] get { throw new NoImpl(0x1d06060); }
    }
    public static string BTN_RECRUIT_CANCEL_FAST_BUILD
    {
        [Rva(0x1d05fc0)] get { throw new NoImpl(0x1d05fc0); }
    }
    public static string DIALOG_RECRUIT_CONFIRM_STOP_BUILD
    {
        [Rva(0x1d1b140)] get { throw new NoImpl(0x1d1b140); }
    }
    public static string BTN_RECRUIT_CONTINUE_BUILD
    {
        [Rva(0x1d06100)] get { throw new NoImpl(0x1d06100); }
    }
    public static string BTN_RECRUIT_STOP_BUILD
    {
        [Rva(0x1d061a0)] get { throw new NoImpl(0x1d061a0); }
    }
    public static string ALERT_RECRUIT_STOP_BUILD_SUCCEED
    {
        [Rva(0x1d00fc0)] get { throw new NoImpl(0x1d00fc0); }
    }
    public static string ALERT_RECRUIT_BUILD_RESOURCE_NOT_ENOUGH
    {
        [Rva(0x1d00d40)] get { throw new NoImpl(0x1d00d40); }
    }
    public static string ALERT_RECRUIT_BUILD_ALREADY_FINISH_FAST_BUILD
    {
        [Rva(0x1d00c00)] get { throw new NoImpl(0x1d00c00); }
    }
    public static string ALERT_RECRUIT_BUILD_ALREAY_FINISH_STOP_BUILD
    {
        [Rva(0x1d00ca0)] get { throw new NoImpl(0x1d00ca0); }
    }
    public static string ERROR_RECRUIT_TARGET_CHAR_UNKNOWN
    {
        [Rva(0x1d20dc0)] get { throw new NoImpl(0x1d20dc0); }
    }
    public static string DESC_RECRUIT_CACHA_COST
    {
        [Rva(0x1d19de0)] get { throw new NoImpl(0x1d19de0); }
    }
    public static string GACHA_ITEM_GET_NEW
    {
        [Rva(0x1d24ba0)] get { throw new NoImpl(0x1d24ba0); }
    }
    public static string GACHA_ITEM_GET_OLD
    {
        [Rva(0x1d24c40)] get { throw new NoImpl(0x1d24c40); }
    }
    public static string GACHA_ITEM_GET_LMTGS_COIN
    {
        [Rva(0x1d24b00)] get { throw new NoImpl(0x1d24b00); }
    }
    public static string GACHA_FAST_BUY_COST
    {
        [Rva(0x1d24920)] get { throw new NoImpl(0x1d24920); }
    }
    public static string GACHA_FAST_BUY_CRYSTAL_COST
    {
        [Rva(0x1d249c0)] get { throw new NoImpl(0x1d249c0); }
    }
    public static string GACHA_BUY_DIAMOND_SHARD
    {
        [Rva(0x1d24560)] get { throw new NoImpl(0x1d24560); }
    }
    public static string GACHA_USE_FAST_FINISH
    {
        [Rva(0x1d24d80)] get { throw new NoImpl(0x1d24d80); }
    }
    public static string GACHA_FAST_BUY_COST_NOT_ENOUGH
    {
        [Rva(0x1d24880)] get { throw new NoImpl(0x1d24880); }
    }
    public static string GACHA_NEWBEE_REOPENTIME
    {
        [Rva(0x1d24ce0)] get { throw new NoImpl(0x1d24ce0); }
    }
    public static string GACHA_GUARANTEEE_DRAW_COUNT
    {
        [Rva(0x1d24a60)] get { throw new NoImpl(0x1d24a60); }
    }
    public static string ERROR_GACHA_POOL_BANNED
    {
        [Rva(0x1d1ff60)] get { throw new NoImpl(0x1d1ff60); }
    }
    public static string ERROR_GACHA_DISPLAY_INTERNAL
    {
        [Rva(0x1d1fec0)] get { throw new NoImpl(0x1d1fec0); }
    }
    public static string ALERT_GACHA_DIAMOND_EXCHANGE_NOT_ENOUGHT
    {
        [Rva(0x1cffb20)] get { throw new NoImpl(0x1cffb20); }
    }
    public static string RECRUIT_BUILD_HIRE_OFFICE_POS
    {
        [Rva(0x1d2e880)] get { throw new NoImpl(0x1d2e880); }
    }
    public static string RECRUIT_COMBINE
    {
        [Rva(0x1d2eb00)] get { throw new NoImpl(0x1d2eb00); }
    }
    public static string RECRUIT_COMBINE_GACHA_TK_ITEM
    {
        [Rva(0x1d2e9c0)] get { throw new NoImpl(0x1d2e9c0); }
    }
    public static string RECRUIT_COMBINE_DIAMOND_SHD_ITEM
    {
        [Rva(0x1d2e920)] get { throw new NoImpl(0x1d2e920); }
    }
    public static string RECRUIT_COMBINE_ITEM_DIV
    {
        [Rva(0x1d2ea60)] get { throw new NoImpl(0x1d2ea60); }
    }
    public static string RECRUIT_UNLOCK_BUILD_SLOT
    {
        [Rva(0x1d2f1e0)] get { throw new NoImpl(0x1d2f1e0); }
    }
    public static string RECRUIT_SPECIAL_TAG
    {
        [Rva(0x1d2ee20)] get { throw new NoImpl(0x1d2ee20); }
    }
    public static string RECRUIT_STAR
    {
        [Rva(0x1d2f0a0)] get { throw new NoImpl(0x1d2f0a0); }
    }
    public static string RECRUIT_INSTANT_NOT_ENOUGH
    {
        [Rva(0x1d2eba0)] get { throw new NoImpl(0x1d2eba0); }
    }
    public static string BUILD_SLOT_UNLOCK_SUCC
    {
        [Rva(0x1d0fac0)] get { throw new NoImpl(0x1d0fac0); }
    }
    public static string RECRUIT_REFRESH_CONFIRM
    {
        [Rva(0x1d2ed80)] get { throw new NoImpl(0x1d2ed80); }
    }
    public static string RECRUIT_TIME_OUT
    {
        [Rva(0x1d2f140)] get { throw new NoImpl(0x1d2f140); }
    }
    public static string RECRUIT_SPECLIAL_TAG_CONFIRM
    {
        [Rva(0x1d2eec0)] get { throw new NoImpl(0x1d2eec0); }
    }
    public static string RECRUIT_SPECLIAL_TAG_TIME_CONFIRM
    {
        [Rva(0x1d2f000)] get { throw new NoImpl(0x1d2f000); }
    }
    public static string RECRUIT_SPECLIAL_TAG_REFRESH_CONFIRM
    {
        [Rva(0x1d2ef60)] get { throw new NoImpl(0x1d2ef60); }
    }
    public static string GACHA_DETAIL_PER_AVAIL
    {
        [Rva(0x1d246a0)] get { throw new NoImpl(0x1d246a0); }
    }
    public static string GACHA_DETAIL_UP_AVAIL
    {
        [Rva(0x1d24740)] get { throw new NoImpl(0x1d24740); }
    }
    public static string GACHA_DETAIL_CHAR_LIMITED
    {
        [Rva(0x1d24600)] get { throw new NoImpl(0x1d24600); }
    }
    public static string GACHA_DETAIL_WEIGHT_UP
    {
        [Rva(0x1d247e0)] get { throw new NoImpl(0x1d247e0); }
    }
    public static string TOAST_RECRUIT_REFRESH_TAG_SUC
    {
        [Rva(0x1d508e0)] get { throw new NoImpl(0x1d508e0); }
    }
    public static string TOAST_RECRUIT_ONLY_ACT_TAG
    {
        [Rva(0x1d50840)] get { throw new NoImpl(0x1d50840); }
    }
    public static string LIMIT_FREE_GACHA_CONFIRM
    {
        [Rva(0x1d29420)] get { throw new NoImpl(0x1d29420); }
    }
    public static string LIMIT_FREE_GACHA_DESC
    {
        [Rva(0x1d294c0)] get { throw new NoImpl(0x1d294c0); }
    }
    public static string FES_CLASSIC_GACHA_CHOOSE_CHAR_5_FORMAT
    {
        [Rva(0x1d223a0)] get { throw new NoImpl(0x1d223a0); }
    }
    public static string FES_CLASSIC_GACHA_CHOOSE_CHAR_6_FORMAT
    {
        [Rva(0x1d22440)] get { throw new NoImpl(0x1d22440); }
    }
    public static string FES_CLASSIC_GACHA_IN_SHOP
    {
        [Rva(0x1d224e0)] get { throw new NoImpl(0x1d224e0); }
    }
    public static string FES_CLASSIC_CHOOSE_CONFIRM_TIPS
    {
        [Rva(0x1d22260)] get { throw new NoImpl(0x1d22260); }
    }
    public static string FES_CLASSIC_CHOOSE_RULE_TYPE
    {
        [Rva(0x1d22300)] get { throw new NoImpl(0x1d22300); }
    }
    public static string FES_CLASSIC_CHOOSE_CONFIRM_BTN_CONFIRM
    {
        [Rva(0x1d221c0)] get { throw new NoImpl(0x1d221c0); }
    }
    public static string FES_CLASSIC_CHOOSE_CONFIRM_BTN_CANCEL
    {
        [Rva(0x1d22120)] get { throw new NoImpl(0x1d22120); }
    }
    public static string FES_CLASSIC_SHOP_JUMP_TO_GACHA_TOAST
    {
        [Rva(0x1d22580)] get { throw new NoImpl(0x1d22580); }
    }
    public static string SPECIAL_GACHA_JUMP_TO_GACHA_TOAST_SPLIT
    {
        [Rva(0x1d4ac60)] get { throw new NoImpl(0x1d4ac60); }
    }
    public static string SPECIAL_GACHA_JUMP_TO_GACHA_TOAST_NAME_FORMAT
    {
        [Rva(0x1d4abc0)] get { throw new NoImpl(0x1d4abc0); }
    }
    public static string SPECIAL_GACHA_JUMP_TO_GACHA_TOAST_FORMAT
    {
        [Rva(0x1d4ab20)] get { throw new NoImpl(0x1d4ab20); }
    }
    public static string SPECIAL_GACHA_CHOOSE_CONFIRM_BTN_CONFIRM
    {
        [Rva(0x1d4aa80)] get { throw new NoImpl(0x1d4aa80); }
    }
    public static string SPECIAL_GACHA_CHOOSE_CONFIRM_BTN_CANCEL
    {
        [Rva(0x1d4a9e0)] get { throw new NoImpl(0x1d4a9e0); }
    }
    public static string SPECIAL_GACHA_CHOOSE_CHAR_TITLE_FORMAT
    {
        [Rva(0x1d4a940)] get { throw new NoImpl(0x1d4a940); }
    }
    public static string ROGUELIKE_INIT_GAIN
    {
        [Rva(0x1d36300)] get { throw new NoImpl(0x1d36300); }
    }
    public static string ROGUELIKE_OTHER_MODE
    {
        [Rva(0x1d36d00)] get { throw new NoImpl(0x1d36d00); }
    }
    public static string ROGUELIKE_HAVE_ACTIVE_TOPIC
    {
        [Rva(0x1d361c0)] get { throw new NoImpl(0x1d361c0); }
    }
    public static string ROGUELIKE_INIT_RELIC_BORN
    {
        [Rva(0x1d364e0)] get { throw new NoImpl(0x1d364e0); }
    }
    public static string ROGUELIKE_INIT_REWARD
    {
        [Rva(0x1d36580)] get { throw new NoImpl(0x1d36580); }
    }
    public static string ROGUELIKE_INIT_RECRUIT_GRP
    {
        [Rva(0x1d363a0)] get { throw new NoImpl(0x1d363a0); }
    }
    public static string ROGUELIKE_INIT_RECRUIT
    {
        [Rva(0x1d36440)] get { throw new NoImpl(0x1d36440); }
    }
    public static string ROGUELIKE_INIT_STABLE_SQUAD
    {
        [Rva(0x1d36620)] get { throw new NoImpl(0x1d36620); }
    }
    public static string ROGUELIKE_INIT_EXPLORE_TOOL
    {
        [Rva(0x1d36260)] get { throw new NoImpl(0x1d36260); }
    }
    public static string ROGUELIKE_RT_SELECT
    {
        [Rva(0x1d37480)] get { throw new NoImpl(0x1d37480); }
    }
    public static string ROGUELIKE_RELIC_SELECT
    {
        [Rva(0x1d36f80)] get { throw new NoImpl(0x1d36f80); }
    }
    public static string ROGUELIKE_EXPLORE_TOOL_SELECT
    {
        [Rva(0x1d35b80)] get { throw new NoImpl(0x1d35b80); }
    }
    public static string ROGUELIKE_GAME_BANK_WITHDRAW_COST
    {
        [Rva(0x1d35d60)] get { throw new NoImpl(0x1d35d60); }
    }
    public static string ROGUELIKE_SHOP_SLOT_LOCK
    {
        [Rva(0x1d38060)] get { throw new NoImpl(0x1d38060); }
    }
    public static string ROGUELIKE_SHOP_SLOT_LOCK_CLOSED
    {
        [Rva(0x1d37fc0)] get { throw new NoImpl(0x1d37fc0); }
    }
    public static string ROGUELIKE_SHOP_WITHDRAWL_TIPS
    {
        [Rva(0x1d38100)] get { throw new NoImpl(0x1d38100); }
    }
    public static string ROGUELIKE_SHOP_REFRESH_SUCCESS_TOAST
    {
        [Rva(0x1d37d40)] get { throw new NoImpl(0x1d37d40); }
    }
    public static string ROGUELIKE_SHOP_RECYCLE_COUNT_FORMAT
    {
        [Rva(0x1d37c00)] get { throw new NoImpl(0x1d37c00); }
    }
    public static string ROGUELIKE_SHOP_CONFIRM_BUY_VALID
    {
        [Rva(0x1d37a20)] get { throw new NoImpl(0x1d37a20); }
    }
    public static string ROGUELIKE_SHOP_CONFIRM_BUY_INVALID_FORMAT
    {
        [Rva(0x1d37980)] get { throw new NoImpl(0x1d37980); }
    }
    public static string ROGUELIKE_SHOP_CONFIRM_BUY_INVALID_FORMAT_GOLD
    {
        [Rva(0x1d378e0)] get { throw new NoImpl(0x1d378e0); }
    }
    public static string ROGUELIKE_SHOP_CONFIRM_RECYCLE_VALID
    {
        [Rva(0x1d37b60)] get { throw new NoImpl(0x1d37b60); }
    }
    public static string ROGUELIKE_SHOP_CONFIRM_RECYCLE_INVALID
    {
        [Rva(0x1d37ac0)] get { throw new NoImpl(0x1d37ac0); }
    }
    public static string ROGUELIKE_SHOP_REFRESH_TIP_WITHOUT_COST
    {
        [Rva(0x1d37de0)] get { throw new NoImpl(0x1d37de0); }
    }
    public static string ROGUELIKE_SHOP_REFRESH_TIP_WITH_COST_FREE_FORMAT
    {
        [Rva(0x1d37f20)] get { throw new NoImpl(0x1d37f20); }
    }
    public static string ROGUELIKE_SHOP_REFRESH_TIP_WITH_COST_FORMAT
    {
        [Rva(0x1d37e80)] get { throw new NoImpl(0x1d37e80); }
    }
    public static string ROGUELIKE_SHOP_REFRESH_REMAIN_COUNT_FORMAT
    {
        [Rva(0x1d37ca0)] get { throw new NoImpl(0x1d37ca0); }
    }
    public static string ROGUELIKE_HARD_MODE_UNLOCK_HINT
    {
        [Rva(0x1d36120)] get { throw new NoImpl(0x1d36120); }
    }
    public static string ROGUELIKE_BANK_INVEST_MAX
    {
        [Rva(0x1d34820)] get { throw new NoImpl(0x1d34820); }
    }
    public static string ROGUELIKE_BANK_INVEST_TOAST
    {
        [Rva(0x1d348c0)] get { throw new NoImpl(0x1d348c0); }
    }
    public static string ROGUELIKE_BANK_REWARD_TOAST
    {
        [Rva(0x1d34960)] get { throw new NoImpl(0x1d34960); }
    }
    public static string ROGUELIKE_BANK_WITHDRAW_TOAST
    {
        [Rva(0x1d34a00)] get { throw new NoImpl(0x1d34a00); }
    }
    public static string ROGUELIKE_COMMON_COST_COUNT_FORMAT
    {
        [Rva(0x1d35180)] get { throw new NoImpl(0x1d35180); }
    }
    public static string ROGUELIKE_UPGRADABLE_CHARACTER
    {
        [Rva(0x1d3a540)] get { throw new NoImpl(0x1d3a540); }
    }
    public static string ROGUELIKE_RECRUIT_SIMILAR_CHARACTER
    {
        [Rva(0x1d36e40)] get { throw new NoImpl(0x1d36e40); }
    }
    public static string ROGUELIKE_STASHED_RECRUIT_TICKET_SIMILAR_CHARACTER
    {
        [Rva(0x1d38380)] get { throw new NoImpl(0x1d38380); }
    }
    public static string ROGUELIKE_STASHED_RECRUIT_TICKET_COST_ADD
    {
        [Rva(0x1d382e0)] get { throw new NoImpl(0x1d382e0); }
    }
    public static string ROGUELIKE_STASHED_RECRUIT_TICKET_USE_DEFAULT_EMPTY_TIPS
    {
        [Rva(0x1d384c0)] get { throw new NoImpl(0x1d384c0); }
    }
    public static string ROGUELIKE_STASHED_RECRUIT_TICKET_USE_DEFAULT_USE_LIMIT_FORMAT
    {
        [Rva(0x1d38560)] get { throw new NoImpl(0x1d38560); }
    }
    public static string ROGUELIKE_STASHED_RECRUIT_TICKET_USE_DEFAULT_CONFIRM_TOAST
    {
        [Rva(0x1d38420)] get { throw new NoImpl(0x1d38420); }
    }
    public static string ROGUELIKE_CHOICE_STASHED_RECRUIT_HINT_TIP
    {
        [Rva(0x1d35040)] get { throw new NoImpl(0x1d35040); }
    }
    public static string ROGUELIKE_EFFECTIVE_CHARACTER
    {
        [Rva(0x1d35680)] get { throw new NoImpl(0x1d35680); }
    }
    public static string ROGUELIKE_REPLACE_TRAP_TIP
    {
        [Rva(0x1d37020)] get { throw new NoImpl(0x1d37020); }
    }
    public static string ROGUELIKE_NOT_ENOUGH_ITEM
    {
        [Rva(0x1d36c60)] get { throw new NoImpl(0x1d36c60); }
    }
    public static string ROGUELIKE_DISCARD_RECRUIT_TICKET
    {
        [Rva(0x1d354a0)] get { throw new NoImpl(0x1d354a0); }
    }
    public static string ROGUELIKE_DISCARD_UPGRADE_TICKET
    {
        [Rva(0x1d35540)] get { throw new NoImpl(0x1d35540); }
    }
    public static string ROGUELIKE_NEXT_LEVEL
    {
        [Rva(0x1d36bc0)] get { throw new NoImpl(0x1d36bc0); }
    }
    public static string ROGUELIKE_NEXT_LEVEL_MAX
    {
        [Rva(0x1d36b20)] get { throw new NoImpl(0x1d36b20); }
    }
    public static string ROGUELIKE_POP_ADD_TEXT
    {
        [Rva(0x1d36da0)] get { throw new NoImpl(0x1d36da0); }
    }
    public static string ROGUELIKE_SQUAD_ADD_TEXT
    {
        [Rva(0x1d381a0)] get { throw new NoImpl(0x1d381a0); }
    }
    public static string ROGUELIKE_MAX_HP_ADD_TEXT
    {
        [Rva(0x1d368a0)] get { throw new NoImpl(0x1d368a0); }
    }
    public static string ROGUELIKE_UPGARDE
    {
        [Rva(0x1d3a4a0)] get { throw new NoImpl(0x1d3a4a0); }
    }
    public static string ROGUELIKE_DISABLE_SKILL_EVOLVE
    {
        [Rva(0x1d35360)] get { throw new NoImpl(0x1d35360); }
    }
    public static string ROGUELIKE_DISABLE_SKILL_UPGRADE
    {
        [Rva(0x1d35400)] get { throw new NoImpl(0x1d35400); }
    }
    public static string ROGUELIKE_LEVEL_LIMITED
    {
        [Rva(0x1d36760)] get { throw new NoImpl(0x1d36760); }
    }
    public static string ROGUELIKE_LEVEL_MAX
    {
        [Rva(0x1d36800)] get { throw new NoImpl(0x1d36800); }
    }
    public static string ROGUELIKE_RECRUIT
    {
        [Rva(0x1d36ee0)] get { throw new NoImpl(0x1d36ee0); }
    }
    public static string ROGUELIKE_GET
    {
        [Rva(0x1d35e00)] get { throw new NoImpl(0x1d35e00); }
    }
    public static string ROGUELIKE_EXCHANGE
    {
        [Rva(0x1d35860)] get { throw new NoImpl(0x1d35860); }
    }
    public static string ROGUELIKE_SWAP
    {
        [Rva(0x1d387e0)] get { throw new NoImpl(0x1d387e0); }
    }
    public static string ROGUELIKE_CHOOSE
    {
        [Rva(0x1d350e0)] get { throw new NoImpl(0x1d350e0); }
    }
    public static string ROGUELIKE_TAKE
    {
        [Rva(0x1d38880)] get { throw new NoImpl(0x1d38880); }
    }
    public static string ROGUELIKE_GAIN_ITEM
    {
        [Rva(0x1d35cc0)] get { throw new NoImpl(0x1d35cc0); }
    }
    public static string ROGUELIKE_GIVE_UP_REWARD
    {
        [Rva(0x1d36080)] get { throw new NoImpl(0x1d36080); }
    }
    public static string ROGUELIKE_EXIT_SHOP
    {
        [Rva(0x1d35900)] get { throw new NoImpl(0x1d35900); }
    }
    public static string ROGUELIKE_START_BATTLE_WITH_NO_CHARACTER
    {
        [Rva(0x1d38240)] get { throw new NoImpl(0x1d38240); }
    }
    public static string ROGUELIKE_GIVE_UP_BATTLE
    {
        [Rva(0x1d35fe0)] get { throw new NoImpl(0x1d35fe0); }
    }
    public static string ROGUELIKE_GIVE_UP_BATTLE_CHALLENGE
    {
        [Rva(0x1d35ea0)] get { throw new NoImpl(0x1d35ea0); }
    }
    public static string ROGUELIKE_GIVE_UP_BATTLE_CONTINUE
    {
        [Rva(0x1d35f40)] get { throw new NoImpl(0x1d35f40); }
    }
    public static string ROGUELIKE_DUEL_START_BATTLE_NOT_FULL
    {
        [Rva(0x1d355e0)] get { throw new NoImpl(0x1d355e0); }
    }
    public static string ROGUELIKE_DEIFY_START_BATTLE_NOT_FULL
    {
        [Rva(0x1d352c0)] get { throw new NoImpl(0x1d352c0); }
    }
    public static string ROGUE_5_DEIFY_GIVE_UP_BATTLE
    {
        [Rva(0x1d3afe0)] get { throw new NoImpl(0x1d3afe0); }
    }
    public static string ROGUELIKE_ZONE_GIVE_UP_BATTLE_CONTINUE
    {
        [Rva(0x1d3a680)] get { throw new NoImpl(0x1d3a680); }
    }
    public static string ROGUELIKE_STEAL_GOLD
    {
        [Rva(0x1d38740)] get { throw new NoImpl(0x1d38740); }
    }
    public static string ROGUELIKE_ACTIVE_TOOL_DESC
    {
        [Rva(0x1d346e0)] get { throw new NoImpl(0x1d346e0); }
    }
    public static string ROGUELIKE_TOPIC_PINNED_TOAST
    {
        [Rva(0x1d3a0e0)] get { throw new NoImpl(0x1d3a0e0); }
    }
    public static string ROGUELIKE_TOPIC_UNPINNED_TOAST
    {
        [Rva(0x1d3a360)] get { throw new NoImpl(0x1d3a360); }
    }
    public static string ROGUELIKE_TOPIC_PIN_REPLACE_TOAST
    {
        [Rva(0x1d3a180)] get { throw new NoImpl(0x1d3a180); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_SQUAD_TASK_COMPLETED
    {
        [Rva(0x1d39b40)] get { throw new NoImpl(0x1d39b40); }
    }
    public static string ROGUELIKE_ENTRY_HAS_ON_BATTLE_TOAST
    {
        [Rva(0x1d357c0)] get { throw new NoImpl(0x1d357c0); }
    }
    public static string ROGUELIKE_REWARD_TREASURE_DICE_NO_ENOUGH_TIPS
    {
        [Rva(0x1d37160)] get { throw new NoImpl(0x1d37160); }
    }
    public static string ROGUELIKE_REWARD_TREASURE_KEY_NO_ENOUGH_TIPS
    {
        [Rva(0x1d37200)] get { throw new NoImpl(0x1d37200); }
    }
    public static string ROGUELIKE_BATTLE_PASS_DETAIL_PROMOTE_CAPTION
    {
        [Rva(0x1d34b40)] get { throw new NoImpl(0x1d34b40); }
    }
    public static string ROGUELIKE_BATTLE_PASS_EXPAND_CAPTION
    {
        [Rva(0x1d34be0)] get { throw new NoImpl(0x1d34be0); }
    }
    public static string ROGUELIKE_BATTLE_PASS_NEXT_EXPAND_HINT
    {
        [Rva(0x1d34c80)] get { throw new NoImpl(0x1d34c80); }
    }
    public static string ROGUELIKE_WITHDRAWL_ENTRY_MAX_TIPS
    {
        [Rva(0x1d3a5e0)] get { throw new NoImpl(0x1d3a5e0); }
    }
    public static string ROGUELIKE_BATTLE_PASS_DETAIL_NORMAL_MODE_CAPTION
    {
        [Rva(0x1d34aa0)] get { throw new NoImpl(0x1d34aa0); }
    }
    public static string ROGUELIKE_CHALLENGE_BOOK_LOCKED_ENTRY_HINT
    {
        [Rva(0x1d34dc0)] get { throw new NoImpl(0x1d34dc0); }
    }
    public static string ROGUELIKE_CHALLENGE_BOOK_LOCKED_ITEM_HINT
    {
        [Rva(0x1d34e60)] get { throw new NoImpl(0x1d34e60); }
    }
    public static string ROGUELIKE_REWARD_LOSE_HP_TITLE
    {
        [Rva(0x1d370c0)] get { throw new NoImpl(0x1d370c0); }
    }
    public static string ROGUELIKE_COMMON_I18N_COMMA_SPLIT
    {
        [Rva(0x1d35220)] get { throw new NoImpl(0x1d35220); }
    }
    public static string ROGUELIKE_SEED_INPUT_PLACE_HOLDER
    {
        [Rva(0x1d37840)] get { throw new NoImpl(0x1d37840); }
    }
    public static string ROGUELIKE_STASH_TICKET_FORMAT
    {
        [Rva(0x1d38600)] get { throw new NoImpl(0x1d38600); }
    }
    public static string ROGUELIKE_STASH_TICKET_FULL
    {
        [Rva(0x1d386a0)] get { throw new NoImpl(0x1d386a0); }
    }
    public static string RL02_MUTATION_DESC
    {
        [Rva(0x1d30680)] get { throw new NoImpl(0x1d30680); }
    }
    public static string RL02_MUTATION_DESC_SEPARATOR
    {
        [Rva(0x1d305e0)] get { throw new NoImpl(0x1d305e0); }
    }
    public static string ROGUELIKE_SACRIFICE_DEFAULT_NAME
    {
        [Rva(0x1d37520)] get { throw new NoImpl(0x1d37520); }
    }
    public static string ROGUELIKE_SACRIFICE_DEFAULT_USAGE
    {
        [Rva(0x1d375c0)] get { throw new NoImpl(0x1d375c0); }
    }
    public static string ROGUELIKE_SACRIFICE_EMPTY_TIP
    {
        [Rva(0x1d37660)] get { throw new NoImpl(0x1d37660); }
    }
    public static string ROGUELIKE_SACRIFICE_REQUIRE_SELECT_TIPS
    {
        [Rva(0x1d37700)] get { throw new NoImpl(0x1d37700); }
    }
    public static string ROGUELIKE_SACRIFICE_USAGE_WITH_COST_TIPS_FORMAT
    {
        [Rva(0x1d377a0)] get { throw new NoImpl(0x1d377a0); }
    }
    public static string ROGUELIKE_MENU_TASK_NORMAL_DESC
    {
        [Rva(0x1d369e0)] get { throw new NoImpl(0x1d369e0); }
    }
    public static string ROGUELIKE_MENU_TASK_COMPLETED_DESC
    {
        [Rva(0x1d36940)] get { throw new NoImpl(0x1d36940); }
    }
    public static string ROGUELIKE_MENU_TASK_RECEIVE_INVALID
    {
        [Rva(0x1d36a80)] get { throw new NoImpl(0x1d36a80); }
    }
    public static string RL02_EXPEDITION_SELECT_DESC_NO_MUTATION
    {
        [Rva(0x1d30540)] get { throw new NoImpl(0x1d30540); }
    }
    public static string RL_EXPEDITION_RETURN_DETAIL_REWARD_ITEM
    {
        [Rva(0x1d34140)] get { throw new NoImpl(0x1d34140); }
    }
    public static string RL_EXPEDITION_RETURN_ITEM_SPLIT
    {
        [Rva(0x1d341e0)] get { throw new NoImpl(0x1d341e0); }
    }
    public static string RL_EXPEDITION_RETURN_TITLE
    {
        [Rva(0x1d34280)] get { throw new NoImpl(0x1d34280); }
    }
    public static string RL_TRAVEL_RETURN_TITLE
    {
        [Rva(0x1d34640)] get { throw new NoImpl(0x1d34640); }
    }
    public static string RL02_EXPEDITION_SELECT_DESC_MUTATION
    {
        [Rva(0x1d304a0)] get { throw new NoImpl(0x1d304a0); }
    }
    public static string RL02_EXPEDITION_SELECT_DESC_EVOLUTION
    {
        [Rva(0x1d30400)] get { throw new NoImpl(0x1d30400); }
    }
    public static string ROGUELIKE_EXPEDITION_EMPTY_TIP
    {
        [Rva(0x1d35a40)] get { throw new NoImpl(0x1d35a40); }
    }
    public static string ROGUELIKE_EXPEDITION_REQUIRE_SELECT_TIPS
    {
        [Rva(0x1d35ae0)] get { throw new NoImpl(0x1d35ae0); }
    }
    public static string ROGUELIKE_EXPEDITION_COST_TIPS_FORMAT
    {
        [Rva(0x1d359a0)] get { throw new NoImpl(0x1d359a0); }
    }
    public static string RL02_SHOP_DICE_COUNT_LACK_TOAST
    {
        [Rva(0x1d30720)] get { throw new NoImpl(0x1d30720); }
    }
    public static string RL_SHOP_REFRESH_COUNT_LACK_TOAST
    {
        [Rva(0x1d345a0)] get { throw new NoImpl(0x1d345a0); }
    }
    public static string RL_SHOP_REFRESH_COST_LACK_TOAST
    {
        [Rva(0x1d34500)] get { throw new NoImpl(0x1d34500); }
    }
    public static string ROGUELIKE_BUFF_TOAST_NAME_SEPARATOR
    {
        [Rva(0x1d34d20)] get { throw new NoImpl(0x1d34d20); }
    }
    public static string RL_EXPEDITION_CHOICE_TIP
    {
        [Rva(0x1d340a0)] get { throw new NoImpl(0x1d340a0); }
    }
    public static string RL_SACRIFICE_CHOICE_TIP
    {
        [Rva(0x1d34460)] get { throw new NoImpl(0x1d34460); }
    }
    public static string RL_HP_CHOICE_TIP
    {
        [Rva(0x1d34320)] get { throw new NoImpl(0x1d34320); }
    }
    public static string RL_KEY_ITEM_NOT_ENOUGH
    {
        [Rva(0x1d343c0)] get { throw new NoImpl(0x1d343c0); }
    }
    public static string RL02_SHOP_REFRESH_TIP
    {
        [Rva(0x1d307c0)] get { throw new NoImpl(0x1d307c0); }
    }
    public static string RL03_CHALLENGE_MODE_DETAIL_TARGET_PREFIX_FORMAT
    {
        [Rva(0x1d30860)] get { throw new NoImpl(0x1d30860); }
    }
    public static string RL03_SACRIFICE_TOTEM_CHOICE_TIP
    {
        [Rva(0x1d30cc0)] get { throw new NoImpl(0x1d30cc0); }
    }
    public static string RL03_COST_TEXT
    {
        [Rva(0x1d309a0)] get { throw new NoImpl(0x1d309a0); }
    }
    public static string RL03_VISION_CHOICE_TIP
    {
        [Rva(0x1d313a0)] get { throw new NoImpl(0x1d313a0); }
    }
    public static string RL03_VISION_MAX_TIP
    {
        [Rva(0x1d31440)] get { throw new NoImpl(0x1d31440); }
    }
    public static string RL03_SHOP_WITHDRAWL_TIPS
    {
        [Rva(0x1d30f40)] get { throw new NoImpl(0x1d30f40); }
    }
    public static string RL03_CHAOS_CHOICE_TIP
    {
        [Rva(0x1d30900)] get { throw new NoImpl(0x1d30900); }
    }
    public static string RL03_GET_TOTEM_CHOICE_TIP
    {
        [Rva(0x1d30ae0)] get { throw new NoImpl(0x1d30ae0); }
    }
    public static string RL03_OUTER_BUFF_EFFECTIVE_GRADE
    {
        [Rva(0x1d30b80)] get { throw new NoImpl(0x1d30b80); }
    }
    public static string RL03_OUTER_BUFF_SUMMARY_COUNT_FORMAT
    {
        [Rva(0x1d30c20)] get { throw new NoImpl(0x1d30c20); }
    }
    public static string RL03_SACRIFICE_TOTEM_EMPTY_TIP
    {
        [Rva(0x1d30e00)] get { throw new NoImpl(0x1d30e00); }
    }
    public static string RL03_SACRIFICE_TOTEM_DEFAULT_NAME
    {
        [Rva(0x1d30d60)] get { throw new NoImpl(0x1d30d60); }
    }
    public static string RL03_TOTEM_SELECT_DESC
    {
        [Rva(0x1d31300)] get { throw new NoImpl(0x1d31300); }
    }
    public static string RL03_SHOP_REFRESH_TIP
    {
        [Rva(0x1d30ea0)] get { throw new NoImpl(0x1d30ea0); }
    }
    public static string RL03_TOTEM_CANT_USE_TOAST
    {
        [Rva(0x1d30fe0)] get { throw new NoImpl(0x1d30fe0); }
    }
    public static string RL03_TOTEM_PREDICT_TOAST
    {
        [Rva(0x1d31260)] get { throw new NoImpl(0x1d31260); }
    }
    public static string RL03_TOTEM_ONLY_DISPLAY_TOAST
    {
        [Rva(0x1d311c0)] get { throw new NoImpl(0x1d311c0); }
    }
    public static string RL03_TOTEM_CONFIRM_DEFAULT
    {
        [Rva(0x1d31080)] get { throw new NoImpl(0x1d31080); }
    }
    public static string RL03_TOTEM_CONFIRM_NEED_NODE
    {
        [Rva(0x1d31120)] get { throw new NoImpl(0x1d31120); }
    }
    public static string RL03_DIFF_RULE_ACTIVE_GRADE
    {
        [Rva(0x1d30a40)] get { throw new NoImpl(0x1d30a40); }
    }
    public static string RL04_FRAGMENT_DROP_TOAST
    {
        [Rva(0x1d32200)] get { throw new NoImpl(0x1d32200); }
    }
    public static string RL04_FRAGMENT_USE_INSPIRATION_TOAST
    {
        [Rva(0x1d32660)] get { throw new NoImpl(0x1d32660); }
    }
    public static string RL04_FRAGMENT_INSPIRATION_COVER_TOAST
    {
        [Rva(0x1d323e0)] get { throw new NoImpl(0x1d323e0); }
    }
    public static string RL04_FRAGMENT_CHECK_ONLY_TOAST
    {
        [Rva(0x1d32020)] get { throw new NoImpl(0x1d32020); }
    }
    public static string RL04_FRAGMENT_HINT_LIMIT_WEIGHT
    {
        [Rva(0x1d322a0)] get { throw new NoImpl(0x1d322a0); }
    }
    public static string RL04_FRAGMENT_HINT_OVER_WEIGHT
    {
        [Rva(0x1d32340)] get { throw new NoImpl(0x1d32340); }
    }
    public static string RL04_FRAGMENT_CHOICE_HINT_LIMIT_WEIGHT
    {
        [Rva(0x1d320c0)] get { throw new NoImpl(0x1d320c0); }
    }
    public static string RL04_FRAGMENT_CHOICE_HINT_OVER_WEIGHT
    {
        [Rva(0x1d32160)] get { throw new NoImpl(0x1d32160); }
    }
    public static string RL04_FRAGMENT_CHAR_SELECT_DESC
    {
        [Rva(0x1d31f80)] get { throw new NoImpl(0x1d31f80); }
    }
    public static string RL04_MENU_STATUS_BAR_WEIGHT
    {
        [Rva(0x1d32840)] get { throw new NoImpl(0x1d32840); }
    }
    public static string ROGUELIKE_ROLL_NODE_DIALOG_DESC
    {
        [Rva(0x1d372a0)] get { throw new NoImpl(0x1d372a0); }
    }
    public static string ROGUELIKE_ROLL_NODE_DIALOG_FREE_DESC
    {
        [Rva(0x1d37340)] get { throw new NoImpl(0x1d37340); }
    }
    public static string ROGUELIKE_ROLL_NODE_LEFT_COUNT
    {
        [Rva(0x1d373e0)] get { throw new NoImpl(0x1d373e0); }
    }
    public static string RL04_SHOP_REFRESH_TIP
    {
        [Rva(0x1d32f20)] get { throw new NoImpl(0x1d32f20); }
    }
    public static string RL04_SHOP_WITHDRAW_TIPS
    {
        [Rva(0x1d32fc0)] get { throw new NoImpl(0x1d32fc0); }
    }
    public static string ROGUELIKE_ITEM_OBTAIN_COUNT
    {
        [Rva(0x1d366c0)] get { throw new NoImpl(0x1d366c0); }
    }
    public static string RL04_MENU_DISASTER_STEP
    {
        [Rva(0x1d327a0)] get { throw new NoImpl(0x1d327a0); }
    }
    public static string RL04_MENU_WINDOW_DISASTER_STEP
    {
        [Rva(0x1d328e0)] get { throw new NoImpl(0x1d328e0); }
    }
    public static string RL04_NODE_UPGRADE_ITEM_COST_STR
    {
        [Rva(0x1d32b60)] get { throw new NoImpl(0x1d32b60); }
    }
    public static string RL04_NODE_UPGRADE_ITEM_CNT_STR
    {
        [Rva(0x1d32ac0)] get { throw new NoImpl(0x1d32ac0); }
    }
    public static string RL04_NODE_UPGRADE_BTN_PERM_NAME
    {
        [Rva(0x1d32980)] get { throw new NoImpl(0x1d32980); }
    }
    public static string RL04_NODE_UPGRADE_BTN_TEMP_NAME
    {
        [Rva(0x1d32a20)] get { throw new NoImpl(0x1d32a20); }
    }
    public static string RL04_PERM_NODE_UPGRADE_TOAST_STR
    {
        [Rva(0x1d32ca0)] get { throw new NoImpl(0x1d32ca0); }
    }
    public static string RL04_TEMP_NODE_UPGRADE_TOAST_STR
    {
        [Rva(0x1d33060)] get { throw new NoImpl(0x1d33060); }
    }
    public static string RL04_NODE_UPGRADE_ITEM_LACK_STR
    {
        [Rva(0x1d32c00)] get { throw new NoImpl(0x1d32c00); }
    }
    public static string ROGUELIKE_FRAGMENT_COST_KEY_DESC
    {
        [Rva(0x1d35c20)] get { throw new NoImpl(0x1d35c20); }
    }
    public static string RL04_FRAGMENT_NO_ENOUGH_KEY
    {
        [Rva(0x1d32480)] get { throw new NoImpl(0x1d32480); }
    }
    public static string RL04_FRAGMENT_OVER_WEIGHT_TO_MOVE
    {
        [Rva(0x1d32520)] get { throw new NoImpl(0x1d32520); }
    }
    public static string RL04_FRAGMENT_REWARD_SELECT_DESC
    {
        [Rva(0x1d325c0)] get { throw new NoImpl(0x1d325c0); }
    }
    public static string RL04_DIFF_RULE_ACTIVE_GRADE
    {
        [Rva(0x1d31e40)] get { throw new NoImpl(0x1d31e40); }
    }
    public static string RL04_TRAVEL_TOAST_SEPARATOR
    {
        [Rva(0x1d33100)] get { throw new NoImpl(0x1d33100); }
    }
    public static string RL04_ALCHEMY_GROUP_TITLE
    {
        [Rva(0x1d31760)] get { throw new NoImpl(0x1d31760); }
    }
    public static string RL04_ALCHEMY_TIPS
    {
        [Rva(0x1d31da0)] get { throw new NoImpl(0x1d31da0); }
    }
    public static string RL04_ALCHEMY_TIPS_1
    {
        [Rva(0x1d31d00)] get { throw new NoImpl(0x1d31d00); }
    }
    public static string RL04_ALCHEMY_RESULT_NORMAL
    {
        [Rva(0x1d319e0)] get { throw new NoImpl(0x1d319e0); }
    }
    public static string RL04_ALCHEMY_RESULT_FAIL
    {
        [Rva(0x1d318a0)] get { throw new NoImpl(0x1d318a0); }
    }
    public static string RL04_ALCHEMY_RESULT_SSR
    {
        [Rva(0x1d31b20)] get { throw new NoImpl(0x1d31b20); }
    }
    public static string RL04_ALCHEMY_RESULT_NORMAL_MULTI_CHOICE
    {
        [Rva(0x1d31940)] get { throw new NoImpl(0x1d31940); }
    }
    public static string RL04_ALCHEMY_RESULT_SSR_MULTI_CHOICE
    {
        [Rva(0x1d31a80)] get { throw new NoImpl(0x1d31a80); }
    }
    public static string RL04_ALCHEMY_IS_IN_DISASTER_TOAST
    {
        [Rva(0x1d31800)] get { throw new NoImpl(0x1d31800); }
    }
    public static string RL04_ALCHEMY_START_BTN_IS_IN_DISASTER_TOAST
    {
        [Rva(0x1d31bc0)] get { throw new NoImpl(0x1d31bc0); }
    }
    public static string RL04_ALCHEMY_START_BTN_NOT_READY_TOAST
    {
        [Rva(0x1d31c60)] get { throw new NoImpl(0x1d31c60); }
    }
    public static string RL04_ALCHEMY_FORECAST_REWARD_TIPS_NOT_READY
    {
        [Rva(0x1d31580)] get { throw new NoImpl(0x1d31580); }
    }
    public static string RL04_ALCHEMY_FORECAST_REWARD_TIPS_NORMAL
    {
        [Rva(0x1d314e0)] get { throw new NoImpl(0x1d314e0); }
    }
    public static string RL04_ALCHEMY_FORECAST_REWARD_TIPS_RARE
    {
        [Rva(0x1d31620)] get { throw new NoImpl(0x1d31620); }
    }
    public static string RL04_ALCHEMY_FORECAST_REWARD_TIPS_SSR
    {
        [Rva(0x1d316c0)] get { throw new NoImpl(0x1d316c0); }
    }
    public static string ROGUE_ARCHIVE_DISASTER_LOCKED_DESC
    {
        [Rva(0x1d3c020)] get { throw new NoImpl(0x1d3c020); }
    }
    public static string ROGUE_ARCHIVE_DISASTER_LOCKED_EFFECT
    {
        [Rva(0x1d3c0c0)] get { throw new NoImpl(0x1d3c0c0); }
    }
    public static string RL04_FRAGMENT_WEIGHT_DIALOG_HEAVY_DEBUFF_FORMAT
    {
        [Rva(0x1d32700)] get { throw new NoImpl(0x1d32700); }
    }
    public static string RL04_DISASTER_TOAST_NAME
    {
        [Rva(0x1d31ee0)] get { throw new NoImpl(0x1d31ee0); }
    }
    public static string RL04_ROLL_NODE_NO_COUNT_TOAST
    {
        [Rva(0x1d32d40)] get { throw new NoImpl(0x1d32d40); }
    }
    public static string RL04_ROLL_NODE_NO_ITEM_TOAST
    {
        [Rva(0x1d32de0)] get { throw new NoImpl(0x1d32de0); }
    }
    public static string RL04_ROLL_NODE_SUCC_TOAST
    {
        [Rva(0x1d32e80)] get { throw new NoImpl(0x1d32e80); }
    }
    public static string RL05_ROLL_NODE_SUCC_TOAST
    {
        [Rva(0x1d339c0)] get { throw new NoImpl(0x1d339c0); }
    }
    public static string RL05_ROLL_NODE_ROLL_CONFIRM_DIALOG_DESC
    {
        [Rva(0x1d33880)] get { throw new NoImpl(0x1d33880); }
    }
    public static string RL05_ROLL_NODE_ROLL_CONFIRM_DIALOG_LEFT_COUNT
    {
        [Rva(0x1d33920)] get { throw new NoImpl(0x1d33920); }
    }
    public static string RL05_SKY_NODE_UNLOCK
    {
        [Rva(0x1d33e20)] get { throw new NoImpl(0x1d33e20); }
    }
    public static string RL05_CAN_NOT_REDRAW_COPPER
    {
        [Rva(0x1d331a0)] get { throw new NoImpl(0x1d331a0); }
    }
    public static string RL05_DIVINATION_KIT_NOT_ENOUGH
    {
        [Rva(0x1d332e0)] get { throw new NoImpl(0x1d332e0); }
    }
    public static string RL05_SWAP_COPPER_EMPTY
    {
        [Rva(0x1d33f60)] get { throw new NoImpl(0x1d33f60); }
    }
    public static string RL05_SWAP_DRAWN_COPPER
    {
        [Rva(0x1d34000)] get { throw new NoImpl(0x1d34000); }
    }
    public static string RL05_SWAP_COPPER_CHECK_TIPS
    {
        [Rva(0x1d33ec0)] get { throw new NoImpl(0x1d33ec0); }
    }
    public static string RL05_GIVE_UP_SWAP_COPPER_TIPS
    {
        [Rva(0x1d33380)] get { throw new NoImpl(0x1d33380); }
    }
    public static string RL05_REDRAW_COPPER_FREE_TIPS
    {
        [Rva(0x1d337e0)] get { throw new NoImpl(0x1d337e0); }
    }
    public static string RL05_REDRAW_COPPER_COST_TIPS
    {
        [Rva(0x1d33740)] get { throw new NoImpl(0x1d33740); }
    }
    public static string RL05_REDRAW_COPPER_ADD_COST_TIPS
    {
        [Rva(0x1d336a0)] get { throw new NoImpl(0x1d336a0); }
    }
    public static string RL05_NODE_UNLOCK_COPPER_FREE_MOVE_TIPS
    {
        [Rva(0x1d33560)] get { throw new NoImpl(0x1d33560); }
    }
    public static string RL05_NODE_UNLOCK_COPPER_LEFT_TIPS
    {
        [Rva(0x1d33600)] get { throw new NoImpl(0x1d33600); }
    }
    public static string RL05_COPPER_PACKAGE_DETAIL_REDRAW_CNT
    {
        [Rva(0x1d33240)] get { throw new NoImpl(0x1d33240); }
    }
    public static string RL05_SKY_NODE_LOCKED
    {
        [Rva(0x1d33b00)] get { throw new NoImpl(0x1d33b00); }
    }
    public static string RL05_SKY_NODE_CLOSED
    {
        [Rva(0x1d33a60)] get { throw new NoImpl(0x1d33a60); }
    }
    public static string RL05_SKY_NODE_SHOP_EMPTY
    {
        [Rva(0x1d33d80)] get { throw new NoImpl(0x1d33d80); }
    }
    public static string RL05_SKY_NODE_SHOP_EMPTY_COST
    {
        [Rva(0x1d33c40)] get { throw new NoImpl(0x1d33c40); }
    }
    public static string RL05_SKY_NODE_SHOP_EMPTY_CNT
    {
        [Rva(0x1d33ba0)] get { throw new NoImpl(0x1d33ba0); }
    }
    public static string RL05_SKY_NODE_SHOP_EMPTY_NONE
    {
        [Rva(0x1d33ce0)] get { throw new NoImpl(0x1d33ce0); }
    }
    public static string ROGUE_5_CHOICE_CANDLE_HINT_TIP
    {
        [Rva(0x1d3ad60)] get { throw new NoImpl(0x1d3ad60); }
    }
    public static string ROGUE_5_CHOICE_CANDLED_CHAR_HINT_TIP
    {
        [Rva(0x1d3acc0)] get { throw new NoImpl(0x1d3acc0); }
    }
    public static string ROGUE_5_CHOICE_SP_ZONE_AP_HINT_TIP
    {
        [Rva(0x1d3aea0)] get { throw new NoImpl(0x1d3aea0); }
    }
    public static string ROGUE_5_CHOICE_COPPER_LUCK_HINT_TIP
    {
        [Rva(0x1d3ae00)] get { throw new NoImpl(0x1d3ae00); }
    }
    public static string ROGUE_5_SHOP_WITHDRAW_TIPS
    {
        [Rva(0x1d3b800)] get { throw new NoImpl(0x1d3b800); }
    }
    public static string ROGUE_5_SHOP_COPPER_EXTRA_INFO
    {
        [Rva(0x1d3b760)] get { throw new NoImpl(0x1d3b760); }
    }
    public static string ROGUE_5_SHOP_COPPER_CONFIRM_BUY
    {
        [Rva(0x1d3b6c0)] get { throw new NoImpl(0x1d3b6c0); }
    }
    public static string ROGUE_5_SACRIFICE_COPPER_EMPTY_TIP
    {
        [Rva(0x1d3b580)] get { throw new NoImpl(0x1d3b580); }
    }
    public static string ROGUE_5_SACRIFICE_COPPER_DEFAULT_NAME
    {
        [Rva(0x1d3b3a0)] get { throw new NoImpl(0x1d3b3a0); }
    }
    public static string ROGUE_5_SACRIFICE_COPPER_DEFAULT_USAGE
    {
        [Rva(0x1d3b440)] get { throw new NoImpl(0x1d3b440); }
    }
    public static string ROGUE_5_SACRIFICE_COPPER_DRAWN_CONFIRM_DESC
    {
        [Rva(0x1d3b4e0)] get { throw new NoImpl(0x1d3b4e0); }
    }
    public static string ROGUE_5_SACRIFICE_COPPER_REQUIRE_SELECT_TIPS
    {
        [Rva(0x1d3b620)] get { throw new NoImpl(0x1d3b620); }
    }
    public static string ROGUE_5_EXPEDITION_CHAR_CANDLED_CONFIRM_DESC
    {
        [Rva(0x1d3b120)] get { throw new NoImpl(0x1d3b120); }
    }
    public static string ROGUE_5_EXPEDITION_CHAR_CANDLED_CONFIRM_TIPS
    {
        [Rva(0x1d3b1c0)] get { throw new NoImpl(0x1d3b1c0); }
    }
    public static string ROGUE_5_EXPEDITION_NO_UPGRADE_RETURN_TITLE
    {
        [Rva(0x1d3b300)] get { throw new NoImpl(0x1d3b300); }
    }
    public static string ROGUE_5_EXPEDITION_NO_UPGRADE_RETURN_DESC
    {
        [Rva(0x1d3b260)] get { throw new NoImpl(0x1d3b260); }
    }
    public static string ROGUELIKE_ENDING_UNLOCK_COPPER_COUNT
    {
        [Rva(0x1d35720)] get { throw new NoImpl(0x1d35720); }
    }
    public static string ROGUE_5_COPPER_REWARD_SELECT_DESC
    {
        [Rva(0x1d3af40)] get { throw new NoImpl(0x1d3af40); }
    }
    public static string RL05_MENU_WINDOW_WRATH_LEVEL_NUM
    {
        [Rva(0x1d334c0)] get { throw new NoImpl(0x1d334c0); }
    }
    public static string RL05_MENU_COPPER_LIST_WINDOW_COUNT_DOWN
    {
        [Rva(0x1d33420)] get { throw new NoImpl(0x1d33420); }
    }
    public static string ROGUE_5_START_BATTLE_CANT_GO_CHAR_IN_SLOT
    {
        [Rva(0x1d3b9e0)] get { throw new NoImpl(0x1d3b9e0); }
    }
    public static string ROGUE_5_START_BATTLE_CANT_GO_CHAR_IN_SLOT_SUB_TIPS
    {
        [Rva(0x1d3b940)] get { throw new NoImpl(0x1d3b940); }
    }
    public static string ROGUE_5_SP_ZONE_STEP_LEAVE_DESC
    {
        [Rva(0x1d3b8a0)] get { throw new NoImpl(0x1d3b8a0); }
    }
    public static string ROGUE_5_DIFF_RULE_ACTIVE_GRADE
    {
        [Rva(0x1d3b080)] get { throw new NoImpl(0x1d3b080); }
    }
    public static string ROGUE_5_UPTEXT_RECRUIT_GET_CANDLE
    {
        [Rva(0x1d3bb20)] get { throw new NoImpl(0x1d3bb20); }
    }
    public static string ROGUE_5_UPTEXT_GET_CANDLE
    {
        [Rva(0x1d3ba80)] get { throw new NoImpl(0x1d3ba80); }
    }
    public static string ROGUE_5_UPTEXT_UPGRADE
    {
        [Rva(0x1d3bc60)] get { throw new NoImpl(0x1d3bc60); }
    }
    public static string ROGUE_5_UPTEXT_UPGRADE_GET_CANDLE
    {
        [Rva(0x1d3bbc0)] get { throw new NoImpl(0x1d3bbc0); }
    }
    public static string ROGUE_5_ARCHIVE_WRATH_LOCKED
    {
        [Rva(0x1d3ac20)] get { throw new NoImpl(0x1d3ac20); }
    }
    public static string ROGUE_5_ARCHIVE_WRATH_LEVEL_LOCKED
    {
        [Rva(0x1d3ab80)] get { throw new NoImpl(0x1d3ab80); }
    }
    public static string ROGUE_5_ARCHIVE_COPPER_UNATTAINED
    {
        [Rva(0x1d3a7c0)] get { throw new NoImpl(0x1d3a7c0); }
    }
    public static string ROGUE_5_ARCHIVE_COPPER_UNATTAINED_SEC
    {
        [Rva(0x1d3a720)] get { throw new NoImpl(0x1d3a720); }
    }
    public static string ROGUE_5_ARCHIVE_GILD_UNATTAINED
    {
        [Rva(0x1d3a9a0)] get { throw new NoImpl(0x1d3a9a0); }
    }
    public static string ROGUE_5_ARCHIVE_GILD_SEC
    {
        [Rva(0x1d3a860)] get { throw new NoImpl(0x1d3a860); }
    }
    public static string ROGUE_5_ARCHIVE_LUCKY_LEVEL_TITLE
    {
        [Rva(0x1d3aa40)] get { throw new NoImpl(0x1d3aa40); }
    }
    public static string ROGUE_5_ARCHIVE_GILD_TITLE
    {
        [Rva(0x1d3a900)] get { throw new NoImpl(0x1d3a900); }
    }
    public static string ROGUE_5_ARCHIVE_UNKNOWN_NAME
    {
        [Rva(0x1d3aae0)] get { throw new NoImpl(0x1d3aae0); }
    }
    public static string ROGUELIKE_TOPIC_ENDING_SP_OPERATOR_INFO_EVOLVE_UNLOCK
    {
        [Rva(0x1d39280)] get { throw new NoImpl(0x1d39280); }
    }
    public static string ROGUELIKE_TOPIC_ENDING_SP_OPERATOR_INFO_EVOLVE_ACTIVE
    {
        [Rva(0x1d391e0)] get { throw new NoImpl(0x1d391e0); }
    }
    public static string ROGUELIKE_TOPIC_ENDING_SP_OPERATOR_INFO_SKILL_ACTIVE
    {
        [Rva(0x1d393c0)] get { throw new NoImpl(0x1d393c0); }
    }
    public static string ROGUELIKE_TOPIC_ENDING_SP_OPERATOR_INFO_TALENT_ACTIVE
    {
        [Rva(0x1d39460)] get { throw new NoImpl(0x1d39460); }
    }
    public static string ROGUELIKE_TOPIC_ENDING_SP_OPERATOR_INFO_MASTER_ACTIVE
    {
        [Rva(0x1d39320)] get { throw new NoImpl(0x1d39320); }
    }
    public static string ROGUELIKE_TOPIC_ENDING_SP_OPERATOR_INFO_UNIEQUIP_ACTIVE
    {
        [Rva(0x1d39500)] get { throw new NoImpl(0x1d39500); }
    }
    public static string ROGUELIKE_TOPIC_SYSTEM_UNLOCK_TOAST
    {
        [Rva(0x1d3a2c0)] get { throw new NoImpl(0x1d3a2c0); }
    }
    public static string ROGUELIKE_TOPIC_CHALLENGE_MODE_CHALLENGE_COMPLETED_TOP
    {
        [Rva(0x1d38ec0)] get { throw new NoImpl(0x1d38ec0); }
    }
    public static string ROGUELIKE_TOPIC_CHALLENGE_MODE_CHALLENGE_REWARD_CLAIMED
    {
        [Rva(0x1d38f60)] get { throw new NoImpl(0x1d38f60); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_SQUAD_DESC
    {
        [Rva(0x1d39820)] get { throw new NoImpl(0x1d39820); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_SQUAD_DESC_TASK
    {
        [Rva(0x1d39780)] get { throw new NoImpl(0x1d39780); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_SQUAD_SUB_DESC
    {
        [Rva(0x1d39a00)] get { throw new NoImpl(0x1d39a00); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_SQUAD_TARGET_DESC
    {
        [Rva(0x1d39aa0)] get { throw new NoImpl(0x1d39aa0); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_SQUAD_RECEIVE_BP_DESC
    {
        [Rva(0x1d398c0)] get { throw new NoImpl(0x1d398c0); }
    }
    public static string ROGUELIKE_TOPIC_CHALLENGE_MODE_DESC
    {
        [Rva(0x1d39000)] get { throw new NoImpl(0x1d39000); }
    }
    public static string ROGUELIKE_TOPIC_CHALLENGE_MODE_SUB_DESC
    {
        [Rva(0x1d390a0)] get { throw new NoImpl(0x1d390a0); }
    }
    public static string ROGUELIKE_TOPIC_FACTOR_DESC
    {
        [Rva(0x1d395a0)] get { throw new NoImpl(0x1d395a0); }
    }
    public static string ROGUELIKE_TOPIC_SELECT_DIFFICULTY_DESC
    {
        [Rva(0x1d3a220)] get { throw new NoImpl(0x1d3a220); }
    }
    public static string ROGUELIKE_TOPIC_DIFFICULTY_NEED_TOAST
    {
        [Rva(0x1d39140)] get { throw new NoImpl(0x1d39140); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_TASK_PROGRESS
    {
        [Rva(0x1d39c80)] get { throw new NoImpl(0x1d39c80); }
    }
    public static string ROGUELIKE_TOPIC_BP_GRAND_PRIZE_CAN_RECEIVE
    {
        [Rva(0x1d38920)] get { throw new NoImpl(0x1d38920); }
    }
    public static string ROGUELIKE_TOPIC_BP_GRAND_PRIZE_RECEIVED
    {
        [Rva(0x1d389c0)] get { throw new NoImpl(0x1d389c0); }
    }
    public static string ROGUELIKE_TOPIC_BP_LEVEL_PREFIX
    {
        [Rva(0x1d38ba0)] get { throw new NoImpl(0x1d38ba0); }
    }
    public static string ROGUELIKE_TOPIC_BP_REWARD_COUNT
    {
        [Rva(0x1d38e20)] get { throw new NoImpl(0x1d38e20); }
    }
    public static string ROGUELIKE_TOPIC_BP_LEVEL_CHANGE_DETAIL
    {
        [Rva(0x1d38a60)] get { throw new NoImpl(0x1d38a60); }
    }
    public static string ROGUELIKE_TOPIC_BP_LEVEL_MAX
    {
        [Rva(0x1d38b00)] get { throw new NoImpl(0x1d38b00); }
    }
    public static string ROGUELIKE_TOPIC_BP_OVERFLOW_CONFIRM
    {
        [Rva(0x1d38c40)] get { throw new NoImpl(0x1d38c40); }
    }
    public static string ROGUELIKE_TOPIC_BP_PURCHASE_GRAND_PRIZE_CAN_RECEIVE
    {
        [Rva(0x1d38ce0)] get { throw new NoImpl(0x1d38ce0); }
    }
    public static string ROGUELIKE_TOPIC_BP_PURCHASE_GRAND_PRIZE_RECEIVED
    {
        [Rva(0x1d38d80)] get { throw new NoImpl(0x1d38d80); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_TASK_RULE
    {
        [Rva(0x1d39dc0)] get { throw new NoImpl(0x1d39dc0); }
    }
    public static string ROGUELIKE_TOPIC_MONSH_TASK_REFRESH
    {
        [Rva(0x1d39640)] get { throw new NoImpl(0x1d39640); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_TASK_REFRESH_ALERT
    {
        [Rva(0x1d39d20)] get { throw new NoImpl(0x1d39d20); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_SQUAD_REFRESH_TIME
    {
        [Rva(0x1d39960)] get { throw new NoImpl(0x1d39960); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_SQUAD_BP_MAX
    {
        [Rva(0x1d396e0)] get { throw new NoImpl(0x1d396e0); }
    }
    public static string ROGUELIKE_TOPIC_MONTH_TASK_END_TIME
    {
        [Rva(0x1d39be0)] get { throw new NoImpl(0x1d39be0); }
    }
    public static string ROGUELIKE_TOPIC_OUTER_BUFF_PROGRESS_UNLOCKED
    {
        [Rva(0x1d39e60)] get { throw new NoImpl(0x1d39e60); }
    }
    public static string ROGUELIKE_TOPIC_OUTER_BUFF_UPGRADE_FORBIDDEN_IN_EXPLORATION
    {
        [Rva(0x1d39f00)] get { throw new NoImpl(0x1d39f00); }
    }
    public static string JUDGE_ROGUELIKE_GIVEUP
    {
        [Rva(0x1d288e0)] get { throw new NoImpl(0x1d288e0); }
    }
    public static string ROGUELIKE_CHAT_UNLOCK_MORE
    {
        [Rva(0x1d34fa0)] get { throw new NoImpl(0x1d34fa0); }
    }
    public static string ROGUELIKE_CHAT_UNLOCK_ALL
    {
        [Rva(0x1d34f00)] get { throw new NoImpl(0x1d34f00); }
    }
    public static string JUDGE_ROGUELIKE_CHAT_SKIP
    {
        [Rva(0x1d28840)] get { throw new NoImpl(0x1d28840); }
    }
    public static string ROGUELIKE_TOPIC_OUTER_BUFF_UPGRADE_FORBIDDEN_TOKEN_LACK
    {
        [Rva(0x1d39fa0)] get { throw new NoImpl(0x1d39fa0); }
    }
    public static string ROGUELIKE_TOPIC_OUTER_BUFF_UPGRADE_TOKEN_ACQUIRE_METHOD
    {
        [Rva(0x1d3a040)] get { throw new NoImpl(0x1d3a040); }
    }
    public static string ROGUE_ARCHIVE_CHAT_UNLOCK
    {
        [Rva(0x1d3bf80)] get { throw new NoImpl(0x1d3bf80); }
    }
    public static string ROGUE_ARCHIVE_RELIC_UNATTAINED
    {
        [Rva(0x1d3c5c0)] get { throw new NoImpl(0x1d3c5c0); }
    }
    public static string ROGUE_ARCHIVE_RELIC_ATTAINED_NUM
    {
        [Rva(0x1d3c3e0)] get { throw new NoImpl(0x1d3c3e0); }
    }
    public static string ROGUE_ARCHIVE_RELIC_ALL_NUM
    {
        [Rva(0x1d3c2a0)] get { throw new NoImpl(0x1d3c2a0); }
    }
    public static string ROGUE_ARCHIVE_RELIC_ATTAINED_EMPTY
    {
        [Rva(0x1d3c340)] get { throw new NoImpl(0x1d3c340); }
    }
    public static string ROGUE_ARCHIVE_RELIC_UNATTAINED_EMPTY
    {
        [Rva(0x1d3c520)] get { throw new NoImpl(0x1d3c520); }
    }
    public static string ROGUE_ARCHIVE_RELIC_UNATTAINED_DESC
    {
        [Rva(0x1d3c480)] get { throw new NoImpl(0x1d3c480); }
    }
    public static string ROGUE_ARCHIVE_TOTEM_UNATTAINED_USAGE_TOTEM
    {
        [Rva(0x1d3c840)] get { throw new NoImpl(0x1d3c840); }
    }
    public static string ROGUE_ARCHIVE_TOTEM_UNATTAINED_USAGE_AFFIX
    {
        [Rva(0x1d3c7a0)] get { throw new NoImpl(0x1d3c7a0); }
    }
    public static string ROGUE_ARCHIVE_TOTEM_UNATTAINED_DESC_TOTEM
    {
        [Rva(0x1d3c700)] get { throw new NoImpl(0x1d3c700); }
    }
    public static string ROGUE_ARCHIVE_TOTEM_UNATTAINED_DESC_AFFIX
    {
        [Rva(0x1d3c660)] get { throw new NoImpl(0x1d3c660); }
    }
    public static string ROGUE_ARCHIVE_CAPSULE_UNATTAINED_USAGE
    {
        [Rva(0x1d3bee0)] get { throw new NoImpl(0x1d3bee0); }
    }
    public static string ROGUE_ARCHIVE_TRAP_UNATTAINED
    {
        [Rva(0x1d3c980)] get { throw new NoImpl(0x1d3c980); }
    }
    public static string ROGUE_ARCHIVE_TRAP_UNATTAINED_DESC
    {
        [Rva(0x1d3c8e0)] get { throw new NoImpl(0x1d3c8e0); }
    }
    public static string ROGUE_ARCHIVE_FRAGMENT_UNATTAINED
    {
        [Rva(0x1d3c200)] get { throw new NoImpl(0x1d3c200); }
    }
    public static string ROGUE_ARCHIVE_FRAGMENT_DESC_LOCKED
    {
        [Rva(0x1d3c160)] get { throw new NoImpl(0x1d3c160); }
    }
    public static string ROGUE_ENDING_BASIC_INFO
    {
        [Rva(0x1d3cc00)] get { throw new NoImpl(0x1d3cc00); }
    }
    public static string ROGUE_ENDING_FAIL_ENDING_INFO
    {
        [Rva(0x1d3cd40)] get { throw new NoImpl(0x1d3cd40); }
    }
    public static string ROGUE_ENDING_FAIL_ENDING_INFO_WITH_DIFFICULTY
    {
        [Rva(0x1d3cca0)] get { throw new NoImpl(0x1d3cca0); }
    }
    public static string ROGUE_ENDING_SUC_ENDING_INFO
    {
        [Rva(0x1d3ce80)] get { throw new NoImpl(0x1d3ce80); }
    }
    public static string ROGUE_ENDING_SUC_ENDING_INFO_WITH_DIFFICULTY
    {
        [Rva(0x1d3cde0)] get { throw new NoImpl(0x1d3cde0); }
    }
    public static string ROGUE_ENDING_UNLOCK_RELIC_COUNT
    {
        [Rva(0x1d3cfc0)] get { throw new NoImpl(0x1d3cfc0); }
    }
    public static string ROGUE_ENDING_UNLOCK_TOTEM_COUNT
    {
        [Rva(0x1d3d060)] get { throw new NoImpl(0x1d3d060); }
    }
    public static string ROGUE_ENDING_UNLOCK_FRAGMENT_COUNT
    {
        [Rva(0x1d3cf20)] get { throw new NoImpl(0x1d3cf20); }
    }
    public static string ROGUE_BP_UPDATE_NOTICE
    {
        [Rva(0x1d3cac0)] get { throw new NoImpl(0x1d3cac0); }
    }
    public static string ROGUE_BP_COUNTDOWN_NOTICE
    {
        [Rva(0x1d3ca20)] get { throw new NoImpl(0x1d3ca20); }
    }
    public static string ROGUE_MONTH_MISSION_ZONE_PASS
    {
        [Rva(0x1d3d2e0)] get { throw new NoImpl(0x1d3d2e0); }
    }
    public static string ROGUE_MONTH_MISSION_ZONE_NOT_PASS
    {
        [Rva(0x1d3d240)] get { throw new NoImpl(0x1d3d240); }
    }
    public static string ROGUE_MONTH_MISSION_FINISH
    {
        [Rva(0x1d3d100)] get { throw new NoImpl(0x1d3d100); }
    }
    public static string ROGUE_MONTH_MISSION_PROCESS
    {
        [Rva(0x1d3d1a0)] get { throw new NoImpl(0x1d3d1a0); }
    }
    public static string ROGUELIKE_UNLOCK_ROAD
    {
        [Rva(0x1d3a400)] get { throw new NoImpl(0x1d3a400); }
    }
    public static string ROGUELIKE_AVAIL_ITEM_COUNT
    {
        [Rva(0x1d34780)] get { throw new NoImpl(0x1d34780); }
    }
    public static string ROGUE_COMMON_CHANGE_ITEM_TAG
    {
        [Rva(0x1d3cb60)] get { throw new NoImpl(0x1d3cb60); }
    }
    public static string ROGUE_6_STEAL_GOLD
    {
        [Rva(0x1d3bd00)] get { throw new NoImpl(0x1d3bd00); }
    }
    public static string ROGUE_6_STEAL_MODEL
    {
        [Rva(0x1d3bda0)] get { throw new NoImpl(0x1d3bda0); }
    }
    public static string ROGUE_6_STEAL_STEP
    {
        [Rva(0x1d3be40)] get { throw new NoImpl(0x1d3be40); }
    }
    public static string SANDBOX_V2_RACER_BAG_FULL_TOAST_FORMAT
    {
        [Rva(0x1d45440)] get { throw new NoImpl(0x1d45440); }
    }
    public static string SANDBOX_V2_RACER_REGISTER_TOAST_FORMAT
    {
        [Rva(0x1d45760)] get { throw new NoImpl(0x1d45760); }
    }
    public static string SANDBOX_V2_RACER_TEMP_NAME
    {
        [Rva(0x1d45c60)] get { throw new NoImpl(0x1d45c60); }
    }
    public static string SANDBOX_V2_RACER_REFRESH_TALENT_TOKEN_NOT_ENOUGH_TOAST
    {
        [Rva(0x1d456c0)] get { throw new NoImpl(0x1d456c0); }
    }
    public static string SANDBOX_V2_RACER_START_BATTLE_NO_SELECT_TOAST
    {
        [Rva(0x1d45bc0)] get { throw new NoImpl(0x1d45bc0); }
    }
    public static string SANDBOX_V2_RACER_RELEASE_ALL_DIALOG_TITLE
    {
        [Rva(0x1d45940)] get { throw new NoImpl(0x1d45940); }
    }
    public static string SANDBOX_V2_RACER_RELEASE_ALL_DIALOG_DESC
    {
        [Rva(0x1d458a0)] get { throw new NoImpl(0x1d458a0); }
    }
    public static string SANDBOX_V2_RACER_RELEASE_ALL_DIALOG_CONFIRM_DESC
    {
        [Rva(0x1d45800)] get { throw new NoImpl(0x1d45800); }
    }
    public static string SANDBOX_V2_TEMP_RACER_BAG_NOT_ENOUGH_DIALOG_TITLE
    {
        [Rva(0x1d46ca0)] get { throw new NoImpl(0x1d46ca0); }
    }
    public static string SANDBOX_V2_TEMP_RACER_BAG_NOT_ENOUGH_DIALOG_DESC
    {
        [Rva(0x1d46c00)] get { throw new NoImpl(0x1d46c00); }
    }
    public static string SANDBOX_V2_TEMP_RACER_BAG_NOT_ENOUGH_DIALOG_CONFIRM_DESC
    {
        [Rva(0x1d46b60)] get { throw new NoImpl(0x1d46b60); }
    }
    public static string SANDBOX_V2_RACER_RELEASE_DIALOG_TITLE
    {
        [Rva(0x1d45b20)] get { throw new NoImpl(0x1d45b20); }
    }
    public static string SANDBOX_V2_RACER_RELEASE_DIALOG_DESC
    {
        [Rva(0x1d45a80)] get { throw new NoImpl(0x1d45a80); }
    }
    public static string SANDBOX_V2_RACER_RELEASE_DIALOG_CONFIRM_DESC
    {
        [Rva(0x1d459e0)] get { throw new NoImpl(0x1d459e0); }
    }
    public static string SANDBOX_V2_RACER_REFRESH_TALENT_DIALOG_TITLE
    {
        [Rva(0x1d45620)] get { throw new NoImpl(0x1d45620); }
    }
    public static string SANDBOX_V2_RACER_REFRESH_TALENT_DIALOG_DESC
    {
        [Rva(0x1d45580)] get { throw new NoImpl(0x1d45580); }
    }
    public static string SANDBOX_V2_RACING_UNFINISHED_TIME_STR
    {
        [Rva(0x1d45d00)] get { throw new NoImpl(0x1d45d00); }
    }
    public static string SANDBOX_V2_RACER_REFRESH_TALENT_DIALOG_CONFIRM_DESC
    {
        [Rva(0x1d454e0)] get { throw new NoImpl(0x1d454e0); }
    }
    public static string SANDBOX_V2_BATTLE_EXIT_CONFIRM
    {
        [Rva(0x1d3dc40)] get { throw new NoImpl(0x1d3dc40); }
    }
    public static string SANDBOX_V2_BATTLE_EXIT_HINT
    {
        [Rva(0x1d3dd80)] get { throw new NoImpl(0x1d3dd80); }
    }
    public static string SANDBOX_V2_BATTLE_EXIT_HINT_RUSH
    {
        [Rva(0x1d3dce0)] get { throw new NoImpl(0x1d3dce0); }
    }
    public static string SANDBOX_V2_BATTLE_REMOVE_RES
    {
        [Rva(0x1d3e140)] get { throw new NoImpl(0x1d3e140); }
    }
    public static string SANDBOX_V2_BATTLE_REMOVE_RES_LOTS
    {
        [Rva(0x1d3e0a0)] get { throw new NoImpl(0x1d3e0a0); }
    }
    public static string SANDBOX_V2_BATTLE_BATTLE_EXIT_TITLE
    {
        [Rva(0x1d3da60)] get { throw new NoImpl(0x1d3da60); }
    }
    public static string SANDBOX_V2_BATTLE_BATTLE_EXIT_DESC
    {
        [Rva(0x1d3d9c0)] get { throw new NoImpl(0x1d3d9c0); }
    }
    public static string SANDBOX_V2_BATTLE_GIVEUP_EXIT_TITLE
    {
        [Rva(0x1d3dec0)] get { throw new NoImpl(0x1d3dec0); }
    }
    public static string SANDBOX_V2_BATTLE_GIVEUP_EXIT_DESC
    {
        [Rva(0x1d3de20)] get { throw new NoImpl(0x1d3de20); }
    }
    public static string SANDBOX_V2_MONTHLY_BATTLE_GIVEUP_EXIT_TITLE
    {
        [Rva(0x1d44a40)] get { throw new NoImpl(0x1d44a40); }
    }
    public static string SANDBOX_V2_MONTHLY_BATTLE_GIVEUP_EXIT_DESC
    {
        [Rva(0x1d449a0)] get { throw new NoImpl(0x1d449a0); }
    }
    public static string SANDBOX_V2_BATTLE_TIMEMODE_EXIT_TITLE
    {
        [Rva(0x1d3e280)] get { throw new NoImpl(0x1d3e280); }
    }
    public static string SANDBOX_V2_BATTLE_TIMEMODE_EXIT_DESC
    {
        [Rva(0x1d3e1e0)] get { throw new NoImpl(0x1d3e1e0); }
    }
    public static string SANDBOX_V2_BATTLE_RACING_GIVEUP_EXIT_TITLE
    {
        [Rva(0x1d3e000)] get { throw new NoImpl(0x1d3e000); }
    }
    public static string SANDBOX_V2_BATTLE_RACING_GIVEUP_EXIT_DESC
    {
        [Rva(0x1d3df60)] get { throw new NoImpl(0x1d3df60); }
    }
    public static string SANDBOX_V2_ITEM_CARD_MAX_COUNT_FORMAT
    {
        [Rva(0x1d440e0)] get { throw new NoImpl(0x1d440e0); }
    }
    public static string SANDBOX_V2_CHAR_REPO_NAME
    {
        [Rva(0x1d3f2c0)] get { throw new NoImpl(0x1d3f2c0); }
    }
    public static string SANDBOX_V2_BAG_NAME
    {
        [Rva(0x1d3d560)] get { throw new NoImpl(0x1d3d560); }
    }
    public static string SANDBOX_V2_COOK_NAME
    {
        [Rva(0x1d40760)] get { throw new NoImpl(0x1d40760); }
    }
    public static string SANDBOX_V2_WORKBENCH_NAME
    {
        [Rva(0x1d472e0)] get { throw new NoImpl(0x1d472e0); }
    }
    public static string SANDBOX_V2_SHOP_NAME
    {
        [Rva(0x1d46700)] get { throw new NoImpl(0x1d46700); }
    }
    public static string SANDBOX_V2_CHAR_SELECT_EXPED_TEXT
    {
        [Rva(0x1d3f360)] get { throw new NoImpl(0x1d3f360); }
    }
    public static string SANDBOX_V2_CONSTRUCT_NOT_UNLOCK
    {
        [Rva(0x1d3ff40)] get { throw new NoImpl(0x1d3ff40); }
    }
    public static string SANDBOX_V2_CONSTRUCT_TOP_UID
    {
        [Rva(0x1d406c0)] get { throw new NoImpl(0x1d406c0); }
    }
    public static string SANDBOX_V2_CONSTRUCT_TOP_NAME
    {
        [Rva(0x1d40620)] get { throw new NoImpl(0x1d40620); }
    }
    public static string SANDBOX_V2_CONSTRUCT_HOME
    {
        [Rva(0x1d3fcc0)] get { throw new NoImpl(0x1d3fcc0); }
    }
    public static string SANDBOX_V2_AUTO_ADD_TOOL_TOAST
    {
        [Rva(0x1d3d4c0)] get { throw new NoImpl(0x1d3d4c0); }
    }
    public static string SANDBOX_V2_CONSTRUCT_PORT
    {
        [Rva(0x1d40120)] get { throw new NoImpl(0x1d40120); }
    }
    public static string SANDBOX_V2_CONSTRUCT_HOME_OUTPOST
    {
        [Rva(0x1d3fc20)] get { throw new NoImpl(0x1d3fc20); }
    }
    public static string SANDBOX_V2_CONSTRUCT_CONFIRM
    {
        [Rva(0x1d3fb80)] get { throw new NoImpl(0x1d3fb80); }
    }
    public static string SANDBOX_V2_CONSTRUCT_SAVE_CONFIRM
    {
        [Rva(0x1d40580)] get { throw new NoImpl(0x1d40580); }
    }
    public static string SANDBOX_V2_CONSTRUCT_RESET_CONFIRM
    {
        [Rva(0x1d40440)] get { throw new NoImpl(0x1d40440); }
    }
    public static string SANDBOX_V2_CONSTRUCT_LEAVE_CONFIRM
    {
        [Rva(0x1d3fe00)] get { throw new NoImpl(0x1d3fe00); }
    }
    public static string SANDBOX_V2_CONSTRUCT_NO_NEED_TO_SAVE
    {
        [Rva(0x1d3ffe0)] get { throw new NoImpl(0x1d3ffe0); }
    }
    public static string SANDBOX_V2_CONSTRUCT_RESET_SUCCEED
    {
        [Rva(0x1d404e0)] get { throw new NoImpl(0x1d404e0); }
    }
    public static string SANDBOX_V2_CONSTRUCT_RESET_CONFIRM_TITLE
    {
        [Rva(0x1d403a0)] get { throw new NoImpl(0x1d403a0); }
    }
    public static string SANDBOX_V2_CONSTRUCT_REPAIR_CONFIRM_TITLE
    {
        [Rva(0x1d40260)] get { throw new NoImpl(0x1d40260); }
    }
    public static string SANDBOX_V2_CONSTRUCT_LEAVE_CONFIRM_TITLE
    {
        [Rva(0x1d3fd60)] get { throw new NoImpl(0x1d3fd60); }
    }
    public static string SANDBOX_V2_CONSTRUCT_PAGE_CRAFT_CONFIRM_TITLE
    {
        [Rva(0x1d40080)] get { throw new NoImpl(0x1d40080); }
    }
    public static string SANDBOX_V2_CONSTRUCT_RESET_CONFIRM_CONTENT
    {
        [Rva(0x1d40300)] get { throw new NoImpl(0x1d40300); }
    }
    public static string SANDBOX_V2_CONSTRUCT_AUTO_SAVE_CONTENT
    {
        [Rva(0x1d3fae0)] get { throw new NoImpl(0x1d3fae0); }
    }
    public static string SANDBOX_V2_CONSTRUCT_LEAVE_SAVE_CONTENT
    {
        [Rva(0x1d3fea0)] get { throw new NoImpl(0x1d3fea0); }
    }
    public static string SANDBOX_V2_CONSTRUCT_REPAIR_CONFIRM_CONTENT
    {
        [Rva(0x1d401c0)] get { throw new NoImpl(0x1d401c0); }
    }
    public static string SANDBOX_V2_CONSTRUCT_ANIMAL_FULL
    {
        [Rva(0x1d3fa40)] get { throw new NoImpl(0x1d3fa40); }
    }
    public static string SANDBOX_V2_SCIENCE_NAME
    {
        [Rva(0x1d46520)] get { throw new NoImpl(0x1d46520); }
    }
    public static string SANDBOX_V2_SCIENCE_PRENODE_LOCKED
    {
        [Rva(0x1d465c0)] get { throw new NoImpl(0x1d465c0); }
    }
    public static string SANDBOX_V2_SCIENCE_BASEMENT_LEVEL_NOT_ENOUGH
    {
        [Rva(0x1d46480)] get { throw new NoImpl(0x1d46480); }
    }
    public static string SANDBOX_V2_SCIENCE_TECH_POINTS_NOT_ENOUGH
    {
        [Rva(0x1d46660)] get { throw new NoImpl(0x1d46660); }
    }
    public static string SANDBOX_V2_BASEMENT_SEVERELY_DAMAGED_TIP
    {
        [Rva(0x1d3d740)] get { throw new NoImpl(0x1d3d740); }
    }
    public static string SANDBOX_V2_BASEMENT_BUILDING_DAMAGED_TIP
    {
        [Rva(0x1d3d6a0)] get { throw new NoImpl(0x1d3d6a0); }
    }
    public static string SANDBOX_V2_BATTLE_BUILDING_DAMAGED_TIP
    {
        [Rva(0x1d3dba0)] get { throw new NoImpl(0x1d3dba0); }
    }
    public static string SANDBOX_V2_BASEMENT_BUILDING_CAN_UPGRADE_TIP
    {
        [Rva(0x1d3d600)] get { throw new NoImpl(0x1d3d600); }
    }
    public static string SANDBOX_V2_BATTLE_BUILDING_CAN_UPGRADE_TIP
    {
        [Rva(0x1d3db00)] get { throw new NoImpl(0x1d3db00); }
    }
    public static string SANDBOX_V2_ENEMY_RUSH_COUNT_STR
    {
        [Rva(0x1d42880)] get { throw new NoImpl(0x1d42880); }
    }
    public static string SANDBOX_V2_BUILDING_INFO_TITLE
    {
        [Rva(0x1d3e320)] get { throw new NoImpl(0x1d3e320); }
    }
    public static string SANDBOX_V2_NO_BUILDING_INFO
    {
        [Rva(0x1d45260)] get { throw new NoImpl(0x1d45260); }
    }
    public static string SANDBOX_V2_NODE_PREVIEW_START_ACTION
    {
        [Rva(0x1d45120)] get { throw new NoImpl(0x1d45120); }
    }
    public static string SANDBOX_V2_NODE_PREVIEW_ENTER_BASEMENT
    {
        [Rva(0x1d45080)] get { throw new NoImpl(0x1d45080); }
    }
    public static string SANDBOX_V2_CANNOT_UPGRADE_BASEMENT_TOAST
    {
        [Rva(0x1d3e5a0)] get { throw new NoImpl(0x1d3e5a0); }
    }
    public static string SANDBOX_V2_NODE_PREVIEW_CONSTRUCT_LOCKED
    {
        [Rva(0x1d44fe0)] get { throw new NoImpl(0x1d44fe0); }
    }
    public static string SANDBOX_V2_NODE_UPDATE_UNLOCK_DESC_FORMAT
    {
        [Rva(0x1d451c0)] get { throw new NoImpl(0x1d451c0); }
    }
    public static string SANDBOX_V2_FOOD_SUB_USAGE_SEPARATOR
    {
        [Rva(0x1d438c0)] get { throw new NoImpl(0x1d438c0); }
    }
    public static string SANDBOX_V2_FOOD_CURRENT_RECIPE_FORMAT
    {
        [Rva(0x1d43500)] get { throw new NoImpl(0x1d43500); }
    }
    public static string SANDBOX_V2_FOOD_DURATION_FORMAT
    {
        [Rva(0x1d435a0)] get { throw new NoImpl(0x1d435a0); }
    }
    public static string SANDBOX_V2_FOOD_DURATION_LASTING
    {
        [Rva(0x1d43640)] get { throw new NoImpl(0x1d43640); }
    }
    public static string SANDBOX_V2_FOOD_MAT_EMPTY_FORMAT
    {
        [Rva(0x1d436e0)] get { throw new NoImpl(0x1d436e0); }
    }
    public static string SANDBOX_V2_FOOD_STATUS_DURATION_FORMAT
    {
        [Rva(0x1d43780)] get { throw new NoImpl(0x1d43780); }
    }
    public static string SANDBOX_V2_FOOD_STATUS_DURATION_LASTING
    {
        [Rva(0x1d43820)] get { throw new NoImpl(0x1d43820); }
    }
    public static string SANDBOX_V2_DINE_NO_RECIPE_TIP
    {
        [Rva(0x1d40bc0)] get { throw new NoImpl(0x1d40bc0); }
    }
    public static string SANDBOX_V2_DINE_COMPLETE_TOAST_FORMAT
    {
        [Rva(0x1d40b20)] get { throw new NoImpl(0x1d40b20); }
    }
    public static string SANDBOX_V2_DINE_REPLACE_TITLE
    {
        [Rva(0x1d40da0)] get { throw new NoImpl(0x1d40da0); }
    }
    public static string SANDBOX_V2_DINE_REPLACE_DESC
    {
        [Rva(0x1d40d00)] get { throw new NoImpl(0x1d40d00); }
    }
    public static string SANDBOX_V2_DINE_REPLACE_CONFIRM
    {
        [Rva(0x1d40c60)] get { throw new NoImpl(0x1d40c60); }
    }
    public static string SANDBOX_V2_WORKBENCH_BUILDING_DEPLOY_FULL
    {
        [Rva(0x1d46e80)] get { throw new NoImpl(0x1d46e80); }
    }
    public static string SANDBOX_V2_WORKBENCH_BUILDING_DEPLOY_STATUS_FORMAT
    {
        [Rva(0x1d46f20)] get { throw new NoImpl(0x1d46f20); }
    }
    public static string SANDBOX_V2_WORKBENCH_CRAFT_MAKE_FORMAT
    {
        [Rva(0x1d471a0)] get { throw new NoImpl(0x1d471a0); }
    }
    public static string SANDBOX_V2_WORKBENCH_CRAFT_MAKE_TOTAL_FORMAT
    {
        [Rva(0x1d47240)] get { throw new NoImpl(0x1d47240); }
    }
    public static string SANDBOX_V2_WORKBENCH_ALCHEMY_MAKE_FORMAT
    {
        [Rva(0x1d46d40)] get { throw new NoImpl(0x1d46d40); }
    }
    public static string SANDBOX_V2_WORKBENCH_ALCHEMY_MAKE_TOTAL_FORMAT
    {
        [Rva(0x1d46de0)] get { throw new NoImpl(0x1d46de0); }
    }
    public static string SANDBOX_V2_WORKBENCH_NOT_ENOUGH_MAT_TIP
    {
        [Rva(0x1d47380)] get { throw new NoImpl(0x1d47380); }
    }
    public static string SANDBOX_V2_WORKBENCH_BUILDING_LIMIT_TITLE
    {
        [Rva(0x1d47100)] get { throw new NoImpl(0x1d47100); }
    }
    public static string SANDBOX_V2_WORKBENCH_BUILDING_LIMIT_DESC_FORMAT
    {
        [Rva(0x1d47060)] get { throw new NoImpl(0x1d47060); }
    }
    public static string SANDBOX_V2_WORKBENCH_BUILDING_LIMIT_CONFIRM
    {
        [Rva(0x1d46fc0)] get { throw new NoImpl(0x1d46fc0); }
    }
    public static string SANDBOX_V2_CHAR_STATUS_NONE
    {
        [Rva(0x1d3f540)] get { throw new NoImpl(0x1d3f540); }
    }
    public static string SANDBOX_V2_CHAR_STATUS_USED
    {
        [Rva(0x1d3f720)] get { throw new NoImpl(0x1d3f720); }
    }
    public static string SANDBOX_V2_CHAR_STATUS_SUPPLY
    {
        [Rva(0x1d3f5e0)] get { throw new NoImpl(0x1d3f5e0); }
    }
    public static string SANDBOX_V2_CHAR_STATUS_EXPED
    {
        [Rva(0x1d3f4a0)] get { throw new NoImpl(0x1d3f4a0); }
    }
    public static string SANDBOX_V2_CLEAR_SQUAD_HINT
    {
        [Rva(0x1d3f860)] get { throw new NoImpl(0x1d3f860); }
    }
    public static string SANDBOX_V2_CLEAR_SQUAD_DESC
    {
        [Rva(0x1d3f7c0)] get { throw new NoImpl(0x1d3f7c0); }
    }
    public static string SANDBOX_V2_CHAR_STATUS_AVAIL
    {
        [Rva(0x1d3f400)] get { throw new NoImpl(0x1d3f400); }
    }
    public static string SANDBOX_V2_CHAR_STATUS_UNAVAIL
    {
        [Rva(0x1d3f680)] get { throw new NoImpl(0x1d3f680); }
    }
    public static string SANDBOX_V2_CHAR_FOOD_REMAIN_FORMAT
    {
        [Rva(0x1d3f180)] get { throw new NoImpl(0x1d3f180); }
    }
    public static string SANDBOX_V2_CHAR_FOOD_REMAIN_LASTING
    {
        [Rva(0x1d3f220)] get { throw new NoImpl(0x1d3f220); }
    }
    public static string SANDBOX_V2_MONTH_REMAIN_TIME
    {
        [Rva(0x1d44ea0)] get { throw new NoImpl(0x1d44ea0); }
    }
    public static string SANDBOX_V2_MONTH_UDPATE_TIME
    {
        [Rva(0x1d44f40)] get { throw new NoImpl(0x1d44f40); }
    }
    public static string SANDBOX_V2_MONTH_COIN_TIME
    {
        [Rva(0x1d44b80)] get { throw new NoImpl(0x1d44b80); }
    }
    public static string SANDBOX_V2_MONTH_NODEVIEW_START
    {
        [Rva(0x1d44d60)] get { throw new NoImpl(0x1d44d60); }
    }
    public static string SANDBOX_V2_MONTH_NODEVIEW_TIME
    {
        [Rva(0x1d44e00)] get { throw new NoImpl(0x1d44e00); }
    }
    public static string SANDBOX_V2_MONTH_NODEVIEW_RIFT_TIPS
    {
        [Rva(0x1d44cc0)] get { throw new NoImpl(0x1d44cc0); }
    }
    public static string SANDBOX_V2_MONTH_BEFORE_STARTING
    {
        [Rva(0x1d44ae0)] get { throw new NoImpl(0x1d44ae0); }
    }
    public static string SANDBOX_V2_DRINK_LACK_HINT
    {
        [Rva(0x1d40f80)] get { throw new NoImpl(0x1d40f80); }
    }
    public static string SANDBOX_V2_DRINK_LACK_DESC
    {
        [Rva(0x1d40ee0)] get { throw new NoImpl(0x1d40ee0); }
    }
    public static string SANDBOX_V2_DRINK_LACK_CONFIRM_DESC
    {
        [Rva(0x1d40e40)] get { throw new NoImpl(0x1d40e40); }
    }
    public static string SANDBOX_V2_SQUAD_EMPTY_HINT
    {
        [Rva(0x1d46980)] get { throw new NoImpl(0x1d46980); }
    }
    public static string SANDBOX_V2_SQUAD_EMPTY_DESC
    {
        [Rva(0x1d468e0)] get { throw new NoImpl(0x1d468e0); }
    }
    public static string SANDBOX_V2_SQUAD_ABNORMAL_HINT
    {
        [Rva(0x1d46840)] get { throw new NoImpl(0x1d46840); }
    }
    public static string SANDBOX_V2_SQUAD_ABNORMAL_DESC
    {
        [Rva(0x1d467a0)] get { throw new NoImpl(0x1d467a0); }
    }
    public static string SANDBOX_V2_SQUAD_PORTABLE_ISSUE_HINT
    {
        [Rva(0x1d46ac0)] get { throw new NoImpl(0x1d46ac0); }
    }
    public static string SANDBOX_V2_SQUAD_PORTABLE_ISSUE_DESC
    {
        [Rva(0x1d46a20)] get { throw new NoImpl(0x1d46a20); }
    }
    public static string SANDBOX_V2_HOME_MONTH_TIME
    {
        [Rva(0x1d43f00)] get { throw new NoImpl(0x1d43f00); }
    }
    public static string SANDBOX_V2_EVENT_NO_ACTION
    {
        [Rva(0x1d42d80)] get { throw new NoImpl(0x1d42d80); }
    }
    public static string SANDBOX_V2_EVENT_NO_RESOURCE
    {
        [Rva(0x1d42e20)] get { throw new NoImpl(0x1d42e20); }
    }
    public static string SANDBOX_V2_EVENT_FINISH
    {
        [Rva(0x1d42ce0)] get { throw new NoImpl(0x1d42ce0); }
    }
    public static string SANDBOX_V2_EVENT_CHOICE_TITLE_FORMAT
    {
        [Rva(0x1d42c40)] get { throw new NoImpl(0x1d42c40); }
    }
    public static string SANDBOX_V2_EXPEDITION_START
    {
        [Rva(0x1d431e0)] get { throw new NoImpl(0x1d431e0); }
    }
    public static string SANDBOX_V2_ENEMY_RUSH_ARRIVE_TIP
    {
        [Rva(0x1d427e0)] get { throw new NoImpl(0x1d427e0); }
    }
    public static string SANDBOX_V2_ENEMY_RUSH_REMAIN_TIP
    {
        [Rva(0x1d42b00)] get { throw new NoImpl(0x1d42b00); }
    }
    public static string SANDBOX_V2_ENEMY_RUSH_ESCAPE_TIP
    {
        [Rva(0x1d429c0)] get { throw new NoImpl(0x1d429c0); }
    }
    public static string SANDBOX_V2_ENEMY_RUSH_DESTROY_TIP
    {
        [Rva(0x1d42920)] get { throw new NoImpl(0x1d42920); }
    }
    public static string SANDBOX_V2_ENEMY_RUSH_GO_TIP
    {
        [Rva(0x1d42a60)] get { throw new NoImpl(0x1d42a60); }
    }
    public static string SANDBOX_V2_ENEMY_RUSH_STAY_TIP
    {
        [Rva(0x1d42ba0)] get { throw new NoImpl(0x1d42ba0); }
    }
    public static string SANDBOX_V2_QUEST_TARGET_PROGRESS
    {
        [Rva(0x1d453a0)] get { throw new NoImpl(0x1d453a0); }
    }
    public static string SANDBOX_V2_RIFT_START_REMAIN_TIME
    {
        [Rva(0x1d462a0)] get { throw new NoImpl(0x1d462a0); }
    }
    public static string SANDBOX_V2_EXPEDITION_NO_CHARS
    {
        [Rva(0x1d43140)] get { throw new NoImpl(0x1d43140); }
    }
    public static string SANDBOX_V2_LOGISTICS_NO_CHAR_DESC
    {
        [Rva(0x1d444a0)] get { throw new NoImpl(0x1d444a0); }
    }
    public static string SANDBOX_V2_LOGISTICS_NO_DRINK_DESC
    {
        [Rva(0x1d44540)] get { throw new NoImpl(0x1d44540); }
    }
    public static string SANDBOX_V2_LOGISTICS_IN_RIFT_DESC
    {
        [Rva(0x1d44400)] get { throw new NoImpl(0x1d44400); }
    }
    public static string SANDBOX_V2_LOGISTICS_DRINK_STOCK_CAPACITY
    {
        [Rva(0x1d44360)] get { throw new NoImpl(0x1d44360); }
    }
    public static string SANDBOX_V2_LOGISTICS_BUFF_COUNT
    {
        [Rva(0x1d44220)] get { throw new NoImpl(0x1d44220); }
    }
    public static string SANDBOX_V2_LOGISTICS_BASEMENT_LEVEL
    {
        [Rva(0x1d44180)] get { throw new NoImpl(0x1d44180); }
    }
    public static string SANDBOX_V2_LOGISTICS_POPULATION
    {
        [Rva(0x1d44680)] get { throw new NoImpl(0x1d44680); }
    }
    public static string SANDBOX_V2_LOGISTICS_CONFIRM_DIALOG_TITLE
    {
        [Rva(0x1d442c0)] get { throw new NoImpl(0x1d442c0); }
    }
    public static string SANDBOX_V2_LOGISTICS_SQUAD_EMPTY_TOAST
    {
        [Rva(0x1d44860)] get { throw new NoImpl(0x1d44860); }
    }
    public static string SANDBOX_V2_LOGISTICS_SQUAD_EMPTY_RIFT_TOAST
    {
        [Rva(0x1d447c0)] get { throw new NoImpl(0x1d447c0); }
    }
    public static string SANDBOX_V2_LOGISTICS_SQUAD_BLOCK_TOAST
    {
        [Rva(0x1d44720)] get { throw new NoImpl(0x1d44720); }
    }
    public static string SANDBOX_V2_CONFIRM_DIALOG_COMMON_CONFIRM_TEXT
    {
        [Rva(0x1d3f9a0)] get { throw new NoImpl(0x1d3f9a0); }
    }
    public static string SANDBOX_V2_CONFIRM_DIALOG_COMMON_CANCEL_TEXT
    {
        [Rva(0x1d3f900)] get { throw new NoImpl(0x1d3f900); }
    }
    public static string SANDBOX_V2_EXPEDITION_EFFECT_RETURN
    {
        [Rva(0x1d42ec0)] get { throw new NoImpl(0x1d42ec0); }
    }
    public static string SANDBOX_V2_READ_ARCHIVE_CONFIRM
    {
        [Rva(0x1d45da0)] get { throw new NoImpl(0x1d45da0); }
    }
    public static string SANDBOX_V2_CROSS_DAY_SUPPLY_BUFF_TIPS
    {
        [Rva(0x1d40940)] get { throw new NoImpl(0x1d40940); }
    }
    public static string SANDBOX_V2_CROSS_DAY_SUPPLY_DRINK_NOT_ENOUGH_TIPS
    {
        [Rva(0x1d40a80)] get { throw new NoImpl(0x1d40a80); }
    }
    public static string SANDBOX_V2_CROSS_DAY_SUPPLY_DRINK_HAS_COUNT
    {
        [Rva(0x1d409e0)] get { throw new NoImpl(0x1d409e0); }
    }
    public static string SANDBOX_V2_CANNOT_SELECT_NODE_EMERGENCY
    {
        [Rva(0x1d3e460)] get { throw new NoImpl(0x1d3e460); }
    }
    public static string SANDBOX_V2_CANNOT_SELECT_NODE_EMERGENCY_RIFT
    {
        [Rva(0x1d3e3c0)] get { throw new NoImpl(0x1d3e3c0); }
    }
    public static string SANDBOX_V2_CANNOT_SELECT_NODE_LOCKED
    {
        [Rva(0x1d3e500)] get { throw new NoImpl(0x1d3e500); }
    }
    public static string SANDBOX_V2_HOME_SHOP_NEXT_UPDATE
    {
        [Rva(0x1d44040)] get { throw new NoImpl(0x1d44040); }
    }
    public static string SANDBOX_V2_HOME_SHOP_CURRENT_UPDATE
    {
        [Rva(0x1d43fa0)] get { throw new NoImpl(0x1d43fa0); }
    }
    public static string SANDBOX_V2_RIFT_REWARD_DESC_NORMAL
    {
        [Rva(0x1d46020)] get { throw new NoImpl(0x1d46020); }
    }
    public static string SANDBOX_V2_RIFT_REWARD_DESC_DUBIOUS
    {
        [Rva(0x1d45f80)] get { throw new NoImpl(0x1d45f80); }
    }
    public static string SANDBOX_V2_RIFT_DAY_TEXT
    {
        [Rva(0x1d45e40)] get { throw new NoImpl(0x1d45e40); }
    }
    public static string SANDBOX_V2_RIFT_TARGET_PROGRESS
    {
        [Rva(0x1d46340)] get { throw new NoImpl(0x1d46340); }
    }
    public static string SANDBOX_V2_DUNGEON_SPHERE_MAX_DAY_FORMAT
    {
        [Rva(0x1d42380)] get { throw new NoImpl(0x1d42380); }
    }
    public static string SANDBOX_V2_DUNGEON_SPHERE_DAY_ASSESSMENT_FORMAT
    {
        [Rva(0x1d42240)] get { throw new NoImpl(0x1d42240); }
    }
    public static string SANDBOX_V2_DUNGEON_SPHERE_SETTLE_DAY_FORMAT
    {
        [Rva(0x1d426a0)] get { throw new NoImpl(0x1d426a0); }
    }
    public static string SANDBOX_V2_DUNGEON_SPHERE_RIFT_RESERVE_FORMAT
    {
        [Rva(0x1d424c0)] get { throw new NoImpl(0x1d424c0); }
    }
    public static string SANDBOX_V2_DUNGEON_SPHERE_RIFT_TODAY
    {
        [Rva(0x1d42560)] get { throw new NoImpl(0x1d42560); }
    }
    public static string SANDBOX_V2_DUNGEON_SPHERE_SEASON_REMAIN_FORMAT
    {
        [Rva(0x1d42600)] get { throw new NoImpl(0x1d42600); }
    }
    public static string SANDBOX_V2_DUNGEON_SPHERE_EMERGENCY_NO_ACTION
    {
        [Rva(0x1d422e0)] get { throw new NoImpl(0x1d422e0); }
    }
    public static string SANDBOX_V2_DUNGEON_SPHERE_RIFT_EMERGENCY_NO_ACTION
    {
        [Rva(0x1d42420)] get { throw new NoImpl(0x1d42420); }
    }
    public static string SANDBOX_V2_DUNGEON_DISCARD_AP_TITLE
    {
        [Rva(0x1d41160)] get { throw new NoImpl(0x1d41160); }
    }
    public static string SANDBOX_V2_DUNGEON_DISCARD_AP_DESC
    {
        [Rva(0x1d410c0)] get { throw new NoImpl(0x1d410c0); }
    }
    public static string SANDBOX_V2_DUNGEON_DISCARD_AP_CONFIRM
    {
        [Rva(0x1d41020)] get { throw new NoImpl(0x1d41020); }
    }
    public static string SANDBOX_V2_DUNGEON_SETTLE_GAME_TITLE
    {
        [Rva(0x1d421a0)] get { throw new NoImpl(0x1d421a0); }
    }
    public static string SANDBOX_V2_DUNGEON_SETTLE_GAME_DESC
    {
        [Rva(0x1d42060)] get { throw new NoImpl(0x1d42060); }
    }
    public static string SANDBOX_V2_DUNGEON_SETTLE_GAME_CONFIRM
    {
        [Rva(0x1d41f20)] get { throw new NoImpl(0x1d41f20); }
    }
    public static string SANDBOX_V2_DUNGEON_LOAD_ARCHIVE_TITLE
    {
        [Rva(0x1d41520)] get { throw new NoImpl(0x1d41520); }
    }
    public static string SANDBOX_V2_DUNGEON_LOAD_ARCHIVE_DESC
    {
        [Rva(0x1d412a0)] get { throw new NoImpl(0x1d412a0); }
    }
    public static string SANDBOX_V2_DUNGEON_LOAD_ARCHIVE_CONFIRM
    {
        [Rva(0x1d41200)] get { throw new NoImpl(0x1d41200); }
    }
    public static string SANDBOX_V2_DUNGEON_LOAD_ARCHIVE_SECOND_TITLE
    {
        [Rva(0x1d41480)] get { throw new NoImpl(0x1d41480); }
    }
    public static string SANDBOX_V2_DUNGEON_LOAD_ARCHIVE_SECOND_DESC
    {
        [Rva(0x1d413e0)] get { throw new NoImpl(0x1d413e0); }
    }
    public static string SANDBOX_V2_DUNGEON_LOAD_ARCHIVE_SECOND_CONFIRM
    {
        [Rva(0x1d41340)] get { throw new NoImpl(0x1d41340); }
    }
    public static string SANDBOX_V2_DUNGEON_SETTLE_GAME_TITLE_2
    {
        [Rva(0x1d42100)] get { throw new NoImpl(0x1d42100); }
    }
    public static string SANDBOX_V2_DUNGEON_SETTLE_GAME_DESC_2
    {
        [Rva(0x1d41fc0)] get { throw new NoImpl(0x1d41fc0); }
    }
    public static string SANDBOX_V2_DUNGEON_SETTLE_GAME_CONFIRM_2
    {
        [Rva(0x1d41e80)] get { throw new NoImpl(0x1d41e80); }
    }
    public static string SANDBOX_V2_DUNGEON_START_BATTLE_AP_NOT_ENOUGH
    {
        [Rva(0x1d42740)] get { throw new NoImpl(0x1d42740); }
    }
    public static string SANDBOX_V2_EXPEDITION_NODRINK_TITLE
    {
        [Rva(0x1d430a0)] get { throw new NoImpl(0x1d430a0); }
    }
    public static string SANDBOX_V2_EXPEDITION_NODRINK_DESC
    {
        [Rva(0x1d43000)] get { throw new NoImpl(0x1d43000); }
    }
    public static string SANDBOX_V2_EXPEDITION_NODRINK_CONFIRM
    {
        [Rva(0x1d42f60)] get { throw new NoImpl(0x1d42f60); }
    }
    public static string SANDBOX_V2_LOGISTICS_TITLE_FORMAT
    {
        [Rva(0x1d44900)] get { throw new NoImpl(0x1d44900); }
    }
    public static string SANDBOX_V2_LOGISTICS_OBTAIN_COUNT_FORMAT
    {
        [Rva(0x1d445e0)] get { throw new NoImpl(0x1d445e0); }
    }
    public static string SANDBOX_V2_DUNGEON_MISC_RIFT_END_ZERO_DAY_TIPS
    {
        [Rva(0x1d41700)] get { throw new NoImpl(0x1d41700); }
    }
    public static string SANDBOX_V2_DUNGEON_MISC_RIFT_END_TIPS
    {
        [Rva(0x1d41660)] get { throw new NoImpl(0x1d41660); }
    }
    public static string SANDBOX_V2_DUNGEON_MISC_RIFT_MAIN_MISSION_FINISH
    {
        [Rva(0x1d418e0)] get { throw new NoImpl(0x1d418e0); }
    }
    public static string SANDBOX_V2_DUNGEON_MISC_RIFT_MAIN_MISSION_NOT_FINISH
    {
        [Rva(0x1d41980)] get { throw new NoImpl(0x1d41980); }
    }
    public static string SANDBOX_V2_DUNGEON_MISC_RIFT_MAIN_MISSION_FAIL
    {
        [Rva(0x1d41840)] get { throw new NoImpl(0x1d41840); }
    }
    public static string SANDBOX_V2_DUNGEON_MISC_RIFT_RANDOM_NO_DIFFICULTY
    {
        [Rva(0x1d41a20)] get { throw new NoImpl(0x1d41a20); }
    }
    public static string SANDBOX_V2_BASEMENT_UPDATE_UNLOCK_DESC
    {
        [Rva(0x1d3d7e0)] get { throw new NoImpl(0x1d3d7e0); }
    }
    public static string SANDBOX_V2_DUNGEON_MISC_RIFT_DIFFICULTY_TITLE
    {
        [Rva(0x1d415c0)] get { throw new NoImpl(0x1d415c0); }
    }
    public static string SANDBOX_V2_DUNGEON_MISC_RIFT_GLOBAL_EFFECT_TITLE
    {
        [Rva(0x1d417a0)] get { throw new NoImpl(0x1d417a0); }
    }
    public static string SANDBOX_V2_ARCHIVE_FORMAT_ACHIEVEMENT_PROGRESS
    {
        [Rva(0x1d3d380)] get { throw new NoImpl(0x1d3d380); }
    }
    public static string SANDBOX_V2_DUNGEON_RIFT_CONFIRM_TITLE
    {
        [Rva(0x1d41de0)] get { throw new NoImpl(0x1d41de0); }
    }
    public static string SANDBOX_V2_DUNGEON_RIFT_CONFIRM_SUB_TITLE_SUC
    {
        [Rva(0x1d41ca0)] get { throw new NoImpl(0x1d41ca0); }
    }
    public static string SANDBOX_V2_DUNGEON_RIFT_CONFIRM_SUB_TITLE_FAIL
    {
        [Rva(0x1d41c00)] get { throw new NoImpl(0x1d41c00); }
    }
    public static string SANDBOX_V2_DUNGEON_RIFT_CONFIRM_SUB_TITLE_UN_COMPLETE
    {
        [Rva(0x1d41d40)] get { throw new NoImpl(0x1d41d40); }
    }
    public static string SANDBOX_V2_DUNGEON_RIFT_CONFIRM_LEAVE
    {
        [Rva(0x1d41b60)] get { throw new NoImpl(0x1d41b60); }
    }
    public static string SANDBOX_V2_RIFT_HAVE_AP_NOT_USED_TEXT
    {
        [Rva(0x1d45ee0)] get { throw new NoImpl(0x1d45ee0); }
    }
    public static string SANDBOX_V2_RIFT_TEAM_NOT_SELECTED_TEXT
    {
        [Rva(0x1d463e0)] get { throw new NoImpl(0x1d463e0); }
    }
    public static string SANDBOX_V2_ARCHIVE_QUEST_TYPE_LOCKED_TEXT
    {
        [Rva(0x1d3d420)] get { throw new NoImpl(0x1d3d420); }
    }
    public static string SANDBOX_V2_RIFT_SETTLE_MAIN_COMPLETE
    {
        [Rva(0x1d460c0)] get { throw new NoImpl(0x1d460c0); }
    }
    public static string SANDBOX_V2_RIFT_SETTLE_MAIN_UNCOMPLETE
    {
        [Rva(0x1d46200)] get { throw new NoImpl(0x1d46200); }
    }
    public static string SANDBOX_V2_RIFT_SETTLE_MAIN_FAIL
    {
        [Rva(0x1d46160)] get { throw new NoImpl(0x1d46160); }
    }
    public static string SANDBOX_V2_DUNGEON_QUEST_FINISH
    {
        [Rva(0x1d41ac0)] get { throw new NoImpl(0x1d41ac0); }
    }
    public static string SANDBOX_V2_COOK_RECIPE_UNLOCK
    {
        [Rva(0x1d40800)] get { throw new NoImpl(0x1d40800); }
    }
    public static string SANDBOX_V2_CRAFT_UNLOCK
    {
        [Rva(0x1d408a0)] get { throw new NoImpl(0x1d408a0); }
    }
    public static string SANDBOX_V2_GET_NEW_ACHIEVEMENT
    {
        [Rva(0x1d43960)] get { throw new NoImpl(0x1d43960); }
    }
    public static string SANDBOX_V2_MONTH_FIRST_PASS_TOAST
    {
        [Rva(0x1d44c20)] get { throw new NoImpl(0x1d44c20); }
    }
    public static string SANDBOX_V2_PREVIEW_SUPPLY_LOCK_TOAST
    {
        [Rva(0x1d45300)] get { throw new NoImpl(0x1d45300); }
    }
    public static string SANDBOX_V2_BASEMENT_UPGRADE_NOT_ENOUGH
    {
        [Rva(0x1d3d920)] get { throw new NoImpl(0x1d3d920); }
    }
    public static string SANDBOX_V2_BASEMENT_UPGRADE_ENOUGH
    {
        [Rva(0x1d3d880)] get { throw new NoImpl(0x1d3d880); }
    }
    public static string SANDBOX_V2_EXPLORE_MODE_ON_TITLE
    {
        [Rva(0x1d433c0)] get { throw new NoImpl(0x1d433c0); }
    }
    public static string SANDBOX_V2_EXPLORE_MODE_OFF_TITLE
    {
        [Rva(0x1d43320)] get { throw new NoImpl(0x1d43320); }
    }
    public static string SANDBOX_V2_EXPLORE_MODE_CONFIRM
    {
        [Rva(0x1d43280)] get { throw new NoImpl(0x1d43280); }
    }
    public static string SANDBOX_V2_EXPLORE_MODE_TOAST
    {
        [Rva(0x1d43460)] get { throw new NoImpl(0x1d43460); }
    }
    public static string SANDBOX_V2_GUIDE_GIVE_UP_FIRST_TITLE
    {
        [Rva(0x1d43be0)] get { throw new NoImpl(0x1d43be0); }
    }
    public static string SANDBOX_V2_GUIDE_GIVE_UP_FIRST_DESC
    {
        [Rva(0x1d43b40)] get { throw new NoImpl(0x1d43b40); }
    }
    public static string SANDBOX_V2_GUIDE_GIVE_UP_FIRST_CANCEL
    {
        [Rva(0x1d43a00)] get { throw new NoImpl(0x1d43a00); }
    }
    public static string SANDBOX_V2_GUIDE_GIVE_UP_FIRST_CONFIRM
    {
        [Rva(0x1d43aa0)] get { throw new NoImpl(0x1d43aa0); }
    }
    public static string SANDBOX_V2_GUIDE_GIVE_UP_SECOND_TITLE
    {
        [Rva(0x1d43e60)] get { throw new NoImpl(0x1d43e60); }
    }
    public static string SANDBOX_V2_GUIDE_GIVE_UP_SECOND_DESC
    {
        [Rva(0x1d43dc0)] get { throw new NoImpl(0x1d43dc0); }
    }
    public static string SANDBOX_V2_GUIDE_GIVE_UP_SECOND_CANCEL
    {
        [Rva(0x1d43c80)] get { throw new NoImpl(0x1d43c80); }
    }
    public static string SANDBOX_V2_GUIDE_GIVE_UP_SECOND_CONFIRM
    {
        [Rva(0x1d43d20)] get { throw new NoImpl(0x1d43d20); }
    }
    public static string SANDBOX_V2_CHALLENGE_START_DAY_DESC
    {
        [Rva(0x1d3f040)] get { throw new NoImpl(0x1d3f040); }
    }
    public static string SANDBOX_V2_CHALLENGE_DEFAULT_START_TS
    {
        [Rva(0x1d3e640)] get { throw new NoImpl(0x1d3e640); }
    }
    public static string SANDBOX_V2_CHALLENGE_NO_RECORD_DESC
    {
        [Rva(0x1d3ec80)] get { throw new NoImpl(0x1d3ec80); }
    }
    public static string SANDBOX_V2_CHALLENGE_HAS_RECORD_DESC
    {
        [Rva(0x1d3e6e0)] get { throw new NoImpl(0x1d3e6e0); }
    }
    public static string SANDBOX_V2_CHALLENGE_INACTIVATED_DESC
    {
        [Rva(0x1d3eb40)] get { throw new NoImpl(0x1d3eb40); }
    }
    public static string SANDBOX_V2_CHALLENGE_OCCUPIED_DESC
    {
        [Rva(0x1d3ed20)] get { throw new NoImpl(0x1d3ed20); }
    }
    public static string SANDBOX_V2_CHALLENGE_START_BATTLE_NO_RECORD
    {
        [Rva(0x1d3efa0)] get { throw new NoImpl(0x1d3efa0); }
    }
    public static string SANDBOX_V2_CHALLENGE_START_BATTLE_HAS_RECORD
    {
        [Rva(0x1d3ef00)] get { throw new NoImpl(0x1d3ef00); }
    }
    public static string SANDBOX_V2_CHALLENGE_REWARD_DESC
    {
        [Rva(0x1d3edc0)] get { throw new NoImpl(0x1d3edc0); }
    }
    public static string SANDBOX_V2_CHALLENGE_NEW_DEBUFF_DESC
    {
        [Rva(0x1d3ebe0)] get { throw new NoImpl(0x1d3ebe0); }
    }
    public static string SANDBOX_V2_CHALLENGE_SETTLE_ENEMY_RUSH_KILL_DESC
    {
        [Rva(0x1d3ee60)] get { throw new NoImpl(0x1d3ee60); }
    }
    public static string SANDBOX_V2_CHALLENGE_HOME_SETTLE_CONFIRM_TITLE
    {
        [Rva(0x1d3eaa0)] get { throw new NoImpl(0x1d3eaa0); }
    }
    public static string SANDBOX_V2_CHALLENGE_HOME_SETTLE_CONFIRM_DESC
    {
        [Rva(0x1d3e960)] get { throw new NoImpl(0x1d3e960); }
    }
    public static string SANDBOX_V2_CHALLENGE_HOME_SETTLE_CONFIRM_STR
    {
        [Rva(0x1d3ea00)] get { throw new NoImpl(0x1d3ea00); }
    }
    public static string SANDBOX_V2_CHALLENGE_HOME_FIRST_ENTRY_CONFIRM_TITLE
    {
        [Rva(0x1d3e8c0)] get { throw new NoImpl(0x1d3e8c0); }
    }
    public static string SANDBOX_V2_CHALLENGE_HOME_FIRST_ENTRY_CONFIRM_DESC
    {
        [Rva(0x1d3e780)] get { throw new NoImpl(0x1d3e780); }
    }
    public static string SANDBOX_V2_CHALLENGE_HOME_FIRST_ENTRY_CONFIRM_STR
    {
        [Rva(0x1d3e820)] get { throw new NoImpl(0x1d3e820); }
    }
    public static string SANDBOX_V2_CHALLENGE_UNLOCK_TOAST
    {
        [Rva(0x1d3f0e0)] get { throw new NoImpl(0x1d3f0e0); }
    }
    public static string VASE_BATTLE_SELECT_START
    {
        [Rva(0x1d53040)] get { throw new NoImpl(0x1d53040); }
    }
    public static string VASE_BATTLE_SELECT_NOT_ENOUGH
    {
        [Rva(0x1d52f00)] get { throw new NoImpl(0x1d52f00); }
    }
    public static string VASE_BATTLE_SELECT_OVERFLOW
    {
        [Rva(0x1d52fa0)] get { throw new NoImpl(0x1d52fa0); }
    }
    public static string VASE_BATTLE_SELECT_CLEAN
    {
        [Rva(0x1d52e60)] get { throw new NoImpl(0x1d52e60); }
    }
    public static string VASE_BATTLE_COST_HINT
    {
        [Rva(0x1d52d20)] get { throw new NoImpl(0x1d52d20); }
    }
    public static string VASE_BATTLE_SELECT_TIP_TITLE
    {
        [Rva(0x1d53180)] get { throw new NoImpl(0x1d53180); }
    }
    public static string VASE_BATTLE_SELECT_TIP_DESC
    {
        [Rva(0x1d530e0)] get { throw new NoImpl(0x1d530e0); }
    }
    public static string VASE_BATTLE_CLOUD_TIP
    {
        [Rva(0x1d52c80)] get { throw new NoImpl(0x1d52c80); }
    }
    public static string VASE_BATTLE_HINT_CONST_STRING
    {
        [Rva(0x1d52dc0)] get { throw new NoImpl(0x1d52dc0); }
    }
    public static string VASE_BATTLE_SYSMENU_CONTINUE
    {
        [Rva(0x1d53220)] get { throw new NoImpl(0x1d53220); }
    }
    public static string VASE_BATTLE_SYSMENU_QUIT
    {
        [Rva(0x1d532c0)] get { throw new NoImpl(0x1d532c0); }
    }
    public static string VASE_BATTLE_SYSMENU_RESTART
    {
        [Rva(0x1d53360)] get { throw new NoImpl(0x1d53360); }
    }
    public static string VASE_BATTLE_BATTLE_FINISH_WIN
    {
        [Rva(0x1d52be0)] get { throw new NoImpl(0x1d52be0); }
    }
    public static string VASE_BATTLE_BATTLE_FINISH_FAIL
    {
        [Rva(0x1d52b40)] get { throw new NoImpl(0x1d52b40); }
    }
    public static string VASE_BATTLE_BATTLE_FINISH_FAIL_TIP_1
    {
        [Rva(0x1d52960)] get { throw new NoImpl(0x1d52960); }
    }
    public static string VASE_BATTLE_BATTLE_FINISH_FAIL_TIP_2
    {
        [Rva(0x1d52a00)] get { throw new NoImpl(0x1d52a00); }
    }
    public static string VASE_BATTLE_BATTLE_FINISH_FAIL_TIP_3
    {
        [Rva(0x1d52aa0)] get { throw new NoImpl(0x1d52aa0); }
    }
    public static string VEC_BREAK_V2_SQUAD_ASSIST_CHAR_BANNED_IN_DEFENSE
    {
        [Rva(0x1d53b80)] get { throw new NoImpl(0x1d53b80); }
    }
    public static string VEC_BREAK_V2_ACT_NAME
    {
        [Rva(0x1d53400)] get { throw new NoImpl(0x1d53400); }
    }
    public static string VEC_BREAK_V2_DEFENSE_UNLOCK_COND_FORMAT
    {
        [Rva(0x1d53680)] get { throw new NoImpl(0x1d53680); }
    }
    public static string VEC_BREAK_V2_STAGE_CURR_LV_FMT
    {
        [Rva(0x1d53c20)] get { throw new NoImpl(0x1d53c20); }
    }
    public static string VEC_BREAK_V2_STAGE_MAX_LV_FMT
    {
        [Rva(0x1d53cc0)] get { throw new NoImpl(0x1d53cc0); }
    }
    public static string VEC_BREAK_V2_OFFENSE_LEVEL_CODE_NAME_FORMAT
    {
        [Rva(0x1d53a40)] get { throw new NoImpl(0x1d53a40); }
    }
    public static string VEC_BREAK_V2_DEFENSE_REMOVE_SQUAD_CONFIRM
    {
        [Rva(0x1d53540)] get { throw new NoImpl(0x1d53540); }
    }
    public static string VEC_BREAK_V2_DEFENSE_REMOVE_SQUAD_CANCEL
    {
        [Rva(0x1d534a0)] get { throw new NoImpl(0x1d534a0); }
    }
    public static string VEC_BREAK_V2_STAGE_ZONE_HOME_TODO_TITLE
    {
        [Rva(0x1d53e00)] get { throw new NoImpl(0x1d53e00); }
    }
    public static string VEC_BREAK_V2_UNLOCK_TIME_HINT_STR
    {
        [Rva(0x1d53ea0)] get { throw new NoImpl(0x1d53ea0); }
    }
    public static string VEC_BREAK_V2_DEFENSE_SCHEDULE_HINT_STR
    {
        [Rva(0x1d535e0)] get { throw new NoImpl(0x1d535e0); }
    }
    public static string VEC_BREAK_V2_ENTRY_OFFENSE_STAGE_NUM_TEXT
    {
        [Rva(0x1d53720)] get { throw new NoImpl(0x1d53720); }
    }
    public static string VEC_BREAK_V2_MILESTONE_ITEM_LOCK_TEXT
    {
        [Rva(0x1d537c0)] get { throw new NoImpl(0x1d537c0); }
    }
    public static string VEC_BREAK_V2_MILESTONE_TOTAL_PROGRESS_FORMAT
    {
        [Rva(0x1d539a0)] get { throw new NoImpl(0x1d539a0); }
    }
    public static string VEC_BREAK_V2_MILESTONE_REWARD_INFO_FORMAT
    {
        [Rva(0x1d53900)] get { throw new NoImpl(0x1d53900); }
    }
    public static string VEC_BREAK_V2_MILESTONE_PROGRESS_ALL_FINISHED
    {
        [Rva(0x1d53860)] get { throw new NoImpl(0x1d53860); }
    }
    public static string VEC_BREAK_V2_STAGE_NO_DATA_TOAST
    {
        [Rva(0x1d53d60)] get { throw new NoImpl(0x1d53d60); }
    }
    public static string VEC_BREAK_V2_REWARD_HINT_FMT
    {
        [Rva(0x1d53ae0)] get { throw new NoImpl(0x1d53ae0); }
    }
    [Rva(0x1cef100)] public static string GetErrorCodeDesc(long errorCode) { throw new NoImpl(0x1cef100); }
    [Rva(0x1cef550)] public static string MULTI_RET_CODE_TIP(int retCode) { throw new NoImpl(0x1cef550); }
    [Rva(0x1cef390)] public static string MULTI_BATTLE_ERROR_TIP(Torappu.Multiplayer.Servers.BattleProtocol.GameSettleInfo info) { throw new NoImpl(0x1cef390); }
    [Rva(0x1cef260)] public static string MULTI_BATTLE_ERROR_TIP_PUNISH(Torappu.Multiplayer.Servers.BattleProtocol.GameSettleInfo info) { throw new NoImpl(0x1cef260); }
    static StringRes() { } // .cctor 0x1cef6b0: static data is imported from original memory
}
