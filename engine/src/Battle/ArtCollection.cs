using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ArtCollection : SingletonMonoBehaviour<ArtCollection>, Torappu.UI.ILoadAsset
{
    public Sprite _defaultIcon;
    public UnityEngine.UI.Image _defaultIllust;
    public Torappu.Resource.BaseAssetLoader.Assets m_assetLoader;
    public Torappu.UI.AutoPackSpriteHub m_avatarHub;
    public Torappu.UI.AutoPackSpriteHub m_skillIconHub;
    public Torappu.UI.AutoPackSpriteHub m_enemyIconHub;
    public Torappu.UI.AutoPackSpriteHub m_enemyBossHpIconHub;
    public SpriteHub m_cardAdditionIconHub;
    public Torappu.UI.AutoPackSpriteHub m_subPrefessionIconHub;
    public Torappu.UI.AutoPackSpriteHub m_equipDirectionSpriteHub;
    public Torappu.UI.UIAssetLoader.Assets m_sharedAssetLoader;

    public Torappu.Resource.BaseAssetLoader.Assets assetLoader
    {
        [Rva(0x682110)] get { if(m_assetLoader==null)m_assetLoader=Torappu.Resource.BaseAssetLoader.Assets.Create(GetInstanceID()); return m_assetLoader; }
    }
    public Torappu.UI.ILoadAsset sharedAssetLoader
    {
        [Rva(0x682190)] get { throw new NoImpl(0x682190); }
    }
    [Rva(0x67fc40)] public Sprite GetAvatar(BattleCharacterData data) { throw new NoImpl(0x67fc40); }
    [Rva(0x67fdc0)] public Sprite GetAvatar(string avatarId) { throw new NoImpl(0x67fdc0); }
    [Rva(0x680820)] public Sprite GetSubProfessionlIcon(string subProfessionId, out bool isDefaultIcon) { throw new NoImpl(0x680820); }
    [Rva(0x6805b0)] public Sprite GetSkillIcon(ISkillData skillData) { throw new NoImpl(0x6805b0); }
    [Rva(0x6803e0)] public Sprite GetEnemyIcon(string enemyId) { throw new NoImpl(0x6803e0); }
    [Rva(0x6802c0)] public Sprite GetEnemyBossHpIcon(string enemyId) { throw new NoImpl(0x6802c0); }
    [Rva(0x680510)] public UnityEngine.UI.Image GetIllust(BattleCharacterData data) { throw new NoImpl(0x680510); }
    [Rva(0x681770)] public bool TryGetEquipDirectionSprite(UniEquipData data, out Sprite sprite) { throw new NoImpl(0x681770); }
    [Rva(0x680f00)] public Sprite LoadEtIcon(string iconId) { throw new NoImpl(0x680f00); }
    [Rva(0x681f70)] public static Sprite _TryLoadSpriteFromAutoPackHub(string hubPath, string spriteId, Torappu.Resource.BaseAssetLoader.Assets loader) { throw new NoImpl(0x681f70); }
    [Rva(0x681350)] public void PreloadIllustrations(BattlePlayerData playerData, LevelData levelData, LevelData.Difficulty difficulty) { throw new NoImpl(0x681350); }
    [Rva(0x680a00)] public GameObject LoadActivityGameObject(string assetId) { throw new NoImpl(0x680a00); }
    [Rva(0x6811d0)] public GameObject LoadUIBattlePlugin(string assetId) {
        var assets = assetLoader;
        if (assets == null) return null;
        return assets.LoadAsset<GameObject>(ResourceUrls.GetBattlePluginPath(assetId));
    }
    [Rva(0x681070)] public GameObject LoadUIBattleHudPlugin(string assetId) { throw new NoImpl(0x681070); }
    [Rva(0x680c20)] public GameObject LoadBattleMetaUIPlugin(string assetId) { throw new NoImpl(0x680c20); }
    [Rva(0x680950)] public GameObject LoadActivityDependentUIBattlePlugin(string activityId) { throw new NoImpl(0x680950); }
    [Rva(0x681120)] public GameObject LoadUIBattlePluginByPath(string path) { throw new NoImpl(0x681120); }
    [Rva(0x680cd0)] public RectTransform LoadCardEffectPlugin(string assetId) { throw new NoImpl(0x680cd0); }
    [Rva(0x680e20)] public Torappu.UI.Atlas.SpriteRenderData LoadCharPortrait(string portraitId) { throw new NoImpl(0x680e20); }
    [Rva(0x681c80)] public bool _TryLoadIllust(CharQuery charQuery, EvolvePhase evolvePhase, out UnityEngine.UI.Image illust) { throw new NoImpl(0x681c80); }
    [Rva(0x681db0)] public bool _TryLoadIllust(BattleCharacterData charData, out UnityEngine.UI.Image illust) { throw new NoImpl(0x681db0); }
    [Rva(0x681930)] public bool _TryLoadIllust(CharQuery charQuery, CharUISkinStruct skin, out UnityEngine.UI.Image illust) { throw new NoImpl(0x681930); }
    [Rva(0x680040)] public Sprite GetContentPictureFunLiveModeOnly(string picId) { throw new NoImpl(0x680040); }
    [Rva(0x67fed0)] public Sprite GetCardAdditionIcon(string cardIcon) {
        if (m_cardAdditionIconHub == null)
            m_cardAdditionIconHub = assetLoader.LoadAsset<SpriteHub>(ResourceUrls.GetCardAdditionIconHubPath());
        if (m_cardAdditionIconHub != null && m_cardAdditionIconHub.TryGetSprite(cardIcon, out var sprite)) return sprite;
        return null;
    }
    [Rva(0x680180)] public Sprite GetEmojiPictureFunLiveModeOnly(string emojiId) { throw new NoImpl(0x680180); }
    [Rva(0x67fb00)] public Sprite GetAct5FunNpcIconAct5FunModeOnly(string npcId) { throw new NoImpl(0x67fb00); }
    [Rva(0x680790)] public Sprite GetSquadSpecialEffectIconCoopModeOnly(string iconId) { throw new NoImpl(0x680790); }
    [Rva(0x681580)] public void Start() { throw new NoImpl(0x681580); }
    [Rva(0x681280)] public override void OnDestroy() { throw new NoImpl(0x681280); }
    public T LoadAsset<T>(string path) where T : UnityEngine.Object { return assetLoader.LoadAsset<T>(path); }
    [Rva(0x680b80)] public UnityEngine.Object LoadAsset(string path) { throw new NoImpl(0x680b80); }
    [Rva(0x6818a0)] public void UnloadAsset(UnityEngine.Object asset) { throw new NoImpl(0x6818a0); }
    [Rva(0x6820a0)] public ArtCollection() { throw new NoImpl(0x6820a0); }
}
