using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RegisterAsStand : ActionNode
    {
        public ActionTargetType _source;
        public string _hostAbilityName;
        public string _standAbilityName;
        public bool useIdToFindHost;
        public string hostId;

        public override SourceType allowedSource
        {
            [Rva(0x11c3730)] get { return SourceType.ALL; }
        }
        [Rva(0x11c2f90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c2f90); }
        [Rva(0x11c32c0)] public bool _RegistStand(Enemy host, Enemy stand) { throw new NoImpl(0x11c32c0); }
        [Rva(0x11c3660)] public RegisterAsStand() { throw new NoImpl(0x11c3660); }
    }
}
