using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BuffToCharacterTileListener : AttachListenerToTileAbility.AttachableTileListener, IBuffSource
{
    public TargetValidator _targetValidator;
    public BuffData[] _buffs;
    public BuffData[] _buffsWhenCasted;
    public string[] _whiteListBuffKeys;
    public bool _clearBuffWhenAbilityDetached;
    public bool _clearBuffWhenTileListenerRemoved;
    public bool _useBlackList;
    public bool _includeAllBuildSlots;
    public const string CASTED_TIMES = "casted_times";
    public Blackboard m_blackboard;
    public List<ObjectPtr<Buff>> m_buffs;

    [Rva(0x1095ec0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1095ec0); }
    [Rva(0x1095d20)] public override void DoSetData(Ability.Options options) { if(_targetValidator!=null)_targetValidator.SetData(owner,options.blackboard,false);if(_clearBuffWhenTileListenerRemoved)BattleController.instance.eventPool.On((BattleEvent)60,_OnTileListenerRemoved); }
    [Rva(0x1096030)] public override void OnDetached() { if (_clearBuffWhenAbilityDetached) _RemoveAttachedBuffs(); if (_clearBuffWhenTileListenerRemoved) BattleController.instance.eventPool.Remove((BattleEvent)60, _OnTileListenerRemoved); m_buffs.Clear(); }
    [Rva(0x1095fa0)] public override void OnCasted(Tile tile, int times) { _BuffToCharactersOnTile(_buffsWhenCasted,tile); }
    [Rva(0x1096190)] public override void OnLocatedCharacterUpdate(Character character) { _BuffToCharacter(_buffs,character); }
    [Rva(0x1096210)] public override void OnRefresh(Tile tile) { _BuffToCharactersOnTile(_buffs,tile); }
    [Rva(0x1096700)] public void _BuffToCharactersOnTile(BuffData[] buffs, Tile tile) { if(_includeAllBuildSlots){using var it=tile.slotEnumerator;while(it.MoveNext())_BuffToCharacter(buffs,it.Current.Lock());}else _BuffToCharacter(buffs,tile.GetCharacter()); }
    [Rva(0x1096b60)] public bool _IsTargetInvalidated(Character character) { throw new NoImpl(0x1096b60); }
    [Rva(0x1096300)] public void _BuffToCharacter(BuffData[] buffs, Character character) { if(buffs==null || buffs.Length==0 || !owner.alive || character==null)return;bool white=false;if(_whiteListBuffKeys!=null)foreach(var str in _whiteListBuffKeys)if(character.ContainsBuff(str)){white=true;break;}if(!white && _targetValidator!=null && !_targetValidator.Validate(character))return;if(_useBlackList && _CheckTargetInBlackList(character))return;int n=ability.GetTileCastedTimes(character.rootTile);if(n<1)return;m_blackboard.Assign("casted_times",n);foreach(var data in buffs)m_buffs.Add(character.AddBuff(data,owner,ability,ability.blackboard,m_blackboard,null,null)); }
    [Rva(0x1096fe0)] public void _RemoveAttachedBuffs() { foreach (var p in m_buffs) if (p.isValid) p.Lock().MarkFinish(true); }
    [Rva(0x1096cf0)] public void _OnTileListenerRemoved(object arg) { var tile=arg as Tile;if(tile==null || tile.ContainsListener(this))return;for(int i=m_buffs.Count-1;i>=0;i--){var p=m_buffs[i];if(!p.isValid){m_buffs.RemoveAt(i);continue;}var o=p.Lock().owner;if(o!=null && o.rootTile!=null && o.rootTile.Equals(tile)){p.Lock().MarkFinish(true);m_buffs.RemoveAt(i);}} }
    [Rva(0x1096970)] public bool _CheckTargetInBlackList(Entity target) { return target is Token t && t.tokenCanBeOverlapDontAddTileBuff; }
    [Rva(0x1097170)] public BuffToCharacterTileListener() { throw new NoImpl(0x1097170); }
}
