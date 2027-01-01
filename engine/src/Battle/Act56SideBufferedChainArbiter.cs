using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class Act56SideBufferedChainArbiter
{
    public Dictionary<uint, SourcePool> m_pools;
    public List<uint> m_workingSourceIds;
    public long m_nextArrivalSequence;
    public Func<uint, string> m_debugNameResolver;

    public int pendingSourceCount
    {
        [Rva(0x865e20)] get { throw new NoImpl(0x865e20); }
    }
    public int pendingCandidateCount
    {
        [Rva(0x865cb0)] get { throw new NoImpl(0x865cb0); }
    }
    public string debugDescription
    {
        [Rva(0x865a40)] get { throw new NoImpl(0x865a40); }
    }
    public CandidateDebugView[] candidatesDebug
    {
        [Rva(0x865540)] get { throw new NoImpl(0x865540); }
    }
    [Rva(0x525040)] public void SetDebugNameResolver(Func<uint, string> debugNameResolver) { throw new NoImpl(0x525040); }
    [Rva(0x865150)] public string _GetDebugName(uint characterId) { throw new NoImpl(0x865150); }
    [Rva(0x8642f0)] public bool Record(uint source, uint target, long recordedTick, bool isDamage) { throw new NoImpl(0x8642f0); }
    [Rva(0x864220)] public bool IsDamageCandidate(uint source, uint target) { throw new NoImpl(0x864220); }
    [Rva(0x864120)] public bool ContainsSource(uint source) { throw new NoImpl(0x864120); }
    [Rva(0x864180)] public int GetCandidateCount(uint source) { throw new NoImpl(0x864180); }
    [Rva(0x864530)] public void RemoveCharacter(uint characterId, Action<uint> onSourceFinished) { throw new NoImpl(0x864530); }
    [Rva(0x864850)] public int Resolve(long currentTick, Func<uint, bool> isSourceValid, Func<uint, bool> isTargetValid, Func<uint, uint, int> compareTargetPriority, Func<uint, uint, Act56SideChainStateMachine.CommitResult> tryCommit, Action<uint, uint> onCommitted, Action<uint> onSourceFinished) { throw new NoImpl(0x864850); }
    [Rva(0x863f70)] public void Clear(Action<uint> onSourceFinished) { throw new NoImpl(0x863f70); }
    [Rva(0x865200)] public static bool _TrySelectSourceCandidate(SourcePool pool, Func<uint, bool> isTargetValid, Func<uint, uint, int> compareTargetPriority, out Candidate selected) { throw new NoImpl(0x865200); }
    [Rva(0x865060)] public static int _CompareArrival(Candidate left, Candidate right) { throw new NoImpl(0x865060); }
    [Rva(0x8650d0)] public void _FinishSource(uint sourceId, Action<uint> onSourceFinished) { throw new NoImpl(0x8650d0); }
    [Rva(0x865470)] public Act56SideBufferedChainArbiter() { throw new NoImpl(0x865470); }

    public partial struct Candidate
    {
        public uint source { get; set; }
        public uint target { get; set; }
        public long arrivalSequence { get; set; }
        public bool isDamage { get; set; }
        [Rva(0x875b80)] public Candidate(uint source, uint target, long arrivalSequence, bool isDamage) : this() { throw new NoImpl(0x875b80); }
    }

    public sealed partial class SourcePool
    {
        public Dictionary<uint, Candidate> m_candidates;
        public long m_recordedTick;

        [Rva(0x877da0)] public SourcePool(long recordedTick) { throw new NoImpl(0x877da0); }
        protected SourcePool() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class CandidateDebugView
    {
        public string sourceName { get; set; }
        public string targetName { get; set; }
        public long recordedTick { get; set; }
        public long arrivalSequence { get; set; }
        public string debugDescription
        {
            [Rva(0x875980)] get { throw new NoImpl(0x875980); }
        }
        [Rva(0x875910)] public CandidateDebugView(string sourceName, string targetName, long recordedTick, long arrivalSequence) { throw new NoImpl(0x875910); }
        protected CandidateDebugView() { } // Placeholder: for subclasses and for loading snapshots
    }
}
