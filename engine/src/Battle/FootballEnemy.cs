using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FootballEnemy : BounceEnemy
{
    public FootBallHudPluginTalent _footBallHudPluginTalent;
    public string _collideSignalId;
    public string _takeDamageSignalId;
    public string _unbalancedSignalId;
    public bool _disableIdleAnimation;
    public ActionArray _actionsWhenCollide;
    public bool _contKnockInUnbalanceImmune;
    public const float UNSTOPPABLE_TIME = 0.300000012f;
    public HashSet<Tile> m_surroundTiles;
    public FP m_attenuation;
    public bool m_isSelected;
    public bool m_isUnStoppable;
    public Vector2[] m_directionVectors;
    public string MOVE_LEFT_KEY;
    public string MOVE_RIGHT_KEY;
    public PeriodicTimer m_unstoppableTicker;
    public Tile m_cacheRootTile;
    public bool m_needCheckKnock;

    public override bool disableUIUnitHud
    {
        [Rva(0xb0f580)] get { return false; }
    }
    public bool isSelected { get; set; }
    public bool contKnockInUnbalanceImmune
    {
        [Rva(0xb0f520)] get { return _contKnockInUnbalanceImmune; }
    }
    [Rva(0xb0e5e0)] public override void OnTick(FP fixedDeltaTime) { throw new NoImpl(0xb0e5e0); }
    [Rva(0xb0dd50)] public override void OnTakeDamage(ref Modifier modifier, bool force) { throw new NoImpl(0xb0dd50); }
    [Rva(0xb0d800)] public override void KnockBack(Vector2 direction, float force, bool changeFaceByDirection) { throw new NoImpl(0xb0d800); }
    [Rva(0xb0d440)] public override bool BeginPull(BObject source, Vector2 direction, float force) { throw new NoImpl(0xb0d440); }
    [Rva(0xb0e800)] public override void PlayUnbalanceAnimation() { throw new NoImpl(0xb0e800); }
    [Rva(0xb0d730)] public void KickByEnemy(Vector2 direction, FP forceScale) { throw new NoImpl(0xb0d730); }
    [Rva(0xb0ece0)] public void _FindSurroundingTiles() { throw new NoImpl(0xb0ece0); }
    [Rva(0xb0f0d0)] public void _UpdateUnbalanceAnimation() { throw new NoImpl(0xb0f0d0); }
    [Rva(0xb0eb60)] public void UpdateRestitutionFactor(FP value) { throw new NoImpl(0xb0eb60); }
    [Rva(0xb0e970)] public bool StopBall(Character source, bool force, bool ignoreUnstoppable) { throw new NoImpl(0xb0e970); }
    [Rva(0xb0d590)] public bool CheckStopedInPenalty() { throw new NoImpl(0xb0d590); }
    [Rva(0xb0dc30)] public void OnLandFootball() { throw new NoImpl(0xb0dc30); }
    [Rva(0xb0d950)] public void ModifyKickValue(FP value) { throw new NoImpl(0xb0d950); }
    [Rva(0xb0d680)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> actions) { throw new NoImpl(0xb0d680); }
    [Rva(0xb0e860)] public override void PreloadSpecialAudioSignals(string unitId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0xb0e860); }
    [Rva(0xb0d9e0)] public void OnCollisionEnter2D(Collision2D other) { throw new NoImpl(0xb0d9e0); }
    [Rva(0xb0ee90)] public void _RunActionsWhenCollide(Entity target) { throw new NoImpl(0xb0ee90); }
    [Rva(0xb0dca0)] public override void OnReset() { throw new NoImpl(0xb0dca0); }
    [Rva(0xb0f210)] public FootballEnemy() { throw new NoImpl(0xb0f210); }
}
