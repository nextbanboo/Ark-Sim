using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharSkinData
{
    public static CharSkinData EMPTY;
    public string skinId;
    public string charId;
    public List<TokenSkinInfo> tokenSkinMap;
    public string m_illustId;
    public string m_spIllustId;
    public string m_dynIllustId;
    public string m_spDynIllustId;
    public string m_avatarId;
    public string m_spAvatarId;
    public string m_portraitId;
    public string m_spPortraitId;
    public string m_dynPortraitId;
    public string m_dynEntranceId;
    public string m_buildingId;
    public BattleSkin m_battleSkin;
    public bool m_isBuyAble;
    public string tmplId;
    public string voiceId;
    public SkinVoiceType voiceType;
    public DisplaySkin displaySkin;

    public string FBOnly_illustId
    {
        [Rva(0x5222c0)] get { return m_illustId; }
        [Rva(0x525040)] set { throw new NoImpl(0x525040); }
    }
    public string FBOnly_spIllustId
    {
        [Rva(0x522390)] get { return m_spIllustId; }
        [Rva(0x52d090)] set { throw new NoImpl(0x52d090); }
    }
    public string FBOnly_dynIllustId
    {
        [Rva(0x52cd20)] get { return m_dynIllustId; }
        [Rva(0x52ce40)] set { throw new NoImpl(0x52ce40); }
    }
    public string FBOnly_spDynIllustId
    {
        [Rva(0x5307e0)] get { return m_spDynIllustId; }
        [Rva(0x841020)] set { throw new NoImpl(0x841020); }
    }
    public string FBOnly_avatarId
    {
        [Rva(0x5307d0)] get { return m_avatarId; }
        [Rva(0x5308c0)] set { throw new NoImpl(0x5308c0); }
    }
    public string FBOnly_spAvatarId
    {
        [Rva(0x693a20)] get { return m_spAvatarId; }
        [Rva(0x964160)] set { throw new NoImpl(0x964160); }
    }
    public string FBOnly_portraitId
    {
        [Rva(0x685f20)] get { return m_portraitId; }
        [Rva(0x55c840)] set { throw new NoImpl(0x55c840); }
    }
    public string FBOnly_spPortraitId
    {
        [Rva(0x693a30)] get { return m_spPortraitId; }
        [Rva(0x1133430)] set { throw new NoImpl(0x1133430); }
    }
    public string FBOnly_dynPortraitId
    {
        [Rva(0xb7e9c0)] get { return m_dynPortraitId; }
        [Rva(0x2147f90)] set { throw new NoImpl(0x2147f90); }
    }
    public string FBOnly_dynEntranceId
    {
        [Rva(0x13a64b0)] get { return m_dynEntranceId; }
        [Rva(0x2476590)] set { throw new NoImpl(0x2476590); }
    }
    public string FBOnly_buildingId
    {
        [Rva(0x155be50)] get { return m_buildingId; }
        [Rva(0x15c96e0)] set { throw new NoImpl(0x15c96e0); }
    }
    public BattleSkin FBOnly_battleSkin
    {
        [Rva(0x2567330)] get { throw new NoImpl(0x2567330); }
        [Rva(0x2567350)] set { throw new NoImpl(0x2567350); }
    }
    public bool FBOnly_isBuySkin
    {
        [Rva(0x2566bd0)] get { return m_isBuyAble; }
        [Rva(0x2567370)] set { throw new NoImpl(0x2567370); }
    }
    public bool isEmpty
    {
        [Rva(0x2567340)] get { throw new NoImpl(0x2567340); }
    }
    [Rva(0x2566fe0)] public CharSkinData() { throw new NoImpl(0x2566fe0); }
    [Rva(0x2567060)] public CharSkinData(string skinId, string charId, string illustId, string spIllustId, string dynIllustId, string dynPortraitId, string dynEntranceId, string spDynIllustId, string avatarId, string spAvatarId, string portraitId, string spPortraitId, bool isBuySkin, string buildingId, BattleSkin battleSkin, DisplaySkin displaySkin) { throw new NoImpl(0x2567060); }
    [Rva(0x2566df0)] public CharSkinData(string skinId, string charId, string illustId, string spIllustId, string dynIllustId, string dynPortraitId, string dynEntranceId, string spDynIllustId, string avatarId, string spAvatarId, string portraitId, string spPortraitId, bool isBuySkin, string buildingId, DisplaySkin displaySkin) { throw new NoImpl(0x2566df0); }
    [Rva(0x2567130)] public CharSkinData(string skinId, string charId, string illustId, string spIllustId, string dynIllustId, string dynPortraitId, string dynEntranceId, string spDynIllustId, string avatarId, string spAvatarId, string portraitId, string spPortraitId, bool isBuySkin, string buildingId, List<TokenSkinInfo> tokenSkinMap, BattleSkin battleSkin, DisplaySkin displaySkin) { throw new NoImpl(0x2567130); }
    [Rva(0x5222c0)] public string GetIllustId() { return m_illustId; }
    [Rva(0x522390)] public string GetSpIllustId() { return m_spIllustId; }
    [Rva(0x52cd20)] public string GetDynIllustId() { return m_dynIllustId; }
    [Rva(0x5307e0)] public string GetSpDynIllustId() { return m_spDynIllustId; }
    [Rva(0xb7e9c0)] public string GetDynPortraitId() { return m_dynPortraitId; }
    [Rva(0x13a64b0)] public string GetDynEntranceId() { return m_dynEntranceId; }
    [Rva(0x2566af0)] public string GetIllustIdForBattle() { throw new NoImpl(0x2566af0); }
    [Rva(0x2566b60)] public string GetSpIllustIdForBattle() { throw new NoImpl(0x2566b60); }
    [Rva(0x2566a20)] public string GetAvatarId() { throw new NoImpl(0x2566a20); }
    [Rva(0x2566b30)] public string GetSpAvatarId() { throw new NoImpl(0x2566b30); }
    [Rva(0x685f20)] public string GetPortraitId() { return m_portraitId; }
    [Rva(0x2566ba0)] public string GetSpPortraitId() { throw new NoImpl(0x2566ba0); }
    [Rva(0x2566ac0)] public string GetBuildingId() { throw new NoImpl(0x2566ac0); }
    [Rva(0x2566a50)] public string GetBattlePrefabId() { throw new NoImpl(0x2566a50); }
    [Rva(0x2566bd0)] public bool IsBuyAble() { return m_isBuyAble; }
    [Rva(0x2566c60)] public bool TryGetBattleSkin(out BattleSkin skin) { if (string.IsNullOrEmpty(m_battleSkin.skinOrPrefabId)) { skin = BattleSkin.EMPTY; return false; } skin = m_battleSkin; return true; }
    [Rva(0x25669e0)] public void AuditOnlyHookData(string illustId, string buildingId) { throw new NoImpl(0x25669e0); }
    [Rva(0x2566be0)] public static bool IsTrapOrToken(string charId) { throw new NoImpl(0x2566be0); }
    static CharSkinData() { } // .cctor 0x2566d20: static data is imported from original memory

    public partial class DisplaySkin
    {
        public string skinName;
        public List<string> colorList;
        public List<string> titleList;
        public string modelName;
        public List<string> drawerList;
        public List<string> designerList;
        public string skinGroupId;
        public string skinGroupName;
        public int skinGroupSortIndex;
        public string content;
        public string dialog;
        public string usage;
        public string description;
        public string obtainApproach;
        public int sortId;
        public string displayTagId;
        public long getTime;
        public int onYear;
        public int onPeriod;

        [Rva(0x52acc0)] public DisplaySkin() { }
    }

    public partial class TokenSkinInfo
    {
        public string tokenId;
        public string tokenSkinId;

        [Rva(0x52acc0)] public TokenSkinInfo() { }
    }

    public partial struct BattleSkin
    {
        public static BattleSkin EMPTY;
        public bool overwritePrefab;
        public string skinOrPrefabId;

        public bool isValid
        {
            [Rva(0x2477cf0)] get { throw new NoImpl(0x2477cf0); }
        }
        static BattleSkin() { } // .cctor 0x527f60: static data is imported from original memory
    }
}
