using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnTokenOnTargetTile : ActionNode, IEffectSource, IBuffSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _ignoreSourceType;
        public bool _ignoreTargetType;
        public bool _spawnTokenFromCards;
        public bool _readDataFromBlackboard;
        public bool _refreshTokenCardCooldown;
        public bool _useTokenKeyDirectly;
        public bool _forceSpawn;
        public string _spawnTokenKey;
        public bool _respawnSameToken;
        public bool _returnIfSpawnFailed;
        public AdvancedCharacterInst _tokenToSpawn;
        public bool _specifierSideType;
        public bool _specifierRelativeSideType;
        public SideType _spawnedTokenSideType;
        public bool _specifierPlayerSideType;
        public PlayerSide _playerSide;
        public bool _checkBuildableType;
        public bool _doRuneProcess;
        public string _tileEffect;
        public bool _createEffectOnTokenTile;
        public bool _tileFromBlackboard;
        public bool _tileFromBlackboardFixed;
        public bool _tileFromSnapshot;
        public bool _loadTileFromCharacterSharedData;
        public string _locatedColBBKey;
        public string _locatedRowBBKey;
        public bool _ignoreAdvancedBuildableMask;
        public List<BuffData> _buffs;
        public bool _useDirectionFromSharedData;

        public bool spawnTokenFromCards
        {
            [Rva(0x1292150)] get { return _spawnTokenFromCards; }
        }
        public bool notSpawnTokenFromCards
        {
            [Rva(0x12920f0)] get { return _spawnTokenFromCards == false; }
        }
        public bool hasTileEffect
        {
            [Rva(0x1292090)] get { throw new NoImpl(0x1292090); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1292030)] get { return SourceType.ALL; }
        }
        [Rva(0x1291110)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var source=GetActionTarget(ref snapshot,_sourceType);if(source==null && !_ignoreSourceType)return false;var x=GetActionTarget(ref snapshot,_targetType);if(x==null && !_ignoreTargetType)return false;if(!_spawnTokenFromCards && !_tokenToSpawn.isValid && !_readDataFromBlackboard)return false;var tile=_tileFromSnapshot?snapshot.tile:x.rootTile;
            if(_loadTileFromCharacterSharedData){var c=x as Character;if(c==null || string.IsNullOrEmpty(_locatedColBBKey) || string.IsNullOrEmpty(_locatedRowBBKey))return false;var bb=c.sharedData.blackboard;int col=bb.GetInt(_locatedColBBKey),row=bb.GetInt(_locatedRowBBKey);if(!Map.instance.TryGetTile(new GridPosition(row,col),out tile))return false;}
            if(_tileFromBlackboardFixed && (!blackboard.TryGetInt("col",out int col2) || !blackboard.TryGetInt("row",out int row2) || !Map.instance.CheckTileValid(row2,col2,MapLayer.DEFAULT) || !Map.instance.TryGetTile(new GridPosition(row2,col2),out tile)))return false;
            if(_tileFromBlackboard && !_tileFromBlackboardFixed){int col=blackboard.GetInt("col"),row=blackboard.GetInt("row");tile=Map.instance[tile.row+row,tile.col+col];}if(tile==null || _useDirectionFromSharedData && !(source is Character))return false;
            var direction=_useDirectionFromSharedData?(SharedConsts.Direction)((Character)source).sharedData.blackboard.GetIntOrDefault("direction",3,true):SharedConsts.Direction.LEFT;Character token=null;
            if(!_spawnTokenFromCards){var side=_specifierSideType?_SpecifySide(source!=null?source.side:SideType.ALLY):source.side;var pSide=_specifierSideType?_playerSide:source.playerSide;var inst=_readDataFromBlackboard?BattleUtil.CreateAdvCharInstFromBlackboard(blackboard,true):_tokenToSpawn;if(inst!=null || !_readDataFromBlackboard)token=BattleController.instance.CreateRuntimeInstance(inst,direction,tile,true,side,pSide,_checkBuildableType,false,_doRuneProcess);}
            else if(!_useTokenKeyDirectly){var c=source as Character;if(c==null)return false;var key=c.data.isToken?c.id:c.data.tokenOrHostKey;if(_respawnSameToken){var old=tile.GetCharacter();if(old!=null && string.Equals(old.data.id,key))tile.ClearCharacterIfExists();}
                bool ok=BattleController.instance.SpawnTokenBySkillFreely(key,c,_useDirectionFromSharedData?direction:c.direction,tile,out token,source.playerSide,_refreshTokenCardCooldown,_ignoreAdvancedBuildableMask,_forceSpawn,false);if(_returnIfSpawnFailed && !ok)return false;}
            else{var key=blackboard.GetStringOrDefault("token_key",_spawnTokenKey,false);var deck=BattleController.instance.GetDeck(PlayerSide.DEFAULT);foreach(var card in deck.cards)if(string.Equals(card.data.id,key)){if(!deck.SpawnCharacterOrToken(card,direction,tile,false,false,true,out token,_ignoreAdvancedBuildableMask,_forceSpawn,true,false,false))return false;if(_refreshTokenCardCooldown)card.ResetRespawnTime(false);}}
            if(!string.IsNullOrEmpty(_tileEffect))BattleController.instance.CreateEffect(_tileEffect,_createEffectOnTokenTile?tile:x.rootTile,source,1f);if(!CollectionExtensions.IsNullOrEmpty(_buffs) && token!=null)token.AddBuffs(_buffs,source,snapshot.ability,new Blackboard(blackboard),null,null);return true; }
        [Rva(0x1291eb0)] public SideType _SpecifySide(SideType sourceType) { throw new NoImpl(0x1291eb0); }
        [Rva(0x1291e10)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1291e10); }
        [Rva(0x1291c90)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1291c90); }
        [Rva(0x1291f30)] public SpawnTokenOnTargetTile() { throw new NoImpl(0x1291f30); }
    }
}
