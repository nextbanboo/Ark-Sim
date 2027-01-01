using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UI;

public partial class UICardEffectHolder : UIFollower
{
    public UnityEngine.UI.Image _comboImageOutline;
    public GameObject _durangeImage;
    public GameObject _tauntImage;
    public GameObject _devouredImage;
    public GameObject _mutationImage;
    public GameObject _selectImage;
    public GameObject _wtrmanDisturbImage;
    public GameObject _chosenOneImage;
    public GameObject _ascensionImage;
    public GameObject _angel2Image;
    public GameObject _rl5RelicImage;
    public GameObject _rl5CandleImage;
    public RectTransform m_rectTransform;
    public RectTransform m_targetRectTransform;
    public List<CardEffectPlugin> m_plugins;

    [Rva(0x130f6e0)] [Visual] public void UpdateState(UICard card) { }
    [Rva(0x130f430)] [Visual] public void UpdateEffect(UICard card) { }
    [Rva(0x130ef90)] [Visual] public void ShowSelectImage(bool isShow) { }
    [Rva(0x130ee10)] [Visual] public override void LateUpdate() { }
    [Rva(0x130ed50)] [Visual] public void Awake() { }
    [Rva(0x130f020)] [Visual] public void UpdateCardEffectPlugin(Deck.Card card) { }
    [Rva(0x130eef0)] [Visual] public void RemoveCardEffectPlugin(CardEffectPlugin plugin) { }
    [Rva(0x130f8b0)] [Visual] public UICardEffectHolder() { }

    public abstract partial class CardEffectPlugin
    {
        public UICardEffectHolder m_holder;
        public RectTransform m_pluginObj;
        public RectTransform m_pluginPrefab;

        public bool isAttached { get; set; }
        public RectTransform pluginObj
        {
            [Rva(0x130c380)] [Visual] get { return default; }
        }
        [Rva(0x130c2a0)] [Visual] public CardEffectPlugin(RectTransform pluginPrefab) { }
        [Rva(0x130bb30)] [Visual] public bool CreatePlugin(Transform parent) { return default; }
        [Rva(0x130c0a0)] [Visual] public void _SetPluginParent(Transform parent) { }
        [Rva(0x130b7b0)] [Visual] public bool Attach(UICardEffectHolder holder) { return default; }
        [Rva(0x130bc50)] [Visual] public void Detach(UICardEffectHolder holder) { }
        [Rva(0x130bde0)] [Visual] public bool DoReAttach(UICardEffectHolder holder) { return default; }
        [Rva(0x130bf80)] [Visual] public virtual void OnAttach(UICardEffectHolder holder) { }
        [Rva(0x130bfe0)] [Visual] public virtual void OnDetach() { }
        [Rva(0x130c040)] [Visual] public virtual void OnTick(FP deltaTime) { }
        protected CardEffectPlugin() { } // Placeholder: for subclasses and for loading snapshots
    }
}
