using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Act55SideBossManager : GlobalEnvSystem.EnvManager, IAudioSource
{
    public const float FIREBALL_HIT_RADIUS = 0.200000003f;
    public string _blksnkEnemyKey;
    public string _hlystpEnemyKey;
    public string[] _kingdomAnchorTileBlackboardKeys;
    public BuffData _buffWhenPartnerFinished;
    public BuffData _buffToCastSharedSkill;
    public float _sharedSkillInterval;
    public float _sharedSkillFirstInterval;
    public string _sharedSkillIntervalKey;
    public string _sharedSkillFirstIntervalKey;
    public DeckBuff _igniteDeckBuff;
    public float _permanentIgniteRefreshInterval;
    public string[] _batEnemyKeys;
    public BuffData _buffWhileBatsOnField;
    public Ability _fireballAbility;
    public ColRange[] _fireballColRanges;
    public string _fireballColRangesKey;
    public Blackboard m_fireballBlackboard;
    public List<ColRange> m_fireballColRanges;
    public List<Torappu.Battle.Abilities.KingdomZoneAbility> m_kingdomAbilities;
    public Dictionary<string, AnchorGroup> m_kingdomAnchorGroups;
    public List<ObjectPtr<Enemy>> m_bats;
    public HashSet<Deck.Card> m_permanentlyIgnitedCards;
    public ObjectPtr<Enemy> m_blksnk;
    public ObjectPtr<Enemy> m_hlystp;
    public FP m_sharedSkillInterval;
    public FP m_sharedSkillFirstInterval;
    public FP m_sharedSkillLeft;
    public FP m_permanentIgniteTimer;
    public bool m_isHandPermanentlyIgnited;
    public bool m_isFinalPhase;

    public bool isFinalPhase
    {
        [Rva(0x854450)] get { return m_isFinalPhase; }
    }
    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x854220)] get { throw new NoImpl(0x854220); }
    }
    [Rva(0x84f590)] public override void Init(GlobalEnvSystem system) { throw new NoImpl(0x84f590); }
    [Rva(0x84f7f0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x84f7f0); }
    [Rva(0x84f470)] public override void GatherBuffs(List<BuffData> buffs) { throw new NoImpl(0x84f470); }
    [Rva(0x84f3b0)] public void GatherAudio(List<string> results) { throw new NoImpl(0x84f3b0); }
    [Rva(0x84f930)] public Ability PrepareFireballAbility(Entity owner) { throw new NoImpl(0x84f930); }
    [Rva(0x84ffd0)] public bool TryGetFireballExplodeCol(int fromCol, int colStep, out int explodeCol) { throw new NoImpl(0x84ffd0); }
    [Rva(0x850b10)] public void _CollectFireballColRanges() { throw new NoImpl(0x850b10); }
    [Rva(0x852c30)] public static void _ParseColRanges(string source, List<ColRange> results) { throw new NoImpl(0x852c30); }
    [Rva(0x84f160)] public void DoMoveCameraWithCharacterWithdraw(Vector3 offset, float delay, string cameraEffectKey) { throw new NoImpl(0x84f160); }
    [Rva(0x851510)] public IEnumerator _DoMoveCameraWithDelay(Vector3 offset, float delay, int spawnedWavesCntOnTrigger) { throw new NoImpl(0x851510); }
    [Rva(0x851120)] public void _DoMoveCameraInternal(Vector3 offset, bool clearBattleArea) { throw new NoImpl(0x851120); }
    [Rva(0x8518a0)] public static int _GetSpawnedWavesCnt() { throw new NoImpl(0x8518a0); }
    [Rva(0x851ce0)] public static void _KillAllEnemiesForCameraTransition() { throw new NoImpl(0x851ce0); }
    [Rva(0x853450)] public static void _ReleaseAllActionsForCameraTransition() { throw new NoImpl(0x853450); }
    [Rva(0x851fe0)] public static void _OnFinishCameraMoveWithWithdraw() { throw new NoImpl(0x851fe0); }
    [Rva(0x851be0)] public bool _IsBlksnk(Enemy enemy) { throw new NoImpl(0x851be0); }
    [Rva(0x851c60)] public bool _IsHlystp(Enemy enemy) { throw new NoImpl(0x851c60); }
    [Rva(0x850870)] public static bool _CheckEnemyKeyMatch(Enemy enemy, string key) { throw new NoImpl(0x850870); }
    [Rva(0x84ff00)] public bool TryGetBlksnk(out Enemy blksnk) { throw new NoImpl(0x84ff00); }
    [Rva(0x850100)] public bool TryGetHlystp(out Enemy hlystp) { throw new NoImpl(0x850100); }
    [Rva(0x8501d0)] public bool TryGetPartner(Entity boss, out Enemy partner) { throw new NoImpl(0x8501d0); }
    [Rva(0x84fa90)] public void RegisterKingdomZoneAbility(Torappu.Battle.Abilities.KingdomZoneAbility ability) { throw new NoImpl(0x84fa90); }
    [Rva(0x8506b0)] public void UnregisterKingdomZoneAbility(Torappu.Battle.Abilities.KingdomZoneAbility ability) { throw new NoImpl(0x8506b0); }
    [Rva(0x84fc70)] public int RemoveKingdomTiles(ICollection<Tile> tiles) { throw new NoImpl(0x84fc70); }
    [Rva(0x84fb90)] public int RemoveAllKingdomZones() { throw new NoImpl(0x84fb90); }
    [Rva(0x84eea0)] public int CastKingdomZonesAtAnchors(Torappu.Battle.Abilities.KingdomZoneAbility ability, int count, string anchorKey) { throw new NoImpl(0x84eea0); }
    [Rva(0x850d70)] public void _CollectKingdomAnchors() { throw new NoImpl(0x850d70); }
    [Rva(0x853600)] public void _TickSharedSkill(FP deltaTime) { throw new NoImpl(0x853600); }
    [Rva(0x853b10)] public static bool _TryGetBossToCastSharedSkill(ObjectPtr<Enemy> bossPtr, out Enemy boss) { throw new NoImpl(0x853b10); }
    [Rva(0x851ac0)] public bool _IsBat(Enemy enemy) { throw new NoImpl(0x851ac0); }
    [Rva(0x852e10)] public void _RefreshBatProtection() { throw new NoImpl(0x852e10); }
    [Rva(0x850750)] public void _ApplyBatProtection(Enemy boss, bool protect) { throw new NoImpl(0x850750); }
    [Rva(0x853300)] public void _RefreshBossBGM() { throw new NoImpl(0x853300); }
    [Rva(0x84fe30)] public void SetHandPermanentlyIgnited(bool ignited) { throw new NoImpl(0x84fe30); }
    [Rva(0x8519b0)] public void _IgniteCardsInHand() { throw new NoImpl(0x8519b0); }
    [Rva(0x853590)] public void _StopHandIgnite() { throw new NoImpl(0x853590); }
    [Rva(0x8509d0)] public void _ClearIgniteFromAllCards() { throw new NoImpl(0x8509d0); }
    [Rva(0x852460)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x852460); }
    [Rva(0x8527d0)] public void _OnUnitFinish(object arg) { throw new NoImpl(0x8527d0); }
    [Rva(0x850940)] public static bool _CheckKilled(Enemy enemy) { throw new NoImpl(0x850940); }
    [Rva(0x8517b0)] public static void _ForgetBoss(ref ObjectPtr<Enemy> boss, Enemy finished) { throw new NoImpl(0x8517b0); }
    [Rva(0x851620)] public void _ForgetBat(Enemy bat) { throw new NoImpl(0x851620); }
    [Rva(0x853c40)] public void _TryGrantPartnerFinishedBuff(Entity finished) { throw new NoImpl(0x853c40); }
    [Rva(0x853a70)] public void _TryEnterFinalPhase() { throw new NoImpl(0x853a70); }
    [Rva(0x853d20)] public Act55SideBossManager() { throw new NoImpl(0x853d20); }
    [Rva(0x850490)] public void __IgniteCardsInHand_b__71_0(Deck.Card[] cards) { throw new NoImpl(0x850490); }
    [Rva(0x8503c0)] public void __ClearIgniteFromAllCards_b__73_0(Deck.Card[] cards) { throw new NoImpl(0x8503c0); }

    public partial class AnchorGroup
    {
        public List<Tile> anchors;
        public int nextIndex;

        [Rva(0x858ba0)] public AnchorGroup() { throw new NoImpl(0x858ba0); }
    }

    public partial struct ColRange
    {
        public int startCol;
        public int endCol;

        [Rva(0x858c30)] public bool Contains(int col) { throw new NoImpl(0x858c30); }
    }
}
