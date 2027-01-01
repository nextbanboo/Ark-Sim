using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class EventActionTrigger : ActionExecutor
{
    public ActionHeader header;

    public string eventKey
    {
        [Rva(0xd67f50)] get { throw new NoImpl(0xd67f50); }
    }
    public uint eventKeyEnum
    {
        [Rva(0xd67f00)] get { throw new NoImpl(0xd67f00); }
    }
    [Rva(0xd67a50)] public static EventActionTrigger NewEventActionTrigger() { throw new NoImpl(0xd67a50); }
    [Rva(0xd67a10)] public bool CheckCanInvoke(string eventKey) { throw new NoImpl(0xd67a10); }
    [Rva(0xd679a0)] public bool CheckCanInvoke(uint eventKeyEnum) { throw new NoImpl(0xd679a0); }
    [Rva(0xd67e00)] public bool TryInvoke(string eventKey, EventParams eventParams) { throw new NoImpl(0xd67e00); }
    [Rva(0xd67d60)] public bool TryInvoke(uint eventKeyEnum, EventParams eventParams) { throw new NoImpl(0xd67d60); }
    [Rva(0xd67c50)] public static bool TryCreateNew(ActionContext actionContext, ActionHeader header, out EventActionTrigger result) { throw new NoImpl(0xd67c50); }
    [Rva(0xd67bd0)] public override void Recycle() { throw new NoImpl(0xd67bd0); }
    [Rva(0xd67ad0)] public override void OnAllocate() { throw new NoImpl(0xd67ad0); }
    [Rva(0xd67ba0)] public override void OnRecycle() { throw new NoImpl(0xd67ba0); }
    [Rva(0xd67e90)] public void _Clear() { throw new NoImpl(0xd67e90); }
    [Rva(0xd67eb0)] public EventActionTrigger() { throw new NoImpl(0xd67eb0); }
}
