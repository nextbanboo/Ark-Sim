using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.DataCenter;

public partial class AutoChessMapInfoChecker
{
    public AutoChessDataCenter.DataChecker m_dataChecker;

    [Rva(0xbb3d60)] public bool IsDirty() { throw new NoImpl(0xbb3d60); }
    [Rva(0xbb3df0)] public AutoChessMapInfoChecker() { throw new NoImpl(0xbb3df0); }
}
