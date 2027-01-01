using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TokenMode : UnitMode
{
    public Tile.Options _tileOptions;
    public bool _keepCurrentPassableMask;
    public bool _keepCurrentBuildableType;
    public bool _rewriteTileHeightType;
    public bool _rewriteTileHeight;
    public float _rewriteHeight;
    public bool _rewriteTileAdvancedBuildMask;
    public bool _doCategoryChangedOperation;

    public Tile.Options tileOptions
    {
        [Rva(0xb30980)] get { throw new NoImpl(0xb30980); }
    }
    public bool keepCurrentPassableMask
    {
        [Rva(0xb30930)] get { return _keepCurrentPassableMask; }
    }
    public bool keepCurrentBuildableType
    {
        [Rva(0xb30920)] get { return _keepCurrentBuildableType; }
    }
    public bool rewriteTileHeightType
    {
        [Rva(0xb30960)] get { return _rewriteTileHeightType; }
    }
    public bool rewriteTileHeight
    {
        [Rva(0xb30970)] get { return _rewriteTileHeight; }
    }
    public float rewriteHeight
    {
        [Rva(0xb30940)] get { return _rewriteHeight; }
    }
    public bool rewriteTileAdvancedBuildMask
    {
        [Rva(0xb30950)] get { return _rewriteTileAdvancedBuildMask; }
    }
    public bool doCategoryChangedOperation
    {
        [Rva(0xb30910)] get { return _doCategoryChangedOperation; }
    }
    [Rva(0xb308f0)] public TokenMode() { throw new NoImpl(0xb308f0); }
}
