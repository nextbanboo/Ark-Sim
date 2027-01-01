using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SpineOutlineOption
{
    public Torappu.Battle.UnitAnimator m_animator;
    public Dictionary<Renderer, Material> m_materials;
    public Material m_currentMaterial;
    public Renderer m_currentRender;
    public MeshFilter m_currentMeshFilter;
    public Transform m_currentTransform;
    public BattleOutlineConfig m_config;
    public Shader m_outlineShader;
    public bool m_isEnabled;

    public bool isEnabled { get; set; }
    [Rva(0x1e4eae0)] public SpineOutlineOption(Torappu.Battle.UnitAnimator unitAnimator, BattleOutlineConfig config, Shader outlineShader) { throw new NoImpl(0x1e4eae0); }
    [Rva(0x1e4e650)] public void UpdateOutlineOption(Torappu.Battle.UnitAnimator animator, bool force) { throw new NoImpl(0x1e4e650); }
    [Rva(0x1e4e420)] public void Release() { throw new NoImpl(0x1e4e420); }
    [Rva(0x1e4de70)] public void DoLateUpdate() { throw new NoImpl(0x1e4de70); }
    protected SpineOutlineOption() { } // Placeholder: for subclasses and for loading snapshots
}
