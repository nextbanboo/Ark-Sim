using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class ActionUtil
{
    [Rva(0x1298d70)] public static bool CheckExecute(ActionNode nextAction, bool lastOneIsSucceed) { switch(nextAction.executeCondition){ case ActionNode.ExecuteCondition.ALWAYS:return true; case ActionNode.ExecuteCondition.PREVIOUS_SUCCEED:return lastOneIsSucceed; case ActionNode.ExecuteCondition.PREVIOUS_FAILED:return !lastOneIsSucceed; default:return false;} }
    [Rva(0x1299800)] public static bool RunActions(IList<ActionNode> actions, ActionNode.SourceType sourceType, Blackboard blackboard, ref Context.Snapshot snapshot) { if(actions==null||actions.Count==0)return true;bool ok=true;for(int i=0;i<actions.Count;i++){var a=actions[i];if((a.allowedSource&sourceType)!=sourceType){DLog.LogError(string.Format("[Action] {0} is not allowed to executed with current sourceType: {1} vs {2}",a,sourceType,a.allowedSource));return false;}if(!CheckExecute(a,ok))return false;ok=a.Execute(blackboard,sourceType,ref snapshot);}return ok; }
    [Rva(0x12995c0)] public static Context.Snapshot RunActions(IList<ActionNode> actions, ActionNode.SourceType sourceType, Blackboard blackboard) { var s=BattleController.instance.context.TakeSnapshot();RunActions(actions,sourceType,blackboard,ref s);return s; }
    [Rva(0x1298f50)] public static void Dump(List<ActionNode> dumpTo, IList<ActionNode> dumpFrom, bool recursive) { throw new NoImpl(0x1298f50); }
    [Rva(0x1298e40)] public static void Dump(List<ActionNode> dumpTo, ActionNode dumpFrom, bool recursive) { throw new NoImpl(0x1298e40); }
    [Rva(0x12993a0)] public static void ReplaceFirst(IList<ActionNode> list, ActionNode item, ActionNode replace) { for(int i=0;i<list.Count;i++) if(list[i]==item)list[i]=replace; }
    public static bool TryFindFirst<T>(IList<ActionNode> list, out T result) where T : ActionNode { for (int i = 0; i < list.Count; i++) if (typeof(T).IsAssignableFrom(list[i].GetType())) { result = (T)list[i]; return true; } result = null; return false; }
    [Rva(0x12991f0)] public static ActionPurposeMask GeneratePurposeMask(IList<ActionNode> list) { ActionPurposeMask mask=0; int count=list?.Count ?? 0; for(int i=0;i<count;i++) if(list[i] is IDamageOrHealSourceNode n)mask|=n.purposeMask; return mask; }
}
