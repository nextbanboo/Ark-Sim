using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HasCharacterInCertainDirection : ActionNode
    {
        public SharedConsts.Direction _direction;
        public ActionTargetType _target;
        public bool _checkSameSide;
        public bool _excludeTrapCategory;
        public bool _considerLocateRange;
        public bool _includeSelfPos;
        public ProfessionCategory _filterProfession;

        public override SourceType allowedSource
        {
            [Rva(0x12600a0)] get { return SourceType.ALL; }
        }
        [Rva(0x125f300)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125f300); }
        [Rva(0x125f920)] public IDisposable _CollectBorderTiles(Range range, Enemy enemy, out Dictionary<int, Tile> borderTiles) { throw new NoImpl(0x125f920); }
        [Rva(0x125fd80)] public bool _HasCharacterInGrids(List<GridPosition> grids, Entity target) { throw new NoImpl(0x125fd80); }
        [Rva(0x1260030)] public HasCharacterInCertainDirection() { throw new NoImpl(0x1260030); }
    }
}
