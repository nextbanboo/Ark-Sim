using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.TPhysic2D;

public partial class TDynamicTree<T>
{
    public const int NULL_NODE = -1;
    public const float TAABB_EXTENSION = 0.100000001f;
    public const float TAABB_MULTIPLIER = 4f;
    public int m_root;
    public int m_nodeCapacity;
    public int m_nodeCount;
    public TDynamicTreeNode<T>[] m_nodes;
    public int m_freeList;
    public int m_insertionCount;
    public Dictionary<T, int> m_userDataMap;
    public Stack<int> m_queryStack;

    public TDynamicTreeNode<T>[] nodes
    {
        get { throw new NoImpl(0x0); }
    }
    public Dictionary<T, int> userDataMap
    {
        get { throw new NoImpl(0x0); }
    }
    public void OnInit() { throw new NoImpl(0x0); }
    public void OnRelease() { throw new NoImpl(0x0); }
    public int CreateProxy(TAABB taabb, T userData) { int id = _AllocateNode(); m_nodes[id].aabb.lowerBound = new Vector2(taabb.lowerBound.x - TAABB_EXTENSION, taabb.lowerBound.y - TAABB_EXTENSION); m_nodes[id].aabb.upperBound = new Vector2(taabb.upperBound.x + TAABB_EXTENSION, taabb.upperBound.y + TAABB_EXTENSION); m_nodes[id].nodeData = userData; m_nodes[id].height = 0; m_nodes[id].moved = true; m_userDataMap[userData] = id; _InsertLeaf(id); return id; }
    public void DestroyProxy(int proxyId) { if (proxyId < 0 || proxyId >= m_nodeCapacity) return; if (!m_nodes[proxyId].IsLeaf()) return; m_userDataMap.Remove(m_nodes[proxyId].nodeData); _RemoveLeaf(proxyId); _FreeNode(proxyId); }
    public void DestroyProxy(T data) { if (!m_userDataMap.ContainsKey(data)) return; DestroyProxy(m_userDataMap[data]); }
    public bool MoveProxy(int proxyId, TAABB taabb, Vector2 displacement) { if (proxyId < 0 || proxyId >= m_nodeCapacity) return false; if (!m_nodes[proxyId].IsLeaf()) return false;
        TAABB fat = default; fat.lowerBound = new Vector2(taabb.lowerBound.x - TAABB_EXTENSION, taabb.lowerBound.y - TAABB_EXTENSION); fat.upperBound = new Vector2(taabb.upperBound.x + TAABB_EXTENSION, taabb.upperBound.y + TAABB_EXTENSION);
        float dx = displacement.x * TAABB_MULTIPLIER, dy = displacement.y * TAABB_MULTIPLIER;
        if (dx < 0f) fat.lowerBound.x = dx + fat.lowerBound.x; else fat.upperBound.x = dx + fat.upperBound.x;
        if (dy < 0f) fat.lowerBound.y = dy + fat.lowerBound.y; else fat.upperBound.y = dy + fat.upperBound.y;
        TAABB tree = m_nodes[proxyId].aabb;
        if (tree.Contains(ref taabb))
        {
            TAABB huge = default; huge.lowerBound = new Vector2(fat.lowerBound.x - 0.4f, fat.lowerBound.y - 0.4f); huge.upperBound = new Vector2(fat.upperBound.x + 0.4f, fat.upperBound.y + 0.4f);
            if (huge.Contains(ref tree)) return false;
        }
        _RemoveLeaf(proxyId); m_nodes[proxyId].aabb = fat; _InsertLeaf(proxyId); m_nodes[proxyId].moved = true; return true; }
    public bool MoveProxy(T data, TAABB taabb, Vector2 displacement) { if (!m_userDataMap.ContainsKey(data)) return false; return MoveProxy(m_userDataMap[data], taabb, displacement); }
    public T GetUserData(int proxyId) { throw new NoImpl(0x0); }
    public bool WasMoved(int proxyId) { throw new NoImpl(0x0); }
    public void ClearMoved(int proxyId) { throw new NoImpl(0x0); }
    public TAABB GetFatAABB(int proxyId) { throw new NoImpl(0x0); }
    public void Query(TAABB aabb, List<T> result) { throw new NoImpl(0x0); }
    public void Query(TCircle aabb, List<T> result) { throw new NoImpl(0x0); }
    public void QueryEntity(TAABB aabb, List<Entity> result) { throw new NoImpl(0x0); }
    public void QueryEntity(TCircle circle, List<Entity> result) { throw new NoImpl(0x0); }
    public int GetHeight() { throw new NoImpl(0x0); }
    public int GetMaxBalance() { throw new NoImpl(0x0); }
    public float GetAreaRatio() { throw new NoImpl(0x0); }
    public void ShiftOrigin(Vector2 newOrigin) { throw new NoImpl(0x0); }
    public int _AllocateNode() { if (m_freeList == -1)
        {
            var old = m_nodes; m_nodeCapacity *= 2; m_nodes = new TDynamicTreeNode<T>[m_nodeCapacity]; Array.Copy(old, m_nodes, m_nodeCount);
            for (int i = 0; i < m_nodes.Length; i++) if (m_nodes[i] == null) m_nodes[i] = new TDynamicTreeNode<T>();
            for (int i = m_nodeCount; i < m_nodeCapacity - 1; i++) { m_nodes[i].next = i + 1; m_nodes[i].height = -1; }
            m_nodes[m_nodeCapacity - 1].next = -1; m_nodes[m_nodeCapacity - 1].height = -1; m_freeList = m_nodeCount;
        }
        int id = m_freeList; var n = m_nodes[id]; m_freeList = n.next; n.parent = -1; n.child1 = -1; n.child2 = -1; n.height = 0; n.nodeData = default; n.moved = false; m_nodeCount++; return id; }
    public void _FreeNode(int nodeId) { m_nodes[nodeId].next = m_freeList; m_nodes[nodeId].height = -1; m_nodeCount--; m_freeList = nodeId; }
    public void _InsertLeaf(int leaf) { m_insertionCount++; if (m_root == -1) { m_root = leaf; m_nodes[leaf].parent = -1; return; }
        TAABB leafAABB = m_nodes[leaf].aabb; int index = m_root;
        while (!m_nodes[index].IsLeaf())
        {
            int child1 = m_nodes[index].child1, child2 = m_nodes[index].child2; float area = m_nodes[index].aabb.GetPerimeter(); TAABB combined = default; combined.Combine(ref m_nodes[index].aabb, ref leafAABB); float combinedArea = combined.GetPerimeter();
            float cost = 2f * combinedArea, inherit = 2f * (combinedArea - area), cost1, cost2; TAABB t = default;
            if (m_nodes[child1].IsLeaf()) { t.Combine(ref leafAABB, ref m_nodes[child1].aabb); cost1 = t.GetPerimeter() + inherit; } else { t.Combine(ref leafAABB, ref m_nodes[child1].aabb); float o = m_nodes[child1].aabb.GetPerimeter(); cost1 = (t.GetPerimeter() - o) + inherit; }
            if (m_nodes[child2].IsLeaf()) { t.Combine(ref leafAABB, ref m_nodes[child2].aabb); cost2 = t.GetPerimeter() + inherit; } else { t.Combine(ref leafAABB, ref m_nodes[child2].aabb); float o = m_nodes[child2].aabb.GetPerimeter(); cost2 = (t.GetPerimeter() - o) + inherit; }
            if (cost < cost1 && cost < cost2) break; index = cost1 < cost2 ? child1 : child2;
        }
        int sibling = index, oldParent = m_nodes[sibling].parent, newParent = _AllocateNode();
        m_nodes[newParent].parent = oldParent; m_nodes[newParent].nodeData = default; m_nodes[newParent].aabb.Combine(ref leafAABB, ref m_nodes[sibling].aabb); m_nodes[newParent].height = m_nodes[sibling].height + 1; m_nodes[leaf].aabb = leafAABB;
        if (oldParent != -1) { if (m_nodes[oldParent].child1 == sibling) m_nodes[oldParent].child1 = newParent; else m_nodes[oldParent].child2 = newParent; }
        m_nodes[newParent].child1 = sibling; m_nodes[newParent].child2 = leaf; m_nodes[sibling].parent = newParent; m_nodes[leaf].parent = newParent; if (oldParent == -1) m_root = newParent;
        _FixUpwards(m_nodes[leaf].parent); }
    public void _RemoveLeaf(int leaf) { if (leaf == m_root) { m_root = -1; return; }
        int parent = m_nodes[leaf].parent, grand = m_nodes[parent].parent, sibling = m_nodes[parent].child1 == leaf ? m_nodes[parent].child2 : m_nodes[parent].child1;
        if (grand == -1) { m_root = sibling; m_nodes[sibling].parent = -1; _FreeNode(parent); return; }
        if (m_nodes[grand].child1 == parent) m_nodes[grand].child1 = sibling; else m_nodes[grand].child2 = sibling;
        m_nodes[sibling].parent = grand; _FreeNode(parent); _FixUpwards(grand); }
    public int _Balance(int iA) { var A = m_nodes[iA]; if (A.IsLeaf() || A.height < 2) return iA; int iB = A.child1, iC = A.child2; var B = m_nodes[iB]; var C = m_nodes[iC]; int balance = C.height - B.height;
        if (balance > 1)
        {
            int iF = C.child1, iG = C.child2; var F = m_nodes[iF]; var G = m_nodes[iG]; C.child1 = iA; C.parent = A.parent; A.parent = iC; _Reparent(C.parent, iA, iC);
            if (F.height > G.height) { C.child2 = iF; A.child2 = iG; G.parent = iA; A.aabb.Combine(ref B.aabb, ref G.aabb); C.aabb.Combine(ref A.aabb, ref F.aabb); A.height = 1 + Math.Max(B.height, G.height); C.height = 1 + Math.Max(A.height, F.height); }
            else { C.child2 = iG; A.child2 = iF; F.parent = iA; A.aabb.Combine(ref B.aabb, ref F.aabb); C.aabb.Combine(ref A.aabb, ref G.aabb); A.height = 1 + Math.Max(B.height, F.height); C.height = 1 + Math.Max(A.height, G.height); }
            return iC;
        }
        if (balance < -1)
        {
            int iD = B.child1, iE = B.child2; var D = m_nodes[iD]; var E = m_nodes[iE]; B.child1 = iA; B.parent = A.parent; A.parent = iB; _Reparent(B.parent, iA, iB);
            if (D.height > E.height) { B.child2 = iD; A.child1 = iE; E.parent = iA; A.aabb.Combine(ref C.aabb, ref E.aabb); B.aabb.Combine(ref A.aabb, ref D.aabb); A.height = 1 + Math.Max(C.height, E.height); B.height = 1 + Math.Max(A.height, D.height); }
            else { B.child2 = iE; A.child1 = iD; D.parent = iA; A.aabb.Combine(ref C.aabb, ref D.aabb); B.aabb.Combine(ref A.aabb, ref E.aabb); A.height = 1 + Math.Max(C.height, D.height); B.height = 1 + Math.Max(A.height, E.height); }
            return iB;
        }
        return iA; }
    /* small helper, inlined in the original */
    void _Reparent(int parent, int from, int to) { if (parent == -1) m_root = to; else if (m_nodes[parent].child1 == from) m_nodes[parent].child1 = to; else m_nodes[parent].child2 = to; }
    void _FixUpwards(int i) { while (i != -1) { i = _Balance(i); var n = m_nodes[i]; int c1 = n.child1, c2 = n.child2; n.height = 1 + Math.Max(m_nodes[c1].height, m_nodes[c2].height); n.aabb.Combine(ref m_nodes[c1].aabb, ref m_nodes[c2].aabb); i = n.parent; } }
    public int ComputeHeight() { throw new NoImpl(0x0); }
    public int _ComputeHeight(int nodeId) { throw new NoImpl(0x0); }
    public TDynamicTree() { throw new NoImpl(0x0); }
}
