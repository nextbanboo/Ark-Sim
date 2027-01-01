using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Context
{
    public const int INITIAL_STACK_CAPACITY = 100;
    public ContextPtrStack<Entity> m_source;
    public ContextPtrStack<Entity> m_target;
    public ContextPtrStack<Buff> m_buff;
    public ContextValueStack<Ability> m_ability;
    public ContextValueStack<Modifier> m_modifier;
    public ContextPtrStack<Projectile> m_projectile;
    public ContextPtrStack<Tile> m_tile;
    public ContextValueStack<BattleFormula.AttackInfo> m_atkInfo;
    public ContextValueStack<Entity> m_mainTarget;
    public ContextPtrStack<Buff> m_mainBuff;

    public ContextPtrStack<Entity> source
    {
        [Rva(0x52e660)] get { return m_source; }
    }
    public ContextPtrStack<Entity> target
    {
        [Rva(0x523c50)] get { return m_target; }
    }
    public ContextPtrStack<Buff> buff
    {
        [Rva(0x523c40)] get { return m_buff; }
    }
    public ContextValueStack<Ability> ability
    {
        [Rva(0x5222c0)] get { return m_ability; }
    }
    public ContextValueStack<Modifier> modifier
    {
        [Rva(0x522390)] get { return m_modifier; }
    }
    public ContextPtrStack<Projectile> projectile
    {
        [Rva(0x52cd20)] get { return m_projectile; }
    }
    public ContextPtrStack<Tile> tile
    {
        [Rva(0x5307e0)] get { return m_tile; }
    }
    public ContextValueStack<BattleFormula.AttackInfo> atkInfo
    {
        [Rva(0x5307d0)] get { return m_atkInfo; }
    }
    public ContextValueStack<Entity> mainTarget
    {
        [Rva(0x693a20)] get { return m_mainTarget; }
    }
    public ContextPtrStack<Buff> mainBuff
    {
        [Rva(0x685f20)] get { return m_mainBuff; }
    }
    [Rva(0x709130)] public Snapshot TakeSnapshot() { Snapshot snap = default;
        snap.source = m_source.value; snap.target = m_target.value; snap.buff = m_buff.value; snap.ability = m_ability.value;
        snap.modifier = m_modifier.value; snap.projectile = m_projectile.value; snap.tile = m_tile.value;
        snap.atkInfo = m_atkInfo.value; snap.mainTarget = m_mainTarget.value; snap.mainBuff = m_mainBuff.value;
        return snap; }
    [Rva(0x708f80)] public ChangeGuard BeginChangeGard() { _DuplicateAll(); return new ChangeGuard { m_context = this }; }
    [Rva(0x708fc0)] public void Clear() { throw new NoImpl(0x708fc0); }
    [Rva(0x709420)] public Snapshot _DuplicateAll() { Snapshot snap = default;
        snap.source = m_source._Dup(); snap.target = m_target._Dup(); snap.buff = m_buff._Dup(); snap.ability = m_ability._Dup();
        snap.modifier = m_modifier._Dup(); snap.projectile = m_projectile._Dup(); snap.tile = m_tile._Dup();
        snap.mainTarget = m_mainTarget._Dup(); snap.atkInfo = m_atkInfo._Dup(); snap.mainBuff = m_mainBuff._Dup();
        return snap; }
    /// <summary>Running a buff action: BeginChangeGard, replacing buff/source/target/tile, and TakeSnapshot merged into one step. Each stack is pushed once and ends up in the same state. Also released with ChangeGuard.Dispose</summary>
    internal void _Enter(Buff buff, Entity source, Entity target, bool setTarget, Tile tile, bool setTile, out Snapshot snap)
    {
        snap.source = m_source._Put(source); snap.target = setTarget ? m_target._Put(target) : m_target._Dup(); snap.buff = m_buff._Put(buff);
        snap.ability = m_ability._Dup(); snap.modifier = m_modifier._Dup(); snap.projectile = m_projectile._Dup(); snap.tile = setTile ? m_tile._Put(tile) : m_tile._Dup();
        snap.mainTarget = m_mainTarget._Dup(); snap.atkInfo = m_atkInfo._Dup(); snap.mainBuff = m_mainBuff._Dup();
    }
    [Rva(0x709b00)] public void _PopAll() { throw new NoImpl(0x709b00); }
    [Rva(0x709c80)] public Context() { throw new NoImpl(0x709c80); }

    public partial struct Snapshot
    {
        public Entity source;
        public Entity target;
        public Buff buff;
        public Ability ability;
        public Modifier modifier;
        public Projectile projectile;
        public Tile tile;
        public Entity mainTarget;
        public BattleFormula.AttackInfo atkInfo;
        public Buff mainBuff;

    }

    public partial class ContextPtrStack<T> : Stack<ObjectPtr<T>> where T : class, IPtrObject
    {
        public T value
        {
            get { return Peek(); }
        }
        public ContextPtrStack() { throw new NoImpl(0x0); }
        public void Push(T obj) { base.Push(new ObjectPtr<T>(obj)); }
        public T Pop() { return Count < 1 ? null : base.Pop().Lock(); }
        public T Peek() { return Count < 1 ? null : base.Peek().Lock(); }
        // The next three avoid redundant validity checks: push a copy of the top, replace the top, drop the top
        public T _Dup() { ObjectPtr<T> p = default; if (Count > 0) { p = base.Peek(); if (!p.isValid) p = default; } base.Push(p); return p.obj; }
        public T _Put(T v) { var p = new ObjectPtr<T>(v); base.Push(p); return p.obj != null && p.isValid ? p.obj : null; }
        public void _Swap(T v) { if (Count > 0) base.Pop(); Push(v); }
        public void _Drop() { if (Count > 0) base.Pop(); }
    }

    public partial class ContextValueStack<T> : Stack<T>
    {
        public T value
        {
            get { return Peek(); }
        }
        public ContextValueStack() { throw new NoImpl(0x0); }
        public T Pop() { return Count < 1 ? default : base.Pop(); }
        public T Peek() { return Count < 1 ? default : base.Peek(); }
        public T _Dup() { var v = Peek(); Push(v); return v; }
        public void _Drop() { if (Count > 0) base.Pop(); }
    }

    public partial struct ChangeGuard
    {
        public Context m_context;

        public Context context
        {
            [Rva(0x706310)] get { throw new NoImpl(0x706310); }
        }
        public Entity source
        {
            [Rva(0x7064f0)] get { throw new NoImpl(0x7064f0); }
            [Rva(0x706a80)] set { if (m_context != null && m_context.m_source != null) { m_context.m_source._Swap(value); } }
        }
        public Entity target
        {
            [Rva(0x706540)] get { throw new NoImpl(0x706540); }
            [Rva(0x706b10)] set { if (m_context != null && m_context.m_target != null) { m_context.m_target._Swap(value); } }
        }
        public Buff buff
        {
            [Rva(0x7062c0)] get { throw new NoImpl(0x7062c0); }
            [Rva(0x706720)] set { if (m_context != null && m_context.m_buff != null) { m_context.m_buff._Swap(value); } }
        }
        public Ability ability
        {
            [Rva(0x7061f0)] get { throw new NoImpl(0x7061f0); }
            [Rva(0x7065e0)] set { if (m_context != null && m_context.m_ability != null) { m_context.m_ability.Pop(); m_context.m_ability.Push(value); } }
        }
        public Modifier modifier
        {
            [Rva(0x7063c0)] get { throw new NoImpl(0x7063c0); }
            [Rva(0x7068d0)] set
            {
                if (m_context != null && m_context.m_modifier != null)
                {
                    m_context.m_modifier.Pop();
                    if (m_context != null && m_context.m_modifier != null)
                        m_context.m_modifier.Push(value);
                }
            }
        }
        public Projectile projectile
        {
            [Rva(0x7064a0)] get { throw new NoImpl(0x7064a0); }
            [Rva(0x7069f0)] set { if (m_context != null && m_context.m_projectile != null) { m_context.m_projectile._Swap(value); } }
        }
        public Tile tile
        {
            [Rva(0x706590)] get { throw new NoImpl(0x706590); }
            [Rva(0x706ba0)] set { if (m_context != null && m_context.m_tile != null) { m_context.m_tile._Swap(value); } }
        }
        public BattleFormula.AttackInfo atkInfo
        {
            [Rva(0x706240)] get { throw new NoImpl(0x706240); }
            [Rva(0x706670)] set
            {
                if (m_context != null && m_context.m_atkInfo != null)
                {
                    m_context.m_atkInfo.Pop();
                    if (m_context != null && m_context.m_atkInfo != null)
                        m_context.m_atkInfo.Push(value);
                }
            }
        }
        public Entity mainTarget
        {
            [Rva(0x706370)] get { throw new NoImpl(0x706370); }
            [Rva(0x706840)] set { if (m_context != null && m_context.m_mainTarget != null) { m_context.m_mainTarget.Pop(); m_context.m_mainTarget.Push(value); } }
        }
        public Buff mainBuff
        {
            [Rva(0x706320)] get { throw new NoImpl(0x706320); }
            [Rva(0x7067b0)] set { throw new NoImpl(0x7067b0); }
        }
        [Rva(0x7061c0)] public ChangeGuard(Context context) : this() { throw new NoImpl(0x7061c0); }
        [Rva(0x706030)] public void Dispose() { if (m_context == null) return; m_context.m_source._Drop(); m_context.m_target._Drop(); m_context.m_buff._Drop(); m_context.m_ability._Drop(); m_context.m_modifier._Drop(); m_context.m_projectile._Drop(); m_context.m_tile._Drop(); m_context.m_mainTarget._Drop(); m_context.m_atkInfo._Drop(); m_context.m_mainBuff._Drop(); }
    }
}
