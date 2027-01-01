using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RangeLineEffectHandler
{
    public InitParms m_initParms;
    public List<List<int>> m_isEdgePassingCorner;
    public List<List<bool>> m_isTileInEdges;
    public List<List<GridPosition>> m_edgeLines;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_edgeEffects;
    public int m_width;
    public int m_height;
    public bool m_needUpdateEdges;
    public bool m_isDisabled;
    public bool m_init;
    public bool m_animatorState;
    public bool m_animatorStateDirty;
    public bool m_defaultHighlandOffsetInited;
    public Vector3 m_defaultHighlandOffsetCache;
    public List<GridPosition> m_gridPosOffset;

    public Vector3 defaultHighlandOffset
    {
        [Rva(0x725e90)] [Visual] get { return default; }
    }
    public bool isDisabled
    {
        [Rva(0x7260c0)] [Visual] set { }
    }
    public bool animatorState
    {
        [Rva(0x726040)] [Visual] set { }
    }
    [Rva(0x723510)] [Visual] public void Init(InitParms initParms, Blackboard blackboard) { }
    [Rva(0x7237c0)] [Visual] public void SetTileStatus(GridPosition grid, bool isInside) { }
    [Rva(0x723750)] [Visual] public void Reset() { }
    [Rva(0x723630)] [Visual] public void OnTick() { }
    [Rva(0x7238d0)] [Visual] public bool _CheckUpdateEdgeLine() { return default; }
    [Rva(0x723ac0)] [Visual] public bool _CheckUpdateHeightOffset() { return default; }
    [Rva(0x7240f0)] [Visual] public virtual void _InitMapIfNot() { }
    [Rva(0x723b20)] [Visual] public void _ClearEffects() { }
    [Rva(0x724880)] [Visual] public virtual void _RenderLine() { }
    [Rva(0x723cc0)] [Visual] public List<GridPosition> _DFSGetNewLineFromCurrentPoint(GridPosition currentPos) { return default; }
    [Rva(0x724540)] [Visual] public bool _IsValidMove(GridPosition pos, GridPosition offset) { return default; }
    [Rva(0x724200)] [Visual] public bool _IsStraightMove(GridPosition pos, GridPosition offset) { return default; }
    [Rva(0x725110)] [Visual] public virtual void _UpdateEdgeCornerStatus() { }
    [Visual] public static void _ResizeList<T>(List<List<T>> target, int height, int width) { }
    [Rva(0x7259d0)] [Visual] public void _UpdateEffectAnimatorState() { }
    [Rva(0x725bc0)] [Visual] public RangeLineEffectHandler() { }

    public partial struct InitParms
    {
        public string edgeLineRendererEffectKey;
        public string disableBlackboardKey;
        public float heightOffset;
        public Vector3 lineOffsetToMapCenter;
        public Func<List<GridPosition>, float> heightOffsetGetterFunc;
        public Dictionary<int, string> effectKeyByStatus;

    }
}
