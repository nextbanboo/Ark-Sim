using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ManageSbell2AttachListenerAbility : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public bool _isS1RelatedOperate;
        public bool _clearS1SnowTileList;
        public bool _triggerS1SnowForward;
        public bool _isS2RelatedOperate;
        public bool _triggerS2SnowOutward;
        public bool _tryCreateTokenEndTile;
        public bool _isS3RelatedOperate;
        public bool _resetTilesInRangeList;

        public override SourceType allowedSource
        {
            [Rva(0x11abe90)] get { return SourceType.ALL; }
        }
        [Rva(0x11abb50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            var owner = GetActionTarget(ref snapshot, _ownerType) as Unit;
            if (owner == null || !owner.alive) return false;
            var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
            if (string.IsNullOrEmpty(name)) return false;
            var ability = owner.TryFindFirstAttachedAbility<Abilities.Sbell2AttachListenerToTileAbility>(name);
            if (ability == null) return false;
            if (_isS1RelatedOperate)
            {
                if (_clearS1SnowTileList) ability.ClearS1SnowTileList();
                else if (_triggerS1SnowForward) ability.MoveManagedS1TileListSnowForward();
            }
            else if (_isS2RelatedOperate)
            {
                if (_triggerS2SnowOutward) ability.ExpandManagedS2TileListSnowOutward();
                else if (_tryCreateTokenEndTile) ability.CheckToCreateTokenInEndTile();
            }
            else if (_isS3RelatedOperate && _resetTilesInRangeList) ability.ResetTilesInRangeList();
            return true;
        }
        [Rva(0x11abe00)] public ManageSbell2AttachListenerAbility() { throw new NoImpl(0x11abe00); }
    }
}
