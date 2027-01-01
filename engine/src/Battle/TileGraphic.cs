using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TileGraphic : MonoBehaviour
{
    public Tile _tile;
    public GridPosition _gridPos;
    public Vector2 _mapOffset;
    public bool _prohibitHighLight;
    public HighlightType m_highlightType;
    public bool m_prohibitHighLight;
    public static string BRIGHT_TILE_KEYWORD;

    public HighlightType highlightType
    {
        [Rva(0x95fd20)] get { return m_highlightType; }
        [Rva(0x95fe80)] set { throw new NoImpl(0x95fe80); }
    }
    public GridPosition gridPos
    {
        [Rva(0x95fcb0)] get { return _gridPos; }
    }
    public Tile tile
    {
        [Rva(0x95fe10)] get { return _tile; }
    }
    public Vector2 mapOffset
    {
        [Rva(0x95fd90)] get { return _mapOffset; }
    }
    [Rva(0x95f250)] public virtual void Init() { throw new NoImpl(0x95f250); }
    [Rva(0x95f920)] public void SetTile(Tile tile) { _tile = tile; }
    [Rva(0x95f890)] public void SetProhibitHighLight(bool prohibit) { m_prohibitHighLight = prohibit; }
    [Rva(0x95f9b0)] public void UpdateGridPosition(Transform anchor) { throw new NoImpl(0x95f9b0); }
    [Rva(0x95f2f0)] public virtual void OnTriggered(int triggerCnt) { }
    [Rva(0x95f370)] public virtual void RefreshThemeConfig() { }
    [Rva(0x95f3e0)] public virtual void ResetTile() { }
    [Rva(0x95f450)] public virtual bool SetHighlight(HighlightType value, bool force) { throw new NoImpl(0x95f450); }
    [Rva(0x95f630)] public virtual void SetLitState(bool state) { throw new NoImpl(0x95f630); }
    [Rva(0x95f520)] public virtual void SetLitState(int litLevel) { throw new NoImpl(0x95f520); }
    [Rva(0x95f780)] public virtual void SetLitStrength(float strength) { throw new NoImpl(0x95f780); }
    [Rva(0x95fbf0)] public TileGraphic() { throw new NoImpl(0x95fbf0); }
    static TileGraphic() { } // .cctor 0x95fb80: static data is imported from original memory

    public enum HighlightType
    {
        NONE = 0,
        BUILDABLE = 1,
        FOCUSED = 2,
        REPLACEABLE = 3,
        CUSTOM = 4,
    }
}
