// Play only, no recording: runs a battle from a plan and reports the result, per-unit data and key events. Used for batches and by the interface.
#include "trace/trace_battle.h"
#include "host.h"
#include "play.h"
#include "jobs.h"
#include "state.h"
#include <fstream>
#include <map>
#include <set>
#include <memory>
#include <cmath>
#include <cstring>
using namespace il2; using J = nlohmann::json; using observer::trace::Battle;

static size_t off(const char* k, const char* f) { return field_get_offset(fld(cls(k), f)); }
template <class V> static V& mem(void* o, size_t at) { return *(V*)((char*)o + at); }
static double num(int64_t fp) { return (double)fp / 4294967296.0; } // The original fixed-point number: the low 32 bits are the fraction

struct Offsets {
  size_t uid = off("Torappu.Battle.BObject", "instanceUid"), side = off("Torappu.Battle.BObject", "side"), id = off("Torappu.Battle.Entity", "id"), hp = off("Torappu.Battle.Entity", "m_hp"), reason = off("Torappu.Battle.Entity", "finishReason"), foot = off("Torappu.Battle.Entity", "m_footMountPoint"), enemyTile = off("Torappu.Battle.Enemy", "m_currentTile"), graphic = off("Torappu.Battle.Tile", "_graphic");
  K entity = cls("Torappu.Battle.Entity"), enemy = cls("Torappu.Battle.Enemy"), character = cls("Torappu.Battle.Character"); M grid = mth(cls("Torappu.Battle.MountPoint"), "get_gridPosition", 0), tile = mth(cls("Torappu.Battle.TileGraphic"), "get_gridPos", 0), owner = mth(cls("Torappu.Battle.BasicSkill"), "get_owner", 0);
};
static Offsets* O_;
struct Grid { int row, col; };
struct Unit { std::string id; uint32_t uid; bool foe; int born = 0, hit = -9999, gone = -1, exit = -1, reason = 0, skills = 0, kills = 0; Grid at{-1, -1}; double dealt = 0, healed = 0, taken = 0; uint32_t hitBy = 0; void* obj = nullptr; void* tile = nullptr; J path; };

struct When { int tick = 0, after = 0, cost = 0, kills = 0, spawned = 0, leaks = 0, gain = 0; }; static int costMark; /* DP when the previous step finished */ // Conditions of an action; all must hold
struct Act { std::string op, unit, dir, extra; int row = 0, col = 0, value = 0, face = 0; bool au = false, busy = false, repeat = false, done = false, tried = false; When at; int tick = -1; J raw; }; // au: does not queue, fires when ready; tried: already tried in this frame
struct Play {
  J job; ark::il2cpp::Runtime rt; void* bc = nullptr; void* deck = nullptr; std::unique_ptr<Battle> battle; std::map<uint32_t, Unit> units; std::vector<void*> fresh; J events = J::array(), rejected = J::array(), looks = J::array(), panels = J::object();
  std::vector<uint32_t> calls; J grab; int frame = 0, result = 0, life = 0, life0 = 0, kills = 0, spawned = 0, leaks = 0; bool done = false, inside = false, full = false, foes = false, paths = false; std::string why; LARGE_INTEGER t0{}; double ms = 0;
  std::vector<Act> exact, any, seq; size_t next = 0; std::set<std::string> held; uint64_t dice = 0; int lastDone = 0, steps = 0; bool armed = false; std::vector<When> watch; // held: whose automatic skills are on hold; steps: how many steps of the plan are done; armed: waiting to save a snapshot before a fork; watch: conditions of the next step in each plan
};
static Play* P;
static const char* REASON[] = {"NONE", "REACH_EXIT", "HP_ZERO", "FALLDOWN", "WITHDRAW", "DEADLIKE_WITHDRAW", "SILENT_WITHDRAW", "OTHER", "HP_ZERO_WITH_NO_SOURCE", "REPLACED", "RESPAWN_SELF", "MOVE_LIKE_RESPAWN_SELF", "MOVE_LIKE_RESPAWN_EXTERNAL"};
static const char* reason(int r) { return r >= 0 && r < 13 ? REASON[r] : "?"; }
template <class V, class... A> static V ask(const char* name, A... a) { return P->rt.unbox<V>(P->rt.call(P->bc, name, {&a...})); }
static Unit* unit(uint32_t uid) { auto i = P->units.find(uid); return i == P->units.end() ? nullptr : &i->second; }
static Grid gridOf(void* o) { void* f = mem<void*>(o, O_->foot); if (!f) { int foot = 0; f = call((O)o, "GetMountPoint", {&foot}); } if (!f) return {-1, -1}; return unbox<Grid>(inv(O_->grid, f, {})); } // Which tile it stands on. The foot position is only created when first asked for (by the health bar in the original; there is none here)
static Grid tileOf(void* t, void* o) { void* g = t ? mem<void*>(t, O_->graphic) : nullptr; return g ? unbox<Grid>(inv(O_->tile, g, {})) : gridOf(o); } // In the frame it crosses into a new tile the feet still count as on the old one, so ask the tile itself
// Panel: actual values after talents, trust and stage effects
static J panel(void* o) {
  static M get = mth(cls("Torappu.Battle.Attributes"), "GetValue", 1); O a = call((O)o, "get_attributes"); J r; if (!a) return r;
  for (auto [n, t] : {std::pair{"hp", 0}, {"atk", 1}, {"def", 2}, {"res", 3}, {"cost", 4}, {"block", 5}, {"speed", 6}, {"aspd", 7}, {"interval", 8}, {"hp_regen", 13}, {"taunt", 20}, {"redeploy", 21}, {"weight", 23}}) { int64_t v = unbox<int64_t>(inv(get, a, {&t})); if (v || t < 4) r[n] = std::round(num(v) * 1000) / 1000; } return r;
}
static void event(J e) { P->events.push_back(std::move(e)); }

// ---------- recording attached to original functions ----------
typedef void (*Reg)(void*, void*, M); static Reg oRegister, oUnregister;
static void myRegister(void* self, void* o, M m) { oRegister(self, o, m); if (P && !P->done && class_is_assignable_from(O_->entity, object_get_class((O)o))) P->fresh.push_back(o); }
static void meet() { // Units that appeared in this frame: id and position are only complete now
  for (void* o : P->fresh) { uint32_t id = mem<uint32_t>(o, O_->uid); if (!id || unit(id)) continue; Unit u; u.uid = id; u.obj = o; u.foe = class_is_assignable_from(O_->enemy, object_get_class((O)o)); u.id = text(mem<O>(o, O_->id)); u.born = P->frame; u.at = gridOf(o); if (u.foe) P->spawned++; if (P->full || !u.foe) event({P->frame, "spawn", u.id, id, {u.at.row, u.at.col}}); if (P->full || P->paths) if (std::string k = u.id; !P->panels.contains(k)) P->panels[k] = panel(o); P->units[id] = u; }
  P->fresh.clear();
}
static void myUnregister(void* self, void* o, M m) {
  if (P && !P->done && class_is_assignable_from(O_->entity, object_get_class((O)o))) { meet(); if (Unit* u = unit(mem<uint32_t>(o, O_->uid)); u && u->gone < 0) { u->gone = P->frame; u->obj = nullptr; u->reason = mem<int>(o, O_->reason); Unit* by = unit(u->hitBy); bool dead = u->reason == 2 || u->reason == 8 || u->reason == 3;
    if (u->foe) { if (dead) { P->kills++; if (by) by->kills++; if (P->full) event({P->frame, "kill", u->id, u->uid, by ? by->id : ""}); } }
    else event({P->frame, dead ? "down" : "leave", u->id, u->uid, reason(u->reason)}); } }
  oUnregister(self, o, m);
}
static void (*oExit)(void*, void*, void*, M); static void myExit(void* self, void* enemy, void* tile, M m) { if (P && P->bc == self && !P->done) { meet(); P->leaks++; if (Unit* u = unit(mem<uint32_t>(enemy, O_->uid))) { u->exit = P->frame; event({P->frame, "leak", u->id, u->uid}); } } oExit(self, enemy, tile, m); } // Counts as a leak the moment it reaches the goal
static bool (*oApply)(void*, char*, bool, M);
static bool myApply(void* self, char* mod, bool force, M m) {
  bool ok = oApply(self, mod, force, m); if (!P || P->done || *(int*)(mod + 0x60) != 0) return ok; // Health only
  double d = num(*(int64_t*)(mod + 0x48)); if (d == 0) return ok; bool minus = *(int*)(mod + 0x64) == 2; if (d < 0) d = -d; uint32_t src = *(uint32_t*)(mod + 0x8); meet();
  Unit* t = unit(mem<uint32_t>(self, O_->uid)); Unit* s = unit(src); if (minus) { if (t) { t->taken += d; if (src) t->hitBy = src; } if (s) s->dealt += d; } else if (s) s->healed += d; if (s) s->hit = P->frame;
  if (P->full) event({P->job.contains("pace") && !P->inside ? P->frame - 1 : P->frame, minus ? "damage" : "heal", s ? s->id : "", src, t ? t->id : "", t ? t->uid : 0, d, *(int*)(mod + 0x68)}); return ok;
}
static void (*oSkill)(void*, M); static void mySkill(void* self, M m) { oSkill(self, m); if (!P || P->done) return; O o = inv(O_->owner, self, {}); if (!o) return; meet(); if (Unit* u = unit(mem<uint32_t>(o, O_->uid))) { u->skills++; event({P->frame, "skill", u->id, u->uid}); } }

// ---------- plans ----------
// Things tried every frame: look up methods and fields only once
struct Ops { const char* bc = "Torappu.Battle.BattleController"; M cost = mth(cls(bc), "GetCost", 1), spawn = mth(cls(bc), "PlayerOp_Spawn", 3), trig = mth(cls(bc), "PlayerOp_TrigSkill", 2), away = mth(cls(bc), "PlayerOp_Withdraw", 1), tile = mth(cls("Torappu.Battle.Map"), "TryGetTile", 2), deck = mth(cls(bc), "GetDeck", 1, "PlayerSide"); size_t map = off(bc, "_map"), cards = off("Torappu.Battle.Deck", "m_cards"), data = off("Torappu.Battle.Deck+Card", "m_data"), id = off("Torappu.Battle.BattleEntityData", "id"), uid = off("Torappu.Battle.BattleCharacterData", "uniqueId"); };
static Ops& ops() { static Ops o; return o; }
static bool same(O text, const std::string& ascii) { if (!text || *(int*)((char*)text + 0x10) != (int)ascii.size()) return false; auto* p = (const char16_t*)((char*)text + 0x14); for (size_t i = 0; i < ascii.size(); i++) if (p[i] != (unsigned char)ascii[i]) return false; return true; }
static int cost() { Ops& o = ops(); return ((int (*)(void*, int, M))addr(o.cost))(P->bc, 0, o.cost); }
static bool deploy(const Act& a) {
  Ops& o = ops(); int side = 0; if (!P->deck) P->deck = inv(o.deck, (O)P->bc, {&side}); O cards = mem<O>(P->deck, o.cards); int n = (int)array_length(cards); for (int i = 0; i < n; i++) { O card = ((O*)((char*)cards + 32))[i]; if (!card) continue; O d = mem<O>(card, o.data); if (!same(mem<O>(d, o.id), a.unit)) continue;
    void* tile = nullptr; Grid g{a.row, a.col}; if (!((bool (*)(void*, Grid, void**, M))addr(o.tile))(mem<void*>(P->bc, o.map), g, &tile, o.tile)) return false; uint32_t uid = mem<uint32_t>(d, o.uid); int face = a.face; return unbox<bool>(inv(o.spawn, (O)P->bc, {&uid, &face, tile})); }
  return false; // Not in the deploy area: still on the field, or the summon has not been given yet
}
static bool each(const Act& a, bool trig) { // Use skill or withdraw; applies to every summon with the same name
  static std::map<std::string, O> texts; O& text = texts[a.extra]; if (!text) text = keep(str(a.extra)); Ops& o = ops(); bool any = false; for (auto& [id, u] : P->units) { if (u.foe || !u.obj || u.id != a.unit || (a.busy && P->frame - u.hit > 30) || !class_is_assignable_from(O_->character, object_get_class((O)u.obj))) continue; any |= unbox<bool>(trig ? inv(o.trig, (O)P->bc, {u.obj, text}) : inv(o.away, (O)P->bc, {u.obj})); } return any;
}
static bool ready(const When& w) { return P->frame >= w.tick && P->frame >= P->lastDone + w.after && P->kills >= w.kills && P->spawned >= w.spawned && P->leaks >= w.leaks && (!w.cost || cost() >= w.cost) && (!w.gain || cost() - costMark >= w.gain); }
static When when(const J& a) { When w; if (a.contains("at")) for (auto& [k, v] : a["at"].items()) { int* p = k == "tick" ? &w.tick : k == "after" ? &w.after : k == "cost" ? &w.cost : k == "kills" ? &w.kills : k == "spawned" ? &w.spawned : k == "leaks" ? &w.leaks : k == "gain" ? &w.gain : nullptr; if (!p) fail("unknown condition %s", k.c_str()); *p = v; } return w; }
static std::vector<Act> read(const char* key) { std::vector<Act> r; const J& s = P->job.at("script"); if (!s.contains(key)) return r; for (const J& x : s[key]) { const J& j = x.contains("payload") ? x["payload"] : x; Act a; a.raw = j; a.op = j.at("op"); a.unit = j.value("unit", ""); a.extra = j.value("extra", ""); a.value = j.value("value", 0); a.au = j.value("auto", false); a.busy = j.value("busy", false); a.repeat = j.value("repeat", false); if (a.op == "deploy") { a.row = j.at("row"); a.col = j.at("col"); a.dir = j.at("direction"); static const char* names[] = {"UP", "RIGHT", "DOWN", "LEFT"}; auto* f = std::find(names, names + 4, a.dir); if (f == names + 4) fail("bad direction %s, must be UP RIGHT DOWN LEFT", a.dir.c_str()); a.face = (int)(f - names); } a.at = when(j); if (x.contains("tick")) a.tick = x["tick"]; r.push_back(a); } return r; }
static bool act(const Act& a) { // Returns true when done; false when not possible yet (not enough DP, skill not ready, not on the field)
  if (a.op == "deploy") return deploy(a); if (a.op == "skill") return each(a, true); if (a.op == "withdraw") return each(a, false); if (a.op == "hold") { P->held.insert(a.unit); return true; } if (a.op == "free") { P->held.erase(a.unit); return true; }
  int v = a.value, side = 0; bool force = true; if (a.op == "set_cost") { ask<int>("SetCost", v, side); return true; } // The next three are for testing and exploring only and do not exist in real battles: set DP, set life points, fill SP
  if (a.op == "set_life") { P->rt.call(P->bc, "SetLifePoint", {&v, &side, &force}); return true; }
  if (a.op == "fill_sp") { bool any = false; for (auto& [id, x] : P->units) if (x.obj && !x.foe && x.id == a.unit) { int64_t sp = (int64_t)unbox<int>(call((O)x.obj, "get_maxSp")) << 32; call((O)x.obj, "EnsureMinSp", {&sp}); any = true; } return any; }
  fail("unknown action %s", a.op.c_str());
}
static void note(const Act& a) { if (a.op == "deploy") event({P->frame, "deploy", a.unit, {a.row, a.col}, a.dir}); else if (a.op == "withdraw" || a.op == "hold" || a.op == "free") event({P->frame, a.op, a.unit}); }
static int seedOf(const J& job, const char* k = "seed") { return job.contains(k) && job[k].is_number() ? job[k].get<int>() : 0; }
static void seed() { if (int n = seedOf(P->job)) P->battle->reset_seed(n, seedOf(P->job, "map_seed")); }
// Before laying out the map the original picks some seed. Use the one from the plan instead, so that random numbers drawn before the start (when heat pumps first erupt) follow the seed too
static uint64_t dice() { // Current state of both random sources
  uint64_t h = 14695981039346656037ull; auto mix = [&](int v) { h = (h ^ (uint32_t)v) * 1099511628211ull; };
  for (const char* n : {"s_randomImp", "s_randomTrivial"}) if (O w = sget<O>("Torappu.Battle.BattleController", n)) { O r = at<O>(w, "m_random"), a = at<O>(r, "SeedArray"); mix(at<int>(r, "inext")); for (uint32_t i = 0; i < array_length(a); i++) mix(((int*)((char*)a + 32))[i]); } return h;
}
static void (*oSeed)(O, M); static void mySeed(O self, M m) {
  int n = P && !P->bc ? seedOf(P->job) : 0; if (!n) return oSeed(self, m); static M set = mth(cls("Torappu.Battle.BattleController"), "ResetSeed", 1), look = tryMth(cls("UnityEngine.Random"), "InitState", 1);
  inv(set, self, {&n}); if (look) inv(look, nullptr, {&n}); P->dice = dice();
}
static void arm() { P->armed = wantFork(P->steps); if (!P->armed) return; P->watch.clear(); for (const J& a : forkNext(P->steps)) P->watch.push_back(when(a)); }
static void adopt() { // Switch to another plan; the steps already done are the same in both, and automatic skills tried in this frame are not tried again
  std::vector<J> tried; for (auto& a : P->seq) if (a.au && a.tried) tried.push_back(a.raw); { std::string d = P->job.value("detail", "brief"); P->full = d == "full"; P->foes = P->full || d == "foes"; } P->paths = P->job.value("paths", false); P->exact = read("inputs"); P->any = read("plan"); P->seq = read("actions");
  int done = 0; for (auto& a : P->seq) if (a.au) a.tried = std::find(tried.begin(), tried.end(), a.raw) != tried.end(); else if (done < P->steps) { a.done = true; done++; } arm();
}
static bool fork() { int r = stateSave(); if (r >= 0 || r == -1000) { if (r == -1000) unFork(); P->armed = false; return false; } P->job = forkJob(); QueryPerformanceCounter(&P->t0); adopt(); return true; } // Save a snapshot. After a restore, switch to the next plan, continue, and return true
static void operate() {
  meet(); // Units that only appeared after OnTick of the previous frame (respawning elsewhere) count as on the field too
  while (P->next < P->exact.size() && P->exact[P->next].tick == P->frame) { const Act& a = P->exact[P->next++]; if (act(a)) note(a); else P->rejected.push_back({{"tick", P->frame}, {"action", a.raw}}); } // Recording style: act at the given frame, and note it if that fails
  for (Act& a : P->any) if (!a.done && act(a)) { note(a); a.done = !a.repeat; } // List style: try everything in order each frame and do what is possible
  for (Act& a : P->seq) a.tried = false; bool wait = false; // Step style: the next step starts when the previous one is done; auto=true does not queue and fires when ready
  for (size_t i = 0; i < P->seq.size(); i++) { Act* a = &P->seq[i]; if (a->done || (a->au ? a->tried || P->held.count(a->unit) : wait)) continue;
    if (!a->au && P->armed) { bool any = false; for (const When& w : P->watch) any |= ready(w); if (any && fork()) { i = (size_t)-1; continue; } } // One of the later plans differs from this frame on: save a snapshot first. After switching plans, start this frame from the top
    if (a->au) a->tried = true; if (!ready(a->at) || !act(*a)) { if (!a->au) wait = true; continue; }
    note(*a); if (a->au) continue; a->done = true; P->lastDone = P->frame; costMark = cost(); P->steps++; arm(); }
}
void grabStart(const J& g); J grabStop(); void grabFrame(int f); // grab.cpp
static void look() { // The field at a given frame
  J l = {{"tick", P->frame}}; int s = 0; l["cost"] = ask<int>("GetCost", s); l["life"] = ask<int>("GetLifePoint", s); J a = J::array();
  for (auto& [id, u] : P->units) if (u.gone < 0 && u.obj) { Grid g = gridOf(u.obj); a.push_back({{"id", u.id}, {"uid", id}, {"hp", num(mem<int64_t>(u.obj, O_->hp))}, {"at", {g.row, g.col}}}); }
  l["units"] = a; P->looks.push_back(l);
}
static void finish(const char* why) {
  if (P->done) return; P->done = true; { auto c = coverStop(); if (!c.empty()) P->calls = c; } if (P->job.contains("grab")) P->grab = grabStop(); { extern void tellFx(); if (getenv("ARK_FXSTAT") || getenv("ARK_FXWHO")) tellFx(); } if (!getenv("ARK_PROFALL")) profStop(); LARGE_INTEGER t, f; QueryPerformanceCounter(&t); QueryPerformanceFrequency(&f); P->ms = 1000.0 * (t.QuadPart - P->t0.QuadPart) / f.QuadPart; int s = 0; P->life = ask<int>("GetLifePoint", s); P->why = why;
  static auto gcs = (int (*)(int))GetProcAddress(GA, "il2cpp_gc_collection_count"); log("played %d ticks, result %d %s, life left %d, %.0f ms, %.3f ms per tick, %d collections, heap %lld MB", P->frame, P->result, why, P->life, P->ms, P->ms / std::max(1, P->frame), gcs ? gcs(0) : -1, (long long)gc_get_used_size() >> 20);
}
typedef void (*Tick)(void*, M); static Tick oTick;
static bool nobody() { // Everything is done and none of our units are on the field: the outcome is known without playing on
  if (P->next < P->exact.size()) return false; for (auto& a : P->any) if (!a.done) return false; for (auto& a : P->seq) if (!a.au && !a.done) return false; for (auto& [id, u] : P->units) if (!u.foe && u.gone < 0) return false; return true;
}
static void myTick(void* self, M m) {
  if (!P || P->done) return oTick(self, m); effectsReset();
  try {
    if (!P->bc) { P->bc = self; P->battle = std::make_unique<Battle>(P->rt, self); battleReady(P->rt); int s = 0; P->life0 = ask<int>("GetLifePoint", s); log("battle started"); if (const char* p = getenv("ARK_PROF")) { static bool on; if (!on || !getenv("ARK_PROFALL")) profStart(p); on = true; } QueryPerformanceCounter(&P->t0); loadedWith(seedOf(P->job), P->dice && P->dice != dice()); if (wantFork(-1)) fork(); adopt(); seed(); }
    if (!P->frame && P->job.value("calls", false)) coverStart(); { int at = P->job.value("callsAt", -1); if (P->frame == at) coverStart(); else if (at >= 0 && P->frame == at + 1) { P->calls = coverStop(); return finish("CALLS"); } } if (!P->frame && P->job.contains("grab")) grabStart(P->job["grab"]); grabFrame(P->frame); operate();
  } catch (std::exception& e) { log("error at tick %d: %s", P->frame, e.what()); P->events.push_back({P->frame, "error", e.what()}); finish("ERROR"); }
  if (P->done) return oTick(self, m);
  P->inside = true; oTick(self, m); P->inside = false; meet(); P->frame++;
  if (P->paths) for (auto& [id, u] : P->units) if (u.foe && u.obj) if (void* t = mem<void*>(u.obj, O_->enemyTile); t != u.tile) { u.tile = t; Grid g = tileOf(t, u.obj); u.path.push_back({P->frame, g.row, g.col}); } // When each enemy reaches which tile
  static const J none = J::object(); const J& stop = P->job.contains("stop") ? P->job["stop"] : none;
  if (P->job.contains("inspect")) for (auto& n : P->job["inspect"]) if (n == P->frame) look();
  { static const char* c = getenv("ARK_CENSUS"); if (c && P->frame == atoi(c)) try { census(); } catch (std::exception& e) { log("census error %s", e.what()); } }
  if (P->result) finish("END"); else if (stop.contains("leak") && P->leaks >= stop["leak"].get<int>()) finish("LEAK"); else if (P->frame >= stop.value("tick", 30000)) finish("TICK"); else if (stop.value("empty", false) && nobody()) finish("EMPTY");
}
static void (*oFinish)(void*, int, bool, M); static void myFinish(void* self, int r, bool silent, M m) { if (P && P->bc == self && !P->done) { P->result = r; if (!P->inside) finish("END"); } oFinish(self, r, silent, m); }

void playHooks() {
  oSeed = (void (*)(O, M))hookM("Torappu.Battle.BattleController", "ResetSeed", 0, (void*)&mySeed);
  O_ = new Offsets; const char *bc = "Torappu.Battle.BattleController", *om = "Torappu.Battle.ObjectManager", *en = "Torappu.Battle.Entity";
  oTick = (Tick)hookM(bc, "OnTick", 0, (void*)&myTick); oFinish = (void (*)(void*, int, bool, M))hookM(bc, "_DoFinishGame", 2, (void*)&myFinish); oExit = (void (*)(void*, void*, void*, M))hookM(bc, "OnEnemyReachedExit", 2, (void*)&myExit);
  oRegister = (Reg)hookM(om, "Register", 1, (void*)&myRegister); oUnregister = (Reg)hookM(om, "Unregister", 1, (void*)&myUnregister); oApply = (bool (*)(void*, char*, bool, M))hookM(en, "ApplyModifier", 2, (void*)&myApply); oSkill = (void (*)(void*, M))hookM("Torappu.Battle.BasicSkill", "OnSkillStart", 0, (void*)&mySkill);
}
void playStart(const J& job) { delete P; P = new Play; P->job = job; }
bool playDone() { return P && P->done; }
// "pace" in a task: the length of each render frame of the real client (entry 0 is the leading frame); "phase": the time owed at the start, as a fraction of a logic frame. Input for comparisons only: following this rhythm makes logic and render frames interleave as in the recording
void paceNext() { // Called once per render frame to set the length of the next one
  if (!P || !P->bc || P->done || !P->job.contains("pace")) return; static const void* of; static size_t i; static M set = mth(cls("UnityEngine.Time"), "set_captureDeltaTime", 1); const J& v = P->job["pace"];
  double add = 0; if (of != P) { of = P; i = 0; float big = 1; inv(mth(cls("UnityEngine.Time"), "set_maximumDeltaTime", 1), nullptr, {&big}); double now = unbox<double>(scall("UnityEngine.Time", "get_timeAsDouble")), fix = unbox<double>(scall("UnityEngine.Time", "get_fixedTimeAsDouble")), dt = unbox<float>(scall("UnityEngine.Time", "get_fixedDeltaTime")); add = P->job.value("phase", 0.0) * dt - (now - fix); log("pace: owed %.5f, step %.9f, added %.5f", (now - fix) / dt, dt, add); }
  if (++i >= v.size()) return; float d = (float)(v[i].get<double>() + add); inv(set, nullptr, {&d});
  static int dbg = getenv("ARK_PACEDBG") ? 60 : 0; if (dbg-- > 0) log("frame %d finished tick %d, next frame %.5f", (int)i - 1, P->frame - 1, d);
}
bool playBegan() { return P && P->bc; }
J playResult() {
  J r = {{"result", P->why != "END" ? P->why : P->result == 1 ? "WIN" : "LOSE"}, {"life", P->life}, {"life_max", P->life0}, {"ticks", P->frame}, {"kills", P->kills}, {"leaks", P->leaks}, {"spawned", P->spawned}, {"ms", (int)P->ms}, {"events", P->events}}; J us = J::array(); auto one = [](double v) { return std::round(v * 10) / 10; };
  for (auto& [id, u] : P->units) if (!u.foe) us.push_back({{"id", u.id}, {"uid", id}, {"at", {u.at.row, u.at.col}}, {"from", u.born}, {"to", u.gone}, {"end", u.gone < 0 ? "ALIVE" : reason(u.reason)}, {"damage", one(u.dealt)}, {"heal", one(u.healed)}, {"taken", one(u.taken)}, {"kills", u.kills}, {"skills", u.skills}}); else if (P->foes || P->paths) { J e = {{"id", u.id}, {"uid", id}, {"from", u.born}, {"to", u.exit >= 0 ? u.exit : u.gone}, {"start", {u.at.row, u.at.col}}, {"end", u.exit >= 0 ? "REACH_EXIT" : u.gone < 0 ? "ALIVE" : reason(u.reason)}, {"taken", one(u.taken)}}; if (P->paths) e["path"] = u.path; r["enemies"].push_back(e); }
  r["units"] = us; if (!P->calls.empty()) r["calls"] = P->calls; if (!P->grab.is_null()) r["grab"] = P->grab; if (!P->panels.empty()) r["panels"] = P->panels; if (!P->rejected.empty()) r["rejected"] = P->rejected; if (!P->looks.empty()) r["inspect"] = P->looks;
  J left = J::array(); for (size_t i = 0; i < P->seq.size(); i++) if (!P->seq[i].au && !P->seq[i].done) left.push_back(i); if (!left.empty()) r["not_done"] = left; // Steps never done by the end
  return r;
}

int playFrame() { return P ? P->frame : -1; }
