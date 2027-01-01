using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class DeviceInfoUtil
{
    public const string IOS_ON_MAC_SDK_IDENTIFIER = "YES";
    public const string CPU_MODEL_INTEL = "intel";
    public const string CPU_MODEL_AMD = "amd";
    public static SimulatorInfo s_simInfo;
    public const int SYS_MEMORY_LIMIT_2G = 2200;
    public const int SYS_MEMORY_LIMIT_4G = 4500;
    public const string UI_PC_MODE_LOCAL_CACHE = "key_ui_pc_mode_localcache";

    [Rva(0x6a70ce0)] public static SimulatorInfo EstimateSimulatorInfo() { throw new NoImpl(0x6a70ce0); }
    [Rva(0x6a70f80)] public static SimulatorInfo _SimulatorInfoAndroid() { throw new NoImpl(0x6a70f80); }
    [Rva(0x6a71290)] public static SimulatorInfo _SimulatorInfoIOS() { throw new NoImpl(0x6a71290); }
    [Rva(0x6a70e60)] public static int GetSystemMemorySize() { throw new NoImpl(0x6a70e60); }
    [Rva(0x6a70ec0)] public static bool IsPCMode() { throw new NoImpl(0x6a70ec0); }
    [Rva(0x6a70f20)] public static void SetPCMode(bool isPCMode) { throw new NoImpl(0x6a70f20); }
    [Rva(0x6a71370)] public DeviceInfoUtil() { throw new NoImpl(0x6a71370); }

    public enum SimulatorInfo
    {
        NONE = 0,
        MOBILE = 1,
        MUMU = 2,
        ANDROID_X86 = 3,
        IOS_ON_MAC = 4,
        UNKNOW_SIMULATOR = 5,
        EDITOR = 6,
        WINDOWS = 7,
    }
}
