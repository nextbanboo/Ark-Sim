using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class AttributesCalculator
{
    public static List<ExternalBuff> s_sharedBuffList;
    public static FP[] s_multipliers;
    public static FP[] s_additions;
    public static FP[] s_finalAdditions;
    public static FP[] s_finalScalers;
    public static FP[] s_finalEquipAdditions;

    [Rva(0x1acab00)] public static bool _TryGetRawData(CharacterData data, Input input, out AttributesData attributes) { throw new NoImpl(0x1acab00); }
    [Rva(0x1ac9630)] public static bool TryGetBasicData(CharacterData data, Input input, out AttributesData attributes) { throw new NoImpl(0x1ac9630); }
    [Rva(0x1aca960)] public static void _ResetFormulaItems() { throw new NoImpl(0x1aca960); }
    [Rva(0x1ac97e0)] public static bool TryGetFinalData(CharacterData data, Input input, string charKey, bool isToken, out AttributesData attributes) { throw new NoImpl(0x1ac97e0); }
    [Rva(0x1ac8fb0)] public static void FetchUniEquipAttributesDelta(List<CharacterData.UniqueEquipPair> queries, string charKey, bool isToken, out AttributeRawDelta attriRawDelta, ref long attributeMask) { throw new NoImpl(0x1ac8fb0); }
    [Rva(0x1ac8d40)] public static void FetchUniEquipAttributeAddition(List<CharacterData.UniqueEquipPair> uniEquipQueries, string charKey, bool isToken, FP[] finalEquipAdditions, ref long attributeMask) { throw new NoImpl(0x1ac8d40); }
    [Rva(0x1ac8c00)] public static void FetchEquipAttributesAdd(Blackboard blackboard, FP[] finalEquipAdditions, ref long attributeMask) { throw new NoImpl(0x1ac8c00); }
    [Rva(0x1ac9490)] public static long LoadAttributeModifiers(FP[] m_attributeAdditions, FP[] m_attributeMultipliers, FP[] m_attributeFinalAdditions, FP[] m_attributeFinalScalers, IList<AttributeModifierData.AttributeModifier> modifiers) { throw new NoImpl(0x1ac9490); }
    [Rva(0x1ac92e0)] public static long LoadAbnormalFlags(IList<AbnormalFlag> flags) { throw new NoImpl(0x1ac92e0); }
    [Rva(0x1ac9130)] public static long LoadAbnormalCombos(IList<AbnormalCombo> combos) { throw new NoImpl(0x1ac9130); }
    [Rva(0x1aca4f0)] public static long _LoadAttributeModifiers(FP[] m_attributeAdditions, FP[] m_attributeMultipliers, FP[] m_attributeFinalAdditions, FP[] m_attributeFinalScalers, IList<AttributeModifierData.AttributeModifier> modifiers) { throw new NoImpl(0x1aca4f0); }
    [Rva(0x1aca360)] public static List<ExternalBuff> _CollectExternalBuffs(CharacterData data, Input input) { throw new NoImpl(0x1aca360); }
    [Rva(0x1aca250)] public static FP _CalculateFinalAttribute(FP rawValue, FP addition, FP multiplier, FP finalAddition, FP finalScaler, FP equipAddValue, TSVector2 range) { throw new NoImpl(0x1aca250); }
    static AttributesCalculator() { } // .cctor 0x1acaba0: static data is imported from original memory

    public partial struct Input
    {
        public EvolvePhase evolvePhase;
        public int level;
        public int potentialRank;
        public int favorBattlePhase;
        public List<CharacterData.UniqueEquipPair> uniEquipQueries;

        [Rva(0x1ad9ac0)] public Input(PlayerCharacter playerChar) : this() { throw new NoImpl(0x1ad9ac0); }
        [Rva(0x1ad98f0)] public Input(Torappu.Battle.BattleLogger.CharInfo charInfo) : this() { throw new NoImpl(0x1ad98f0); }
        [Rva(0x1ad9a20)] public Input(int iLevel, EvolvePhase iEvolvePhase, int iPotentialRank, int iFavorPoint, List<CharacterData.UniqueEquipPair> equipQueries) : this() { throw new NoImpl(0x1ad9a20); }
        [Rva(0x1ad9ce0)] public Input(Torappu.Battle.BattleCharacterData charBattleData) : this() { throw new NoImpl(0x1ad9ce0); }
        [Rva(0x1ad9c30)] public Input(CharacterInst.Metadata charMeta, CharacterData.UniqueEquipPair[] equipQueries) : this() { throw new NoImpl(0x1ad9c30); }
        [Rva(0x1ad9d20)] public static implicit operator Input(PlayerCharacter playerChar) { throw new NoImpl(0x1ad9d20); }
    }

    public partial class AttributeRawDelta
    {
        public FP[] m_delta;

        public FP this[AttributeType attributeType]
        {
            [Rva(0x1ac8bd0)] get { return m_delta[(int)attributeType]; }
        }
        [Rva(0x596fb0)] public AttributeRawDelta(FP[] delta) { m_delta = delta; }
        protected AttributeRawDelta() { } // Placeholder: for subclasses and for loading snapshots
    }
}
