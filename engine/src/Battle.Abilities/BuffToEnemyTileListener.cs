using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BuffToEnemyTileListener : AttachListenerToTileAbility.AttachableTileListener, IBuffSource
{
    public TargetValidator _targetValidator;
    public BuffData[] _buffsWhenCasted;
    public BuffData[] _buffsWhenEnemyEnter;
    public BuffData[] _buffsWhenEnemyLeave;
    public bool _clearBuffWhenAbilityDetached;
    public bool _clearBuffWhenTileListenerRemoved;
    public bool _clearEnterBuffWhenEnemyLeave;
    public bool _pruneInvalidBuffsBeforeApply;
    public const string CASTED_TIMES = "casted_times";
    public Blackboard m_blackboard;
    public List<AttachedBuff> m_buffs;

    [Rva(0x1097480)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1097480); }
    [Rva(0x10972e0)] public override void DoSetData(Ability.Options options) { if(_targetValidator!=null)_targetValidator.SetData(owner,options.blackboard,false);if(_clearBuffWhenTileListenerRemoved || _clearEnterBuffWhenEnemyLeave)BattleController.instance.eventPool.On((BattleEvent)60,_OnTileListenerRemoved); }
    [Rva(0x10977f0)] public override void OnDetached() { if(_clearBuffWhenAbilityDetached)_RemoveAttachedBuffs(false);else if(_clearEnterBuffWhenEnemyLeave)_RemoveAttachedBuffs(true);if(_clearBuffWhenTileListenerRemoved||_clearEnterBuffWhenEnemyLeave)BattleController.instance.eventPool.Remove((BattleEvent)60,_OnTileListenerRemoved);m_buffs.Clear(); }
    [Rva(0x1097590)] public override void OnCasted(Tile tile, int times) { foreach(var p in tile.GetEnemies())_BuffToEnemy(_buffsWhenCasted,p.Lock(),false); }
    [Rva(0x1097b80)] public override void OnRefresh(Tile tile) { foreach(var p in tile.GetEnemies())_BuffToEnemyOnEnter(p.Lock()); }
    [Rva(0x1097960)] public override void OnEntityEnter(Entity entity) { _BuffToEnemyOnEnter(entity as Enemy); }
    [Rva(0x1097a70)] public override void OnEntityLeave(Entity entity) { var e=entity as Enemy;if(_clearEnterBuffWhenEnemyLeave)_TryClearEnterBuffs(e);_BuffToEnemy(_buffsWhenEnemyLeave,e,false); }
    [Rva(0x1097df0)] public void _BuffToEnemyOnEnter(Enemy enemy) { if(_clearEnterBuffWhenEnemyLeave && enemy!=null){for(int i=m_buffs.Count-1;i>=0;i--){var b=m_buffs[i];if(!b.buff.isValid){m_buffs.RemoveAt(i);continue;}if(b.fromEnter && b.buff.Lock().owner==enemy)return;}}_BuffToEnemy(_buffsWhenEnemyEnter,enemy,true); }
    [Rva(0x1098060)] public void _BuffToEnemy(BuffData[] buffs, Enemy enemy, bool fromEnter) { if(enemy==null||buffs==null||buffs.Length==0||!owner.alive)return;if(_targetValidator!=null && !_targetValidator.Validate(enemy))return;int n=ability.GetTileCastedTimes(enemy.rootTile);if(n<1)return;m_blackboard.Assign("casted_times",n);if(_pruneInvalidBuffsBeforeApply)for(int i=m_buffs.Count-1;i>=0;i--)if(!m_buffs[i].buff.isValid)m_buffs.RemoveAt(i);foreach(var d in buffs){var b=enemy.AddBuff(d,owner,ability,ability.blackboard,m_blackboard,null,null);if(b!=null)m_buffs.Add(new AttachedBuff{buff=b,fromEnter=fromEnter});} }
    [Rva(0x10984c0)] public bool _CheckEnterBuffAlive(Enemy enemy) { throw new NoImpl(0x10984c0); }
    [Rva(0x1098b80)] public void _TryClearEnterBuffs(Enemy enemy) { throw new NoImpl(0x1098b80); }
    [Rva(0x10989a0)] public void _RemoveAttachedBuffs(bool onlyFromEnter) { foreach (var p in m_buffs) if ((!onlyFromEnter || p.fromEnter) && p.buff.isValid) p.buff.Lock().MarkFinish(true); }
    [Rva(0x1098680)] public void _OnTileListenerRemoved(object arg) { var tile=arg as Tile;if(tile==null || tile.ContainsListener(this))return;bool all=_clearBuffWhenTileListenerRemoved;for(int i=m_buffs.Count-1;i>=0;i--){var a=m_buffs[i];if(!a.buff.isValid){m_buffs.RemoveAt(i);continue;}if(!all && !a.fromEnter)continue;var b=a.buff.Lock();var e=b.owner;if(e!=null && e.rootTile!=null && e.rootTile.Equals(tile)){b.MarkFinish(true);m_buffs.RemoveAt(i);}} }
    [Rva(0x1098e10)] public BuffToEnemyTileListener() { throw new NoImpl(0x1098e10); }

    public partial struct AttachedBuff
    {
        public ObjectPtr<Buff> buff;
        public bool fromEnter;

    }
}
