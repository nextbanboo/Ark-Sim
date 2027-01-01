using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAttributeRawDataByEntity : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public bool _useCardSnapshot;
        public bool _useRatio;
        public AttributeType[] _typesNeedtoUseRatio;
        public AttributeType[] _typesNeedtoModify;

        public override SourceType allowedSource
        {
            [Rva(0x1162c20)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1161ff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1161ff0); }
        [Rva(0x1162850)] public void _DoModifyRawData(FP[] newData, Character target, FP ratio) { throw new NoImpl(0x1162850); }
        [Rva(0x1162430)] public void _DoModifyRawDataByCardAttribute(Attributes attributes, Character target, FP ratio) { throw new NoImpl(0x1162430); }
        [Rva(0x1162b80)] public ModifyAttributeRawDataByEntity() { throw new NoImpl(0x1162b80); }
    }
}
