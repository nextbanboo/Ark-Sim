using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class Range : MonoBehaviour, IDrawableRange
{
    public bool _useBlackboardRangeId;
    public FP m_currentExtend;

    public abstract bool extendable { get; set; }
    public Ability ability
    {
        [Rva(0xa3e410)] get { return null; }
    }
    [Rva(0xa3e050)] public void Reset(Options options, Blackboard blackboard) { throw new NoImpl(0xa3e050); }
    [Rva(0xa3e280)] public virtual void SetBlackboard(Blackboard blackboard) { }
    [Rva(0xa3e2e0)] public void UpdateExtend(FP extend) { UpdateExtend(extend,false); }
    [Rva(0xa3de80)] public ReusableList<Entity> FindTargets_DISPOSE(Vector2 mapPos, TargetOptions options) { return DoFindTargets_DISPOSE(mapPos,options,null); }
    [Rva(0xa3df60)] public ReusableList<Entity> FindTargets_DISPOSE(Vector2 mapPos, TargetOptions options, Func<Entity, bool> validator) { return DoFindTargets_DISPOSE(mapPos,options,validator); }
    public abstract ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 mapPos, TargetOptions options, Func<Entity, bool> validator);
    public abstract List<Tile> FindTiles(Vector2 mapPos, Func<Tile, bool> validator);
    public abstract bool CheckTargetIn(ILocatable target);
    [Rva(0xa3b660)] public virtual bool CheckTargetInOriginRange(ILocatable target) { throw new NoImpl(0xa3b660); }
    public abstract void OnInit(Options options);
    public abstract void UpdateExtend(FP extend, bool force);
    [Rva(0xa3b6f0)] public virtual void UpdateRangeByOptions(Options options) { }
    [Rva(0xa3e380)] public Range() { m_currentExtend = FP.Zero; }

    public partial struct Options
    {
        public string rangeId;
        public FP initialExtend;

        [Rva(0xa3a310)] public bool Equals(Options obj) { throw new NoImpl(0xa3a310); }
    }
}
