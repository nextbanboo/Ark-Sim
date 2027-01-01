using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AuraAbilityRealCheck : AuraAbility
{
    public override ITargetEnterExitHandler eeHandler
    {
        [Rva(0xfc3be0)] get { throw new NoImpl(0xfc3be0); }
    }
    [Rva(0xfc3860)] public bool _DoTargetCheck(Entity target) { throw new NoImpl(0xfc3860); }
    [Rva(0xfc3a10)] public bool _DoTargetEnter(Entity target) { throw new NoImpl(0xfc3a10); }
    [Rva(0xfc3b80)] public AuraAbilityRealCheck() { throw new NoImpl(0xfc3b80); }

    public partial class TargetEnterExitRealCheckHandler : MultiEnterExitHandler<Entity>, ITargetEnterExitHandler
    {
        public Options m_options;
        public ListSet<ObjectPtr<Entity>> m_enterTargets;
        public HashSet<ObjectPtr<Entity>> m_effectTargets;
        public PeriodicTicker m_triggerTicker;
        public Action<Entity> m_doMultiEnter;
        public Action<Entity> m_doMultiExit;

        [Rva(0xfcd420)] public TargetEnterExitRealCheckHandler(Options options) { throw new NoImpl(0xfcd420); }
        [Rva(0xfccd20)] public override void Clear() { throw new NoImpl(0xfccd20); }
        [Rva(0xfccfe0)] public void OnTargetEnter(Entity target, uint abilityUniqueId) { throw new NoImpl(0xfccfe0); }
        [Rva(0xfcd080)] public void OnTargetExit(Entity target, uint abilityUniqueId) { throw new NoImpl(0xfcd080); }
        [Rva(0xfcd120)] public void OnTick() { throw new NoImpl(0xfcd120); }
        [Rva(0xfccdc0)] public override void OnRealEnter(Entity target) { throw new NoImpl(0xfccdc0); }
        [Rva(0xfccee0)] public override void OnRealExit(Entity target) { throw new NoImpl(0xfccee0); }
        [Rva(0xfcd170)] public void _UpdateCheckTarget() { throw new NoImpl(0xfcd170); }
        protected TargetEnterExitRealCheckHandler() { } // Placeholder: for subclasses and for loading snapshots

        public partial struct Options
        {
            public int periodTick;
            public Func<Entity, bool> checkFunc;
            public Func<Entity, bool> enterFunc;
            public Action<Entity> exitFunc;

        }
    }
}
