using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// 骨架第二版补的嵌套类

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
