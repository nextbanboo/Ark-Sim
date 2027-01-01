using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Headb2S3HighlandAOE : Headb2AttackHighlandAOEBase
{
    public float _intervalTime;
    public float _firstIntervalTime;
    public TargetSelector _aoeSelector;
    public List<string> _groundSplashEffects;
    public Torappu.Battle.Abilities.MultiMeleeAttackWithSplashDmg m_headb2S3Ability;
    public Coroutine m_propagationCoroutine;
    public bool m_isRunning;
    public static List<Tile> s_sharedTiles;

    [Rva(0x62ba30)] public override void Init(AbilityStandard ability) { throw new NoImpl(0x62ba30); }
    [Rva(0x62c290)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);_aoeSelector?.Reset(owner,ability,null);_aoeSelector?.SetData(blackboard);m_propagationCoroutine=null;m_isRunning=false; }
    [Rva(0x62bbc0)] public override void OnEvent(AbilityStandard.Event ev) { if((int)ev!=4||m_headb2S3Ability==null)return;float radius=ability.blackboard.GetFloatOrDefault(_rangeRadiusKey,_splashRadius,true);int n=m_headb2S3Ability.spellCnt;s_sharedTiles.Clear();var front=owner.mapPosition+SharedConsts.FOUR_WAYS[(int)owner.direction];var tile=Map.instance.GetTile(Map.instance.WorldToGridPosition(Map.instance.MapToWorldPosition(front)));using(var hits=LitePhysicsUtil.FindOverlappedTilesInCircle_DISPOSE(radius,front,null))s_sharedTiles.AddRange(hits);_DoDefaultAOE(front);_StopCoroutine();m_isRunning=true;m_propagationCoroutine=StartCoroutine(_PropagateEffect(s_sharedTiles,n+1));if(_TryGetSplashEffectKey(n,out var key)&&tile!=null)BattleController.instance.CreateEffect(key,tile.effectHolder,owner,true,1f); }
    [Rva(0x62c3f0)] public void StopHeadb2HighlandAOE() { _StopCoroutine(); }
    [Rva(0x62c700)] public void _DoDefaultAOE(Vector2 AOECenterMapPos) { if(owner==null||!owner.alive||m_headb2S3Ability==null||_aoeSelector==null)return;foreach(var t in _aoeSelector.FindTargets_DISPOSE(AOECenterMapPos))if(t!=null&&!_CheckTargetAlreadyInCastTargetList(t))m_headb2S3Ability.castTargets.Add(t); }
    [Rva(0x62c470)] public bool _CheckTargetAlreadyInCastTargetList(Entity target) { if(m_headb2S3Ability!=null)foreach(var ptr in m_headb2S3Ability.castTargets)if(ptr!=(ObjectPtr<Entity>)(Entity)null&&ptr.isValid&&ptr.obj==target)return true;return false; }
    [Rva(0x62cc00)] public bool _TryGetSplashEffectKey(int index, out string effectKey) { if(_groundSplashEffects!=null&&_groundSplashEffects.Count!=0&&index<_groundSplashEffects.Count){effectKey=_groundSplashEffects[index];return true;}effectKey=null;return false; }
    [Rva(0x62cb50)] public void _StopCoroutine() { m_isRunning=false;if(m_propagationCoroutine!=null){StopCoroutine(m_propagationCoroutine);m_propagationCoroutine=null;} }
    [Rva(0x62ca40)] public IEnumerator _PropagateEffect(List<Tile> initialTiles, int times) { return new __PropagateEffect_d__16(0){__4__this=this,initialTiles=initialTiles,times=times}; }
    [Rva(0x62cde0)] public Headb2S3HighlandAOE() { throw new NoImpl(0x62cde0); }
    static Headb2S3HighlandAOE() { } // .cctor 0x62cd40: static data is imported from original memory

    public sealed partial class __PropagateEffect_d__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Headb2S3HighlandAOE __4__this;
        public List<Tile> initialTiles;
        public int times;
        public HashSet<Tile> _currentTiles_5__2;
        public HashSet<Tile> _currentTriggered_5__3;
        public int _round_5__4;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __PropagateEffect_d__16(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x633f10)] public bool MoveNext() { var h=__4__this;switch(__1__state){case 0:__1__state=-1;__2__current=AsyncUtil.WaitForFixedSeconds(h._firstIntervalTime);__1__state=1;return true;case 1:__1__state=-1;_currentTiles_5__2=new HashSet<Tile>(initialTiles);_currentTriggered_5__3=new HashSet<Tile>();_round_5__4=0;break;case 2:__1__state=-1;if(!h.m_isRunning)return false;var next=new HashSet<Tile>();foreach(var t in _currentTiles_5__2){if(t==null||(int)t.heightType!=1)continue;foreach(var n in h._GetNeighborTiles(t))if(t!=null&&(int)t.heightType==1&&n!=null&&!_currentTriggered_5__3.Contains(n))next.Add(n);}if(next.Count==0)goto Finished;_currentTiles_5__2=next;_round_5__4++;break;default:return false;}if(_round_5__4>=times)goto Finished;if(!h.m_isRunning)return false;foreach(var t in _currentTiles_5__2){if(t==null||(int)t.heightType!=1||!_currentTriggered_5__3.Add(t))continue;if(h.owner!=null&&h.owner.alive)BattleController.instance.CreateEffect(h._tileEffectKey,t.effectHolder,null,true,1f);h._TriggerAOEFromTile(t,h.owner,h.m_headb2S3Ability.blackboard);}__2__current=AsyncUtil.WaitForFixedSeconds(h._intervalTime);__1__state=2;return true;Finished:h.m_isRunning=false;h.m_propagationCoroutine=null;return false; }
        [Rva(0x6346c0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __PropagateEffect_d__16() { } // Placeholder: for subclasses and for loading snapshots
    }
}
