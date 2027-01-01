// The engine does more than a hundred things in every render frame. During battle only those below are kept; the rest (graphics, UI layout, sound, particles, input and so on) is skipped.
#include "il2.h"
#include "host.h"
#include "play.h"
#include "jobs.h"
#include <algorithm>
#include <cstdlib>
#include <cstring>
#include <map>
#include <set>
#include <sstream>
#include <unordered_map>
#include <unordered_set>
using namespace il2;
struct Node { O type; O fn; void* native; void* cond; int subs; int pad; }; // UnityEngine.LowLevel.PlayerLoopSystemInternal
static O current() { return ((O (*)())resolve_icall("UnityEngine.LowLevel.PlayerLoop::GetCurrentPlayerLoopInternal()"))(); }
static void apply(O a) { ((void (*)(O))resolve_icall("UnityEngine.LowLevel.PlayerLoop::SetPlayerLoopInternal(UnityEngine.LowLevel.PlayerLoopSystemInternal[])"))(a); }
static const char* KEEP = "WaitForLastPresentationAndUpdateTime ExecuteMainThreadJobs UpdatePreloading ScriptRunDelayedStartupFrame PhysicsResetInterpolatedTransformPosition "
  "ScriptRunBehaviourFixedUpdate Physics2DFixedUpdate ScriptRunDelayedFixedFrameRate Physics2DUpdate ScriptRunBehaviourUpdate ScriptRunDelayedDynamicFrameRate ScriptRunDelayedTasks "
  "Physics2DLateUpdate ScriptRunBehaviourLateUpdate PlayerSendFrameComplete TriggerEndOfFrameCallbacks MemoryFrameMaintenance";
// Spine animation: battles only need events such as the attack frame, and mount points such as the muzzle. For most units the original baked both (BakeMuzzleController) and does not look at real bones;
// poses are only computed for models without baked data that have something following a bone. The rest only advance time and fire events. ApplyEventTimelinesOnly is Spine's own way of handling invisible models.
struct Model { void* native; O animator; bool follow; }; static std::unordered_map<void*, Model> models; static bool noPose;
static Model& model(O a) { // Which unit's animation controller a skeleton belongs to
  static size_t ptr = field_get_offset(fld(cls("UnityEngine.Object"), "m_CachedPtr")); void* n = *(void**)((char*)a + ptr); Model& m = models[a]; if (m.native == n) return m;
  static M find = mth(cls("UnityEngine.Component"), "GetComponentInParent", 2, "System.Type,System.Boolean"); static O ty = keep(type_get_object(class_get_type(cls("Torappu.Battle.SpineAnimator")))); bool yes = true; m = {n, inv(find, a, {ty, &yes}), false}; return m;
}
static void (*oFollow)(O, M); static void myFollow(O self, M m) { if (O a = at<O>(self, "skeletonRenderer")) model(a).follow = true; oFollow(self, m); }
static bool posed(O a) {
  static size_t f[3] = {field_get_offset(fld(object_get_class(a), "_UpdateLocal")), field_get_offset(fld(object_get_class(a), "_UpdateWorld")), field_get_offset(fld(object_get_class(a), "_UpdateComplete"))}, bake = field_get_offset(fld(cls("Torappu.Battle.SpineAnimator"), "bakeMuzzleController")), valid = field_get_offset(fld(cls("Torappu.Battle.BakeMuzzleController"), "<isValid>k__BackingField"));
  auto it = models.find(a); bool need = it != models.end() && it->second.follow; for (size_t o : f) need |= *(void**)((char*)a + o) != nullptr; static bool all = getenv("ARK_POSE"); if (!need || all) return need; O an = model(a).animator, b = an ? *(O*)((char*)an + bake) : nullptr; return !b || !*(bool*)((char*)b + valid);
}
static void (*oAnim)(O, float, M); static void myAnim(O self, float dt, M m) { bool was = noPose; noPose = !posed(self); oAnim(self, dt, m); noPose = was; }
static void (*oAnim0)(O, M); static void myAnim0(O self, M m) { bool was = noPose; noPose = !posed(self); oAnim0(self, m); noPose = was; }
static bool (*oApply)(O, O, M); static bool (*eventsOnly)(O, O, M); static bool myApply(O self, O skeleton, M m) { return noPose ? eventsOnly(self, skeleton, m) : oApply(self, skeleton, m); }
static void (*oWorld)(O, M); static void myWorld(O self, M m) { if (!noPose) oWorld(self, m); }
static void skipPose() {
  const char *a = "Spine.Unity.SkeletonAnimation", *s = "Spine.AnimationState"; oFollow = (void (*)(O, M))hookM("Spine.Unity.BoneFollower", "Initialize", 0, (void*)&myFollow); eventsOnly = (bool (*)(O, O, M))addr(mth(cls(s), "ApplyEventTimelinesOnly", 1));
  oAnim0 = (void (*)(O, M))hookM(a, "Update", 0, (void*)&myAnim0); oAnim = (void (*)(O, float, M))hookM(a, "Update", 1, (void*)&myAnim); oApply = (bool (*)(O, O, M))hookM(s, "Apply", 1, (void*)&myApply); oWorld = (void (*)(O, M))hookM("Spine.Skeleton", "UpdateWorldTransform", 0, (void*)&myWorld);
}
// Baked mount points (muzzle, hit point and so on) are interpolated every frame, but are only asked for on attacks and when effects are created. Compute them only when asked.
// They must also be computed before an animation or facing change: mount points missing from the new animation stay at the old position, and after a facing change they hang under another model.
static std::unordered_set<void*> late; static void (*oPoints)(O, O, M); static M pointsM; static size_t busy[3], points;
static void myPoints(O self, O dict, M m) { pointsM = m; char* p = (char*)self; if (*(bool*)(p + busy[0]) || *(bool*)(p + busy[1]) || *(void**)(p + busy[2])) { late.erase(self); oPoints(self, dict, m); } else late.insert(self); } // Animations in transition are still computed every frame
static void settle(O self) { if (self && late.erase(self)) oPoints(self, *(O*)((char*)self + points), pointsM); }
template <int N> struct First { static uint64_t (*o)(O, void*, void*, void*, void*, void*); static size_t at; static uint64_t mine(O self, void* a, void* b, void* c, void* d, void* e) { settle(at ? *(O*)((char*)self + at) : self); return o(self, a, b, c, d, e); } };
template <int N> uint64_t (*First<N>::o)(O, void*, void*, void*, void*, void*); template <int N> size_t First<N>::at;
template <int N> static void settleBefore(const char* k, const char* m, size_t at = 0) { First<N>::at = at; First<N>::o = (decltype(First<N>::o))hookM(k, m, -1, (void*)&First<N>::mine); }
int playFrame(); static void (*oBaked)(O, int64_t, M); static void myBaked(O self, int64_t d, M m) { oBaked(self, d, m); int f = playFrame(); static int a = atoi(getenv("ARK_BAKED")); if (f < a || f > a + 45) return; static K k = cls("Torappu.Battle.BakeMuzzleController"); static size_t t = field_get_offset(fld(k, "m_currentAnimTime")), n = field_get_offset(fld(k, "m_animationName")), sp = field_get_offset(fld(k, "m_currentAnimSpeed")); O nm = *(O*)((char*)self + n); log("bake %d %p %s d%.5f t%.5f speed %.3f", f - 1, self, nm ? text(nm).c_str() : "", d / 4294967296.0, *(float*)((char*)self + t), *(float*)((char*)self + sp)); }
static void lateMuzzle() {
  const char* k = "Torappu.Battle.BakeMuzzleController"; auto of = [&](const char* f) { return field_get_offset(fld(cls(k), f)); }; busy[0] = of("m_isMixing"); busy[1] = of("m_isSpineMixing"); busy[2] = of("m_inheritedBattleLogic"); points = of("m_bakedMountPointDict");
  oPoints = (void (*)(O, O, M))hookM(k, "_UpdateCachePointDict", 1, (void*)&myPoints); settleBefore<0>(k, "GetMountPoint"); settleBefore<1>(k, "TryInitialize"); settleBefore<2>(k, "OnSetAnimation"); settleBefore<3>(k, "OnSyncAnimationState"); settleBefore<4>(k, "OnReset"); settleBefore<5>(k, "_InitBakedData");
  size_t own = field_get_offset(fld(cls("Torappu.Battle.SpineAnimator"), "bakeMuzzleController")); settleBefore<6>("Torappu.Battle.CharacterAnimator", "_SwapConfiguration", own); settleBefore<7>("Torappu.Battle.MultiSpineAnimator", "_SwapConfiguration", own);
}
// The original ends effects by real time or when their particles finish. Here particles do not play and little real time passes, so effects would pile up. Use game time instead; non-looping effects end at the first check.
static bool gone; static bool (*oAlive)(O, bool, M); static bool myAlive(O self, bool deep, M m) { return !gone && oAlive(self, deep, m); }
static bool (*oCheck)(O, M); static bool myCheck(O it, M m) {
  static K k = object_get_class(it), e = cls("Torappu.Battle.Effects.ParticleEffect"), w = cls("UnityEngine.WaitForSeconds"); static size_t state = field_get_offset(fld(k, "<>1__state")), now = field_get_offset(fld(k, "<>2__current")), self = field_get_offset(fld(k, "<>4__this")), life = field_get_offset(fld(e, "_maxLifetime")), loop = field_get_offset(fld(e, "_isLoop")); static M ctor = mth(w, ".ctor", 1);
  O fx = *(O*)((char*)it + self); int s = *(int*)((char*)it + state); float t = *(float*)((char*)fx + life);
  if (s == 0 && t >= 0) { O wait = object_new(w); inv(ctor, wait, {&t}); *(O*)((char*)it + now) = wait; *(int*)((char*)it + state) = 2; return true; }
  gone = s == 1 && !*(bool*)((char*)fx + loop); bool r = oCheck(it, m); gone = false; return r;
}
static void shortEffects() {
  oAlive = (bool (*)(O, bool, M))hookM("UnityEngine.ParticleSystem", "IsAlive", 1, (void*)&myAlive); K e = cls("Torappu.Battle.Effects.ParticleEffect"); void* i = nullptr; K n; while ((n = class_get_nested_types(e, &i))) if (!strncmp(class_get_name(n), "<_CheckIfAlive>", 15)) { oCheck = (bool (*)(O, M))hookAddr(addr(mth(n, "MoveNext", 0)), (void*)&myCheck, "effect end"); return; } fail("_CheckIfAlive not found");
}
// Nine out of ten effects come from attacks, hits and projectile trails, for viewing only. They are not created; the original copes with a missing effect in these places (the same happens when an asset is missing).
// Effects elsewhere are still created, because some shields, traps and skills use them for checks or positions.
static int quiet; static O (*oFx)(O, O, M); static O countFx(O, O, M); static bool fxWho = getenv("ARK_FXWHO"); static O myFx(O self, O key, M m) { return quiet ? nullptr : fxWho ? countFx(self, key, m) : oFx(self, key, m); }
template <int N> struct Quiet { static void (*o)(O, void*, void*, void*); static void mine(O self, void* a, void* b, void* c) { quiet++; o(self, a, b, c); quiet--; } static void on(const char* k, const char* m) { o = (decltype(o))hookM(k, m, -1, (void*)&mine); } }; template <int N> void (*Quiet<N>::o)(O, void*, void*, void*);
static bool plainShot(O shot) { // Projectile trails: some projectile components use them (linking, staying, retargeting), so only skip those confirmed unused
  static const char* SAFE = " CacheAtkToBBBehaviour Projectiles.AdvancedMovement Projectiles.AdvancedMovementWithOffset Projectiles.AdvancedMovementWithRandomBodyOffset Projectiles.AmiyaDefaultMovement "
    "Projectiles.AmiyaS2Movement Projectiles.AttachToTarget Projectiles.AuraHitBehaviour Projectiles.BounceHitBehaviour Projectiles.BouncedAdvancedMovement Projectiles.BouncedWithParacurveMovement "
    "Projectiles.BrigidS2ParacurveMovement Projectiles.ChainLightningHitBehaviour Projectiles.ChangeForceWhenHitTgtBehaviour Projectiles.ChangeStateWithHighlandBehaviour Projectiles.ClemntS2Behaviour "
    "Projectiles.ConditionalGridStopMovement Projectiles.DistanceSelectorHitBehaviour Projectiles.EffectBehaviour Projectiles.FaceProjectileRotationToTargetDirection Projectiles.FarthestPointMovement "
    "Projectiles.ForcerSkill2HitBehaviour Projectiles.FunnelHitbehaviour Projectiles.GdglowHitBehaviour Projectiles.GroupedMovement Projectiles.HarpoonMovement Projectiles.HitBehaviour Projectiles.Hsgma2SlowDownBehaviour "
    "Projectiles.MultiFunnelHitBehaviour Projectiles.MultiHitBehaviour Projectiles.NarantS2HitBehaviour Projectiles.NarantS3Movement Projectiles.NearestHighlandWallBottomMovement Projectiles.NetCatcherMovement "
    "Projectiles.ParacurveMovement Projectiles.PhenxiS2Behaviour Projectiles.PolygonSelectorHitBehaviour Projectiles.ProjectileActionBehaviour Projectiles.ProjectileBBIncreaseByGridBehaviour "
    "Projectiles.ProjectileBBIncreaseByTimeBehaviour Projectiles.ProjectileReachConditionBehaviour Projectiles.PullHitTargetBehaviour Projectiles.RayS2Behaviour Projectiles.ReboundMovement "
    "Projectiles.RespawnProjectileAuraBehaviour Projectiles.RotateAroundMovement Projectiles.ScalableAuraHitBehaviour Projectiles.ScaleableHitBehaviour Projectiles.ScatteredProjectileHitBehaviour "
    "Projectiles.SelectorForceHitBehaviour Projectiles.SelectorHitBehaviour Projectiles.SequenceEffectBehaviour Projectiles.SnsantChangeForceBehaviour Projectiles.SourceGraphicFollowBehaviour "
    "Projectiles.StopOnSourceSkillInactiveBehaviour Projectiles.Svash2ProjectileEffectBehaviour Projectiles.Thorn2S2AdvancedMovement Projectiles.TileSelectorHitBehaviour Projectiles.TokenRelayAdvancedMovement "
    "Projectiles.TokenRelayAudioBehaviour Projectiles.TriggerAudioSignalBehaviour Projectiles.VortexMultiHitBehaviour Projectiles.Yato2S2Behaviour ScaleAtkScaleViaTimeRatioBehaviour ";
  static std::unordered_map<K, bool> known; static size_t at = field_get_offset(fld(cls("Torappu.Battle.Projectile"), "m_behaviours")); O a = *(O*)((char*)shot + at); bool ok = a != nullptr;
  for (uint32_t i = 0; a && i < array_length(a); i++) if (O b = ((O*)((char*)a + 32))[i]) { K k = object_get_class(b); auto [it, fresh] = known.insert({k, false}); if (fresh) { std::string n = cname(k); if (!n.compare(0, 15, "Torappu.Battle.")) n = n.substr(15); if (!(it->second = strstr(SAFE, (" " + n + " ").c_str()))) log("projectile component uses trails or was never checked: %s", n.c_str()); } ok &= it->second; } return ok;
}
static void (*oTrail)(O, O, M); static void myTrail(O self, O key, M m) { bool hide = plainShot(self); quiet += hide; oTrail(self, key, m); quiet -= hide; }
void effectsReset() { quiet = 0; } // In case an exception is thrown in between
static void fewerEffects() {
  oFx = (O (*)(O, O, M))hookM("Torappu.Battle.BattleFactory", "CreateEffect", 1, (void*)&myFx); oTrail = (void (*)(O, O, M))hookM("Torappu.Battle.Projectile", "_CreateMainEffect", 1, (void*)&myTrail);
  const char *u = "Torappu.Battle.Abilities.UberEffectEmitter", *e = "Torappu.Battle.Projectiles.EffectBehaviour"; std::string cast = std::string(u) + "+CastEffectOptions", target = std::string(u) + "+CastTargetEffectOptions", hit = std::string(u) + "+HitEffectOptions";
  Quiet<0>::on(cast.c_str(), "PlayEffect"); Quiet<1>::on(target.c_str(), "PlayEffect"); Quiet<2>::on(hit.c_str(), "OnCastOnTarget");
  Quiet<3>::on(e, "OnHitTarget"); Quiet<4>::on(e, "OnProjectileReached"); Quiet<5>::on(e, "OnProjectileStop"); Quiet<6>::on(e, "OnProjectileBorn"); Quiet<7>::on(e, "OnProjectileTrigger"); skipAll("Torappu.Battle.Effects.OnPlayEmitter", {"_DoEmit"}); skipAll("Torappu.Battle.Abilities.UberEffectEmitter", {"OnEvent", "OnCastStart", "OnCastFinish", "OnCastOnTarget"}); skipAll("Torappu.Battle.Abilities.UberAnimationEffectEmitter", {"OnCastFinish", "OnCastOnTarget"}); /* OnCastStart switches the animation, which changes attack timing, so it cannot be skipped */ skipAll("Torappu.Battle.Abilities.MultiHitUberEffectEmitter", {"OnEvent", "OnCastStart", "OnCastFinish"}); /* OnCastOnTarget consumes a battle random number, so it cannot be skipped */ skipAll("Torappu.Battle.Abilities.RangeLineEffectEmitter", {"OnEvent", "OnTick"});
  // Effects that spawn effects: those that differ by side, those that depend on stacks, and the ones of Yu's third skill
  static const std::pair<const char*, std::initializer_list<const char*>> again[] = { {"Act38sideSwitchableEffect", {"_PickOneEmitter"}}, {"EmitterRandomGroup", {"_PickOneEmitter"}}, {"SwitchableBackEffect", {"_CreateEffectOnStart", "_UpdateFace"}}, {"SwitchableDirectionEffectAct45Side", {"OnPlay", "_UpdateFace"}}, {"SwitchableEffectByBlackboardValue", {"_UpdateEffect"}}, {"SwitchableEffectByBuffCnt", {"_UpdateEffectWithBuffCnt"}}, {"SwitchableEffectByBuffStackCnt", {"_UpdateEffectWithBuffCnt"}}, {"SwitchableEffectByFaceDirection", {"_UpdateFace"}}, {"SwitchableEffectByModeIndex", {"_UpdateEffectByModeIndex"}}, {"SwitchableLREffectVarDir", {"_UpdateFace"}}, {"SwitchableMultiEffectByBuffStackCnt", {"_TryPlaySwitchEffect", "_UpdateEffectWithBuffStackCnt"}}, {"SwitchableRightEffect", {"_UpdateFace"}}, {"SwitchableThreeFaceEffect", {"_CreateEffectOnStart", "_UpdateFace"}}, {"SwitchableWhenContainsBuff", {"OnPlay"}}, {"SwitchableWhenContainsEquipment", {"_TrySpawnHookEffect"}}, {"YuS3EffectBehaviour", {"OnPlay"}}, {"YuS3EffectWithEdgeBehaviour", {"OnPlay", "Update"}}, {"RandomFinishEmitter", {"OnFinish", "_DoEmit"}} };
  for (auto& [k, m] : again) skipAll((std::string("Torappu.Battle.Effects.") + k).c_str(), m);
  /* skill effects, not done on the C# side either */ Quiet<8>::on("Torappu.Battle.Effects.OnFinishEmitter", "OnFinish"); skipAll("Torappu.Battle.Projectiles.Svash2ProjectileEffectBehaviour", {"_CreateAlignToProjectileEffect", "_CreateAlignToTargetEff"}); skipAll("Torappu.Battle.Projectiles.ChainLightningEffectBehaviour", {"PlayLineEffect"}); skipAll("DG.Tweening.ShortcutExtensions", {"DOShakePosition"}); /* screen shake during paralysis */ skipAll("Torappu.Battle.Effects.ColorModifier", {"OnPlay", "Update", "OnFinish", "OnPaused"}); /* the lines of chain lightning */ // An effect that spawns another one when it finishes
}
// Debug: who creates effects, and how many
static std::map<std::string, std::pair<int, std::string>> fxBy;
static O countFx(O self, O key, M m) {
  void* f[32]; int n = CaptureStackBackTrace(1, 32, f, nullptr); std::string who; int got = 0; for (int i = 0; i < n && got < 3; i++) { std::string w = where(f[i]); if (w.find("CreateEffect") != std::string::npos || w.find("arksim") != std::string::npos || w.find("Torappu") == std::string::npos) continue; size_t p = w.find("Torappu"), q = w.find('+', p); who += (got++ ? " < " : "") + w.substr(p, q - p); }
  auto& e = fxBy[who]; e.first++; std::string k = key ? text(key) : "(none)"; if (e.second.size() < 160 && e.second.find(k) == std::string::npos) e.second += k + " "; return oFx(self, key, m);
}
void tellFx() { if (fxBy.empty()) return; std::vector<std::pair<int, std::string>> v; for (auto& [k, e] : fxBy) v.push_back({e.first, k + "｜" + e.second}); std::sort(v.rbegin(), v.rend()); for (auto& [n, k] : v) log("effect %d %s", n, k.c_str()); fxBy.clear(); }
// Scripts that only handle graphics and UI and do not affect the battle
void skipVisual() {
  for (const char* k : {"Torappu.Battle.UI.UIUnitHUD", "Torappu.Battle.UI.UIHintController", "Torappu.Battle.UI.UIToastController", "Torappu.Battle.UI.UIController", "Torappu.Battle.CameraController", "Torappu.AudioManager", "Torappu.TorappuAudio", "UnityEngine.EventSystems.EventSystem"})
    if (M m = tryMth(cls(k), "Update", 0); m && method_get_class(m) == cls(k)) skip(k, "Update", 0); else log("has no Update of its own: %s", k);
  for (const char* k : {"Spine.Unity.SkeletonRenderer", "Torappu.Battle.UI.UIFollower"}) skip(k, "LateUpdate", 0);
  skip("Torappu.Battle.ShadowController", "OnUpdate", 0); // Shadow under the feet
  for (const char* m : {"_RefreshCardList", "_RefreshCardCost", "_RefreshCardEffect", "_RefreshCardAppearanceE", "_RefreshCardPlugins", "_RefreshCardTweener", "OnUpdate", "_OnPlayCardAnim", "_OnBlinkCard"}) skip("Torappu.Battle.UI.UICardList", m); // The cards at the bottom are only a display; the deploy area itself is in Deck
  skip("Torappu.Battle.UI.UICardEffectHolder", "LateUpdate", 0);
  { K pool = cls("Torappu.ObjectPool.PoolManager"); void* i = nullptr; K n; bool ok = false; while ((n = class_get_nested_types(pool, &i))) if (!strncmp(class_get_name(n), "<_RunReleasePolicies>", 21)) { hookAddr(addr(mth(n, "MoveNext", 0)), (void*)+[]() -> uint64_t { return 0; }, "release object pools"); ok = true; } if (!ok) fail("_RunReleasePolicies not found"); } // Periodic cleanup of object pools: battles are too short to need it
  if (getenv("ARK_FXSTAT")) oFx = (O (*)(O, O, M))hookM("Torappu.Battle.BattleFactory", "CreateEffect", 1, (void*)&countFx); else if (!getenv("ARK_FX")) fewerEffects();
  if (!getenv("ARK_UI")) {
    skipAll("Torappu.Battle.UI.UIController", {"ShowModifierText", "ShowNumericText", "ShowMessageText", "ShowSlowMessageText", "ShowRetriggerSkillCost", "ShowHint", "_OnDisplayEnemyInfo"}); // Damage numbers, hint texts, new enemy introductions
    if (!recording) skipAll("Torappu.Battle.UI.UIController", {"_OnUnitBorn"}); // Health bars. Kept when recording frame by frame, because recordings contain an "HP bar created" event
    skipAll("Torappu.Battle.UI.VoicePlayer", {"_OnCharacterAtkOrCbt", "_OnSkillBeginBeforeStart", "_OnSkillCasted", "_OnUnitBorn", "_OnTileClicked", "_OnPreviewCursorSpawn", "_PlaySkillVoice", "_PlayVoice"}); // Operator voices
    for (const char* k : {"Torappu.Battle.SpineAnimator", "Torappu.Battle.MeshAnimator"}) skipAll(k, {"OnTakeDamage"}); skipAll("Torappu.Battle.Unit", {"UpdateBodyColor"}); // Flash and tint when hit
  }
  if (getenv("ARK_BAKED")) oBaked = (void (*)(O, int64_t, M))hookM("Torappu.Battle.BakeMuzzleController", "OnUpdate", 1, (void*)&myBaked);
  skipPose(); shortEffects(); if (!getenv("ARK_MUZZLE")) lateMuzzle(); if (!getenv("ARK_CONTACTS")) lessContacts();
}
static O fighting, loading; // Used in battle; loading also needs legacy animation, because the transition into battle waits for it
static O only(const std::string& names) { // Keep only these in the main loop
  std::set<std::string> keepSet, seen; std::istringstream i(names); std::string w; while (i >> w) keepSet.insert(w); O a = keep(current()); int n = *(int*)((char*)a + 0x18); Node* p = (Node*)((char*)a + 0x20);
  for (int i = 0; i < n; i++) { if (!p[i].native && !p[i].fn) continue; std::string t = p[i].type ? show(p[i].type) : ""; t = t.substr(t.rfind('+') + 1); if (keepSet.count(t)) seen.insert(t); else { p[i].native = nullptr; p[i].fn = nullptr; } }
  for (auto& k : keepSet) if (!seen.count(k)) log("the main loop has no %s", k.c_str()); log("main loop trimmed: %d items kept", (int)seen.size()); return a;
}
void loopTrim() { if (!fighting) { const char* more = getenv("ARK_KEEP"); std::string k = std::string(KEEP) + " " + (more ? more : ""); O f = only(k); loading = only(k + " LegacyAnimationUpdate"); fighting = f; } apply(fighting); inBattle = true; }
void loopLoad() { inBattle = false; if (loading) apply(loading); }
// First frame of the battle: the screen must be 1280×720 (used by the facing rules) and each render frame must be exactly one logic frame (as in recordings); then trim the main loop
void battleReady(ark::il2cpp::Runtime& rt) {
  auto get = [&](const char* k, const char* n) { return rt.invoke(rt.method(rt.find("UnityEngine", k), n, 0), nullptr); }; int w = rt.unbox<int>(get("Screen", "get_width")), h = rt.unbox<int>(get("Screen", "get_height")); if (w != 1280 || h != 720) fail("the screen is %dx%d, expected 1280x720", w, h);
  float fx = rt.unbox<float>(get("Time", "get_fixedDeltaTime")); rt.invoke(rt.method(rt.find("UnityEngine", "Time"), "set_captureDeltaTime", 1), nullptr, {&fx}); if (!getenv("ARK_FULL")) loopTrim();
}
// Running tweens (debug): who set them, what they set, when they update
static std::string tween(O t, int depth) {
  auto has = [&](const char* f) { for (K k = object_get_class(t); k; k = class_get_parent(k)) { void* i = nullptr; F x; while ((x = class_get_fields(k, &i))) if (!strcmp(field_get_name(x), f)) return true; } return false; };
  std::string s = "update " + std::to_string(at<int>(t, "updateType")) + " loops " + std::to_string(at<int>(t, "loops")) + " duration " + std::to_string(at<float>(t, "duration")); if (O g = at<O>(t, "target")) try { s += " target " + show(g).substr(0, 60); } catch (std::exception&) {}
  if (has("setter")) if (O d = at<O>(t, "setter")) if (M m = *(M*)((char*)d + 0x28)) s += " sets " + cname(method_get_class(m)) + "." + method_get_name(m);
  for (const char* f : {"onComplete", "onUpdate", "onStepComplete", "onKill", "onPlay", "onStart"}) if (O d = has(f) ? at<O>(t, f) : nullptr) if (M m = *(M*)((char*)d + 0x28)) s += std::string(" ") + f + "=" + cname(method_get_class(m)) + "." + method_get_name(m);
  if (depth && has("sequencedTweens")) if (O l = at<O>(t, "sequencedTweens")) { O a = at<O>(l, "_items"); int n = at<int>(l, "_size"); s += " ["; for (int i = 0; i < n && i < 6; i++) s += tween(((O*)((char*)a + 32))[i], depth - 1) + "; "; s += "]"; }
  return s;
}
static void tweens() { O a = sget<O>("DG.Tweening.Core.TweenManager", "_activeTweens"); std::map<std::string, int> m; for (uint32_t i = 0; i < array_length(a); i++) if (O t = ((O*)((char*)a + 32))[i]) m[tween(t, 2)]++; log("%d kinds of tweens", (int)m.size()); for (auto& [k, n] : m) log("  %d %s", n, k.substr(0, 700).c_str()); }
// What is in the scene (debug): how many of each component, and where
void census() {
  try { tweens(); } catch (std::exception& e) { log("tween error %s", e.what()); }
  auto all = [](const char* t) { O ty = type_get_object(class_get_type(cls(t))); return scall("UnityEngine.Object", "FindObjectsOfType", {ty}); };
  auto path = [](O comp) { std::string s; O tr = call(comp, "get_transform"); for (int i = 0; tr && i < 6; i++) { std::string n = text(call(tr, "get_name")); s = s.empty() ? n : n + "/" + s; tr = call(tr, "get_parent"); } return s; };
  for (const char* t : {"UnityEngine.Animator", "UnityEngine.Animation", "UnityEngine.ParticleSystem", "UnityEngine.Rigidbody2D", "UnityEngine.Collider2D"}) {
    O a = nullptr; try { a = all(t); } catch (std::exception& e) { log("%s %.100s", t, e.what()); continue; } std::map<std::string, int> m; for (uint32_t i = 0; i < array_length(a); i++) m[path(((O*)((char*)a + 0x20))[i])]++;
    log("%s: %u", t, array_length(a)); int k = 0; for (auto& [p, n] : m) if (k++ < 60) log("   %d %s", n, p.c_str()); }
  { O cs = all("UnityEngine.Collider2D"); std::map<std::string, int> m; std::set<int> layers; auto lname = [](int l) -> std::string { auto f = (O (*)(int))resolve_icall("UnityEngine.LayerMask::LayerToName(System.Int32)"); return f ? text(f(l)) : ""; }; auto hits = [](int a, int b) { auto f = (bool (*)(int, int))resolve_icall("UnityEngine.Physics2D::GetIgnoreLayerCollision(System.Int32,System.Int32)"); return !f || !f(a, b); }; auto listens = [](O go) { std::string r; static O ty = keep(type_get_object(class_get_type(cls("UnityEngine.MonoBehaviour")))); O a = inv(mth(cls("UnityEngine.GameObject"), "GetComponents", 1, "System.Type"), go, {ty}); for (uint32_t i = 0; a && i < array_length(a); i++) { O c = ((O*)((char*)a + 0x20))[i]; if (!c) continue; K k = object_get_class(c); for (const char* n : {"OnTriggerEnter2D", "OnTriggerExit2D", "OnTriggerStay2D", "OnCollisionEnter2D"}) if (tryMth(k, n, 1)) { if (r.find(cname(k)) == std::string::npos) r += " " + cname(k); } } return r; };
    for (uint32_t i = 0; i < array_length(cs); i++) { O c = ((O*)((char*)cs + 0x20))[i]; O go = call(c, "get_gameObject"); int l = unbox<int>(call(go, "get_layer")); layers.insert(l); O rb = call(c, "get_attachedRigidbody"); std::string k = cname(object_get_class(c)) + " layer " + std::to_string(l) + lname(l) + " trigger " + std::to_string(unbox<bool>(call(c, "get_isTrigger"))) + " name " + text(call(go, "get_name")).substr(0, 24) + (rb ? " rigidbody " + std::to_string(unbox<int>(call(rb, "get_bodyType"))) : " no rigidbody") + " listens " + listens(go) + (rb ? "/" + listens(call(rb, "get_gameObject")) : ""); m[k]++; }
    for (auto& [k, n] : m) log("  collider %d %s", n, k.c_str()); for (int a : layers) { std::string r; for (int b : layers) { if (hits(a, b)) r += " " + std::to_string(b); } log("  layer %d %s collides with %s", a, lname(a).c_str(), r.c_str()); } }
  O a = all("UnityEngine.MonoBehaviour"); std::map<std::string, std::pair<int, std::string>> m; for (uint32_t i = 0; i < array_length(a); i++) { O o = ((O*)((char*)a + 0x20))[i]; K k = object_get_class(o); auto& e = m[cname(k)]; if (!e.first++) { for (const char* n : {"Update", "LateUpdate", "FixedUpdate"}) if (tryMth(k, n, 0)) e.second += std::string(n) + " "; } }
  for (auto& [n, e] : m) if (!e.second.empty()) log("   %d %s: %s", e.first, n.c_str(), e.second.c_str());
}
