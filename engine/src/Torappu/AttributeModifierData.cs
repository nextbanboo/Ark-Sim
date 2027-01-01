using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AttributeModifierData
{
    public List<AbnormalFlag> abnormalFlags;
    public List<AbnormalFlag> abnormalImmunes;
    public List<AbnormalFlag> abnormalAntis;
    public List<AbnormalCombo> abnormalCombos;
    public List<AbnormalCombo> abnormalComboImmunes;
    public AttributeModifier[] attributeModifiers;

    [Rva(0x23740f0)] public AttributeModifierData DeepClone() { var copy=new AttributeModifierData();if(abnormalFlags!=null && abnormalFlags.Count!=0)copy.abnormalFlags=new List<AbnormalFlag>(abnormalFlags);if(abnormalImmunes!=null && abnormalImmunes.Count!=0)copy.abnormalImmunes=new List<AbnormalFlag>(abnormalImmunes);if(abnormalAntis!=null && abnormalAntis.Count!=0)copy.abnormalAntis=new List<AbnormalFlag>(abnormalAntis);if(abnormalCombos!=null && abnormalCombos.Count!=0)copy.abnormalCombos=new List<AbnormalCombo>(abnormalCombos);if(abnormalComboImmunes!=null && abnormalComboImmunes.Count!=0)copy.abnormalComboImmunes=new List<AbnormalCombo>(abnormalComboImmunes);if(attributeModifiers!=null && attributeModifiers.Length!=0){copy.attributeModifiers=new AttributeModifier[attributeModifiers.Length];for(int i=0;i<attributeModifiers.Length;i++)copy.attributeModifiers[i]=attributeModifiers[i].DeepClone();}return copy; }
    [Rva(0x23745b0)] public AttributeModifierData() { /* Normal constructor has no field initialization. */ }

    public partial class AttributeModifier
    {
        public AttributeType attributeType;
        public FormulaItemType formulaItem;
        public float value;
        public bool loadFromBlackboard;
        public bool fetchBaseValueFromSourceEntity;

        [Rva(0x2374700)] public override string ToString() { throw new NoImpl(0x2374700); }
        [Rva(0x2374610)] public AttributeModifier DeepClone() { return new AttributeModifier{attributeType=attributeType,formulaItem=formulaItem,value=value,loadFromBlackboard=loadFromBlackboard,fetchBaseValueFromSourceEntity=fetchBaseValueFromSourceEntity}; }
        [Rva(0x23747d0)] public AttributeModifier() { loadFromBlackboard=true; }

        public enum FormulaItemType
        {
            ADDITION = 0,
            MULTIPLIER = 1,
            FINAL_ADDITION = 2,
            FINAL_SCALER = 3,
        }
    }
}
