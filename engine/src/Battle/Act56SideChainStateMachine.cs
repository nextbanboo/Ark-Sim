using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class Act56SideChainStateMachine
{
    public Dictionary<uint, Node> m_nodes;
    public Func<uint, string> m_debugNameResolver;
    public Action<Edge> onEdgeCreated;
    public Action<Edge> onEdgeRemoved;

    public int nodeCount
    {
        [Rva(0x869ae0)] get { throw new NoImpl(0x869ae0); }
    }
    public int edgeCount
    {
        [Rva(0x8699a0)] get { throw new NoImpl(0x8699a0); }
    }
    public int pendingCount
    {
        [Rva(0x869ee0)] get { throw new NoImpl(0x869ee0); }
    }
    public string debugDescription
    {
        [Rva(0x869690)] get { throw new NoImpl(0x869690); }
    }
    public NodeDebugView[] nodesDebug
    {
        [Rva(0x869b30)] get { throw new NoImpl(0x869b30); }
    }
    [Rva(0x868af0)] public bool Register(uint nodeId) { throw new NoImpl(0x868af0); }
    [Rva(0x52e730)] public void SetDebugNameResolver(Func<uint, string> debugNameResolver) { m_debugNameResolver = debugNameResolver; }
    [Rva(0x8686c0)] public void GatherEdges(List<Edge> results) { throw new NoImpl(0x8686c0); }
    [Rva(0x8693f0)] public string _GetDebugName(uint nodeId) { throw new NoImpl(0x8693f0); }
    [Rva(0x8684e0)] public bool Contains(uint nodeId) { throw new NoImpl(0x8684e0); }
    [Rva(0x868ce0)] public bool SetDreamkeeper(uint nodeId, bool isDreamkeeper) { throw new NoImpl(0x868ce0); }
    [Rva(0x868900)] public bool IsDreamkeeper(uint nodeId) { throw new NoImpl(0x868900); }
    [Rva(0x868980)] public bool IsMember(uint nodeId) { throw new NoImpl(0x868980); }
    [Rva(0x8682a0)] public bool CanCreateFrom(uint nodeId) { throw new NoImpl(0x8682a0); }
    [Rva(0x868210)] public bool CanBeNewTarget(uint nodeId) { throw new NoImpl(0x868210); }
    [Rva(0x868f90)] public CommitResult TryCommitEdge(uint sourceId, uint targetId) { throw new NoImpl(0x868f90); }
    [Rva(0x868fb0)] public CommitResult TryCommitEdge(uint sourceId, uint targetId, Func<bool> prepareCommit) { throw new NoImpl(0x868fb0); }
    [Rva(0x868a20)] public bool IsSuccessor(uint sourceId, uint targetId) { throw new NoImpl(0x868a20); }
    [Rva(0x869170)] public bool TryGetPredecessor(uint nodeId, out uint predecessor) { throw new NoImpl(0x869170); }
    [Rva(0x869210)] public bool TryGetSuccessor(uint nodeId, out uint successor) { throw new NoImpl(0x869210); }
    [Rva(0x868840)] public NodeState GetState(uint nodeId) { throw new NoImpl(0x868840); }
    [Rva(0x868ee0)] public bool SetPending(uint nodeId, bool isPending) { throw new NoImpl(0x868ee0); }
    [Rva(0x868550)] public bool EnsureValidHead(uint nodeId) { throw new NoImpl(0x868550); }
    [Rva(0x8692b0)] public bool Unregister(uint nodeId) { throw new NoImpl(0x8692b0); }
    [Rva(0x868340)] public void Clear() { throw new NoImpl(0x868340); }
    [Rva(0x868bd0)] public bool RemoveEdge(uint sourceId, uint targetId) { throw new NoImpl(0x868bd0); }
    [Rva(0x8694a0)] public Act56SideChainStateMachine() { throw new NoImpl(0x8694a0); }

    public enum NodeState
    {
        FREE = 0,
        TAIL = 1,
        LOCKED = 2,
        PENDING = 3,
    }

    public enum CommitResult
    {
        CREATED = 0,
        DUPLICATE = 1,
        INVALID_SOURCE = 2,
        INVALID_TARGET = 3,
        SELF_LINK = 4,
        SOURCE_NOT_AUTHORIZED = 5,
        SOURCE_OCCUPIED = 6,
        TARGET_NOT_AUTHORIZED = 7,
        TARGET_OCCUPIED = 8,
        RESOURCE_UNAVAILABLE = 9,
    }

    public partial struct Edge
    {
        public uint source { get; set; }
        public uint target { get; set; }
        [Rva(0x533de0)] public Edge(uint source, uint target) : this() { this.source = source; this.target = target; }
    }

    public sealed partial class Node
    {
        public Act56SideChainStateMachine m_owner;
        public uint m_nodeId;
        public bool m_isDreamkeeper;
        public bool m_isPending;
        public uint m_predecessor;
        public uint m_successor;

        public string debugDescription
        {
            [Rva(0x876c80)] get { throw new NoImpl(0x876c80); }
        }
        [Rva(0x7cece0)] public Node(Act56SideChainStateMachine owner, uint nodeId) { throw new NoImpl(0x7cece0); }
        protected Node() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class NodeDebugView
    {
        public string name { get; set; }
        public NodeState state { get; set; }
        public string predecessor { get; set; }
        public string successor { get; set; }
        public bool isDreamkeeper { get; set; }
        public bool isPending { get; set; }
        public string debugDescription
        {
            [Rva(0x876a20)] get { throw new NoImpl(0x876a20); }
        }
        [Rva(0x876950)] public NodeDebugView(Act56SideChainStateMachine owner, uint nodeId, Node node) { throw new NoImpl(0x876950); }
        protected NodeDebugView() { } // Placeholder: for subclasses and for loading snapshots
    }
}
