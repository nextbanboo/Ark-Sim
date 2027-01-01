using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class SkillDataProvider : BasicSkill.Behaviour
{
    public virtual bool hookProgress
    {
        [Rva(0x9dae90)] get { return false; }
    }
    public virtual FP remainingProgress
    {
        [Rva(0x9daf50)] get { throw new NoImpl(0x9daf50); }
    }
    public virtual bool isAffecting
    {
        [Rva(0x9daef0)] get { return false; }
    }
    [Rva(0x9dad80)] public virtual int GetDefaultModeIndex(Character owner) { return -1; }
    [Rva(0x9dadf0)] public SkillDataProvider() { throw new NoImpl(0x9dadf0); }
}
