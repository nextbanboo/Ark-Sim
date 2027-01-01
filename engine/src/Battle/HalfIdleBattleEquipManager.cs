using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class HalfIdleBattleEquipManager
{
    public ListDict<Act1VHalfIdleEquipType, HalfIdleEquipSlot> m_equipSlots;
    public uint m_instanceIdCounter;
    public bool m_autoUpgradeOn;
    public string actId;

    public bool autoUpgradeOn
    {
        [Rva(0xb605d0)] get { return m_autoUpgradeOn; }
    }
    [Rva(0xb5f3d0)] public void OnInit(string actId) { throw new NoImpl(0xb5f3d0); }
    [Rva(0xb5f180)] public void OnDestroy() { throw new NoImpl(0xb5f180); }
    [Rva(0xb5f9d0)] public void UpgradeRandomEquip() { throw new NoImpl(0xb5f9d0); }
    [Rva(0xb5f670)] public void ToggleEquipAutoUpgradeOn() { throw new NoImpl(0xb5f670); }
    [Rva(0xb5fc60)] public void WearEquip(Act1VHalfIdleEquipType type, uint equipUid) { throw new NoImpl(0xb5fc60); }
    [Rva(0xb5f710)] public bool TryAddEquip(Act1VHalfIdleEquipData data) { throw new NoImpl(0xb5f710); }
    [Rva(0xb5efd0)] public int GetSlotNum(Act1VHalfIdleEquipType type) { throw new NoImpl(0xb5efd0); }
    [Rva(0xb5ef70)] public ListDict<Act1VHalfIdleEquipType, HalfIdleEquipSlot> GetEquipSlots() { return m_equipSlots; }
    [Rva(0xb5fd40)] public void _TryAutoUpgradeAllSlots() { throw new NoImpl(0xb5fd40); }
    [Rva(0xb602b0)] public void _TryUpgradeWithEquip(HalfIdleEquip equip) { throw new NoImpl(0xb602b0); }
    [Rva(0xb60570)] public HalfIdleBattleEquipManager() { }

    public partial class HalfIdleEquipSlot
    {
        public List<HalfIdleEquip> m_equipsInBag;
        public Act1VHalfIdleEquipType m_type;
        public HalfIdleEquip m_currentEquip;

        public List<HalfIdleEquip> equips
        {
            [Rva(0xb61730)] get { return m_equipsInBag; }
        }
        public HalfIdleEquip currentEquip
        {
            [Rva(0xb616d0)] get { return m_currentEquip; }
        }
        [Rva(0xb60a70)] public void OnInit(Act1VHalfIdleEquipType type) { throw new NoImpl(0xb60a70); }
        [Rva(0xb60930)] public void OnDestroy() { throw new NoImpl(0xb60930); }
        [Rva(0xb607f0)] public bool DropEquip(uint instanceId) { throw new NoImpl(0xb607f0); }
        [Rva(0xb60630)] public bool CreateEquip(Act1VHalfIdleEquipData data, uint instanceId) { throw new NoImpl(0xb60630); }
        [Rva(0xb60b70)] public bool UpgradeCurrentEquip(Act1VHalfIdleEquipData data, uint instanceId) { throw new NoImpl(0xb60b70); }
        [Rva(0xb60df0)] public bool WearEquip(uint instanceId, List<Act1VHalfIdleEquipType> autoUpgradedTypes, bool tryAutoUpgrade) { throw new NoImpl(0xb60df0); }
        [Rva(0xb61120)] public void _TryAutoUpgrade() { throw new NoImpl(0xb61120); }
        [Rva(0xb61070)] public void _DropEquipInternal(HalfIdleEquip equip) { throw new NoImpl(0xb61070); }
        [Rva(0xb61670)] public HalfIdleEquipSlot() { }
    }

    public partial class HalfIdleEquip
    {
        public const string EQUIP_VARIANCE_PREFIX = "variance@";
        public const string EQUIP_RUNE_BB_PREFIX_PATTERN = "^hi\\d+@";
        public Act1VHalfIdleEquipData m_data;
        public uint m_instanceId;
        public List<Torappu.Battle.Runes.Rune> m_runes;
        public List<LevelData.GlobalBuffData> m_globalBuffData;
        public List<uint> m_globalBuffUids;
        public bool m_isEnabled;

        public uint instanceId
        {
            [Rva(0xb62ac0)] get { return m_instanceId; }
        }
        public Act1VHalfIdleEquipData data
        {
            [Rva(0xb62a60)] get { return m_data; }
        }
        [Rva(0xb61860)] public void OnInit(Act1VHalfIdleEquipData data, uint instanceId) { throw new NoImpl(0xb61860); }
        [Rva(0xb61b80)] public void SetEnable(bool enable) { throw new NoImpl(0xb61b80); }
        [Rva(0xb61790)] public void OnDispose() { throw new NoImpl(0xb61790); }
        [Rva(0xb61ee0)] public void _InitRunes(Act1VHalfIdleEquipData equipData) { throw new NoImpl(0xb61ee0); }
        [Rva(0xb62280)] public RuneTable.PackedRuneData _PreProcessRuneData(RuneTable.PackedRuneData packedRuneData) { throw new NoImpl(0xb62280); }
        [Rva(0xb620d0)] public void _PreProcessGlobalBuffs(LevelData levelData, MapData mapData) { throw new NoImpl(0xb620d0); }
        [Rva(0xb61cb0)] public void _CreateGlobalBuffs() { throw new NoImpl(0xb61cb0); }
        [Rva(0xb62a00)] public HalfIdleEquip() { }
    }
}
