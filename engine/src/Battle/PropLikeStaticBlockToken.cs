using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class PropLikeStaticBlockToken : Token
{
    public static FP DIST_MAX;
    public bool m_checkedBlock;
    public int m_blockCnt;
    public FilterUtil.FilterFuncWithVolumne m_cachedCheckBlockable;

    public override int blockCnt
    {
        [Rva(0xb2aef0)] get { return m_checkedBlock?m_blockManager.m_blockedEnemyMgr.m_totalVolume:m_blockCnt; }
    }
    [Rva(0xb2a290)] public override void OnInit(float initHeight) { base.OnInit(initHeight);RegisterHitRangeProvider(new Phatm2TokenHitRangeProvider(this));m_checkedBlock=false;m_blockCnt=0; }
    [Rva(0xb2a4d0)] public override void OnReset() { base.OnReset();m_hitRangeManager.Unregister("PHATM2_TOKEN_HIT_RANGE_CHECKER_PROVIDER"); }
    [Rva(0xb29fe0)] public override bool DoApplyModifier(ref Modifier modifier, bool force) { if((int)modifier.targetType==0){var e=modifier.source as Enemy;if(e!=null&&blockedEnemies.Contains(e)){if(modifier.finalDelta<(FP)0){hp=hp-(FP)1;modifier.realDelta=(FP)(-1);}return true;}}else if((int)modifier.targetType==5)return base.DoApplyModifier(ref modifier,force);return false; }
    [Rva(0xb2a910)] public override void _SearchBlockee(bool force) { throw new NoImpl(0xb2a910); }
    [Rva(0xb29c80)] public override Vector2 BlockeeOffsetPosSet(Vector2 offset, Enemy enemy) { throw new NoImpl(0xb29c80); }
    [Rva(0xb2a570)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(alive&&blockedEnemies.Count==0&&alive){m_isSuicide=true;SetHpInternal((FP)0,true,true,true);} }
    [Rva(0xb2a730)] public bool _CheckBlockable(Entity entity, Entity source, out FP weight, out int volume) { weight=(FP)0;volume=0;var e=entity as Enemy;return e!=null&&e.CheckBlockable(this); }
    [Rva(0xb2ae70)] public PropLikeStaticBlockToken() { throw new NoImpl(0xb2ae70); }
    static PropLikeStaticBlockToken() { } // .cctor 0xb2ae00: static data is imported from original memory

    public partial class Phatm2TokenHitRangeProvider : IHitRangeProvider
    {
        public const string PHATM2_TOKEN_HIT_RANGE_CHECKER_PROVIDER = "PHATM2_TOKEN_HIT_RANGE_CHECKER_PROVIDER";
        public RangeData m_data;
        public ObjectPtr<PropLikeStaticBlockToken> m_owner;

        public string providerId
        {
            [Rva(0xb29470)] get { return "PHATM2_TOKEN_HIT_RANGE_CHECKER_PROVIDER"; }
        }
        [Rva(0xb29330)] public Phatm2TokenHitRangeProvider(ObjectPtr<Unit> owner) { m_owner=owner.Lock() as PropLikeStaticBlockToken; }
        [Rva(0xb290e0)] public bool IsInHitRange(HitRangeOption option) { if(!m_owner.isValid)return true;if(option.sourceEntity.isValid){var e=option.sourceEntity.Lock() as Enemy;if(e!=null)return m_owner.Lock().blockedEnemies.Contains(e);}return false; }
        [Rva(0xb292a0)] public bool IsTargetIn(HitRangeOption option) { return true; }
        protected Phatm2TokenHitRangeProvider() { } // Placeholder: for subclasses and for loading snapshots
    }
}
