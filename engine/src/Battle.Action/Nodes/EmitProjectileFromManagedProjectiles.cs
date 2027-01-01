using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EmitProjectileFromManagedProjectiles : ActionNode, IProjectileSource
    {
        public ActionTargetType _targetType;
        public string _projectileKey;
        public bool _useProjectileAsSource;
        public string _addBbKeyForEachProjectile;
        public float _addBbValue;
        public float _addBbDefaultValue;
        public bool _copyBb;

        public override SourceType allowedSource
        {
            [Rva(0x11b5680)] get { return SourceType.ALL; }
        }
        [Rva(0x11b50c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b50c0); }
        [Rva(0x11b5570)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x11b5570); }
        [Rva(0x11b5610)] public EmitProjectileFromManagedProjectiles() { throw new NoImpl(0x11b5610); }
    }
}
