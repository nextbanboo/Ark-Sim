using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BattleSpineOutlineManager
{
    public static string OUTLINE_SHADER_NAME;
    public static float OFFSET_Z;
    public static BattleOutlineConfig DEFAULT_CONFIG;
    public Dictionary<Torappu.Battle.UnitAnimator, SpineOutlineOption> m_options;
    public bool m_isEnabled;
    public Shader m_outlineShader;

    public bool isEnable
    {
        [Rva(0x1e3ad80)] get { throw new NoImpl(0x1e3ad80); }
    }
    [Rva(0x1e3a2e0)] public void Init() { throw new NoImpl(0x1e3a2e0); }
    [Rva(0x1e3a5e0)] public void ResetMeshByAnimator(Torappu.Battle.UnitAnimator animator, bool isEnabled) { throw new NoImpl(0x1e3a5e0); }
    [Rva(0x1e3a1f0)] public void DrawOutline(Torappu.Battle.UnitAnimator animator) { throw new NoImpl(0x1e3a1f0); }
    [Rva(0x1e3a050)] public void DrawAll() { throw new NoImpl(0x1e3a050); }
    [Rva(0x1e3a420)] public void Release() { throw new NoImpl(0x1e3a420); }
    [Rva(0x1e39f30)] public void DisableOutlineByAnimator(Torappu.Battle.UnitAnimator animator) { if (animator == null || !m_options.ContainsKey(animator)) return; m_options[animator].isEnabled = false; }
    [Rva(0x1e3a950)] public BattleOutlineConfig _GetOutlineConfig() { throw new NoImpl(0x1e3a950); }
    [Rva(0x1e3acb0)] public BattleSpineOutlineManager() { throw new NoImpl(0x1e3acb0); }
    static BattleSpineOutlineManager() { } // .cctor 0x1e3abf0: static data is imported from original memory
}
