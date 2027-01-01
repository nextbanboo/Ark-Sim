using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Headb2AttackHighlandAOE : Headb2AttackHighlandAOEBase
{
    public float _intervalTime;
    public string _recoverSpBuffKey;
    public string _recoverSpPerHighlandKey;
    public static List<Tile> s_sharedTiles;
    public bool m_unlocked;
    public Coroutine m_propagationCoroutine;

    [Rva(0x62aed0)] public override void Init(AbilityStandard ability) { this.ability = ability; }
    [Rva(0x62b590)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_propagationCoroutine=null;m_unlocked=blackboard.TryGetFloat(_atkScaleKey,out _); }
    [Rva(0x62af60)] public override void OnEvent(AbilityStandard.Event ev) { if((int)ev!=4||!m_unlocked)return;_StopCoroutine();if(!BattleUtil.ValidAndAlive(ability.inputTarget.Value))return;float radius=ability.blackboard.GetFloatOrDefault(_rangeRadiusKey,_splashRadius,true);s_sharedTiles.Clear();var front=owner.mapPosition+SharedConsts.FOUR_WAYS[(int)owner.direction];Map.instance.GetTile(Map.instance.WorldToGridPosition(Map.instance.MapToWorldPosition(front)));if(!ability.inputTarget.Value.isValid)return;using(var hits=LitePhysicsUtil.FindOverlappedTilesInCircle_DISPOSE(radius,ability.inputTarget.Value.Lock().mapPosition,null))s_sharedTiles.AddRange(hits);m_propagationCoroutine=StartCoroutine(_PropagateEffect(s_sharedTiles)); }
    [Rva(0x62b670)] public void StopHeadb2HighlandAOE() { if (m_propagationCoroutine == null) return; StopCoroutine(m_propagationCoroutine); m_propagationCoroutine = null; }
    [Rva(0x62b800)] public void _StopCoroutine() { if(m_propagationCoroutine!=null){StopCoroutine(m_propagationCoroutine);m_propagationCoroutine=null;} }
    [Rva(0x62b710)] public IEnumerator _PropagateEffect(List<Tile> initialTiles) { return new __PropagateEffect_d__11(0){__4__this=this,initialTiles=initialTiles}; }
    [Rva(0x62b950)] public Headb2AttackHighlandAOE() { throw new NoImpl(0x62b950); }
    static Headb2AttackHighlandAOE() { } // .cctor 0x62b8b0: static data is imported from original memory

    public sealed partial class __PropagateEffect_d__11 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Headb2AttackHighlandAOE __4__this;
        public List<Tile> initialTiles;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __PropagateEffect_d__11(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x6338e0)] public bool MoveNext() { var h=__4__this;if(__1__state==0){__1__state=-1;__2__current=AsyncUtil.WaitForFixedSeconds(h._intervalTime/h.playbackSpeed);__1__state=1;return true;}if(__1__state!=1)return false;__1__state=-1;if(h.owner==null||!h.owner.alive)return false;int count=0;foreach(var t in initialTiles){if(t==null||(int)t.heightType!=1)continue;if(h.owner!=null&&h.owner.alive)BattleController.instance.CreateEffect(h._tileEffectKey,t.effectHolder,null,true,1f);h._TriggerAOEFromTile(t,h.owner,h.ability.blackboard);count++;}if(h.owner.ContainsBuff(h._recoverSpBuffKey)&&count>0){var mult=h.ability.blackboard.GetFloatOrDefault(h._recoverSpPerHighlandKey,1f,true);var m=Modifier.NewSp((FP)(count*mult),h.owner,h.owner);h.owner.ApplyModifier(ref m,false);}h.m_propagationCoroutine=null;return false; }
        [Rva(0x633ec0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __PropagateEffect_d__11() { } // Placeholder: for subclasses and for loading snapshots
    }
}
