using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3Data
{
    public List<ActMultiV3SelectStepData> selectStepDataList;
    public List<ActMultiV3SquadInfoData> squadInfoList;
    public List<ActMultiV3IdentityData> identityDataList;
    public List<ActMultiV3SquadEffectData> squadEffectList;
    public Dictionary<string, ActMultiV3TargetMissionData> targetMissionDataDict;
    public Dictionary<string, ActMultiV3MapTypeData> mapTypeDataDict;
    public Dictionary<string, ActMultiV3MapData> mapDataDict;
    public Dictionary<string, ActMultiV3MapModeData> mapModeDataDict;
    public Dictionary<string, ActMultiV3MapDiffData> mapDiffDataDict;
    public Dictionary<string, string> missionTitleDict;
    public Dictionary<string, ActMultiV3TitleData> titleDataDict;
    public Dictionary<string, ActMultiV3PhotoTypeData> photoTypeDataDict;
    public Dictionary<string, ActMultiV3WeeklyPhotoRewardData> photoWeeklyRewardDataDict;
    public Dictionary<string, ActMultiV3MatchPosData> matchPosDataDict;
    public List<string> enabledEmoticonThemeIdList;
    public Dictionary<string, ActMultiV3DiffStarRewardData> diffStarRewardDict;
    public List<ActMultiV3MilestoneData> milestoneList;
    public List<ActMultiV3TipsData> tipsDataList;
    public List<CommonReportPlayerData> reportDataList;
    public List<ActMultiV3TempCharData> tempCharDataList;
    public ActMultiV3ConstToastData constToastData;
    public ActMultiV3ConstData constData;
    public Dictionary<string, ActMultiV3SailBoatLevelPoolData> sailBoatLevelPoolDict;
    public Dictionary<string, List<ActMultiV3SailBoatBlockPoolData>> sailBoatBlockPoolDict;
    public Dictionary<string, ActMultiV3SailBoatBlockInfoData> sailBoatBlockInfoList;

    [Rva(0x236db80)] public ActMultiV3Data() { throw new NoImpl(0x236db80); }
}
