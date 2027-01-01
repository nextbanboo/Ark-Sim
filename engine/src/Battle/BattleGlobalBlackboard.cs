using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class BattleGlobalBlackboard
{
    public const BlackboardChannelMask ALL_CHANNEL_MASK = (BlackboardChannelMask)(127);
    public Blackboard[] m_blackboards;

    [Rva(0x6bb580)] public void Assign(BlackboardChannel channel, string key, float value) { { _EnsureChannel(channel).Assign(key, value); } }
    [Rva(0x6bb410)] public void Assign(BlackboardChannel channel, string key, int value) { throw new NoImpl(0x6bb410); }
    [Rva(0x6bb630)] public void Assign(BlackboardChannel channel, string key, FP value) { throw new NoImpl(0x6bb630); }
    [Rva(0x6bbd30)] public bool TryGetFP(BlackboardChannel channel, string key, out FP value) { throw new NoImpl(0x6bbd30); }
    [Rva(0x6bb9d0)] public FP GetFpOrDefault(BlackboardChannel channel, string key, FP defaultValue, bool showWarning) { return _EnsureChannel(channel).GetFpOrDefault(key,defaultValue,showWarning); }
    [Rva(0x6bb4d0)] public void Assign(BlackboardChannel channel, string key, string value) { throw new NoImpl(0x6bb4d0); }
    [Rva(0x6bbb70)] public void RemoveKey(BlackboardChannel channel, string key) { throw new NoImpl(0x6bbb70); }
    [Rva(0x6bb850)] public bool ContainsKey(BlackboardChannel channel, string key) { throw new NoImpl(0x6bb850); }
    [Rva(0x6bb780)] public bool ContainsKey(BlackboardChannelMask channelMask, string key) { throw new NoImpl(0x6bb780); }
    [Rva(0x6bbe90)] public bool TryGetInt(BlackboardChannel channel, string key, out int value) { throw new NoImpl(0x6bbe90); }
    [Rva(0x6bbde0)] public bool TryGetFloat(BlackboardChannel channel, string key, out float value) { throw new NoImpl(0x6bbde0); }
    [Rva(0x6bbf40)] public bool TryGetString(BlackboardChannel channel, string key, out string value) { throw new NoImpl(0x6bbf40); }
    [Rva(0x6bbaa0)] public int GetIntOrDefault(BlackboardChannel channel, string key, int defaultValue, bool showWarning) { throw new NoImpl(0x6bbaa0); }
    [Rva(0x6bb900)] public float GetFloatOrDefault(BlackboardChannel channel, string key, float defaultValue, bool showWarning) { { return _EnsureChannel(channel).GetFloatOrDefault(key, defaultValue, showWarning); } }
    [Rva(0x6bbc20)] public void Reset() { throw new NoImpl(0x6bbc20); }
    [Rva(0x6bbff0)] public Blackboard _EnsureChannel(BlackboardChannel channel) { return m_blackboards[(int)channel] ??= new Blackboard(); }
    [Rva(0x6bc110)] public BattleGlobalBlackboard() { throw new NoImpl(0x6bc110); }

    public enum BlackboardChannel
    {
        CHARACTER = 0,
        ENEMY = 1,
        LEVEL = 2,
        ROGUELIKE = 3,
        AUTOCHESS = 4,
        COOPERATE = 5,
        SANDBOXV3 = 6,
        E_NUM = 7,
    }

    public enum BlackboardChannelMask
    {
        CHARACTER = 1,
        ENEMY = 2,
        LEVEL = 4,
        ROGUELIKE = 8,
        AUTOCHESS = 16,
        COOPERATE = 32,
        SANDBOXV3 = 64,
    }
}
