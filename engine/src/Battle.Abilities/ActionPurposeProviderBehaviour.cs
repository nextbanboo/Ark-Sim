using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ActionPurposeProviderBehaviour : AbilityStandard.Behaviour
{
    public ActionPurposeMask _purposeMask;
    public SideType _sideType;

    public ActionPurposeMask purposeMask
    {
        [Rva(0x107a5d0)] get { return _purposeMask; }
    }
    [Rva(0x107a3f0)] public override void OnEvent(AbilityStandard.Event ev) { throw new NoImpl(0x107a3f0); }
    [Rva(0x107a560)] public ActionPurposeProviderBehaviour() { throw new NoImpl(0x107a560); }

    public partial class ActionPurposeProvider : Entity.IHitRangeProvider
    {
        public const string HEAL_PURPOSE_PROVIDER = "HEAL_PURPOSE_PROVIDER";
        public ActionPurposeProviderBehaviour m_behaviour;
        public SideType m_sideType;

        public string providerId
        {
            [Rva(0x107a8d0)] get { throw new NoImpl(0x107a8d0); }
        }
        [Rva(0x107a840)] public ActionPurposeProvider(ActionPurposeProviderBehaviour behaviour, SideType sideType) { throw new NoImpl(0x107a840); }
        [Rva(0x107a630)] public bool IsInHitRange(Entity.HitRangeOption option) { throw new NoImpl(0x107a630); }
        [Rva(0x107a7b0)] public bool IsTargetIn(Entity.HitRangeOption option) { throw new NoImpl(0x107a7b0); }
        protected ActionPurposeProvider() { } // Placeholder: for subclasses and for loading snapshots
    }
}
