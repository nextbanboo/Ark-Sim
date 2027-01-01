using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRecruit
{
    public NormalModel normal;

    [Rva(0x225cd90)] public PlayerRecruit() { throw new NoImpl(0x225cd90); }

    public partial class NormalModel
    {
        public ListDict<string, SlotModel> slots;

        [Rva(0x224c0b0)] public NormalModel() { throw new NoImpl(0x224c0b0); }

        public partial class SlotModel
        {
            public State state;
            public int[] tags;
            public TagItem[] selectTags;
            public DateTime startTs;
            public DateTime maxFinishTs;
            public DateTime realFinishTs;
            public int durationInSec;

            [Rva(0x52acc0)] public SlotModel() { }

            public partial class TagItem
            {
                public int tagId;
                public bool pick;

                [Rva(0x52acc0)] public TagItem() { }
            }

            public enum State
            {
                LOCK = 0,
                IDLE = 1,
                BUSY = 2,
                FAST_FINISH = 3,
            }
        }
    }
}
