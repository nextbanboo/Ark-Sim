using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignStringConcat : ActionNode
    {
        public bool _input1IsInt;
        public string _input1Str;
        public int _input1Int;
        public string _input1Key;
        public bool _input2IsInt;
        public string _input2Str;
        public int _input2Int;
        public string _input2Key;
        public string _outputKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f2fc0)] get { return SourceType.ALL; }
        }
        [Rva(0x10f2ca0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f2ca0); }
        [Rva(0x10f2ec0)] public AssignStringConcat() { throw new NoImpl(0x10f2ec0); }
    }
}
