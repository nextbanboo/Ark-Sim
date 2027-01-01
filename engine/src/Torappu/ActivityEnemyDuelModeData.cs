using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelModeData
{
    public string modeId;
    public bool isMultiPlayer;
    public bool isRoom;
    public EnemyDuelModeType modeType;
    public List<string> stageIds;
    public int pageId;
    public int innerSortId;
    public string modeName;
    public string modeShortName;
    public string modeEnName;
    public int maxPlayer;
    public string preposedMode;
    public long startTs;
    public long endTs;
    public string entryPicId;
    public List<string> titlePics;
    public string modeTarget;
    public string modeDesc;
    public string modeRecordDesc;
    public bool extraTag;
    public string modeAvatarPicId;
    public string modeAvatarName;
    public string modeAvatarText;
    public bool hasUnlockToast;

    [Rva(0x52acc0)] public ActivityEnemyDuelModeData() { }
}
