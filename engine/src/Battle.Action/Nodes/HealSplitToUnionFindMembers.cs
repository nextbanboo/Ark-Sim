using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HealSplitToUnionFindMembers : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public TargetOptions _targetOptions;
        public string[] _filterId;
        public string[] _filterTags;
        public string _customKey;
        public bool _skipModifierEvt;

        public override SourceType allowedSource
        {
            [Rva(0x11a02f0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11a0350)] get { throw new NoImpl(0x11a0350); }
        }
        [Rva(0x119f2e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119f2e0); }
        [Rva(0x11a0020)] public bool _TargetValid(Entity entity) { throw new NoImpl(0x11a0020); }
        [Rva(0x119fea0)] public bool _FilterById(string id) { throw new NoImpl(0x119fea0); }
        [Rva(0x119ff60)] public bool _FilterByTag(Entity entity) { throw new NoImpl(0x119ff60); }
        [Rva(0x119fb50)] public Modifier _CreateSplitModifier(FP heal, Entity target, string customKey) { throw new NoImpl(0x119fb50); }
        [Rva(0x119faf0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x11a0280)] public HealSplitToUnionFindMembers() { throw new NoImpl(0x11a0280); }
    }
}
