using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class StoryDB : Torappu.DB.SimpleKVTable<StoryData, StoryDB>
{
    public const char KEY_SEPARATOR = (char)124;
    public Dictionary<StoryData.Trigger, List<StoryData>> m_triggerToStories;
    public List<StoryData>[] m_regexStories;

    [Rva(0x215cd80)] public override void OnInit() { throw new NoImpl(0x215cd80); }
    [Rva(0x215cab0)] public StoryData GetFirstStoryToTrig(StoryData.Trigger.TriggerType trigType, string key, bool forceRepeatableAndOmitCommitAndStageCond, bool fetchEvenIfAvgIsRunning) { throw new NoImpl(0x215cab0); }
    [Rva(0x215c8a0)] public StoryData GetFirstStoryForResPreference(StoryData.Trigger.TriggerType trigType, string key) { throw new NoImpl(0x215c8a0); }
    [Rva(0x215c9c0)] public StoryData GetFirstStoryOnPageLoaded(AVGPageKey avgPage, bool forceRepeatableAndOmitCommit) { throw new NoImpl(0x215c9c0); }
    [Rva(0x215c650)] public StoryData[] GetAllStoryToTrig(StoryData.Trigger.TriggerType trigType, string key) { throw new NoImpl(0x215c650); }
    [Rva(0x215c4d0)] public bool CheckStoryWithoutConsiderTrigger(string storyId, bool allowMissing) { return false; /* battle only, no story */ }
    [Rva(0x215d2a0)] public void _AddTrigger(StoryData.Trigger trigger, StoryData story) { throw new NoImpl(0x215d2a0); }
    [Rva(0x215d520)] public bool _TryGetCandidates(StoryData.Trigger.TriggerType trigType, string key, out List<StoryData> candidates) { throw new NoImpl(0x215d520); }
    [Rva(0x215d800)] public StoryDB() { throw new NoImpl(0x215d800); }
}
