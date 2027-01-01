using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UI.Sandbox;

public partial class UIBattleSandboxConstructUIHudPlugin : UnitHudPluginManager.HudPlugin, ConstructLandPageBinder.IConstructSceneView
{
    public Torappu.UI.SimpleLayoutContent _iconLayout;
    public List<IconTipPair> _iconPair;
    public Sprite _defaultSprite;
    public bool m_binded;
    public Adapter m_adapter;
    public Character m_characterOwner;
    public ListDict<string, int> m_upgradeCache;

    [Rva(0x13f5ae0)] [Visual] public override void DoAttach(Unit owner) { base.DoAttach(owner); }
    [Rva(0x13f61e0)] [Visual] public void Update() { }
    [Rva(0x13f5e10)] [Visual] public override void DoDetach() { base.DoDetach(); }
    [Rva(0x13f5e90)] [Visual] public void OnValueChanged(ConstructLandPageProp property) { }
    [Rva(0x13f62c0)] [Visual] public UIBattleSandboxConstructUIHudPlugin() { }

    public partial struct IconTipPair {
    } // Empty shell: not translated

    public partial class Adapter {
    } // Empty shell: not translated
}
