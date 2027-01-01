using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ActionExecutor : IReusableObject, Torappu.ObjectPool.IReusable, IPtrObject
{
    public static uint s_globalCounter;
    public int startNodeID;
    public Dictionary<int, int> iteratedNodeSet;
    public List<int> m_cursorStack;
    public List<bool> m_previousExecuteResultStack;
    public ObjectPtr<ActionExecutor> parentExecutorPtr;
    public static ScopeStack<ActionExecutor> s_scopeStack;
    public List<ObjectPtr<ActionExecutor>> subExecutorList;
    public bool isStarted;
    public bool isFinished;
    public FP timer;
    public LevelScriptActionBase currentAction;
    public FP executeTimeStamp;
    public bool needRecycle;
    public int m_executionSafer;
    public const int SAFER_MAX_COUNT = 1024;
    public System.Action onFinishCallback;
    public bool m_isActive;
    public static List<int> s_toRemoveList;
    public const TraceLevel LOG_LEVEL = (TraceLevel)(3);
    public LevelActionExecutorTracer m_tracer;

    public ActionContext context
    {
        [Rva(0xd58430)] get { throw new NoImpl(0xd58430); }
    }
    public ObjectPtr<ActionContext> contextPtr { get; set; }
    public LevelScriptRuntime levelScriptRuntime
    {
        [Rva(0xd584a0)] get { throw new NoImpl(0xd584a0); }
    }
    public EventParams eventParams { get; set; }
    public uint instanceUid { get; set; }
    public bool ticking { get; set; }
    public bool ticked { get; set; }
    public bool isActive
    {
        [Rva(0xd58490)] get { return m_isActive; }
        [Rva(0xd58540)] set { m_isActive = value; }
    }
    [Rva(0xd554f0)] public static ActionExecutor NewExecutor() { throw new NoImpl(0xd554f0); }
    [Rva(0xd55540)] public virtual void OnAllocate() { throw new NoImpl(0xd55540); }
    [Rva(0xd55600)] public virtual void OnRecycle() { throw new NoImpl(0xd55600); }
    [Rva(0xd55c00)] public void Setup(ActionContext context) { throw new NoImpl(0xd55c00); }
    [Rva(0xd55930)] public ScopeStack<ParamBlackboard>.Scope<ParamBlackboard> PushContext() { throw new NoImpl(0xd55930); }
    [Rva(0xd56650)] public void _AssignEventParams(EventParams inputEventParams) { throw new NoImpl(0xd56650); }
    [Rva(0xd55d30)] public bool TryToInvoke(EventParams inputEventParams) { throw new NoImpl(0xd55d30); }
    [Rva(0xd57cf0)] public void _OnStart() { throw new NoImpl(0xd57cf0); }
    [Rva(0xd57c30)] public bool _IsTimerLessThanExecuteTimeStamp() { throw new NoImpl(0xd57c30); }
    [Rva(0xd55490)] public void ManualTick() { throw new NoImpl(0xd55490); }
    [Rva(0xd55cd0)] public void Tick(FP deltaTime) { throw new NoImpl(0xd55cd0); }
    [Rva(0xd56900)] public void _DoLogicTick(FP deltaTime) { throw new NoImpl(0xd56900); }
    [Rva(0xd57f80)] public void _RunSubActionExecutor(int actionID) { throw new NoImpl(0xd57f80); }
    [Rva(0xd58050)] public bool _TryToRemoveInvalidStackLayer(int depth) { throw new NoImpl(0xd58050); }
    [Rva(0xd558e0)] public void PauseAction() { throw new NoImpl(0xd558e0); }
    [Rva(0xd55af0)] public void ResumeAction() { throw new NoImpl(0xd55af0); }
    [Rva(0xd57dc0)] public void _OnSubExecutorFinished(ActionExecutor executor) { throw new NoImpl(0xd57dc0); }
    [Rva(0xd57ce0)] public void _NormalReachEnd() { throw new NoImpl(0xd57ce0); }
    [Rva(0xd54f70)] public void FinishExecution(bool force) { throw new NoImpl(0xd54f70); }
    [Rva(0xd54f20)] public void Dispose() { throw new NoImpl(0xd54f20); }
    [Rva(0xd55a70)] public virtual void Recycle() { throw new NoImpl(0xd55a70); }
    [Rva(0xd56770)] public void _ClearRunningInfo() { throw new NoImpl(0xd56770); }
    [Rva(0xd56890)] public void _Clear() { throw new NoImpl(0xd56890); }
    [Rva(0xd57e20)] public static ScopeStack<ActionExecutor>.Scope<ActionExecutor> _PushScope(ActionExecutor context) { throw new NoImpl(0xd57e20); }
    [Rva(0xd57a90)] public void _InitLoggerIfNeeded() { throw new NoImpl(0xd57a90); }
    [Rva(0xd57ed0)] public void _RecycleLoggerIfNeeded() { throw new NoImpl(0xd57ed0); }
    [Rva(0xd58270)] public ActionExecutor() { throw new NoImpl(0xd58270); }
    static ActionExecutor() { } // .cctor 0xd58150: static data is imported from original memory

    public partial class LevelActionExecutorTracer : Torappu.ObjectPool.IReusable
    {
        public string strId;
        public System.Text.StringBuilder m_builder;
        public TraceLevel m_logLevel;
        public TraceType m_lastStepType;
        public int? m_lastDepth;

        [Rva(0xd68c30)] public static LevelActionExecutorTracer NewLevelActionExecutorTracer() { throw new NoImpl(0xd68c30); }
        [Rva(0xd68ce0)] public void OnAllocate() { throw new NoImpl(0xd68ce0); }
        [Rva(0x527f60)] public void OnRecycle() { }
        [Rva(0xd68b50)] public void Init(uint uid, uint parentUid) { throw new NoImpl(0xd68b50); }
        [Rva(0xd68d60)] public void _BeginExecuteStep(TraceLevel level, TraceType stepName, object[] context) { throw new NoImpl(0xd68d60); }
        [Rva(0xd690e0)] public void _Trace(TraceLevel level, string info) { throw new NoImpl(0xd690e0); }
        [Rva(0xd69030)] public void _TraceInEditor(TraceLevel level, string info) { throw new NoImpl(0xd69030); }
        [Rva(0xd68fe0)] public void _EndExecuteStep() { throw new NoImpl(0xd68fe0); }
        [Rva(0xd68d10)] public string TraceContent() { throw new NoImpl(0xd68d10); }
        [Rva(0xd69110)] public LevelActionExecutorTracer() { throw new NoImpl(0xd69110); }
    }
}
