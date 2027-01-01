using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TorappuAudio : PersistentSingleton<TorappuAudio>
{
    public Torappu.Audio.Middleware.AudioMiddleware m_middleware;
    public static System.Text.StringBuilder m_sb;

    [Rva(0x19d1a20)] [Visual] public static ChannelStatus GetChannelStatus(string channelTag) { return default; }
    [Rva(0x19d21c0)] [Visual] public static bool PlayBattle(string signal, string subSignal) { return default; }
    [Rva(0x19d22f0)] [Visual] public static bool PlayBattle(string signal, string subSignal, Vector3 worldPosition) { return default; }
    [Rva(0x19d2410)] [Visual] public static bool PlayBattle(string signal, string subSignal, Torappu.Audio.Engine.AudioSpatialParams playOptions) { return default; }
    [Rva(0x19d2080)] [Visual] public static Torappu.Audio.Middleware.AudioAtom[] PlayBattleAndGetAtoms(string signal, string subSignal, Vector3 worldPosition) { return default; }
    [Rva(0x19d1f40)] [Visual] public static Torappu.Audio.Middleware.AudioAtom[] PlayBattleAndGetAtoms(string signal, string subSignal, Torappu.Audio.Engine.AudioSpatialParams playOptions) { return default; }
    [Rva(0x19d2910)] [Visual] public static bool PlayUI(string signal, string subSignal) { return default; }
    [Rva(0x19d27e0)] [Visual] public static bool PlaySystem(string signal, string subSignal) { return default; }
    [Rva(0x19d26f0)] [Visual] public static bool PlayEvent(string eventName) { return default; }
    [Rva(0x19d2610)] [Visual] public static bool PlayEvent(string eventName, Vector3 worldPosition) { return default; }
    [Rva(0x19d2530)] [Visual] public static bool PlayEvent(string eventName, Torappu.Audio.Engine.AudioSpatialParams playOptions) { return default; }
    [Rva(0x19d1960)] [Visual] public static string CreateEventName(string module, string signal, string subSignal) { return default; }
    [Rva(0x19d1810)] [Visual] public static Torappu.Audio.AudioChannelConfigScope BeginChannelConfigScope(Torappu.Audio.AudioChannelScopeConfig config) { return default; }
    [Rva(0x19d3230)] [Visual] public static bool TestEvent(string eventName) { return default; }
    [Rva(0x19d3360)] [Visual] public static bool TryResolveSignal(Torappu.Audio.AudioSignalRef signal, out bool isLoopSfx, out bool isMusic, out string eventName) { isLoopSfx = default; isMusic = default; eventName = default; return default; }
    [Rva(0x19d1de0)] [Visual] public static Torappu.Audio.Middleware.AudioAtom[] PlayAndGetAtoms(string module, string signal, string subSignal) { return default; }
    [Rva(0x19d1bc0)] [Visual] public static void PlayAndGetAtoms(string module, string signal, string subSignal, Torappu.Audio.Engine.AudioSpatialParams playOptions, List<Torappu.Audio.Middleware.AudioAtom> atoms) { }
    [Rva(0x19d2da0)] [Visual] public static void SetListenerPosition(Vector3 worldPosition, Quaternion worldRotation) { }
    [Rva(0x19d2a40)] [Visual] public static void PreloadBattle(string persistTag, string signal, string subSignal) { }
    [Rva(0x19d2c20)] [Visual] public static void PreloadUI(string persistTag, string signal, string subSignal) { }
    [Rva(0x19d2b30)] [Visual] public static void PreloadSystem(string persistTag, string signal, string subSignal) { }
    [Rva(0x19d3630)] [Visual] public static void UnloadPreloadedAssets(string persistTag) { }
    [Rva(0x19d30d0)] [Visual] public static void StopPreloadedEvents(string persistTag) { }
    [Rva(0x19d1a90)] [Visual] public static void Init() { }
    [Rva(0x19d2d10)] [Visual] public static void ReloadBanks() { }
    [Rva(0x19d2f60)] [Visual] public static void StopAll(float fadeTime, bool exceptMusic) { }
    [Rva(0x19d3b20)] [Visual] public void _Init() { }
    [Rva(0x19d4640)] [Visual] public void _ReloadBanks() { }
    [Rva(0x19d3850)] [Visual] public static string _GenerateEventName(string module, string signal, string subSignal) { return default; }
    [Rva(0x19d3e40)] [Visual] public bool _Play(string module, string signal, string subSignal, Vector3 worldPosition) { return default; }
    [Rva(0x19d4270)] [Visual] public bool _Play(string module, string signal, string subSignal, Torappu.Audio.Engine.AudioSpatialParams playOptions) { return default; }
    [Rva(0x19d4100)] [Visual] public void _Play(string module, string signal, string subSignal, Vector3 worldPosition, out Torappu.Audio.Middleware.AudioAtom[] atoms) { atoms = default; }
    [Rva(0x19d3f90)] [Visual] public void _Play(string module, string signal, string subSignal, Torappu.Audio.Engine.AudioSpatialParams playOptions, out Torappu.Audio.Middleware.AudioAtom[] atoms) { atoms = default; }
    [Rva(0x19d43c0)] [Visual] public void _Play(string module, string signal, string subSignal, Torappu.Audio.Engine.AudioSpatialParams playOptions, List<Torappu.Audio.Middleware.AudioAtom> atoms) { }
    [Rva(0x19d3d20)] [Visual] public bool _PlayEvent(string eventName, Vector3 worldPosition) { return default; }
    [Rva(0x19d3c10)] [Visual] public bool _PlayEvent(string eventName, Torappu.Audio.Engine.AudioSpatialParams playOptions) { return default; }
    [Rva(0x19d4530)] [Visual] public void _Preload(string persistTag, string module, string signal, string subSignal) { }
    [Rva(0x19d49b0)] [Visual] public void _UnloadPreloadedAssets(string persistTag) { }
    [Rva(0x19d48f0)] [Visual] public void _StopPreloadedEvents(string persistTag) { }
    [Rva(0x19d46f0)] [Visual] public void _SetListenerPosition(Vector3 worldPosition, Quaternion worldRotation) { }
    [Rva(0x19d4810)] [Visual] public void _StopAll(float fadeTime, bool exceptMusic) { }
    [Rva(0x19d1b20)] [Visual] public override void OnInit() { }
    [Rva(0x19d3790)] [Visual] public void Update() { }
    [Rva(0x19d4b00)] [Visual] public TorappuAudio() { }
    static TorappuAudio() { } // .cctor 0x19d4a70: static data is imported from original memory

    public partial struct ChannelStatus
    {
        public float timePercent;

    }
}
