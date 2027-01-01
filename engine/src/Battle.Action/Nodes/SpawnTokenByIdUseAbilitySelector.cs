using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnTokenByIdUseAbilitySelector : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _tokenId;
        public bool _useHostAsSpawnTokenHost;
        public bool _useSourceAbility;
        public bool _force;
        public bool _spawnOnOverlapBuildableTrap;
        public string _abilityName;
        public bool _exceptSourceRootTile;
        public bool _checkTokenMaxDeployCnt;
        public bool _addBuff;
        public BuffData _buffToToken;
        public bool _dontUpdateCardRespawnState;
        public bool _returnIfCreateToken;

        public override SourceType allowedSource
        {
            [Rva(0x128da70)] get { return SourceType.ALL; }
        }
        [Rva(0x128d150)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_sourceType) as Character;if(c==null)return false;var host=_useHostAsSpawnTokenHost?c.FetchHost() as Character:c;if(host==null)return false;var card=BattleController.instance.GetDeck(host.playerSide).FindCard(host.tokenOrHostUid);if(card==null || !string.Equals(card.key,_tokenId))return false;if(_checkTokenMaxDeployCnt && card.isMaxDeployed)return !_returnIfCreateToken;
            var name=blackboard.GetStringOrDefault("ability_name",_abilityName,false);if(string.IsNullOrEmpty(name))return false;bool made=false;var owner=_useSourceAbility?c:host;if(!owner.TryFindFirstAttachedAbility(name,out var a,false))return !_returnIfCreateToken || made;if(a==null)return false;var s=a.selector as TileSelector;if(s==null)return false;var tiles=s.FindTiles(owner.mapPosition);
            for(int i=0;i<CollectionExtensions.SafeCount(tiles);i++){if(_exceptSourceRootTile && c.rootTile!=null && tiles[i]==c.rootTile)continue;if(!_force && tiles[i].GetCharacter()!=null && !(_spawnOnOverlapBuildableTrap && _IsOverlapBuildableTrap(tiles[i].GetCharacter())))continue;
                BattleController.instance.SpawnTokenBySkillFreely(_tokenId,host,SharedConsts.Direction.LEFT,tiles[i],out var token,host.playerSide,false,false,false,_dontUpdateCardRespawnState);if(token==null)continue;made=true;if(_addBuff)token.AddBuff(_buffToToken,null,null,blackboard,null,null,null);if(_checkTokenMaxDeployCnt && card.isMaxDeployed)return true;}return !_returnIfCreateToken || made; }
        [Rva(0x128d7e0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x128d7e0); }
        [Rva(0x128d880)] public bool _IsOverlapBuildableTrap(Character character) { var trap=character as Trap;return trap!=null && trap.CheckHasFilterTag("is_overlap_buildable_trap"); }
        [Rva(0x128d9e0)] public SpawnTokenByIdUseAbilitySelector() { throw new NoImpl(0x128d9e0); }
    }
}
