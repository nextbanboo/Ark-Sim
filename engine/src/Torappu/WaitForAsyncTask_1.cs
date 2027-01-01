using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class WaitForAsyncTask<Result> : CustomYieldInstruction
{
    public Result m_result;
    public bool m_isFinished;
    public Exception m_exception;

    public Result result
    {
        get { throw new NoImpl(0x0); }
    }
    public Exception exception
    {
        get { throw new NoImpl(0x0); }
    }
    public override bool keepWaiting
    {
        get { throw new NoImpl(0x0); }
    }
    public object context { get; set; }
    public WaitForAsyncTask(Func<Result> task, object pContext) { throw new NoImpl(0x0); }
    protected WaitForAsyncTask() { } // Placeholder: for subclasses and for loading snapshots
}
