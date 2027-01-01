using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ContainsBuffHitRangeProviderBehaviour : AbilityStandard.Behaviour
{
    public bool _onlyAllowCharacterClass;
    public List<string> _buffKeys;

    public List<string> buffKeys
    {
        [Rva(0x1083af0)] get { return _buffKeys; }
    }
    [Rva(0x1083930)] public override void OnEvent(AbilityStandard.Event ev) { throw new NoImpl(0x1083930); }
    [Rva(0x1083a90)] public ContainsBuffHitRangeProviderBehaviour() { throw new NoImpl(0x1083a90); }

    public partial class ContainsBuffHitRangeProvider : Entity.IHitRangeProvider
    {
        public const string CONTAINS_BUFF_PROVIDER = "CONTAINS_BUFF_PROVIDER";
        public ContainsBuffHitRangeProviderBehaviour m_behaviour;

        public string providerId
        {
            [Rva(0x1083fd0)] get { throw new NoImpl(0x1083fd0); }
        }
        [Rva(0x1083f50)] public ContainsBuffHitRangeProvider(ContainsBuffHitRangeProviderBehaviour behaviour) { throw new NoImpl(0x1083f50); }
        [Rva(0x1083be0)] public bool IsInHitRange(Entity.HitRangeOption option) { throw new NoImpl(0x1083be0); }
        [Rva(0x1083ec0)] public bool IsTargetIn(Entity.HitRangeOption option) { throw new NoImpl(0x1083ec0); }
        [Rva(0x1083b50)] public bool CheckValidateCondition(Entity.HitRangeOption option) { throw new NoImpl(0x1083b50); }
        protected ContainsBuffHitRangeProvider() { } // Placeholder: for subclasses and for loading snapshots
    }
}
