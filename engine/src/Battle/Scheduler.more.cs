using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class Scheduler
{
    public sealed partial class __c__DisplayClass147_0
    {
        public Action<LevelData.WaveData.FragmentData.ActionData> cb;
        public LevelData.WaveData.FragmentData.ActionData data;

        [Rva(0x52acc0)] public __c__DisplayClass147_0() { }
        [Rva(0x9be7b0)] public void __DoPreviewCursor_b__0() { if (cb != null) cb(data); }
    }

    public sealed partial class __c__DisplayClass148_0
    {
        public Action<LevelData.WaveData.FragmentData.ActionData> cb;
        public LevelData.WaveData.FragmentData.ActionData data;

        [Rva(0x52acc0)] public __c__DisplayClass148_0() { }
        [Rva(0x9be7b0)] public void __DoStory_b__0(Torappu.AVG.Story _) { if (cb != null) cb(data); }
    }
}
