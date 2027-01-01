using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SceneFontHolder : SingletonMonoBehaviour<SceneFontHolder>, ISingletonNotAutoCreate
{
    public Torappu.UI.FontSelect _fontSel;
    public Torappu.UI.FontSelect m_fontSelectPlugin;

    [Rva(0x1e4d710)] public void SetFontPlugin(Torappu.UI.FontSelect fontSelect) { throw new NoImpl(0x1e4d710); }
    [Rva(0x1e4d9c0)] public void UnRegisterFontPlugin() { throw new NoImpl(0x1e4d9c0); }
    [Rva(0x1e4d790)] public bool TryGetFont(string name, out Font font) { throw new NoImpl(0x1e4d790); }
    [Rva(0x1e4da20)] public SceneFontHolder() { throw new NoImpl(0x1e4da20); }
}
