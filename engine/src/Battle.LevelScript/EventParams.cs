using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class EventParams : ParamBlackboard
{
    public static ScopeStack<EventParams> s_scopeReusableStack;

    public static ScopeStack<EventParams> scopeReusableStack
    {
        [Rva(0xd684d0)] get { throw new NoImpl(0xd684d0); }
    }
    [Rva(0xd683b0)] public static EventParams NewEventParams() { throw new NoImpl(0xd683b0); }
    [Rva(0xd680c0)] public static ScopeStack<EventParams>.Scope<EventParams> Allocate(out EventParams context) { context=BattleController.instance.levelScriptManager.m_eventParamsPool.Allocate();if(s_scopeReusableStack==null){s_scopeReusableStack=new ScopeStack<EventParams>();s_scopeReusableStack.onBeforePop=__c.__9__2_0??=__c.__9._get_scopeReusableStack_b__2_0;}return s_scopeReusableStack.PushScopeValue(context); }
    [Rva(0xd68340)] public static EventParams NewEmpty() { throw new NoImpl(0xd68340); }
    [Rva(0xd68460)] public void SetSender(string unitId) { SetValue<string>("sender",unitId); }
    [Rva(0xd68400)] public void SetReceiver(string unitId) { SetValue<string>("receiver",unitId); }
    [Rva(0xd684c0)] public EventParams() { throw new NoImpl(0xd684c0); }

    public sealed partial class __c
    {
        public static __c __9;
        public static Action<EventParams> __9__2_0;

        static __c() { } // .cctor 0xd6aa90: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0xd6a690)] public void _get_scopeReusableStack_b__2_0(EventParams item) { if(item!=null)BattleController.instance.levelScriptManager.m_eventParamsPool.Recycle(item); }
    }
}
