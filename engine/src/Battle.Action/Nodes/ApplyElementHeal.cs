using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyElementHeal : ActionNode, IDamageOrHealSourceNode
    {
        public bool _isCont;
        public ActionTargetType _healTarget;
        public bool _maxEpHeal;
        public bool m_forceUseCacheAtk;
        public FP m_epHealRatio;
        public bool m_ignoreHealFree;
        public FP m_cachedAtk;

        public override SourceType allowedSource
        {
            [Rva(0x1198b30)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1198bf0)] get { throw new NoImpl(0x1198bf0); }
        }
        public FP elementHealScale
        {
            [Rva(0x1198b90)] get { return m_epHealRatio; }
            [Rva(0x1198c50)] set { m_epHealRatio = value; }
        }
        [Rva(0x1198540)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1198540); }
        [Rva(0x1198a90)] public ApplyElementHeal() { throw new NoImpl(0x1198a90); }
        [Rva(0x11989a0)] public ApplyElementHeal(FP epHealScale, bool isCont, bool ignoreHealFree) { throw new NoImpl(0x11989a0); }
        [Rva(0x11988b0)] public void PreprocessForProjectile(Entity source) { throw new NoImpl(0x11988b0); }
    }
}
