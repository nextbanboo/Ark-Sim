using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnTokenInCharacterRangeById : ActionNode
    {
        public ActionTargetType _hostType;
        public ActionTargetType _targetType;
        public string _tokenId;
        public int _maxTileCnt;
        public SideType _targetSide;
        public MotionMask _targetMotion;
        public EntityCategory _targetCategory;
        public bool _checkTokenMaxDeployCnt;
        public bool _checkExtraBuildableCheckers;
        public Deck.Card m_tokenCard;
        public TargetOptions m_targetOptions;
        public Tile m_targetTile;
        public Func<Tile, bool> m_cachedValidateTile;
        public FilterUtil.FilterFuncWithTile m_cachedCheckHatredEnemyOnTile;
        public FilterUtil.FilterFuncWithTile m_cachedCheckNearestToTargetTile;

        public override SourceType allowedSource
        {
            [Rva(0x128f100)] get { return SourceType.ALL; }
        }
        [Rva(0x128dad0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128dad0); }
        [Rva(0x128ebc0)] public void _ClearLocalVariables() { throw new NoImpl(0x128ebc0); }
        [Rva(0x128efa0)] public bool _ValidateTile(Tile tile) { throw new NoImpl(0x128efa0); }
        [Rva(0x128ec70)] public void _OnPostFilter(List<Tile> candidates, Character target) { throw new NoImpl(0x128ec70); }
        [Rva(0x128e460)] public bool _CheckEnemies(DoubleBufferedList<ObjectPtr<Enemy>> enemies) { throw new NoImpl(0x128e460); }
        [Rva(0x128e680)] public bool _CheckHatredEnemyOnTile(Tile tile, out FP weight) { throw new NoImpl(0x128e680); }
        [Rva(0x128ea30)] public bool _CheckNearestToTargetTile(Tile tile, out FP weight) { throw new NoImpl(0x128ea30); }
        [Rva(0x128f050)] public SpawnTokenInCharacterRangeById() { throw new NoImpl(0x128f050); }
    }
}
