using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerDataModel
{
    public const string ACTIVITY_FIELD = "activity";
    public const string SANDBOX_PERM_FIELD = "sandboxPerm";
    public const string SANDBOX_PERM_TEMPLATE_FIELD = "template";
    public PlayerEvents events;
    public PlayerPushFlags pushFlags;
    public PlayerStatus status;
    public Dictionary<string, PlayerMonthlySubPer> monthlySub;
    public PlayerTroop troop;
    public PlayerDungeon dungeon;
    public PlayerCheckIn checkIn;
    public PlayerOpenServer openServer;
    public PlayerOpenServerV3 openServerV3;
    public PlayerActivity activity;
    public PlayerTemplateTrap templateTrap;
    public PlayerRetro retro;
    public PlayerDexNav dexNav;
    public PlayerSkins skin;
    public PlayerMedal medal;
    public PlayerAvatar PlayerAvatar;
    public PlayerCollection collectionReward;
    public PlayerEquipment equipment;
    public Dictionary<string, int> inventory;
    public Dictionary<string, ListDict<int, PlayerConsumableItem>> consumable;
    public Dictionary<string, PlayerTicketItem> ticket;
    public PlayerShop shop;
    public Dictionary<string, Dictionary<string, PlayerInviteData>> invite;
    public Dictionary<string, PlayerTemplateShop> tshop;
    public PlayerRecruit recruit;
    public PlayerCarousel carousel;
    public PlayerGacha gacha;
    public PlayerSocial social;
    public MissionPlayerData mission;
    public PlayerBuilding building;
    public PlayerCrisis crisis;
    public PlayerCrisisV2 crisisV2;
    public PlayerRecalRune recalRune;
    public PlayerStoryReview storyreview;
    public PlayerRoguelike roguelike;
    public PlayerRoguelikeV2 rlv2;
    public PlayerReturnData backflow;
    public PlayerCampaign campaign;
    public PlayerAutoChessPerm autochessPerm;
    public CharmStatus charm;
    public PlayerDeepSea deepSea;
    public PlayerCartInfo car;
    public PlayerTower tower;
    public PlayerSiracusaMap siracusaMap;
    public PlayerFirework firework;
    public PlayerSandboxPerm sandboxPerm;
    public PlayerEmoticon emoticon;
    public PlayerCrossAppShare share;
    public PlayerTrainingCamp trainingGround;
    public PlayerHomeBackground playerHomeBackground;
    public PlayerHomeTheme playerHomeTheme;
    public PlayerNameCardStyle playerNameCardStyle;
    public PlayerSetting playerSetting;
    public PlayerAprilFool playerAprilFool;
    public Dictionary<string, PlayerNpcWithAudio> npcAudio;
    public PlayerCharRotation charRotation;
    public PlayerGallery gallery;
    public PlayerArkOdc arkOdc;
    public PlayerReslock reslock;
    public PlayerMainlineRecord playerMainlineRecord;
    public PlayerLimitedDropBuff limitedBuff;
    public PlayerPerformanceStory performanceStory;

    [Rva(0x2255530)] public string Serialize() { throw new NoImpl(0x2255530); }
    [Rva(0x2255450)] public bool HasFlag(string flag) { throw new NoImpl(0x2255450); }
    [Rva(0x22554c0)] public bool HasVariantStoryUnlocked(string storyId) { throw new NoImpl(0x22554c0); }
    [Rva(0x2255630)] public PlayerDataModel ShallowClone() { throw new NoImpl(0x2255630); }
    [Rva(0x22556e0)] public bool TryGetStageStateForAVGTrigger(string stageId, out PlayerStageState state) { throw new NoImpl(0x22556e0); }
    [Rva(0x22557f0)] public bool _TryGetActFunStageStateForAVGTrigger(string stageId, out PlayerStageState state) { throw new NoImpl(0x22557f0); }
    [Rva(0x22558a0)] public PlayerDataModel() { throw new NoImpl(0x22558a0); }
}
