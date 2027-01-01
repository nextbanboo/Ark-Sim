using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.AVG;

public partial class AVG : SingletonMonoBehaviour<AVG>
{
    public UnityEngine.Object _prefab;
    public Action<Story> _onStoryEndCB;
    public Torappu.Resource.DirectAssetLoader _assetLoader;
    public AVGVariableConfig _variableConfig;
    public PerformanceStoryMiddleware m_performanceStory;

    [Rva(0x423bd40)] [Visual] public PerformanceStoryMiddleware _GetOrCreatePerformanceStory() { return default; }
    [Rva(0x423b870)] [Visual] public void StartStory(string storyId, Action<Story> onStoryEnd) { }
    [Rva(0x423b930)] [Visual] public void StartStory(string storyId, Action<Story> onStoryEnd, Story.StoryParam param) { }
    [Rva(0x423b6f0)] [Visual] public void StartStory(TextAsset storyTextAsset, Action<Story> onStoryEnd, Story.StoryParam param) { }
    [Rva(0x423b630)] [Visual] public void StartStoryByString(string storyContent, Action<Story> onStoryEnd) { }
    [Rva(0x423bca0)] [Visual] public void StopStory() { }
    [Rva(0x423b0f0)] [Visual] public void InterruptStory() { }
    [Rva(0x423b590)] [Visual] public void ReloadCommonData() { }
    [Rva(0x423b090)] [Visual] public AVGVariableConfig GetVariableConfig() { return default; }
    [Rva(0x423c640)] [Visual] public void _StartStoryInternal(TextAsset storyTextAsset, Story.StoryParam param, Action<Story> onStoryEnd) { }
    [Rva(0x423c330)] [Visual] public void _StartStoryInternalByString(string storyContent, Story.StoryParam param, Action<Story> onStoryEnd, string hintName) { }
    [Rva(0x423be90)] [Visual] public void _OnStoryEnd(object arg) { }
    [Rva(0x423c160)] [Visual] public void _OnStoryFailed(object arg) { }
    [Rva(0x423b190)] [Visual] public override void OnInit() { }
    [Rva(0x423c750)] [Visual] public AVG() { }

    public partial class PerformanceStoryMiddleware {
    } // Empty shell: not translated
}
