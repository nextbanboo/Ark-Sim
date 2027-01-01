using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyCharacterSpineColor : ActionNode
    {
        public ActionTargetType _target;
        public SpineColor _color;
        public bool _lockColor;
        public bool _setColorDirectly;
        public Color _newColor;

        public override SourceType allowedSource
        {
            [Rva(0x11631b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1162c80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1162c80); }
        [Rva(0x1162ee0)] public bool _SetColor(Character character, SpineColor color, bool lockAnimatorColor) { throw new NoImpl(0x1162ee0); }
        [Rva(0x1163140)] public ModifyCharacterSpineColor() { throw new NoImpl(0x1163140); }

        public enum SpineColor
        {
            BLACK = 0,
        }
    }
}
