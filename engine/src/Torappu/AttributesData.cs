using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AttributesData
{
    public static AttributesData ZERO;
    public static List<FieldMeta> s_fieldMetas;
    public bool stunImmune;
    public bool silenceImmune;
    public bool sleepImmune;
    public bool frozenImmune;
    public bool levitateImmune;
    public bool disarmedCombatImmune;
    public bool fearedImmune;
    public bool palsyImmune;
    public bool attractImmune;
    public bool teleportImmune;
    public bool groundBoundImmune;
    public bool isolateImmune;

    public static List<FieldMeta> fieldMetas
    {
        [Rva(0x2376210)] get { if(s_fieldMetas==null){s_fieldMetas=new List<FieldMeta>();foreach(var f in typeof(AttributesData).GetFields(System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic)){var item=new FieldMeta{field=f,isPrivate=f.IsPrivate,attributeMeta=Attribute.GetCustomAttribute(f,typeof(AttributeMetaAttribute),false) as AttributeMetaAttribute,abnormalImmuneMeta=Attribute.GetCustomAttribute(f,typeof(AbnormalImmuneMetaAttribute),false) as AbnormalImmuneMetaAttribute,abnormalComboImmuneMeta=Attribute.GetCustomAttribute(f,typeof(AbnormalComboImmuneMetaAttribute),false) as AbnormalComboImmuneMetaAttribute};s_fieldMetas.Add(item);}}return s_fieldMetas; }
    }
    [Rva(0x2374a20)] public void Assign(AttributesData other) { throw new NoImpl(0x2374a20); }
    [Rva(0x2374830)] public void ApplyDelta(AttributesData delta) { throw new NoImpl(0x2374830); }
    [Rva(0x2374e00)] public static AttributesData Lerp(AttributesData a, AttributesData b, float t) { throw new NoImpl(0x2374e00); }
    [Rva(0x2375140)] public static float ReadAttributesField(object fieldVal) { throw new NoImpl(0x2375140); }
    [Rva(0x23753a0)] public static bool WriteAttributesField(System.Reflection.FieldInfo field, AttributesData attr, float value) { throw new NoImpl(0x23753a0); }
    [Rva(0x23756d0)] public static bool WriteAttributesField(System.Reflection.FieldInfo field, AttributesData attr, FP value) { throw new NoImpl(0x23756d0); }
    [Rva(0x2375cd0)] public AttributesData() { throw new NoImpl(0x2375cd0); }
    static AttributesData() { } // .cctor 0x2375770: static data is imported from original memory

    public partial class FieldMeta
    {
        public System.Reflection.FieldInfo field;
        public bool isPrivate;
        public AttributeMetaAttribute attributeMeta;
        public AbnormalImmuneMetaAttribute abnormalImmuneMeta;
        public AbnormalComboImmuneMetaAttribute abnormalComboImmuneMeta;

        [Rva(0x52acc0)] public FieldMeta() { /* Default base constructor. */ }
    }
}
