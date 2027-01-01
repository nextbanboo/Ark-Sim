using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CommonUICardPluginTalent : UIPluginTalent
{
    public bool _isAlwaysAttachedPlugin;

    public override PluginType type
    {
        [Rva(0x9f6f70)] get { return PluginType.ALL_UI_CARD; }
    }
    [Rva(0x9f6db0)] [Visual] public override UnitTalentUIPlugin LoadPlugin(string pluginName) { return default; } // UI plugin on a deploy-bar card
    [Rva(0x9f6c40)] public override void DoAttach() {
        base.DoAttach();
        CreatePlugin();
        AttachPluginToUI();
    }
    [Rva(0x9f6cb0)] public override void DoDetach() { base.DoDetach();FinishPlugin(); }
    [Rva(0x9f6d40)] public override void FinishPlugin() { if(!_isAlwaysAttachedPlugin)base.FinishPlugin(); }
    [Rva(0x9f6f10)] public CommonUICardPluginTalent() { throw new NoImpl(0x9f6f10); }
}
