using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleAudioLoader : MonoBehaviour
{
    public static CharWordShowType[] BATTLE_CHARWORD_TYPES;
    public string[] _extraUISignals;
    public List<string> m_sharedList;
    public List<Ability> m_sharedAbilityList;
    public List<BuffData> m_sharedBuffList;

    [Rva(0x9651b0)] [Visual] public void PreloadOthers(LevelData levelData) { }
    [Rva(0x9649f0)] [Visual] public void PreloadCustomTrigger(string subSignal) { }
    [Rva(0x9656e0)] [Visual] public void PreloadProjectile(string projectileId) { }
    [Rva(0x9642a0)] [Visual] public void PreloadAbility(string abilityId) { }
    [Rva(0x9648a0)] [Visual] public void PreloadCharacter(Torappu.CharWord.VoiceQuery voiceQuery, Character character) { }
    [Rva(0x9660f0)] [Visual] public void PreloadUnit(string unitId, string tmplId, Unit unit) { }
    [Rva(0x964cd0)] [Visual] public void PreloadEnemy(string enemyId, Enemy enemy, bool isBoss) { }
    [Rva(0x965810)] [Visual] public void PreloadSkill(string skillId, BasicSkill skill) { }
    [Rva(0x964670)] [Visual] public void PreloadBuffs(IList<BuffData> buffs) { }
    [Rva(0x9643d0)] [Visual] public void PreloadActionNodes(IList<Torappu.Battle.Action.ActionNode> actionNodes) { }
    [Rva(0x964a90)] [Visual] public void PreloadEffect(Torappu.Battle.Effects.Effect effect) { }
    [Rva(0x964e90)] [Visual] public void PreloadEnvSystem(GlobalEnvSystem envSystem) { }
    [Rva(0x965bf0)] [Visual] public void PreloadSkin(UnitAnimator animator) { }
    [Rva(0x9650c0)] [Visual] public void PreloadOperaRes(List<string> audioList) { }
    [Rva(0x966570)] [Visual] public void UnloadPreloadedAssets() { }
    [Rva(0x9664c0)] [Visual] public IEnumerator UnloadOtherPersistTags() { return default; }
    [Rva(0x966760)] [Visual] public void _PreloadSignal(string signal, string subSignal) { }
    [Rva(0x966650)] [Visual] public void _PreloadBuffSource(IBuffSource buffSource) { }
    [Rva(0x966840)] [Visual] public void _PreloadSpineEventSignal(string signal, string id, Unit unit) { }
    [Rva(0x964170)] [Visual] public void OnDestroy() { }
    [Rva(0x966e90)] [Visual] public BattleAudioLoader() { }
    static BattleAudioLoader() { } // .cctor 0x966e00: static data is imported from original memory
}
