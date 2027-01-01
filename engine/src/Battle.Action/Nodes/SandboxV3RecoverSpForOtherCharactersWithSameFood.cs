using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3RecoverSpForOtherCharactersWithSameFood : ActionNode
    {
        public ActionTargetType _target;
        public string _runeKey;
        public int _spValue;
        public string _spValueBbKey;
        public bool _force;
        public bool _dontShowSpUI;

        public override SourceType allowedSource
        {
            [Rva(0x11e3930)] get { return SourceType.ALL; }
        }
        [Rva(0x11e35a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e35a0); }
        [Rva(0x11e3870)] public SandboxV3RecoverSpForOtherCharactersWithSameFood() { throw new NoImpl(0x11e3870); }
    }
}
