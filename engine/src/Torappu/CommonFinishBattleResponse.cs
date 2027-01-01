using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class CommonFinishBattleResponse : PlayerDeltaResponse, IFinishBattleResult, IAlertResponse
{
    public int result;
    public int apFailReturn;
    public List<RewardModel> itemReturn;
    public List<RewardModel> rewards;
    public List<RewardModel> unusualRewards;
    public List<RewardModel> overrideRewards;
    public List<RewardModel> additionalRewards;
    public List<RewardModel> diamondMaterialRewards;
    public List<RewardModel> furnitureRewards;

    public abstract void GetGoldAndExpScale(out float goldScale, out float expScale);
    public abstract List<RewardModel> GetFirstRewards();
    [Rva(0x6b69e0)] public virtual List<PryResult> GetPryResults() { return default; }
    public abstract string[] GetUnlockStages();
    public abstract List<ServiceAlertStruct> GetAlert();
    [Rva(0x1756e30)] public CommonFinishBattleResponse() { throw new NoImpl(0x1756e30); }

    public partial class RewardModel : ISharedItemModel, IGachaResultHolder
    {
        public string id;
        public ItemType type;
        public int count;
        public GachaResult charGet;

        [Rva(0x52cd30)] public ItemType GetItemType() { return type; }
        [Rva(0x52e660)] public string GetItemId() { return id; }
        [Rva(0x52cd50)] public int GetItemCount() { return count; }
        [Rva(0x52d070)] public void SetItemCount(int count_) { throw new NoImpl(0x52d070); }
        [Rva(0x523c40)] public GachaResult GetGachaResult() { return charGet; }
        [Rva(0x52acc0)] public RewardModel() { }
    }
}
