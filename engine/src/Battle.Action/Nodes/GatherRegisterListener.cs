using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GatherRegisterListener : ActionNode
    {
        public ActionTargetType _target;
        public int _transferPriority;
        public int _maxResCnt;
        public Torappu.Battle.SandboxV3.ListenerType _listenerType;
        public Torappu.Battle.SandboxV3.ListenerType _higherMask;
        public string _rangeId;
        public Torappu.Battle.SandboxV3.GatherSpatialMode _spatialMode;
        public float _interactionRadius;
        public Torappu.Battle.SandboxV3.ProducerDropType _dropType;

        public override SourceType allowedSource
        {
            [Rva(0x11cb020)] get { return SourceType.ALL; }
        }
        public bool isProducer
        {
            [Rva(0x11cb080)] get { throw new NoImpl(0x11cb080); }
        }
        [Rva(0x11cab30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cab30); }
        [Rva(0x11cafb0)] public GatherRegisterListener() { throw new NoImpl(0x11cafb0); }
    }
}
