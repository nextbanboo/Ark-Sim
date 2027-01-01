using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.AVG;

public partial class Story
{
    public const string STORY_PARAM_GOTO_CHARINFOID = "gotoCharInfoId";
    public string id;
    public string title;
    public string briefId;
    public bool isTutorial;
    public bool isSkippable;
    public bool isAutoable;
    public bool isVideoOnly;
    public bool denyAutoSwitchScene;
    public bool dontClearGameObjectPoolOnStart;
    public AVGController.FitMode fitMode;
    public Torappu.UI.CharacterSortType characterSortType;
    public StoryParam param;
    public List<Command> commands;
    public StoryOutPut m_outPut;

    public StoryOutPut Output
    {
        [Rva(0x685f20)] [Visual] get { return default; }
        [Rva(0x42c52e0)] [Visual] set { }
    }
    public string OverrideId
    {
        [Rva(0x52cd20)] [Visual] get { return default; }
        [Rva(0x42c52f0)] [Visual] set { }
    }
    [Rva(0x42c51b0)] [Visual] public string TryGetStrParam(string paramName) { return default; }
    [Rva(0x42c5280)] [Visual] public Story() { }

    public partial struct StoryParam {
    } // Empty shell: not translated

    public partial struct StoryOutPut {
    } // Empty shell: not translated
}
