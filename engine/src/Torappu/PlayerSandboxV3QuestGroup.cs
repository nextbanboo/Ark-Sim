using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3QuestGroup
{
    public List<Quest> quests;
    public List<string> complete;

    [Rva(0x52acc0)] public PlayerSandboxV3QuestGroup() { }

    public partial class Quest
    {
        public string id;
        public State state;
        public List<List<int>> progress;

        [Rva(0x52acc0)] public Quest() { }

        public enum State
        {
            UNCOMPLETE = 0,
            COMPLETED = 1,
            CLOSED = 2,
        }
    }
}
