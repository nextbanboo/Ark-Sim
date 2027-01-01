using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class NoSourceGlobalDamageScaleByBuffCnt : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _sourceType;
        public DamageType _damageType;
        public string _damageKey;
        public string _buffKey;
        public TargetOptions _targetOptions;
        public bool _ignoreForSp;
        public bool _damageWithoutModify;
        public Modifier.SourceAttackType _attackType;
        public bool _isEnvDamage;
        public bool _noSourceDamage;
        public TargetOptions m_targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x1164d80)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1164de0)] get { throw new NoImpl(0x1164de0); }
        }
        [Rva(0x1164660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1164660); }
        [Rva(0x1164c80)] public void PreprocessForProjectile(Entity source) { throw new NoImpl(0x1164c80); }
        [Rva(0x1164ce0)] public NoSourceGlobalDamageScaleByBuffCnt() { throw new NoImpl(0x1164ce0); }
    }
}
