using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class NoSameTileHitRangeProviderBehaviour : AbilityStandard.Behaviour
{
    public SideType _restrictSourceSide;

    [Rva(0x1089380)] public override void OnEvent(AbilityStandard.Event ev) { throw new NoImpl(0x1089380); }
    [Rva(0x10894e0)] public NoSameTileHitRangeProviderBehaviour() { throw new NoImpl(0x10894e0); }

    public partial class NoSameTileHitRangeProvider : Entity.IHitRangeProvider
    {
        public const string PROVIDER_ID = "NO_SAME_TILE_HIT_RANGE_PROVIDER";
        public NoSameTileHitRangeProviderBehaviour m_behaviour;

        public string providerId
        {
            [Rva(0x10898f0)] get { throw new NoImpl(0x10898f0); }
        }
        [Rva(0x1089870)] public NoSameTileHitRangeProvider(NoSameTileHitRangeProviderBehaviour behaviour) { throw new NoImpl(0x1089870); }
        [Rva(0x1089550)] public bool IsInHitRange(Entity.HitRangeOption option) { throw new NoImpl(0x1089550); }
        [Rva(0x10897e0)] public bool IsTargetIn(Entity.HitRangeOption option) { throw new NoImpl(0x10897e0); }
        protected NoSameTileHitRangeProvider() { } // Placeholder: for subclasses and for loading snapshots
    }
}
