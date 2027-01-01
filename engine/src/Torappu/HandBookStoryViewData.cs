using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandBookStoryViewData
{
    public List<StoryText> stories;
    public string storyTitle;
    public bool unLockorNot;

    [Rva(0x246dff0)] public HandBookStoryViewData() { throw new NoImpl(0x246dff0); }

    public partial class StoryText
    {
        public string storyText;
        public DataUnlockType unLockType;
        public string unLockParam;
        public DataUnlockType showType;
        public string showParam;
        public string unLockString;
        public List<string> patchIdList;

        [Rva(0x247b430)] public StoryText() { throw new NoImpl(0x247b430); }
        [Rva(0x247b4a0)] public StoryText(string text, DataUnlockType unLockType, string unLockParam, string unLockString, List<string> patchIdList) { throw new NoImpl(0x247b4a0); }
    }
}
