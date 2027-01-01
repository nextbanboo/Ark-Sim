using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateGlobalBuffToCharacter : ActionNode
    {
        public ActionTargetType _target;
        public string _globalBuffPrefabKey;
        public string _keyFormBb;

        public override SourceType allowedSource
        {
            [Rva(0x1111760)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11111c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11111c0); }
        [Rva(0x1111570)] public static bool UnitVerify(Unit unit, Blackboard blackboard) { throw new NoImpl(0x1111570); }
        [Rva(0x1111700)] public CreateGlobalBuffToCharacter() { throw new NoImpl(0x1111700); }
    }
}
