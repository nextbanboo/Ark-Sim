using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterAbilityFamily : ActionNode
    {
        public Ability.FamilyGroupMask _familyGroupMask;

        public override SourceType allowedSource
        {
            [Rva(0x11fbae0)] get { return SourceType.ALL; }
        }
        [Rva(0x11fb990)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.ability!=null&&Misc.IndexBelongToBinaryMask((int)snapshot.ability.familyGroup,(int)_familyGroupMask); }
        [Rva(0x11fba80)] public FilterAbilityFamily() { throw new NoImpl(0x11fba80); }
    }
}
