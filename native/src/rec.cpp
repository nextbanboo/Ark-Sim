// Frame by frame recording in exactly the format of real client recordings (ported from trace/capture.cpp of battle_inspector).
#include "trace/trace_battle.h"
#include "trace/trace_input.h"
#include "trace/strict_fields.h"
#include "host.h"
#include "rec.h"
#include "play.h"
#include <bit>
#include <fstream>
#include <memory>
#include <tuple>
namespace observer::trace {
using Word = uintptr_t; using Call = Word (*)(Word, Word, Word, Word);
constexpr Word tickR = 0x662d60, sampleR = 0x643ca30; template <Word R> void* go;
struct Session { Runtime rt; Word base; Json job, script; fs::path out; std::string build; void* controller = nullptr; std::unique_ptr<Battle> battle; std::unique_ptr<Recording> run; int result = 0; bool inside = false, done = false; float delta = 0; };
static Session* S; thread_local Session* cur;
static bool start(void* self) {
  S->controller = self; S->battle = std::make_unique<Battle>(S->rt, self); battleReady(S->rt); S->delta = S->rt.unbox<float>(S->rt.invoke(S->rt.method(S->rt.find("UnityEngine", "Time"), "get_captureDeltaTime", 0), nullptr));
  if (S->job.contains("seed")) S->battle->reset_seed(S->job["seed"].get<int>(), S->job.value("map_seed", Json()).is_number() ? S->job["map_seed"].get<int>() : 0); return true; }
static void begin() { auto s = S->battle->snapshot(); if (!S->run) { auto i = S->battle->initial(s); i["capture_delta_bits"] = hex_word(std::bit_cast<uint32_t>(S->delta), 8); S->run = std::make_unique<Recording>(S->out, S->script, S->build, "supported_export", i); } S->run->begin(std::move(s)); S->run->subsystem("BattleController.OnTick"); }
static void finish() { auto f = S->battle->random_streams(); S->run->end(f); auto n = S->run->tick_number(); S->run->finish(S->result, f); S->run.reset(); S->battle.reset(); S->controller = nullptr; S->done = true; il2::log("played %llu ticks, result %d", (unsigned long long)n, S->result); }
static Word tick(Word self, Word info, Word c, Word d) {
  auto next = (Call)go<tickR>; if (S->done || (!S->controller && !start((void*)self))) return next(self, info, c, d);
  Word v = 0;
  try { cur = nullptr; if (S->run) S->run->end(S->battle->random_streams()); begin(); S->inside = true; cur = S; submit_inputs(*S->run, *S->battle); }
  catch (std::exception& e) { il2::log("error at tick %llu: %s", S->run ? (unsigned long long)S->run->tick_number() : 0, e.what()); quit(4); }
  v = next(self, info, c, d); S->inside = false; if (S->result) { cur = nullptr; finish(); } else S->run->after_on_tick_return(); return v;
}
static Word finishGame(Word self, Word r, Word silent, Word info) { auto next = (Call)go<0x66e250>; if (S->controller == (void*)self && S->run) { S->result = (int)r; S->run->event({{"kind", "finish"}, {"result", S->result}}); if (!S->inside) { cur = nullptr; finish(); } } return next(self, r, silent, info); }
static void levelEvents(void* self, int64_t dt, void* info) { auto next = (decltype(&levelEvents))go<0xd71f80>; if (!cur) return next(self, dt, info); cur->run->subsystem("LevelScriptEventManager.OnTick"); next(self, dt, info);
  if ((Word)__builtin_return_address(0) - S->base == 0x6634d8) { auto s = cur; cur = nullptr; s->run->begin_check_window(s->battle->observable_state(), s->battle->random_streams()); cur = s; } }
static bool replayMode(void* self, void* info) { auto next = (decltype(&replayMode))go<0x679950>; if (!cur) return next(self, info); if ((Word)__builtin_return_address(0) - S->base == 0x66354b) { auto s = cur; cur = nullptr; s->run->end_check_window(s->battle->observable_state(), s->battle->random_streams()); s->run->subsystem("BattleController.get_isAutoReplayOn"); cur = s; } return next(self, info); }
struct Float3 { float x, y, z; }; static Json bits(float v) { return hex_word(std::bit_cast<uint32_t>(v), 8); }
template <Word R, bool wrap, typename Result, typename... A> Result randomCall(void* self, A... a) {
  auto next = (Result (*)(void*, A...))go<R>; if (!cur) return next(self, a...); auto& s = *cur; void* src = self; if constexpr (wrap) src = s.rt.get<void*>(self, "m_random"); if (s.rt.klass_name(s.rt.checked_class(src)) != "Torappu.LegacyRandom") return next(self, a...);
  auto site = (Word)__builtin_return_address(0) - s.base; auto i = s.run->event({{"kind", R == sampleR ? "rng" : "rng_call"}, {"tick", s.run->tick_number()}, {"site", rva(site)}, {"method", rva(R)}, {"stream", s.battle->stream(src)}, {"before", s.battle->random_state(src)}});
  if constexpr (std::is_void_v<Result>) { next(self, a...); auto buf = std::get<0>(std::tuple(a...)); std::string b; auto n = s.rt.array_length(buf); for (size_t k = 0; k < n; k++) b += hex_word(strict_bytes<uint8_t>(buf, 0x20 + k), 2); s.run->result(i, "return", nullptr); s.run->result(i, "bytes", b); }
  else { const auto v = next(self, a...); if constexpr (std::is_same_v<Result, double>) s.run->result(i, "return_bits", hex_word(std::bit_cast<uint64_t>(v))); else if constexpr (std::is_same_v<Result, float>) s.run->result(i, "return_bits", bits(v)); else if constexpr (std::is_same_v<Result, Float3>) s.run->result(i, "return_bits", {bits(v.x), bits(v.y), bits(v.z)}); else if constexpr (std::is_same_v<Result, uint64_t>) s.run->result(i, "return_bits", {hex_word((uint32_t)v, 8), hex_word(v >> 32, 8)}); else s.run->result(i, "return", v); return v; }
}
template <Word R> void hook(void* f) { go<R> = hookAddr((void*)(S->base + R), f, rva(R).c_str()); }
template <Word R, bool wrap, typename Result, typename... A> void rnd() { hook<R>((void*)&randomCall<R, wrap, Result, A..., void*>); }
template <Word R> Word observe(Word a, Word b, Word c, Word d) {
  auto next = (Call)go<R>; if (!cur) return next(a, b, c, d); auto& s = *cur; auto& run = *s.run;
  if constexpr (R == 0x95ba10 || R == 0x95bb30) run.event({{"kind", R == 0x95ba10 ? "register" : "unregister"}, {"object", s.battle->event_object((void*)b)}});
  else if constexpr (R == 0x4bc1810 || R == 0x4bc1720 || R == 0x6a83870) run.event({{"kind", "emit"}, {"pool", s.rt.type(s.rt.class_type(s.rt.checked_class((void*)a)))}, {"event", (int32_t)b}, {"method", rva(R)}});
  else if constexpr (R == 0x6d2e70) { auto i = run.event({{"kind", "execute"}, {"op", strict_bytes<int>((void*)b)}}); auto r = next(a, b, c, d); run.result(i, "accepted", bool(r & 0xff)); return r; }
  else if constexpr (R == 0x73db90 || R == 0x73e150 || R == 0x73dfa0) run.event({{"kind", R == 0x73db90 ? "damage" : R == 0x73e150 ? "heal" : "elemental"}, {"object", s.battle->event_object((void*)a)}});
#define SUB(r, n) else if constexpr (R == r) run.subsystem(n);
  SUB(0x6b8c30, "BattleCostManager.UpdateCost") SUB(0x70c8d0, "Deck.OnFixedUpdate") SUB(0x95b5b0, "ObjectManager.OnFixedUpdate") SUB(0x95b7e0, "ObjectManager.OnLateFixedUpdate") SUB(0x8f43c0, "Map.OnFixedUpdate") SUB(0x6d2c00, "PlayerOperationQueue.Drain") SUB(0x692530, "ReplayController.Tick") SUB(0xd54c60, "ActionExecutorManager.Tick")
  SUB(0x675cc0, "BattleController._UpdateDelayToRecycleBuffContainer") SUB(0x691460, "CoroutineSimulator.SimulateTick") SUB(0xd498b0, "DialogController.OnTick") SUB(0x7b3d40, "GlobalEnvSystemController.Tick")
  return next(a, b, c, d);
}
template <Word... R> void listen() { (hook<R>((void*)&observe<R>), ...); }
}
using namespace observer::trace;
void sessionStart(const std::string& job, const std::string& out) {
  static bool hooked; delete S; S = new Session; S->base = (Word)il2::GA; S->job = read_script(job); S->script = S->job.at("script"); S->out = out; S->build = "814b3bc4344cc46df5d1e0b5817acb41510f46d22e611c509688e9829e660c81"; if (hooked) return; hooked = true;
  hook<0xd71f80>((void*)&levelEvents); hook<0x679950>((void*)&replayMode); rnd<sampleR, false, double>(); rnd<0x643c9e0, false, int>(); rnd<0x68615b0, false, int, int>(); rnd<0x68614b0, false, int, int, int>(); rnd<0x68613b0, false, void, void*>();
  rnd<0x94ae70, true, int>(); rnd<0x94add0, true, int, int>(); rnd<0x94af00, true, int, int, int>(); rnd<0x94ad40, true, double>(); rnd<0x94b6a0, true, float>(); rnd<0x94b370, true, int, int, int>(); rnd<0x94b430, true, float, float, float>(); rnd<0x94b4f0, true, double, double, double>(); rnd<0x94b2b0, true, int64_t, int64_t, int64_t>(); rnd<0x94aca0, true, bool, float>(); rnd<0x94ac00, true, bool, int64_t>(); rnd<0x94ab20, true, bool, void*, int, float, int>(); rnd<0x94afc0, true, uint64_t>(); rnd<0x94b050, true, uint64_t, uint64_t>(); rnd<0x94b0f0, true, uint64_t, uint64_t, uint64_t>(); rnd<0x94b1c0, true, Float3, Float3>();
  hook<0x66e250>((void*)&finishGame); listen<0x95ba10, 0x95bb30, 0x4bc1810, 0x4bc1720, 0x6a83870, 0x6d2e70, 0x6d2c00, 0x73db90, 0x73e150, 0x73dfa0, 0x6b8c30, 0x70c8d0, 0x95b5b0, 0x95b7e0, 0x8f43c0, 0x692530, 0xd54c60, 0x691460, 0xd498b0, 0x7b3d40, 0x675cc0>(); hook<tickR>((void*)&tick);
}
bool recordDone() { return S && S->done; }
