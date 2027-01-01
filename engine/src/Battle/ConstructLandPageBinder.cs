using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ConstructLandPageBinder : Torappu.DataBind.DataBinder<ConstructLandPageProp>
{
    public bool m_isReady;
    public EventPool<ConstructPageMsg.EventFromPage> m_eventPool;
    public ConstructPageMsg m_pageMsg;
    public Torappu.Scripts.UI.ConstructLand.ConstructLandPage m_page;
    public ConstructLandPageProp m_prop;
    public ConstructLandPageModel m_fallbackModel;
    public List<IConstructSceneView> m_views;

    public static ConstructLandPageBinder instance { get; set; }
    public PlayerSandboxV2 playerSandboxV2
    {
        [Rva(0x7089e0)] get { throw new NoImpl(0x7089e0); }
    }
    public static bool isReady
    {
        [Rva(0x708820)] get { throw new NoImpl(0x708820); }
    }
    public EventPool<ConstructPageMsg.EventFromPage> eventPool
    {
        [Rva(0x708770)] get { return m_eventPool; }
    }
    public ConstructLandPageModel model
    {
        [Rva(0x708950)] get { throw new NoImpl(0x708950); }
    }
    [Rva(0x707960)] public void Awake() { throw new NoImpl(0x707960); }
    [Rva(0x707b80)] public void OnDestroy() { throw new NoImpl(0x707b80); }
    [Rva(0x707c20)] public void OnGameReady(object arg) { throw new NoImpl(0x707c20); }
    [Rva(0x708170)] public void Update() { throw new NoImpl(0x708170); }
    [Rva(0x707790)] public void AttachSceneBinder(Torappu.Scripts.UI.ConstructLand.ConstructLandPage page, ConstructLandPageProp prop, ConstructPageMsg pageMsg) { throw new NoImpl(0x707790); }
    [Rva(0x7078a0)] public void AttachSceneView(IConstructSceneView view) { throw new NoImpl(0x7078a0); }
    [Rva(0x707a70)] public void DetachSceneView(IConstructSceneView view) { throw new NoImpl(0x707a70); }
    [Rva(0x708010)] public void UpdateConstructDetail() { throw new NoImpl(0x708010); }
    [Rva(0x707ef0)] public void Trigger(ConstructPageMsg.EventFromScene signal) { throw new NoImpl(0x707ef0); }
    [Rva(0x707b00)] public void NotifyPage() { throw new NoImpl(0x707b00); }
    [Rva(0x707d00)] public override void OnValueChanged(ConstructLandPageProp property) { throw new NoImpl(0x707d00); }
    [Rva(0x707e40)] public void ShowSandboxTextToast(string msg) { throw new NoImpl(0x707e40); }
    [Rva(0x7083c0)] public ConstructLandPageBinder() { throw new NoImpl(0x7083c0); }

    public partial interface IConstructSceneView
    {
        void OnValueChanged(ConstructLandPageProp property);
    }
}
