using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class Act56SideIter2ExtraBattleInfo
{
    public const string DREAMKEEPER_LOG_KEY = "SIMPLE,,act56side_dreamkeeper";
    public const string CHAIN_MAX_LOG_KEY = "SIMPLE,,act56side_chain_max";
    public HashSet<uint> m_countedDreamkeeperUids;
    public Dictionary<uint, Character> m_listenedCharacters;
    public EventPool.EventCallbackDelegate m_onUnitBorn;
    public EventPool.EventCallbackDelegate m_onUnitFinish;
    public EventPool.EventCallbackDelegate m_onMarkBuffStart;
    public int m_reportedChainLength;
    public bool m_bound;

    [Rva(0x86ae80)] public Act56SideIter2ExtraBattleInfo() { throw new NoImpl(0x86ae80); }
    [Rva(0x86a180)] public void Bind() { throw new NoImpl(0x86a180); }
    [Rva(0x86a390)] public void Dispose() { throw new NoImpl(0x86a390); }
    [Rva(0x86a640)] public void OnChainEdgeCreated(Act56SideChainStateMachine chain, Act56SideChainStateMachine.Edge edge) { throw new NoImpl(0x86a640); }
    [Rva(0x86ac10)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x86ac10); }
    [Rva(0x86acb0)] public void _OnUnitFinish(object arg) { throw new NoImpl(0x86acb0); }
    [Rva(0x86a830)] public void _ListenCharacter(Character character) { throw new NoImpl(0x86a830); }
    [Rva(0x86a790)] public void _DetachMarkListener(Character character) { throw new NoImpl(0x86a790); }
    [Rva(0x86aab0)] public void _OnMarkBuffStart(object arg) { throw new NoImpl(0x86aab0); }
    [Rva(0x86adc0)] public void _TryCountDreamkeeper(Character character) { throw new NoImpl(0x86adc0); }
    [Rva(0x86a9c0)] public static int _MeasureChainThroughNewEdge(Act56SideChainStateMachine chain, Act56SideChainStateMachine.Edge edge) { throw new NoImpl(0x86a9c0); }
    [Rva(0x86a910)] public static void _Log(string key, int deltaValue) { throw new NoImpl(0x86a910); }
}
