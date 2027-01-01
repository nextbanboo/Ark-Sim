using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Npc
{
    public Dictionary<string, List<Normal>> normal;
    public Base basement;

    [Rva(0x52acc0)] public PlayerSandboxV3Npc() { }

    public enum DialogType
    {
        NONE = 0,
        BEFORE_BATTLE = 1,
        IN_BATTLE = 2,
        AFTER_BATTLE = 3,
    }

    public partial class Normal
    {
        public string id;
        public int instId;
        public bool enable;
        public SandboxV3QuestLineBadgeType badge;
        public List<DialogType> dialog;

        [Rva(0x52acc0)] public Normal() { }
    }

    public partial class Base
    {
        public List<Trap> trap;
        public List<string> enemy;

        [Rva(0x52acc0)] public Base() { }

        public partial class Trap
        {
            public int instId;
            public string id;
            public bool enable;

            [Rva(0x52acc0)] public Trap() { }
        }
    }
}
