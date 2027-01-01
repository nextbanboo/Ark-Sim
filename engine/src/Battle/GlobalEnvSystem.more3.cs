using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class GlobalEnvSystem
{
    partial class EnvManager
    {
        public partial class EnvEvent
        {
            public Entity entity;
            public string eventName;
            public Blackboard eventBlackboard;

            [Rva(0x52acc0)] public EnvEvent() { }
        }
    }
}
