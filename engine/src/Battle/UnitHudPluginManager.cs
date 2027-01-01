using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class UnitHudPluginManager : GlobalEnvSystem.EnvManager
{
    public string _pluginName;
    public bool _characterClassOnly;
    public bool _enemyClassOnly;
    public bool _filterById;
    public List<string> _entityIds;
    public bool _filterByGroupTag;
    public List<string> _groupTags;
    public ListDict<uint, HudPlugin> m_plugin;

    public bool filterById
    {
        [Rva(0x8e1030)] get { return _filterById; }
    }
    public bool filterByGroupTag
    {
        [Rva(0x8e0fd0)] get { return _filterByGroupTag; }
    }
    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x8e0da0)] get { throw new NoImpl(0x8e0da0); }
    }
    [Rva(0x8e0670)] public override void OnPostInit() { throw new NoImpl(0x8e0670); }
    [Rva(0x8e0810)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x8e0810); }
    [Rva(0x8e0a50)] public void _TryAttachPlugin(object arg) { throw new NoImpl(0x8e0a50); }
    [Rva(0x8e0890)] public void _OnUnitFinish(object arg) { throw new NoImpl(0x8e0890); }
    [Rva(0x8e0010)] public bool CheckUnitValid(Unit unit) { throw new NoImpl(0x8e0010); }
    [Rva(0x8e0570)] public HudPlugin LoadPlugin(string pluginName) { throw new NoImpl(0x8e0570); }
    [Rva(0x8e0310)] public virtual HudPlugin CreatePlugin(Unit unit) { throw new NoImpl(0x8e0310); }
    [Rva(0x8e0c60)] public UnitHudPluginManager() { throw new NoImpl(0x8e0c60); }

    public partial class HudPlugin : MonoBehaviour, IReusableObject, Torappu.ObjectPool.IReusable, IPtrObject
    {
        public Unit m_owner;
        public static uint s_globalCounter;

        public uint instanceUid { get; set; }
        public Unit owner
        {
            [Rva(0x8ce640)] get { return m_owner; }
        }
        public bool isAttached { get; set; }
        [Rva(0x8ce3c0)] public virtual void OnAllocate() { throw new NoImpl(0x8ce3c0); }
        [Rva(0x8ce470)] public virtual void OnRecycle() { throw new NoImpl(0x8ce470); }
        [Rva(0x8ce080)] public void Attach(Unit owner) { throw new NoImpl(0x8ce080); }
        [Rva(0x8ce180)] public void Detach() { throw new NoImpl(0x8ce180); }
        [Rva(0x8ce2a0)] public virtual void DoAttach(Unit owner) { }
        [Rva(0x8ce300)] public virtual void DoDetach() { }
        [Rva(0x8ce360)] public Transform GetHudPluginTransform() { throw new NoImpl(0x8ce360); }
        [Rva(0x8ce520)] public HudPlugin() { throw new NoImpl(0x8ce520); }
    }
}
