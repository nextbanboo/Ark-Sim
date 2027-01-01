using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetBodyDirectionByBuffTime : ActionNode
    {
        public ActionTargetType _targetType;
        public string _startDirKey;
        public string _endDirKey;
        public ChangeType _changeType;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x1266130)] get { return SourceType.ALL; }
        }
        [Rva(0x1265b30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1265b30); }
        [Rva(0x1265f30)] public void SetDirection(Entity target, Vector2 targetDir) { throw new NoImpl(0x1265f30); }
        [Rva(0x1266070)] public SetBodyDirectionByBuffTime() { throw new NoImpl(0x1266070); }

        public enum ChangeType
        {
            Face = 0,
            Body = 1,
            FaceAndBody = 2,
        }
    }
}
