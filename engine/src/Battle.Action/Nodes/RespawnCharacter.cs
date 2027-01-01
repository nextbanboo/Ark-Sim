using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RespawnCharacter : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _targetType;
        public bool _ignoreAdvancedBuildableMask;
        public BuildCondition.BuildConditionCheckParams _buildCheckParam;
        public bool _canRespawnInPlace;
        public bool _forceRespawnInPlace;
        public string _rowKey;
        public string _colKey;
        public bool _loadPosFromSharedBlackboard;
        public bool _loadDirectionFromBB;
        public bool _recordRespawnToSharedData;
        public bool _respawnInSameTile;
        public string _respawnBBKey;
        public string _respawnInPlaceBBKey;
        public bool _addSharedBlackboardValueIfExists;
        public bool _assignSkillProgress;
        public string _skillProgressBBKey;
        public List<string> _respawnBlackboardKeys;
        public bool _useExternalRespawn;
        public bool _forceSpawn;
        public bool _addBuffToRespawnedCharacter;
        public BuffData _buff;
        public ActionTargetType _buffSourceType;

        public bool useExternalRespawn
        {
            [Rva(0x1279ec0)] get { return _useExternalRespawn; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1279e60)] get { return SourceType.ALL; }
        }
        [Rva(0x1278c90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character;if(c==null || !c.alive || string.IsNullOrEmpty(_rowKey) || string.IsNullOrEmpty(_colKey))return false;int row,col;if(_respawnInSameTile){row=c.gridPosition.row;col=c.gridPosition.col;}else{var from=_loadPosFromSharedBlackboard?c.sharedData.blackboard:blackboard;if(!from.TryGetInt(_rowKey,out row) || !from.TryGetInt(_colKey,out col))return false;}
            var pos=new GridPosition(row,col);bool inPlace=false;if(!Map.instance.TryGetTile(pos,out var tile) || !c.CheckRespawnSelfBuildable(tile,c.direction,false,_buildCheckParam,_ignoreAdvancedBuildableMask)){if(!_canRespawnInPlace || !_forceRespawnInPlace && pos!=c.gridPosition)return false;tile=c.rootTile;inPlace=true;}
            var direction=c.direction;if(_loadDirectionFromBB)direction=(SharedConsts.Direction)blackboard.GetIntOrDefault("direction",1,true);
            if(_recordRespawnToSharedData){if(inPlace && !string.IsNullOrEmpty(_respawnInPlaceBBKey))c.sharedData.blackboard.Assign(_respawnInPlaceBBKey,_addSharedBlackboardValueIfExists?(float)(c.sharedData.blackboard.GetIntOrDefault(_respawnInPlaceBBKey,1,true)+1):1f);
                if(!string.IsNullOrEmpty(_respawnBBKey))c.sharedData.blackboard.Assign(_respawnBBKey,_addSharedBlackboardValueIfExists?(float)(c.sharedData.blackboard.GetIntOrDefault(_respawnBBKey,1,true)+1):1f);
                if(_assignSkillProgress && !string.IsNullOrEmpty(_skillProgressBBKey) && c.skill!=null)c.sharedData.blackboard.Assign(_skillProgressBBKey,(FP)1-c.skill.remainingProgress);}
            c.sharedData.originPos=c.rootTile.gridPosition;var card=BattleController.instance.GetDeck(c.playerSide).FindCard(c.cardUid);
            if(!_DealWithRespawn(c,tile,direction,out var rebuilt)){var bb=card.data.shared.blackboard;for(int i=0,n=CollectionExtensions.SafeCount(_respawnBlackboardKeys);i<n;i++)bb.RemoveKey(_respawnBlackboardKeys[i]);return false;}_TryAddBuffToRespawnedCharacter(rebuilt,blackboard,ref snapshot);return true; }
        [Rva(0x1279690)] public bool _DealWithRespawn(Character character, Tile respawnTile, SharedConsts.Direction direction, out Character rebuiltCharacter) { rebuiltCharacter=null;if(!_useExternalRespawn)return character.MoveLikeRespawnSelf(respawnTile,direction,out rebuiltCharacter,false,character.playerSide,true,false);FP hp=character.hpRatio,sp=character.spRatio;if(!character.MoveLikeRespawnExternal(respawnTile,direction,out rebuiltCharacter,false,PlayerSide.DEFAULT,true,_forceSpawn) || rebuiltCharacter==null)return false;
            var c=rebuiltCharacter;var m=Modifier.NewHp((hp-c.hpRatio)*c.maxHp,c,c);m.ignoreForSp=false;m.SetSharedFlag((Modifier.SharedFlagIndex)7);c.ApplyModifier(ref m,false);var s=Modifier.NewSp((sp-c.spRatio)*(FP)c.maxSp,c,c);s.SetSharedFlag((Modifier.SharedFlagIndex)7);c.ApplyModifier(ref s,false);return true; }
        [Rva(0x1279ad0)] public void _TryAddBuffToRespawnedCharacter(Character character, Blackboard blackboard, ref Context.Snapshot snapshot) { if(!_addBuffToRespawnedCharacter || character==null || _buff==null)return;var source=GetActionTarget(ref snapshot,_buffSourceType);character.AddBuff(_buff,source,snapshot.buff==null?snapshot.ability:snapshot.buff.ability,new Blackboard(blackboard),null,null,null); }
        [Rva(0x12795f0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x12795f0); }
        [Rva(0x1279c60)] public RespawnCharacter() { throw new NoImpl(0x1279c60); }
    }
}
