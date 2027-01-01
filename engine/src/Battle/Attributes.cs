using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Attributes
{
    public const uint ATTRIBUTES_NUM_FITS_IN_LONG = 24;
    public const uint ABNORMAL_FLAGS_NUM_FITS_IN_LONG = 16;
    public const uint ABNORMAL_COMBO_NUM_FITS_IN_LONG = 58;
    public const long ATTRIBUTES_RANGE = 274877906943;
    public const long ABNORMAL_FLAGS_RANGE = 70368744177663;
    public const long ABNORMAL_COMBO_RANGE = 15;
    public HashSet<IAttributesModifier> m_abnormalFlagModifiers;
    public HashSet<IAttributesModifier>[] m_attributeModifiers;
    public short[] m_abnormalFlagsCounter;
    public short[] m_abnormalImmuneCounter;
    public short[] m_abnormalAntiCounter;
    public HashSet<IAbnormalResistanceModifier> m_abnormalResistanceModifiers;
    public FP[] m_abnormalResistanceCache;
    public long m_abnormalResistanceDirtyMask;
    public AbnormalComboManager m_abnormalComboMgr;
    public TSVector2[] m_dataRange;
    public TSVector2?[] m_overrideDataRange;
    public long m_dirtyMask;
    public Action<AttributeType, FP> onAttributeMarkedDirty;
    public Action<AbnormalFlag> onAbnormalFlagDirty;
    public Action<AbnormalCombo> onAbnormalComboDirty;

    public FP[] rawData
    {
        [Rva(0x685f20)] get { throw new NoImpl(0x685f20); }
    }
    [Rva(0x6859e0)] public Attributes() { throw new NoImpl(0x6859e0); }
    [Rva(0x685c70)] public Attributes(AttributesData rawData) { throw new NoImpl(0x685c70); }
    [Rva(0x6849c0)] public void Reset(AttributesData rawData) { throw new NoImpl(0x6849c0); }
    [Rva(0x684580)] public void OverwriteRawData(AttributeType attributeType, FP rawValue, bool refresh) { throw new NoImpl(0x684580); }
    [Rva(0x6840f0)] public void OverrideDataRange(AttributeType attributeType, FP? min, FP? max, bool refresh) { if (!min.HasValue && !max.HasValue)
            return;
        int i = (int)attributeType;
        m_overrideDataRange[i] = new TSVector2(min ?? m_dataRange[i].x, max ?? m_dataRange[i].y);
        MarkAttributeDirty(attributeType);
        if (refresh)
            GetValue(attributeType); }
    [Rva(0x682da0)] public void ClearDataRangeOverride(AttributeType attributeType, bool refresh) { m_overrideDataRange[(int)attributeType]=null;MarkAttributeDirty(attributeType);if(refresh)GetValue(attributeType); }
    [Rva(0x6842e0)] public void OverwriteAllAttributesRawData(AttributesData attributesData, bool refresh) { throw new NoImpl(0x6842e0); }
    [Rva(0x682a00)] public void AddModifier(IAttributesModifier modifier) { if (m_abnormalFlagModifiers.Add(modifier))
        {
            long immuneMask = modifier.abnormalImmuneMask;
            long antiMask = modifier.abnormalAntiMask;
            long flags = modifier.abnormalFlagMask;
            for (ulong bits = (ulong)(flags & ABNORMAL_FLAGS_RANGE); bits != 0; bits &= bits - 1) ++m_abnormalFlagsCounter[BitArray256.TrailingZeroCount(bits)];
            for (ulong bits = (ulong)(immuneMask & ABNORMAL_FLAGS_RANGE); bits != 0; bits &= bits - 1) ++m_abnormalImmuneCounter[BitArray256.TrailingZeroCount(bits)];
            for (ulong bits = (ulong)(antiMask & ABNORMAL_FLAGS_RANGE); bits != 0; bits &= bits - 1) ++m_abnormalAntiCounter[BitArray256.TrailingZeroCount(bits)];
            m_abnormalComboMgr.PushMask(modifier.abnormalComboMask, modifier.abnormalComboImmuneMask);
        }
        ulong mask = (ulong)(modifier.attributeMask & ATTRIBUTES_RANGE);
        for (ulong bits = mask; bits != 0; bits &= bits - 1) m_attributeModifiers[BitArray256.TrailingZeroCount(bits)].Add(modifier);
        for (ulong bits = mask; bits != 0; bits &= bits - 1) MarkAttributeDirty((AttributeType)BitArray256.TrailingZeroCount(bits));
        _CalculateAbnormalDirtyByModifier(modifier); }
    [Rva(0x684700)] public void RemoveModifier(IAttributesModifier modifier) { if (m_abnormalFlagModifiers.Remove(modifier))
        {
            long immuneMask = modifier.abnormalImmuneMask;
            long antiMask = modifier.abnormalAntiMask;
            long flags = modifier.abnormalFlagMask;
            for (ulong bits = (ulong)(flags & ABNORMAL_FLAGS_RANGE); bits != 0; bits &= bits - 1) --m_abnormalFlagsCounter[BitArray256.TrailingZeroCount(bits)];
            for (ulong bits = (ulong)(immuneMask & ABNORMAL_FLAGS_RANGE); bits != 0; bits &= bits - 1) --m_abnormalImmuneCounter[BitArray256.TrailingZeroCount(bits)];
            for (ulong bits = (ulong)(antiMask & ABNORMAL_FLAGS_RANGE); bits != 0; bits &= bits - 1) --m_abnormalAntiCounter[BitArray256.TrailingZeroCount(bits)];
            m_abnormalComboMgr.PopMask(modifier.abnormalComboMask, modifier.abnormalComboImmuneMask);
        }
        ulong mask = (ulong)(modifier.attributeMask & ATTRIBUTES_RANGE);
        for (ulong bits = mask; bits != 0; bits &= bits - 1) m_attributeModifiers[BitArray256.TrailingZeroCount(bits)].Remove(modifier);
        for (ulong bits = mask; bits != 0; bits &= bits - 1) MarkAttributeDirty((AttributeType)BitArray256.TrailingZeroCount(bits));
        _CalculateAbnormalDirtyByModifier(modifier); }
    [Rva(0x682920)] public void AddModifierToSingleAttribute(IAttributesModifier modifier, AttributeType attributeType)
    {
        m_attributeModifiers[(int)attributeType].Add(modifier);
        if ((modifier.attributeMask & (1L << (int)attributeType)) > 0) MarkAttributeDirty(attributeType);
    }
    [Rva(0x683df0)] public FP GetValue(AttributeType attributeType)
    { throw new NoImpl(0x683df0); }
    [Rva(0x683cf0)] public FP GetRawValue(AttributeType attributeType) { throw new NoImpl(0x683cf0); }
    [Rva(0x683d80)] public int GetValueRoundToInt(AttributeType attributeType) { return MathUtil.RoundToInt(GetValue(attributeType)); }
    [Rva(0x6836d0)] public bool GetAbnormalFlag(AbnormalFlag abnormalFlag) { int index = (int)abnormalFlag; if (m_abnormalImmuneCounter[index] < 1 && m_abnormalFlagsCounter[index] > 0) return true; return (m_abnormalComboMgr.m_abnormalFlagMask & (1L << index)) > 0; }
    [Rva(0x6837c0)] public bool GetAbnormalImmune(AbnormalFlag abnormalFlag) { return m_abnormalImmuneCounter[(int)abnormalFlag] > 0; }
    [Rva(0x683210)] public bool GetAbnormalCombo(AbnormalCombo abnormalCombo)
    {
        return m_abnormalComboMgr.GetComboFlag(abnormalCombo)
            || (abnormalCombo == AbnormalCombo.SLEEPING && m_abnormalComboMgr.GetComboFlag(AbnormalCombo.NIGHTMARE));
    }
    [Rva(0x6831f0)] public bool GetAbnormalComboStrict(AbnormalCombo abnormalCombo) { return m_abnormalComboMgr.GetComboFlag(abnormalCombo); }
    [Rva(0x683180)] public bool GetAbnormalAnti(AbnormalFlag abnormalFlag)
    {
        return m_abnormalAntiCounter[(int)abnormalFlag] > 0;
    }
    [Rva(0x682880)] public void AddAbnormalResistanceModifier(IAbnormalResistanceModifier modifier) { if(m_abnormalResistanceModifiers.Add(modifier))m_abnormalResistanceDirtyMask|=modifier.abnormalResistanceMask; }
    [Rva(0x684660)] public void RemoveAbnormalResistanceModifier(IAbnormalResistanceModifier modifier) { if(m_abnormalResistanceModifiers.Remove(modifier))m_abnormalResistanceDirtyMask|=modifier.abnormalResistanceMask; }
    [Rva(0x683ed0)] public void MarkAbnormalResistanceDirty(long flagMask) { m_abnormalResistanceDirtyMask|=flagMask; }
    [Rva(0x683830)] public FP GetAbnormalResistance(AbnormalFlag abnormalFlag)
    {
        int index = (int)abnormalFlag;
        long mask = 1L << index;
        if ((m_abnormalResistanceDirtyMask & mask) > 0)
        {
            FP sum = (FP)0;
            foreach (var modifier in m_abnormalResistanceModifiers)
                sum += modifier.GetAbnormalResistance(index);
            m_abnormalResistanceCache[index] = sum;
            m_abnormalResistanceDirtyMask &= ~mask;
        }
        return m_abnormalResistanceCache[index];
    }
    [Rva(0x6834b0)] public bool GetAbnormalFlagWithImmune(AbnormalFlag abnormalFlag, AbnormalFlag abnormalImmune, AbnormalCombo abnormalComboImmune) { bool flag;
        if (abnormalImmune == AbnormalFlag.E_NUM)
        {
            flag = GetAbnormalFlag(abnormalFlag);
            if (abnormalComboImmune == AbnormalCombo.E_NUM) return flag;
        }
        else
        {
            ++m_abnormalImmuneCounter[(int)abnormalImmune];
            flag = GetAbnormalFlag(abnormalFlag);
            --m_abnormalImmuneCounter[(int)abnormalImmune];
        }
        if (!flag) return false;
        int index = (int)abnormalFlag;
        if (m_abnormalImmuneCounter[index] < 1 && m_abnormalFlagsCounter[index] > 0) return true;
        if (abnormalComboImmune == AbnormalCombo.E_NUM) return (m_abnormalComboMgr.m_abnormalFlagMask & (1L << index)) > 0;
        long immuneMask = 1L << (int)abnormalComboImmune;
        m_abnormalComboMgr.PushMask(0, immuneMask);
        long flags = m_abnormalComboMgr.m_abnormalFlagMask;
        m_abnormalComboMgr.PopMask(0, immuneMask);
        return (flags & (1L << index)) > 0; }
    [Rva(0x683440)] public bool GetAbnormalFlagWithImmuneFlag(AbnormalFlag abnormalFlag, AbnormalFlag abnormalImmune) { throw new NoImpl(0x683440); }
    [Rva(0x683280)] public bool GetAbnormalFlagWithImmuneCombo(AbnormalFlag abnormalFlag, AbnormalCombo abnormalComboImmune) { throw new NoImpl(0x683280); }
    [Rva(0x683ee0)] public void MarkAttributeDirty(AttributeType attributeType) { throw new NoImpl(0x683ee0); }
    [Rva(0x683fd0)] public void MarkAttributesDirty(long attributeMask)
    { throw new NoImpl(0x683fd0); }
    [Rva(0x682d30)] public bool CheckAbnormalImmune(AbnormalFlag abnormalFlag)
    {
        return m_abnormalImmuneCounter[(int)abnormalFlag] > 0;
    }
    [Rva(0x682cc0)] public bool CheckAbnormalComboImmune(AbnormalCombo abnormalCombo)
    {
        return m_abnormalComboMgr.m_abnormalComboImmuneCounter[(int)abnormalCombo] > 0;
    }
    [Rva(0x682e50)] public AttributesData Dump() { throw new NoImpl(0x682e50); }
    [Rva(0x685310)] public FP _CalculateAttributeValue(AttributeType attributeType) { throw new NoImpl(0x685310); }
    [Rva(0x683c00)] public FP GetMinValue(AttributeType attributeType) { throw new NoImpl(0x683c00); }
    [Rva(0x683b20)] public FP GetMaxValue(AttributeType attributeType) { throw new NoImpl(0x683b20); }
    [Rva(0x6859b0)] public void _MarkAbnormalFlagDirty(AbnormalFlag abnormalFlag) { throw new NoImpl(0x6859b0); }
    [Rva(0x685980)] public void _MarkAbnormalComboDirty(AbnormalCombo abnormalCombo) { throw new NoImpl(0x685980); }
    [Rva(0x6850d0)] public void _CalculateAbnormalDirtyByModifier(IAttributesModifier modifier) { for (ulong bits = (ulong)(modifier.abnormalFlagMask & ABNORMAL_FLAGS_RANGE); bits != 0; bits &= bits - 1) onAbnormalFlagDirty?.Invoke((AbnormalFlag)BitArray256.TrailingZeroCount(bits));
        for (ulong bits = (ulong)(modifier.abnormalComboMask & ABNORMAL_COMBO_RANGE); bits != 0; bits &= bits - 1) onAbnormalComboDirty?.Invoke((AbnormalCombo)BitArray256.TrailingZeroCount(bits));
        for (ulong bits = (ulong)(modifier.abnormalImmuneMask & ABNORMAL_FLAGS_RANGE); bits != 0; bits &= bits - 1) onAbnormalFlagDirty?.Invoke((AbnormalFlag)BitArray256.TrailingZeroCount(bits));
        for (ulong bits = (ulong)(modifier.abnormalComboImmuneMask & ABNORMAL_COMBO_RANGE); bits != 0; bits &= bits - 1) onAbnormalComboDirty?.Invoke((AbnormalCombo)BitArray256.TrailingZeroCount(bits)); }

    public partial interface IAttributesDataProvider<T> where T : struct
    {
        bool GetValue(T attributeType, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler);
    }

    public partial interface IAttributesModifier : IAttributesDataProvider<AttributeType>
    {
        long attributeMask { get; }
        long abnormalFlagMask { get; }
        long abnormalImmuneMask { get; }
        long abnormalAntiMask { get; }
        long abnormalComboMask { get; }
        long abnormalComboImmuneMask { get; }
    }

    public partial interface IAbnormalResistanceModifier
    {
        long abnormalResistanceMask { get; }
        FP GetAbnormalResistance(int abnormalFlagIndex);
    }

    public partial class AbnormalComboManager
    {
        public static long[] ABNORMAL_COMBO_TO_FLAG_MASK;
        public short[] m_abnormalComboCounter;
        public short[] m_abnormalComboImmuneCounter;
        public long m_abnormalComboMask;
        public long m_abnormalFlagMask;

        [Rva(0x67f0a0)] public void Reset() { throw new NoImpl(0x67f0a0); }
        [Rva(0x67ef40)] public void PushMask(long comboMask, long immuneMask) { bool changed = false;
        for (int index = 0; index < (int)AbnormalCombo.E_NUM; ++index)
        {
            long mask = 1L << index;
            bool combo = (comboMask & mask) > 0;
            bool immune = (immuneMask & mask) > 0;
            if (combo) ++m_abnormalComboCounter[index];
            if (immune) ++m_abnormalComboImmuneCounter[index];
            if (combo || immune) changed = _UpdateAbnormalCombo(index, mask) || changed;
        }
        if (changed)
        {
            long flags = 0;
            for (int i = 0; i < (int)AbnormalCombo.E_NUM; ++i)
                if ((m_abnormalComboMask & (1L << i)) > 0) flags |= ABNORMAL_COMBO_TO_FLAG_MASK[i];
            m_abnormalFlagMask = flags;
        } }
        [Rva(0x67ede0)] public void PopMask(long comboMask, long immuneMask) { bool changed = false;
        for (int i = 0; i < (int)AbnormalCombo.E_NUM; ++i)
        {
            long mask = 1L << i;
            bool combo = (comboMask & mask) > 0, immune = (immuneMask & mask) > 0;
            if (combo) --m_abnormalComboCounter[i];
            if (immune) --m_abnormalComboImmuneCounter[i];
            if (combo || immune) changed = _UpdateAbnormalCombo(i, mask) || changed;
        }
        if (changed)
        {
            long flags = 0;
            for (int i = 0; i < (int)AbnormalCombo.E_NUM; ++i)
                if ((m_abnormalComboMask & (1L << i)) > 0) flags |= ABNORMAL_COMBO_TO_FLAG_MASK[i];
            m_abnormalFlagMask = flags;
        } }
        [Rva(0x67ecf0)] public bool GetAbnormalFlag(AbnormalFlag abnormalFlag) { throw new NoImpl(0x67ecf0); }
        [Rva(0x67ebe0)] public bool GetAbnormalFlagWithImmuneComboFlag(AbnormalFlag abnormalFlag, AbnormalCombo abnormalComboImmune) { throw new NoImpl(0x67ebe0); }
        [Rva(0x67ed50)] public bool GetComboFlag(AbnormalCombo abnormalCombo)
        {
            int index = (int)abnormalCombo;
            return m_abnormalComboImmuneCounter[index] < 1 && m_abnormalComboCounter[index] > 0;
        }
        [Rva(0x67eb70)] public bool CheckAbnormalComboImmune(AbnormalCombo abnormalCombo) { throw new NoImpl(0x67eb70); }
        [Rva(0x67f1d0)] public bool _UpdateAbnormalCombo(int index, long pow2Mask)
        {
            bool active = m_abnormalComboCounter[index] > 0 && m_abnormalComboImmuneCounter[index] < 1;
            if (((m_abnormalComboMask & pow2Mask) > 0) == active) return false;
            if (active) m_abnormalComboMask |= pow2Mask;
            else m_abnormalComboMask &= ~pow2Mask;
            return true;
        }
        [Rva(0x67f110)] public long _GenerateAbnormalFlagMaskFromComboMask(long abnormalComboMask) { throw new NoImpl(0x67f110); }
        [Rva(0x67f300)] public AbnormalComboManager() { throw new NoImpl(0x67f300); }
        static AbnormalComboManager() { } // .cctor 0x67f270: static data is imported from original memory
    }
}
