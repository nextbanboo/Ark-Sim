using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.TPhysic2D;

public partial class TDynamicTreeNode<T>
{
    public int parent;
    public int child1;
    public int child2;
    public int height;
    public T nodeData;
    public TAABB aabb;
    public int next;
    public bool moved;

    public void _Reset() { throw new NoImpl(0x0); }
    public bool IsLeaf() { return child1 == -1; }
    public TDynamicTreeNode() { throw new NoImpl(0x0); }
}
