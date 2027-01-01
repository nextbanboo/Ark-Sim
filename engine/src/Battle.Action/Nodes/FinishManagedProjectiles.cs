using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishManagedProjectiles : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11baff0)] get { return SourceType.ALL; }
        }
        [Rva(0x11babb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            Entity target = GetActionTarget(ref snapshot, _targetType);
            if (target == null) return false;
            using (var pooled = GenericListPool<ObjectPtr<Projectile>>.Get(out var projectiles))
            {
                projectiles.AddRange(target.managedProjectiles);
                foreach (var projectile in projectiles)
                    if (projectile.isValid) projectile.Lock().Interrupt();
                target.managedProjectiles.Clear();
            }
            return true;
        }
        [Rva(0x11baf80)] public FinishManagedProjectiles() { throw new NoImpl(0x11baf80); }
    }
}
