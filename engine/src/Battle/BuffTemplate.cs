using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BuffTemplate
{
    public string templateKey;
    public string effectKey;
    public BuffData.OnEventPriority onEventPriority;
    public EventToActionMap eventToActions;

    [Rva(0x52e660)] public override string ToString() { return templateKey; }
    [Rva(0xb5ad40)] public static implicit operator BuffTemplate(BuffTemplateDBData dbData) { if(dbData==null) return null; var t=new BuffTemplate {templateKey=dbData.templateKey,effectKey=dbData.effectKey,onEventPriority=dbData.onEventPriority,eventToActions=new EventToActionMap()}; foreach(var p in dbData.eventToActions) { var arr=new ActionArray(); arr.Value=p.Value.ToArray(); t.eventToActions.Add((Buff.Event)p.Key,arr); } return t; }
    [Rva(0xb5b010)] public static implicit operator BuffTemplateDBData(BuffTemplate template) { throw new NoImpl(0xb5b010); }
    [Rva(0xb5a900)] public BuffTemplateDBData ConvertToDBData() { throw new NoImpl(0xb5a900); }
    [Rva(0xb5ac80)] public BuffTemplate() { templateKey=string.Empty; eventToActions=new EventToActionMap(); }

    public partial class EventToAction : ActionKV<Buff.Event>
    {
        [Rva(0xb5e630)] public EventToAction() { }
    }

    public partial class EventToActionMap : ActionDict<Buff.Event, EventToAction>
    {
        [Rva(0xb5e5f0)] public EventToActionMap() {  }
    }
}
