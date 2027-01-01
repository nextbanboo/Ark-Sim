using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class UIPluginTalent : BasicTalent
{
    public string _pluginName;
    public ObjectPtr<UnitTalentUIPlugin> m_plugin;

    public abstract PluginType type { get; }
    [Rva(0xa26f50)] public override void DoAttach() { base.DoAttach();owner.eventPool.Once(Entity.Event.ON_FINISH,_OnOwnerFinish); } // Small UI icons are skipped; the talent itself still works
    public abstract UnitTalentUIPlugin LoadPlugin(string pluginName);
    [Rva(0xa26c80)] [Visual] public virtual UnitTalentUIPlugin CreatePlugin() { return default; }
    [Rva(0xa27210)] public void _OnOwnerFinish(object arg) { FinishPlugin(); }
    [Rva(0xa27050)] [Visual] public virtual void FinishPlugin() { }
    [Rva(0xa26ac0)] [Visual] public virtual void AttachPluginToUI() { }
    [Rva(0xa272a0)] [Visual] public UIPluginTalent() { }

    public enum PluginType
    {
        UNIT_HUD = 0,
        ALL_UI_CARD = 1,
        E_NUM = 2,
    }

    public abstract partial class UnitTalentUIPlugin : MonoBehaviour, IReusableObject, Torappu.ObjectPool.IReusable, IPtrObject
    {
        public static uint s_globalCounter;
        public Unit m_owner;
        public UIPluginTalent m_talent;

        public uint instanceUid { get; set; }
        public bool isAttached { get; set; }
        public Unit owner
        {
            [Rva(0xa285a0)] [Visual] get { return default; }
        }
        public UIPluginTalent talent
        {
            [Rva(0xa28600)] [Visual] get { return default; }
        }
        [Rva(0xa28330)] [Visual] public virtual void OnAllocate() { }
        [Rva(0xa283e0)] [Visual] public virtual void OnRecycle() { }
        [Rva(0xa27f30)] [Visual] public void AttachFromOtherPlugin(UnitTalentUIPlugin otherPlugin) { }
        [Rva(0xa280c0)] [Visual] public void Attach(Unit owner, UIPluginTalent talent) { }
        [Rva(0xa281f0)] [Visual] public void Detach() { }
        [Rva(0xa114d0)] [Visual] public virtual void DoAttach(Unit owner, UIPluginTalent talent) { }
        [Rva(0xa11550)] [Visual] public virtual void DoDetach() { }
        [Rva(0xa282d0)] [Visual] public Transform GetHudPluginTransform() { return default; }
        [Rva(0xa28480)] [Visual] public UnitTalentUIPlugin() { }
    }
}
