using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BObject : VisualObject, IReusableObject, Torappu.ObjectPool.IReusable, IPtrObject, IComparable<BObject>, IComparable, RandomExtensions.IPRDRandomEntity
{
    public static uint s_globalCounter;
    public int m_prdCounter;
    public List<RandomExtensions.IPRDRandomEntity> m_prdSubEntities;

    public uint instanceUid { get; set; }
    public SideType side { get; set; }
    public PlayerSide playerSide { get; set; }
    public bool inited { get; set; }
    public bool borned { get; set; }
    public bool isValid
    {
        [Rva(0x6b69d0)] get { return instanceUid != 0; }
    }
    public bool validAndBorned
    {
        [Rva(0x6b69f0)] get { return borned && instanceUid != 0; }
    }
    public bool isDisappeared { get; set; }
    public virtual int priority
    {
        [Rva(0x6b69e0)] get { return default; }
    }
    [Rva(0x6b5ed0)] public int CompareTo(BObject another) { return another == null ? -1 : instanceUid.CompareTo(another.instanceUid); }
    [Rva(0x6b5f60)] public int CompareTo(object obj) { throw new NoImpl(0x6b5f60); }
    [Rva(0x6b6930)] public BObject() { m_prdSubEntities = new List<RandomExtensions.IPRDRandomEntity>(); }
    [Rva(0x6b5e90)] public virtual void Born() { OnBorn(); borned = true; }
    [Rva(0x6b6550)] public bool SetDisappeared(bool value) { if(instanceUid==0||value==isDisappeared)return false;OnBeforeDisappearChanged(value);isDisappeared=value;OnDisappearChanged(value);return true; }
    [Rva(0x6b63a0)] public void PreInit(SideType sideType, PlayerSide playerSide) { side = sideType; this.playerSide = playerSide; }
    [Rva(0x6b61d0)] public void Init(SideType side, PlayerSide playerSide, Vector2 pos, float height) { this.side = side; this.playerSide = playerSide; SetPositionWithHeight(pos, height); OnInit(height); OnPostInit(); inited = true; }
    [Rva(0x6b65e0)] public void UpdateSideAndLayer(SideType side) { throw new NoImpl(0x6b65e0); }
    [Rva(0x6b6500)] public void Reset() { throw new NoImpl(0x6b6500); }
    [Rva(0x6b6130)] public void DestroyMe() { Torappu.ObjectPool.PoolManager.Recycle(this); }
    [Rva(0x6b6080)] public void DestroyMe(float delay) { if (MathUtil.LE(delay, 0f)) DestroyMe(); else PoolManagerExtensions.RecycleAsyncByBattleCoroutine(this, delay); }
    [Rva(0x6b6260)] public virtual void OnAllocate() { instanceUid = ++s_globalCounter; inited = false; borned = false; isDisappeared = false; ResetPRDEntity(); OnReset(); BattleController.instance.RegisterBObject(this); }
    [Rva(0x6b6340)] public virtual void OnRecycle() { BattleController.instance.UnregisterBObject(this); instanceUid = 0; }
    [Rva(0x527f60)] public virtual void OnTick(FP deltaTime) { }
    [Rva(0x527f60)] public virtual void OnLateTick(FP deltaTime) { }
    [Rva(0x527f60)] public virtual void OnReset() { }
    [Rva(0x527f60)] public virtual void OnInit(float initHeight) { }
    [Rva(0x527f60)] public virtual void OnPostInit() { }
    [Rva(0x527f60)] public virtual void OnBorn() { }
    [Rva(0x527f60)] public virtual void OnBeforeDisappearChanged(bool newValue) { }
    [Rva(0x6b6310)] public virtual void OnDisappearChanged(bool newValue) { GameObjectUtil.SetActiveIfNecessary(gameObject,!newValue); }
    [Rva(0x6b6700)] public override void _AssignLocalPosInternal(Vector3 localPos) { base._AssignLocalPosInternal(localPos); if (!BattleController.instance.physicManager.ContainsProxy(this)) return; Vector2 p = MapUtil.MapToWorldPos(new Vector2(localPos.x,localPos.y)); var box = TPhysic2D.TAABB.CHAR_COMMON_AABB; box.upperBound = p + box.upperBound; box.lowerBound = p + box.lowerBound; BattleController.instance.physicManager.MoveProxy(this,box,Vector2.zero); }
    [Rva(0x6b6180)] public RandomExtensions.PRDEntityHash GetPRDEntityHash(RandomExtensions.PRDRandomCategory category) { throw new NoImpl(0x6b6180); }
    [Rva(0x6b5e30)] public int AllocatePRDEntitySubHash(RandomExtensions.PRDRandomCategory category, RandomExtensions.IPRDRandomEntity child) { throw new NoImpl(0x6b5e30); }
    [Rva(0x6b63b0)] public void ResetPRDEntity() { m_prdCounter = 0; foreach (var e in m_prdSubEntities) { if (e != null) e.ResetPRDEntity(); } m_prdSubEntities.Clear(); }
}
