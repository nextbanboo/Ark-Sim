using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act55SideEmitHorizontalFireballs : ActionNode, IActionNodeSource
    {
        public const float SPAWN_OFFSET_FROM_LAUNCHER = 0.5f;
        public ActionTargetType _sourceType;
        public string _projectileKey;
        public float _heightOverHighland;
        public Projectile.Event _hitEvent;
        public ActionNode[] _actions;
        public ActionNode[] _reachedEdgeActions;
        public bool _reachedEdgeActionsOnlyInFinalPhase;

        public override SourceType allowedSource
        {
            [Rva(0x10c6eb0)] get { return (SourceType)0x7; }
        }
        [Rva(0x10c62c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c62c0); }
        [Rva(0x10c6800)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x10c6800); }
        [Rva(0x10c6890)] public bool _CheckReachedEdgeActionsEnabled(Act55SideBossManager manager) { throw new NoImpl(0x10c6890); }
        [Rva(0x10c6980)] public bool _TryEmitFireball(string projectileKey, Entity source, Ability ability, Vector2 startMapPos, float height, int startCol, Vector2 direction, int colStep, Act55SideBossManager explodeRuleSource, Blackboard blackboard) { throw new NoImpl(0x10c6980); }
        [Rva(0x10c6e10)] public Act55SideEmitHorizontalFireballs() { throw new NoImpl(0x10c6e10); }
    }
}
