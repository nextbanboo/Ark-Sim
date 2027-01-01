// Sampling: pick some original functions and capture battle memory before and after they are really called, for checking the C# core function by function.
// Only changes are captured: walk the references from static fields and arguments, and write only what differs from last time. For the format see engine/tools/Check/GrabFile.cs
#include "il2.h"
#include "host.h"
#include "query.h"
#include "MinHook.h"
#include <cstring>
#include <map>
#include <set>
#include <unordered_map>
#include <unordered_set>
#include <vector>
#include <fstream>
#include <algorithm>
using namespace il2; using J = nlohmann::json;
#define Y(r,n,a) static r(*n)a = (r(*)a)GetProcAddress(GA, "il2cpp_" #n);
struct Fld { std::string name; int code; uint32_t type; int off; bool ref; uint32_t decl; };
struct Cls { K k; uint32_t id; uint8_t kind; int size; uint32_t elem; std::vector<Fld> f, st; std::vector<int> refs; std::vector<int> srefs; bool follow; uint8_t unity; char* sdata; int ssize; bool deleg, uni = false; std::vector<char> last; std::vector<std::pair<int, int>> hide, shide; bool hidden = false; };
struct Seen { uint32_t cls; uint32_t size; size_t at; uint32_t epoch; uint32_t unityHash; bool dirty = false, told = false, sure = false; uint16_t wait = 0; };
struct Fn { uint32_t rva; void* tramp; M m; uint32_t mid; int left; int seen; };
static FILE* out; static std::unordered_map<K, Cls*> classes; static std::vector<Cls*> order; static std::unordered_map<char*, Seen> seen; static std::vector<char> pool; static uint32_t epoch;
static std::vector<Fn> fns; static std::unordered_set<std::string> full; static std::unordered_map<M, uint32_t> mids; static bool armed, busy; static DWORD mainT; static int per, sample, limit; static size_t written;
template <class V> static void w(V v) { fwrite(&v, sizeof v, 1, out); written += sizeof v; } static void ws(const std::string& s0) { static const std::string none = "(type not recorded)"; bool g = false; { std::string lo = s0; for (char& c : lo) if (c >= 65 && c <= 90) c += 32; for (const char* w1 : {"anticheat", "codestage", "obscured", "decrypter", "cryptopubkey"}) g |= lo.find(w1) != std::string::npos; } const std::string& s = g ? none : s0; w<uint16_t>((uint16_t)s.size()); fwrite(s.data(), 1, s.size(), out); written += s.size(); } static void wb(const void* p, size_t n) { fwrite(p, 1, n, out); written += n; }
static int tcode(T t) { Y(int, type_get_type, (T)) return type_get_type(t); }
static std::string tn(T t) { char* s = type_get_name(t); std::string r = s; il2::free(s); return r; }
static int prim(int c) { switch (c) { case 2: case 4: case 5: return 1; case 3: case 6: case 7: return 2; case 8: case 9: case 12: return 4; default: return 8; } }
static bool isRefCode(int c) { return c == 0x0e || c == 0x12 || c == 0x1c || c == 0x1d || c == 0x14; }
static Cls* clsOf(K k);
// Fields protected by the anti-cheat are never recorded: they are not listed, objects they point to are not followed, and their bytes are written as 0. Samples contain neither names nor contents.
static bool guarded(T t) { std::string n = tn(t); for (const char* w : {"AntiCheat", "Obscured", "CodeStage"}) if (n.find(w) != std::string::npos) return true; return false; }
static int guardSize(T t) { int c = tcode(t); if (c == 0x11 || c == 0x15) { K k = class_from_type(t); if (class_is_valuetype(k)) return (int)class_value_size(k, nullptr); } return 8; }
static std::unordered_set<std::string> stops;
static bool wanted(K k) { if (guarded(class_get_type(k))) return false; // Classes in the skeleton plus a few system containers; for anything else only the address is stored
  if (!stops.empty() && stops.count(cname(k))) return false;
  for (K q = k; q; q = class_get_declaring_type(q)) { std::string n = cname(q); if (full.count(n)) return true; }
  std::string ns = class_get_namespace(k), n = class_get_name(k); if (K o = class_get_declaring_type(k)) { ns = class_get_namespace(o); n = class_get_name(o); }
  if (ns == "System.Collections.Generic") for (const char* a : {"List`1", "Dictionary`2", "HashSet`1", "Queue`1", "Stack`1", "LinkedList`1", "LinkedListNode`1", "KeyValuePair`2", "SortedList`2", "SortedDictionary`2", "SortedSet`1"}) if (n == a) return true;
  if (ns == "System") for (const char* a : {"String", "Nullable`1", "Tuple`2", "Tuple`3", "ValueTuple`2", "ValueTuple`3", "Int32", "Int64", "Single", "Boolean", "Double", "UInt32", "Byte", "Random"}) if (n == a) return true;
  return false;
}
static void layout(Cls* c) {
  Y(int, class_instance_size, (K)) Y(uint32_t, class_array_element_size, (K)) K k = c->k; int code = tcode(class_get_type(k)); c->hidden = guarded(class_get_type(k)); bool vt = class_is_valuetype(k); c->sdata = nullptr; c->ssize = 0; c->elem = 0; c->unity = 0; c->deleg = false;
  if (code == 0x1d || code == 0x14) { c->kind = code == 0x1d ? 3 : 4; K e = class_get_element_class(k); Cls* q = clsOf(e); c->elem = q->id; c->size = class_is_valuetype(e) ? (int)class_value_size(e, nullptr) : 8; c->follow = q->follow || q->unity || class_is_valuetype(e) || !strcmp(class_get_name(e), "Object"); return; }
  if (code == 0x0e) { c->kind = 5; c->size = 0; c->follow = true; return; }
  for (K q = k; q; q = class_get_parent(q)) { if (!strcmp(class_get_name(q), "MulticastDelegate") && q != k) { c->kind = 6; c->deleg = true; c->follow = true; c->size = 0; return; } std::string n = cname(q); if (n == "UnityEngine.GameObject") c->unity = 1; else if (n == "UnityEngine.Transform") c->unity = 2; else if (n == "UnityEngine.Component" && !c->unity) c->unity = 3; else if (n == "UnityEngine.Object" && !c->unity) c->unity = 4; }
  c->kind = class_is_enum(k) ? 2 : vt ? 1 : 0; c->follow = wanted(k); c->size = vt ? (int)class_value_size(k, nullptr) : class_instance_size(k); if (c->kind == 2) { void* i = nullptr; F f; while ((f = class_get_fields(k, &i))) if (!(field_get_flags(f) & 0x10)) c->f.push_back({"value__", tcode(field_get_type(f)), 0, 0, false, 0}); return; }
  if (!c->follow && !c->unity) return;
  for (K q = k; q; q = class_get_parent(q)) { { void* gi = nullptr; F gf; while ((gf = class_get_fields(q, &gi))) { int gl = field_get_flags(gf); if (gl & 0x40) continue; T gt = field_get_type(gf); if (!guarded(gt)) continue; bool gs = gl & 0x10; if (gs && q != k) continue; int at = (int)field_get_offset(gf); if (!gs && vt) at -= 16; if (at >= 0) (gs ? c->shide : c->hide).push_back({at, guardSize(gt)}); } }
    bool own = q == k || wanted(q) || !strcmp(class_get_namespace(q), "UnityEngine") || !strcmp(class_get_namespace(q), "System"); if (!own) continue; void* i = nullptr; F f; while ((f = class_get_fields(q, &i))) { int fl = field_get_flags(f); if (fl & 0x40) continue; const char* n = field_get_name(f); if (!strncmp(n, "__Hotfix", 8) || !strncmp(n, "_c__Hotfix", 10)) continue; bool st = fl & 0x10; if (st && q != k) continue; T t = field_get_type(f); if (guarded(t)) continue; int code = tcode(t); K fk = class_from_type(t); Fld x{n, code, 0, (int)field_get_offset(f), isRefCode(code) || (code == 0x15 && !class_is_valuetype(fk)), 0}; if (!st && vt) x.off -= 16; if (st && x.off < 0) continue; // Thread static
      x.type = clsOf(fk)->id; x.decl = q == k ? 0 : clsOf(q)->id; (st ? c->st : c->f).push_back(x); } }
  Y(int, class_get_flags, (K)) c->uni = (class_get_flags(k) & 0x18) == 0x10; // A union: reference and number overlap and cannot be told apart, so it is not followed
  std::function<void(std::vector<Fld>&, int, std::vector<int>&)> flat = [&](std::vector<Fld>& v, int base, std::vector<int>& r) { for (auto& x : v) { if (x.ref) r.push_back(base + x.off); else if (x.code == 0x11 || x.code == 0x15) { Cls* q = order[x.type - 1]; if (q->kind == 1 && !q->uni) flat(q->f, base + x.off, r); } } };
  if (!c->uni) flat(c->f, 0, c->refs); flat(c->st, 0, c->srefs);
  Y(void*, class_get_static_field_data, (K)) if (!c->st.empty()) { c->sdata = (char*)class_get_static_field_data(k); for (auto& x : c->st) { Cls* q = x.type ? order[x.type - 1] : nullptr; int z = x.ref ? 8 : (x.code == 0x11 || x.code == 0x15) && q ? q->size : prim(x.code); c->ssize = std::max(c->ssize, x.off + z); } }
}
static Cls* clsOf(K k) {
  auto it = classes.find(k); if (it != classes.end()) return it->second; Cls* c = new Cls{}; c->k = k; order.push_back(c); c->id = (uint32_t)order.size(); classes[k] = c; layout(c); K p = class_get_parent(k); uint32_t pid = p ? clsOf(p)->id : 0;
  w<uint8_t>('C'); w<uint32_t>(c->id); ws(tn(class_get_type(k))); ws(cname(k)); w<uint8_t>(c->kind); w<uint8_t>(c->follow); w<uint8_t>(c->unity); w<uint32_t>(pid); w<uint32_t>(c->elem); w<uint32_t>(c->size); w<uint16_t>((uint16_t)(c->f.size() + c->st.size()));
  for (int s = 0; s < 2; s++) for (auto& x : s ? c->st : c->f) { ws(x.name); w<uint8_t>((uint8_t)x.code); w<uint32_t>(x.type); w<int32_t>(x.off); w<uint8_t>((uint8_t)s); w<uint32_t>(x.decl); }
  return c;
}
static uint32_t mid(M m) { auto it = mids.find(m); if (it != mids.end()) return it->second; K k = method_get_class(m); uint32_t c = clsOf(k)->id; uint32_t id = (uint32_t)mids.size() + 1; mids[m] = id; w<uint8_t>('M'); w<uint32_t>(id); w<uint32_t>(c); ws(method_get_name(m)); void* a = addr(m); w<uint32_t>(a ? (uint32_t)((char*)a - (char*)GA) : 0); w<uint8_t>((method_get_flags(m, nullptr) & 0x10) != 0); int n = method_get_param_count(m); w<uint8_t>((uint8_t)n); for (int i = 0; i < n; i++) ws(tn(method_get_param(m, i))); ws(tn(method_get_return_type(m))); return id; }
// ---------- the engine-side half of Unity objects ----------
struct V3 { float x, y, z; }; struct V4 { float x, y, z, w; };
template <class F> static F ic(const char* n) { F f = (F)resolve_icall(n); if (!f) log("grab: no %s", n); return f; }
struct UnityState { uint8_t kind, a, b; int32_t layer; char *go, *parent; V3 lp; V4 lr; V3 ls; int32_t kids; uint32_t kidHash; };
static void* (*kid)(void*, int);
static void unityOf(char* o, Cls* c, UnityState& u) {
  static auto act = ic<bool (*)(void*)>("UnityEngine.GameObject::get_activeSelf"), hier = ic<bool (*)(void*)>("UnityEngine.GameObject::get_activeInHierarchy"); static auto lay = ic<int (*)(void*)>("UnityEngine.GameObject::get_layer"); static auto gtr = ic<void* (*)(void*)>("UnityEngine.GameObject::get_transform"); static auto cgo = ic<void* (*)(void*)>("UnityEngine.Component::get_gameObject"); static auto en = ic<bool (*)(void*)>("UnityEngine.Behaviour::get_enabled"); static auto par = ic<void* (*)(void*)>("UnityEngine.Transform::GetParent");
  static auto lp = ic<void (*)(void*, V3*)>("UnityEngine.Transform::get_localPosition_Injected"), ls = ic<void (*)(void*, V3*)>("UnityEngine.Transform::get_localScale_Injected"); static auto lr = ic<void (*)(void*, V4*)>("UnityEngine.Transform::get_localRotation_Injected"); static K beh = cls("UnityEngine.Behaviour");
  static auto kc = ic<int (*)(void*)>("UnityEngine.Transform::get_childCount"); if (!kid) kid = ic<void* (*)(void*, int)>("UnityEngine.Transform::GetChild");
  memset(&u, 0, sizeof u); u.kind = c->unity; if (!*(void**)(o + 16)) { u.kind = 0; return; } if (c->unity == 1) { char* n = *(char**)(o + 16); if (!*(char**)(n + 0x30) || !*(char**)(*(char**)(n + 0x30) + 8)) { u.kind = 0; return; } } if (c->unity == 2 && !*(char**)(*(char**)(o + 16) + 0x38)) { u.kind = 0; return; } /* not in the hierarchy yet */
  if (c->unity == 1) { u.a = act(o); u.b = hier(o); u.layer = lay(o); u.parent = (char*)gtr(o); } else if (c->unity == 2) { u.go = (char*)cgo(o); u.parent = (char*)par(o); lp(o, &u.lp); lr(o, &u.lr); ls(o, &u.ls); u.kids = kc(o); u.kidHash = 0; for (int i = 0; i < u.kids; i++) u.kidHash = u.kidHash * 31 + (uint32_t)((uint64_t)kid(o, i) >> 4); } else if (c->unity == 3) { u.go = (char*)cgo(o); u.a = class_is_assignable_from(beh, c->k) ? en(o) : 1; }
}
static uint32_t hashOf(const void* p, size_t n) { uint32_t h = 2166136261u; for (size_t i = 0; i < n; i++) h = (h ^ ((const uint8_t*)p)[i]) * 16777619u; return h | 1; }
static std::vector<char*> comps(char* go) { // All components on an object, asked only the first time it is seen
  static K ck = cls("UnityEngine.Component"); static O ty = keep(type_get_object(class_get_type(ck))); static M m = mth(cls("UnityEngine.GameObject"), "GetComponents", 1, "System.Type"); std::vector<char*> r; O ex = nullptr; void* a[] = {ty}; O arr = runtime_invoke(m, go, a, &ex); if (ex || !arr) return r; int n = array_length(arr); for (int i = 0; i < n; i++) if (char* p = ((char**)((char*)arr + 32))[i]) r.push_back(p); return r;
}
// ---------- looking only at written pages ----------
struct Heap { char* p; size_t n; }; static Heap heaps[8192]; static volatile LONG nHeap; static decltype(&VirtualAlloc) oVA; static std::unordered_map<uint64_t, std::vector<char*>> pages; static std::vector<char*> live; static bool delta, verify; static double msScan, msLive, msWalk; static size_t nDirty, nCap;
static LPVOID WINAPI myVA(LPVOID a, SIZE_T n, DWORD t, DWORD p) { // Turn on write watching when the GC heap is allocated
  char* r = (char*)__builtin_return_address(0); static char* g0; static size_t gn; if (!g0) if (HMODULE h = GetModuleHandleA("GameAssembly.dll")) { gn = ((IMAGE_NT_HEADERS*)((char*)h + ((IMAGE_DOS_HEADER*)h)->e_lfanew))->OptionalHeader.SizeOfImage; g0 = (char*)h; }
  bool w = g0 && r >= g0 && r < g0 + gn && (t & MEM_RESERVE); LPVOID q = oVA(a, n, w ? t | MEM_WRITE_WATCH : t, p); if (w && q) { LONG i = InterlockedIncrement(&nHeap) - 1; if (i < 8192) heaps[i] = {(char*)q, n}; } return q;
}
void grabWatch() { if (getenv("ARK_GRABWATCH")) hookInto((void**)&oVA, (void*)GetProcAddress(GetModuleHandleA("kernel32.dll"), "VirtualAlloc"), (void*)&myVA, "VirtualAlloc"); }
static double nowT() { LARGE_INTEGER a, f; QueryPerformanceCounter(&a); QueryPerformanceFrequency(&f); return 1000.0 * a.QuadPart / f.QuadPart; }
static void note(char* o, size_t n) { if (!oVA) return; for (uint64_t p = (uint64_t)o >> 12, e = ((uint64_t)o + (n ? n - 1 : 0)) >> 12; p <= e; p++) pages[p].push_back(o); }
static bool inScene(char* o, int kind) { // Prefabs are in no scene and do not change, so they need no watching
  static auto cgo = ic<void* (*)(void*)>("UnityEngine.Component::get_gameObject"); static auto sc = ic<void (*)(void*, int*)>("UnityEngine.GameObject::get_scene_Injected"); if (!*(void**)(o + 16)) return false; static auto gtr = ic<void* (*)(void*)>("UnityEngine.GameObject::get_transform"); void* g = kind == 1 ? o : cgo(o); int h = 0; char* n = g ? *(char**)((char*)g + 16) : nullptr; if (n && *(char**)(n + 0x30) && *(char**)(*(char**)(n + 0x30) + 8)) { char* t = (char*)gtr(g); if (t && *(void**)(t + 16) && *(char**)(*(char**)(t + 16) + 0x38)) sc(g, &h); } /* +0x30: component table, not there yet on an object that was just created */ return h != 0;
}
static void blank(Cls* c, char* p, int base, int room) { // Zero the bytes to be hidden in a struct like c
  if (c->hidden) { memset(p + base, 0, room); return; } for (auto& [at, n] : c->hide) memset(p + base + at, 0, n);
  for (auto& x : c->f) if (x.code == 0x11 || x.code == 0x15) { Cls* q = order[x.type - 1]; if (q->kind == 1 && q != c) blank(q, p, base + x.off, q->size); }
}
static std::vector<char> clean;
static void wo(Cls* c, const char* o, size_t n) { // Write an object
  clean.assign(o, o + n); char* p = clean.data(); if (c->kind == 0) blank(c, p, 0, (int)n); else if (c->kind == 1) blank(c, p, 16, (int)n - 16); else if (c->kind == 3 || c->kind == 4) { Cls* e = order[c->elem - 1]; if (e->hidden) memset(p + 32, 0, n - 32); else if (e->kind == 1) for (size_t i = 32; i + c->size <= n; i += c->size) blank(e, p, (int)i, c->size); } wb(p, n);
}
static void wv(T t, const char* v, size_t n) { // Write an argument or return value
  if (guarded(t)) { clean.assign(n, 0); wb(clean.data(), n); return; } int c = tcode(t); if ((c == 0x11 || c == 0x15) && class_is_valuetype(class_from_type(t))) { Cls* q = clsOf(class_from_type(t)); if (q->kind == 1 && n >= (size_t)q->size) { clean.assign(v, v + n); blank(q, clean.data(), 0, (int)n); wb(clean.data(), n); return; } } wb(v, n);
}
// ---------- walking ----------
static std::vector<char*> todo; static std::vector<Cls*> statics; static size_t nObj;
static void push(char* p) { if (p) todo.push_back(p); }
static void tellUnity(char* o, Cls* c, Seen& e, bool first);
// out parameters and uninitialised structs may hold leftovers from the stack that are not objects. A class struct stores its own address in one slot, which is used to recognise it
static bool isClass(K k) { return !((uint64_t)k & 7) && (uint64_t)k > 0x10000 && !IsBadReadPtr(k, 0x100) && *(K*)((char*)k + 0x78) == k; }
static void walk() {
  while (!todo.empty()) {
    char* o = todo.back(); todo.pop_back(); K k = *(K*)o; if (!k || !classes.count(k) && !isClass(k)) { static int n = 0; if (n++ < 5) log("grab: after sample %d a reference points to a non-object %p (class %p), skipped", sample, o, k); continue; } auto it = seen.find(o); bool fresh = it == seen.end(); if (!fresh && (it->second.epoch == epoch || (delta && !it->second.dirty && order[it->second.cls - 1]->k == k))) continue; Cls* c = fresh ? clsOf(k) : order[it->second.cls - 1]; if (!fresh && c->k != k) { fresh = true; c = clsOf(k); } nObj++;
    if (c->deleg) { // Delegate: target plus method
      std::vector<std::pair<char*, M>> v; static F fd = fld(cls("System.MulticastDelegate"), "delegates"), ft = fld(cls("System.Delegate"), "m_target"), fm = fld(cls("System.Delegate"), "method"); auto one = [&](char* d) { v.push_back({*(char**)(d + field_get_offset(ft)), *(M*)(d + field_get_offset(fm))}); };
      char* arr = *(char**)(o + field_get_offset(fd)); if (arr) for (int i = 0, n = array_length((O)arr); i < n; i++) one(((char**)(arr + 32))[i]); else one(o); uint32_t h = hashOf(v.data(), v.size() * 16); for (auto& [t, m] : v) push(t);
      if (fresh || it->second.unityHash != h) { std::vector<uint32_t> ids; for (auto& [t, m] : v) ids.push_back(m ? mid(m) : 0); w<uint8_t>('D'); w<uint64_t>((uint64_t)o); w<uint32_t>(c->id); w<uint16_t>((uint16_t)v.size()); for (size_t i = 0; i < v.size(); i++) { w<uint64_t>((uint64_t)v[i].first); w<uint32_t>(ids[i]); } } if (fresh) note(o, 128); seen[o] = {c->id, 0, 0, epoch, h}; continue; }
    if (!c->follow && !c->unity) { if (fresh) { w<uint8_t>('Z'); w<uint64_t>((uint64_t)o); w<uint32_t>(c->id); note(o, 16); const char* kn = class_get_name(k); if (!strcmp(kn, "RuntimeType")) { if (T ty = *(T*)(o + 16)) { w<uint8_t>('N'); w<uint64_t>((uint64_t)o); ws(tn(ty)); } } else if (!strcmp(kn, "MonoField") || !strcmp(kn, "RuntimeFieldInfo")) { static F fn = fld(k, "name"), fk = fld(k, "klass"); O z = *(O*)(o + field_get_offset(fn)); K dk = *(K*)(o + field_get_offset(fk)); if (z && dk) { w<uint8_t>('N'); w<uint64_t>((uint64_t)o); ws(cname(dk) + "::" + text(z)); } } /* a field obtained by reflection: record which one */ } seen[o] = {c->id, 0, 0, epoch, 0}; continue; }
    if (c->kind == 0 && !c->size) { Y(int, class_instance_size, (K)) c->size = class_instance_size(k); } // It was not initialised when the class was recorded, so its size was 0
    size_t n = c->size; if (c->kind == 5) n = 20 + 2 * string_length((O)o); else if (c->kind == 3 || c->kind == 4) n = 32 + (size_t)array_length((O)o) * c->size; else if (c->kind == 1 || c->kind == 2) n = 16 + c->size; if (n > (64u << 20)) fail("implausible object size %s", cname(k).c_str());
    if (!fresh && it->second.size != n) fresh = true;
    if (verify && (fresh || memcmp(pool.data() + it->second.at, o, n))) log("   missed: %s %s %p", fresh ? il2::tr("new") : il2::tr("changed"), cname(k).c_str(), o);
    if (fresh || memcmp(pool.data() + it->second.at, o, n)) { w<uint8_t>('O'); w<uint64_t>((uint64_t)o); w<uint32_t>(c->id); w<uint32_t>((uint32_t)n); wo(c, o, n); if (c->kind == 4) { int64_t* b = *(int64_t**)(o + 16); w<uint8_t>('B'); w<uint64_t>((uint64_t)o); w<int32_t>((int)b[0]); w<int32_t>((int)b[2]); }
      size_t at = fresh ? pool.size() : it->second.at; if (fresh) { pool.resize(at + n); note(o, n); } memcpy(pool.data() + at, o, n); uint32_t uh = fresh ? 0 : it->second.unityHash; if (fresh) { seen[o] = {c->id, (uint32_t)n, at, epoch, uh}; it = seen.find(o); } }
    it->second.epoch = epoch; it->second.dirty = false;
    if (fresh && c->unity && *(void**)(o + 16)) { static auto of = ic<int (*)()>("UnityEngine.Object::GetOffsetOfInstanceIDInCPlusPlusObject"); static int at = of ? of() : -1; if (at >= 0) { w<uint8_t>('I'); w<uint64_t>((uint64_t)o); w<int32_t>(*(int32_t*)(*(char**)(o + 16) + at)); } } // Instance id
    if (fresh && (c->unity == 1 || c->unity == 4) && *(void**)(o + 16)) { static auto gn = ic<O (*)(void*)>("UnityEngine.Object::GetName"); if (gn) if (O z = gn(o)) { std::string t = text(z); w<uint8_t>('N'); w<uint64_t>((uint64_t)o); ws(t.size() > 500 ? t.substr(0, 500) : t); } } // The name lives in the engine half
    if (c->unity && fresh && c->unity < 4 && oVA) { if (!delta && !inScene(o, c->unity)) {} else live.push_back(o); }
    if (c->unity && (!delta || fresh)) tellUnity(o, c, it->second, !it->second.unityHash);
    if (c->kind == 0) for (int r : c->refs) push(*(char**)(o + r)); else if (c->kind == 1) for (int r : c->refs) push(*(char**)(o + 16 + r));
    else if (c->kind == 3 || c->kind == 4) { Cls* e = order[c->elem - 1]; int len = array_length((O)o); if (!class_is_valuetype(e->k)) for (int i = 0; i < len; i++) push(((char**)(o + 32))[i]); else if (!e->refs.empty()) for (int i = 0; i < len; i++) for (int r : e->refs) push(*(char**)(o + 32 + (size_t)i * c->size + r)); }
  }
}
// Data of the 2D physics half (recorded only in per-frame mode): collider shapes, body velocity and whether it sleeps
static bool every; static std::unordered_map<char*, uint32_t> physSeen; static char* scene2d; static void w_(char tag, const std::string& b) { w<uint8_t>((uint8_t)tag); w<uint32_t>((uint32_t)b.size()); wb(b.data(), b.size()); }
// 'Y': the physics engine's own bookkeeping (memory layout of UnityPlayer 2021.3.39f1): bounding box tree, awake bodies, contact list, collision list. C# starts from it and compares with it every frame
static void tellWorld() {
  if (!scene2d) return; std::string b; auto put = [&](auto v) { b.append((char*)&v, sizeof v); }; char *w = *(char**)(scene2d + 8), *cm = w + 0x192a8; auto i4 = [](char* p) { return *(int*)p; }; auto p8 = [](char* p) { return *(char**)p; };
  static std::vector<std::string> old; static uint32_t hc, hk; static bool first = true; char* nodes = p8(cm + 8); int cap = i4(cm + 0x14); if ((int)old.size() < cap) old.resize(cap);
  put(i4(cm)); put(i4(cm + 0x10)); put(cap); put(i4(cm + 0x18)); size_t at = b.size(); put(0); int ch = 0;
  for (int i = 0; i < cap; i++) { char* n = nodes + i * 40; std::string r(n, 16); r.append(n + 0x18, 16); char* u = p8(n + 0x10); uint64_t k = i4(n + 0x24) == 0 && u ? (uint64_t)p8(p8(u + 0x10) + 0x50) : 0; r.append((char*)&k, 8); if (r == old[i]) continue; old[i] = r; put(i); b += r; ch++; } memcpy(&b[at], &ch, 4);
  { char* a = p8(w + 0x19398); int n = i4(w + 0x193a8); put(n); for (int i = 0; i < n; i++) { char* d = p8(a + i * 8); put((uint64_t)p8(d + 0xc0)); put((uint8_t)i4(d)); put(*(uint16_t*)(d + 4)); put(*(float*)(d + 0xb4)); } }
  { std::string c; for (int k = 0; k < 2; k++) { char* a = p8(cm + (k ? 0xb8 : 0x98)); int n = i4(cm + (k ? 0xc8 : 0xa8)); c.append((char*)&n, 4); for (int i = 0; i < n; i++) { char* t = p8(a + i * 8); uint64_t x = (uint64_t)p8(p8(t + 0x60) + 0x50), y = (uint64_t)p8(p8(t + 0x68) + 0x50); c.append((char*)&x, 8); c.append((char*)&y, 8); c.append(t + 8, 4); } } int n = 0; std::string l; for (char* t = p8(cm + 0x78); t; t = p8(t + 0x18), n++) { int x = i4(t + 0x124) | (i4(t + 8) & 0x80 ? 1 << 30 : 0); l.append((char*)&x, 4); } c.append((char*)&n, 4); c += l;
    uint32_t h = hashOf(c.data(), c.size()); put((uint8_t)(first || h != hc)); if (first || h != hc) b += c; hc = h; }
  { std::string c; char* k = p8(scene2d + 0x28); char* a = p8(k + 0x28); int n = i4(k + 0x38); c.append((char*)&n, 4); for (int i = 0; i < n; i++) { char* t = p8(a + i * 8); c.append(t + 0x50, 16); c.append(t + 0x20, 8); c.append(t + 0x60, 3); } uint32_t h = hashOf(c.data(), c.size()); put((uint8_t)(first || h != hk)); if (first || h != hk) b += c; hk = h; }
  put((uint8_t)first); if (first) { int n = 0; for (char* d = p8(w + 0x19380); d; d = p8(d + 0x68)) n++; put(n); for (char* d = p8(w + 0x19380); d; d = p8(d + 0x68)) { put((uint64_t)p8(d + 0xc0)); int m = 0; for (char* f = p8(d + 0x70); f; f = p8(f + 0x18)) m++; put(m); for (char* f = p8(d + 0x70); f; f = p8(f + 0x18)) put((uint64_t)p8(f + 0x50)); } put(i4(w + 0x192a0)); put(i4(cm + 0x60)); }
  first = false; w_('Y', b);
}
static void tellPhys(char* o, Cls* c) {
  Y(bool, class_is_subclass_of, (K, K, bool));
  static std::unordered_map<K, int> kinds; auto it = kinds.find(c->k); if (it == kinds.end()) { int q = 0; auto is = [&](const char* n) { K b = cls(n); return b && class_is_subclass_of(c->k, b, false); }; if (is("UnityEngine.CircleCollider2D")) q = 1; else if (is("UnityEngine.BoxCollider2D")) q = 2; else if (is("UnityEngine.PolygonCollider2D")) q = 3; else if (is("UnityEngine.CapsuleCollider2D")) q = 6; else if (is("UnityEngine.Collider2D")) q = 4; else if (is("UnityEngine.Rigidbody2D")) q = 5; it = kinds.emplace(c->k, q).first; }
  int q = it->second; if (!q || !*(void**)(o + 16)) return; if (q != 5 && !scene2d) scene2d = *(char**)(*(char**)(o + 16) + 0xd8); char b[1024]; size_t n = 0; auto put = [&](auto v) { memcpy(b + n, &v, sizeof v); n += sizeof v; }; struct V2 { float x, y; };
  if (q != 5) { static auto tr = ic<bool (*)(void*)>("UnityEngine.Collider2D::get_isTrigger"); static auto of = ic<void (*)(void*, V2*)>("UnityEngine.Collider2D::get_offset_Injected"); static auto rb = ic<void* (*)(void*)>("UnityEngine.Collider2D::get_attachedRigidbody"); static auto ra = ic<float (*)(void*)>("UnityEngine.CircleCollider2D::get_radius"); static auto si = ic<void (*)(void*, V2*)>("UnityEngine.BoxCollider2D::get_size_Injected"); static auto er = ic<float (*)(void*)>("UnityEngine.BoxCollider2D::get_edgeRadius");
    V2 v{}; put((uint8_t)tr(o)); of(o, &v); put(v); V2 z{}; if (q == 1) z.x = ra(o); if (q == 2) si(o, &z); if (q == 6) { static auto cs = ic<void (*)(void*, V2*)>("UnityEngine.CapsuleCollider2D::get_size_Injected"); cs(o, &z); } put(z); put(q == 2 ? er(o) : 0.f); void* r = rb(o); push((char*)r); put((uint64_t)r); if (q == 6) { static auto cd = ic<int (*)(void*)>("UnityEngine.CapsuleCollider2D::get_direction"); put((uint8_t)cd(o)); } if (q == 3) { static auto pt = ic<O (*)(void*)>("UnityEngine.PolygonCollider2D::get_points"); O a = pt(o); int m = std::min<int>(array_length(a), 100); put((uint16_t)m); for (int i = 0; i < m; i++) put(((V2*)((char*)a + 32))[i]); } static auto fr = ic<float (*)(void*)>("UnityEngine.Collider2D::get_friction"), bo = ic<float (*)(void*)>("UnityEngine.Collider2D::get_bounciness"); put(fr(o)); put(bo(o)); }
  else { static auto bt = ic<int (*)(void*)>("UnityEngine.Rigidbody2D::get_bodyType"), sm = ic<int (*)(void*)>("UnityEngine.Rigidbody2D::get_sleepMode"), cn = ic<int (*)(void*)>("UnityEngine.Rigidbody2D::get_constraints"); static auto si = ic<bool (*)(void*)>("UnityEngine.Rigidbody2D::get_simulated"), sl = ic<bool (*)(void*)>("UnityEngine.Rigidbody2D::IsSleeping"), fk = ic<bool (*)(void*)>("UnityEngine.Rigidbody2D::get_useFullKinematicContacts"); static auto ve = ic<void (*)(void*, V2*)>("UnityEngine.Rigidbody2D::get_velocity_Injected"); static auto av = ic<float (*)(void*)>("UnityEngine.Rigidbody2D::get_angularVelocity"), ma = ic<float (*)(void*)>("UnityEngine.Rigidbody2D::get_mass"), dr = ic<float (*)(void*)>("UnityEngine.Rigidbody2D::get_drag"), ad = ic<float (*)(void*)>("UnityEngine.Rigidbody2D::get_angularDrag"), gs = ic<float (*)(void*)>("UnityEngine.Rigidbody2D::get_gravityScale"); static auto at = ic<int (*)(void*, O)>("UnityEngine.Rigidbody2D::GetAttachedCollidersArray_Internal");
    static O arr = nullptr; if (!arr) { arr = array_new(cls("UnityEngine.Collider2D"), 64); gchandle_new(arr, true); } V2 v{}; ve(o, &v); put((uint8_t)bt(o)); put((uint8_t)sm(o)); put((uint8_t)si(o)); put((uint8_t)sl(o)); put((uint8_t)fk(o)); put((int32_t)cn(o)); put(v); put(av(o)); put(ma(o)); put(dr(o)); put(ad(o)); put(gs(o)); { static auto cm = ic<void (*)(void*, V2*)>("UnityEngine.Rigidbody2D::get_centerOfMass_Injected"); static auto in = ic<float (*)(void*)>("UnityEngine.Rigidbody2D::get_inertia"); V2 c{}; cm(o, &c); put(c); put(in(o)); } int m = std::min(at(o, arr), 64); put((uint16_t)m); for (int i = 0; i < m; i++) { char* k = ((char**)((char*)arr + 32))[i]; push(k); put((uint64_t)k); } static auto dm = ic<int (*)(void*)>("UnityEngine.Rigidbody2D::get_collisionDetectionMode"); put((uint8_t)dm(o)); }
  uint32_t h = hashOf(b, n); auto& old = physSeen[o]; if (old == h) return; old = h; w<uint8_t>('P'); w<uint64_t>((uint64_t)o); w<uint8_t>((uint8_t)q); w<uint16_t>((uint16_t)n); wb(b, n);
}
// 'a': which clips an Animation component has and how long each is. The data is in the engine half and is needed for mesh units created mid-battle
static void tellClips(char* o, Cls* c) {
  static K a = cls("UnityEngine.Animation"); static std::unordered_set<char*> told; if (c->k != a || !*(void**)(o + 16) || !told.insert(o).second) return;
  static auto cnt = ic<int (*)(void*)>("UnityEngine.Animation::GetStateCount"); static auto at = ic<O (*)(void*, int)>("UnityEngine.Animation::GetStateAtIndex"); static auto nm = ic<O (*)(void*)>("UnityEngine.AnimationState::get_name"); static auto ln = ic<float (*)(void*)>("UnityEngine.AnimationState::get_length"); if (!cnt || !at || !nm || !ln) return;
  int n = cnt(o); std::vector<std::pair<std::string, float>> v; for (int i = 0; i < n; i++) if (O s = at(o, i)) v.push_back({text(nm(s)), ln(s)});
  w<uint8_t>('a'); w<uint64_t>((uint64_t)o); w<uint16_t>((uint16_t)v.size()); for (auto& [t, l] : v) { ws(t); w<float>(l); }
}
static void tellUnity(char* o, Cls* c, Seen& e, bool first) {
  if (every) { tellPhys(o, c); tellClips(o, c); }
  UnityState u; unityOf(o, c, u); uint32_t h = hashOf(&u, sizeof u); if (h == e.unityHash) return; if (verify) log("   missed: Unity state %s %p", cname(c->k).c_str(), o); push(u.go); push(u.parent); std::vector<char*> cs; if (!e.told && u.kind == 1) { cs = comps(o); auto it = seen.find(o); if (it != seen.end()) it->second.told = true; } for (char* p : cs) push(p);
  w<uint8_t>('U'); w<uint64_t>((uint64_t)o); w<uint8_t>(u.kind); if (u.kind == 1) { w(u.a); w(u.b); w(u.layer); w<uint64_t>((uint64_t)u.parent); w<uint16_t>((uint16_t)cs.size()); for (char* p : cs) w<uint64_t>((uint64_t)p); } else if (u.kind == 2) { w<uint64_t>((uint64_t)u.go); w<uint64_t>((uint64_t)u.parent); w(u.lp); w(u.lr); w(u.ls); w<uint16_t>((uint16_t)u.kids); for (int i = 0; i < u.kids; i++) { char* q = (char*)kid(o, i); push(q); w<uint64_t>((uint64_t)q); } } else if (u.kind == 3) { w<uint64_t>((uint64_t)u.go); w(u.a); } seen[o].unityHash = h;
}
static void scan() { // Compare each object on written pages with what was recorded last
  static std::vector<void*> buf(1 << 16); static std::vector<char*> cand; cand.clear(); double t0 = nowT();
  for (int i = 0, m = std::min<int>(nHeap, 8192); i < m; i++) for (;;) { ULONG_PTR c = buf.size(); DWORD g; if (GetWriteWatch(WRITE_WATCH_FLAG_RESET, heaps[i].p, heaps[i].n, buf.data(), &c, &g)) { static int once = 0; if (!once++) log("grab: cannot read written pages %lu (%p %zx)", GetLastError(), heaps[i].p, heaps[i].n); break; } nDirty += c; for (size_t k = 0; k < c; k++) { auto it = pages.find((uint64_t)buf[k] >> 12); if (it != pages.end()) cand.insert(cand.end(), it->second.begin(), it->second.end()); } if (c < buf.size()) break; }
  for (char* o : cand) { auto it = seen.find(o); if (it == seen.end()) continue; if (*(K*)o != order[it->second.cls - 1]->k) { seen.erase(it); continue; } it->second.dirty = true; push(o); } double t1 = nowT(); msScan += t1 - t0;
  size_t k = 0; for (char* o : live) { auto it = seen.find(o); if (it == seen.end()) continue; Cls* c = order[it->second.cls - 1]; if (*(K*)o != c->k) continue; tellUnity(o, c, it->second, false); auto j = seen.find(o); if (!j->second.sure) { if (inScene(o, c->unity)) j->second.sure = true; else if (++j->second.wait > 400) continue; } live[k++] = o; } live.resize(k); msLive += nowT() - t1;
}
static void warm();
static void capture(std::initializer_list<char*> more, const std::vector<char*>& extra) {
  epoch++; nObj = 0; nCap++; if (delta) scan();
  for (Cls* c : statics) { if (!c->sdata) { Y(void*, class_get_static_field_data, (K)) c->sdata = (char*)class_get_static_field_data(c->k); } if (!c->sdata || !c->ssize) continue; bool ch = c->last.size() != (size_t)c->ssize || memcmp(c->last.data(), c->sdata, c->ssize); if (ch) { c->last.assign(c->sdata, c->sdata + c->ssize); w<uint8_t>('S'); w<uint32_t>(c->id); w<uint32_t>(c->ssize); { clean.assign(c->sdata, c->sdata + c->ssize); for (auto& [at, n] : c->shide) if (at < c->ssize) memset(clean.data() + at, 0, std::min(n, c->ssize - at)); for (auto& x : c->st) if (x.code == 0x11 || x.code == 0x15) { Cls* q = order[x.type - 1]; if (q->kind == 1) blank(q, clean.data(), x.off, q->size); } wb(clean.data(), c->ssize); } } if (ch || !delta) for (int r : c->srefs) push(*(char**)(c->sdata + r)); }
  double t = nowT(); for (char* p : more) push(p); for (char* p : extra) push(p); walk(); msWalk += nowT() - t;
  static bool chk = getenv("ARK_GRABCHECK"); if (chk && delta && nCap % 25 == 0) { size_t b = written; delta = false; verify = true; epoch++; for (Cls* c : statics) if (c->sdata && c->ssize) for (int r : c->srefs) push(*(char**)(c->sdata + r)); for (char* p : more) push(p); for (char* p : extra) push(p); walk(); delta = true; verify = false; static int n; log("self-check %d: missed %zu bytes, walked %zu objects", ++n, written - b, nObj); nObj = 0; }
}
// ---------- hooks ----------
struct Regs { uint64_t rcx, rdx, r8, r9, rax, r10, r11, pad; double x[6][2]; };
extern "C" void* grabEnter(uint64_t i, Regs* r, uint64_t* ret); extern "C" uint64_t grabExit(uint64_t* v); extern "C" void grabCommon(); extern "C" void grabLeave();
asm(R"(
.intel_syntax noprefix
.globl grabCommon
grabCommon:
  sub rsp, 0xE0
  mov [rsp+0x20], rcx
  mov [rsp+0x28], rdx
  mov [rsp+0x30], r8
  mov [rsp+0x38], r9
  mov [rsp+0x40], rax
  mov [rsp+0x48], r10
  mov [rsp+0x50], r11
  movups [rsp+0x60], xmm0
  movups [rsp+0x70], xmm1
  movups [rsp+0x80], xmm2
  movups [rsp+0x90], xmm3
  movups [rsp+0xA0], xmm4
  movups [rsp+0xB0], xmm5
  mov rcx, [rsp+0xE0]
  lea rdx, [rsp+0x20]
  lea r8, [rsp+0xE8]
  call grabEnter
  mov [rsp+0xE0], rax
  mov rcx, [rsp+0x20]
  mov rdx, [rsp+0x28]
  mov r8, [rsp+0x30]
  mov r9, [rsp+0x38]
  mov rax, [rsp+0x40]
  mov r10, [rsp+0x48]
  mov r11, [rsp+0x50]
  movups xmm0, [rsp+0x60]
  movups xmm1, [rsp+0x70]
  movups xmm2, [rsp+0x80]
  movups xmm3, [rsp+0x90]
  movups xmm4, [rsp+0xA0]
  movups xmm5, [rsp+0xB0]
  add rsp, 0xE0
  ret
.globl grabLeave
grabLeave:
  sub rsp, 0x60
  mov [rsp+0x20], rax
  movups [rsp+0x30], xmm0
  lea rcx, [rsp+0x20]
  call grabExit
  mov [rsp+0x58], rax
  mov rax, [rsp+0x20]
  movups xmm0, [rsp+0x30]
  add rsp, 0x58
  ret
.att_syntax prefix
)");
struct Arg { int kind; T t; int size; char* at; uint64_t raw; }; // kind 0: the value is in raw; 1: at points to the content
struct Cur { int fn; uint64_t back; char* hidden; std::vector<Arg> a; T ret; int rsize; int sample; }; static std::vector<Cur> calls; static int frameOf = 0, deepest = 16; // Calls being sampled can nest: inner ones are captured before the outer one returns
static int sizeOf(T t) { int c = tcode(t); if (isRefCode(c) || c == 0x18 || c == 0x19 || c == 0x0f) return 8; if (c == 1) return 0; if (c == 0x11 || c == 0x15) { K k = class_from_type(t); return class_is_valuetype(k) ? (int)class_value_size(k, nullptr) : 8; } return prim(c); }
static bool isStruct(T t) { int c = tcode(t); return (c == 0x11 || c == 0x15) && class_is_valuetype(class_from_type(t)) && !class_is_enum(class_from_type(t)); }
static void refsIn(T t, char* p, std::vector<char*>& r) { int c = tcode(t); if (isStruct(t)) { Cls* q = clsOf(class_from_type(t)); for (int o : q->refs) r.push_back(*(char**)(p + o)); } else if (isRefCode(c) || (c == 0x15 && !class_is_valuetype(class_from_type(t)))) r.push_back(*(char**)p); }
static int building; // The engine is creating an object: half-built ones must not be queried, so functions called meanwhile are not sampled
template <int N> struct Build { using F = uint64_t (*)(uint64_t, uint64_t, uint64_t, uint64_t, uint64_t, uint64_t); static inline F o; static uint64_t my(uint64_t a, uint64_t b, uint64_t c, uint64_t d, uint64_t e, uint64_t f) { building++; uint64_t r = o(a, b, c, d, e, f); building--; return r; } static void on(const char* n) { if (void* p = (void*)resolve_icall(n)) hookInto((void**)&o, p, (void*)&my, n); else log("grab: no %s", n); } };
void* grabEnter(uint64_t i, Regs* r, uint64_t* ret) {
  Fn& f = fns[i]; if (!armed || busy || building || f.left <= 0 || GetCurrentThreadId() != mainT || (int)calls.size() >= deepest) return f.tramp; f.seen++; if (f.seen != 1 && f.seen != 2 && f.seen != 5 && f.seen != 20 && f.seen != 100 && f.seen % 500) return f.tramp; busy = true;
  try { f.left--; Cur cur; Y(bool, type_is_byref, (T)) M m = f.m; T rt = method_get_return_type(m); cur.fn = (int)i; cur.a.clear(); cur.ret = rt; cur.rsize = sizeOf(rt); cur.hidden = nullptr; int slot = 0; uint64_t* g = &r->rcx; char* st = (char*)ret; auto next = [&](bool fp, uint64_t& v) { if (slot < 4) v = fp ? *(uint64_t*)r->x[slot] : g[slot]; else v = *(uint64_t*)(st + 0x28 + 8 * (slot - 4)); slot++; };
    bool vt = isStruct(rt); uint64_t v; if (vt && cur.rsize != 1 && cur.rsize != 2 && cur.rsize != 4 && cur.rsize != 8) { next(false, v); cur.hidden = (char*)v; }
    if (!(method_get_flags(m, nullptr) & 0x10)) { next(false, v); K k = method_get_class(m); T t = class_get_type(k); if (class_is_valuetype(k)) cur.a.push_back({1, t, sizeOf(t), (char*)v, v}); else cur.a.push_back({0, t, 8, nullptr, v}); }
    for (int j = 0, n = method_get_param_count(m); j < n; j++) { T t = method_get_param(m, j); int c = tcode(t), z = sizeOf(t); bool by = type_is_byref(t); next(!by && (c == 12 || c == 13), v); if (by || (isStruct(t) && z != 1 && z != 2 && z != 4 && z != 8)) cur.a.push_back({1, t, z, (char*)v, v}); else cur.a.push_back({0, t, z, nullptr, v}); }
    static bool dbg = getenv("ARK_GRABDBG"); if (dbg) { std::string z; for (auto& a : cur.a) { char b[64]; snprintf(b, 64, " %d:%llx/%d", a.kind, (unsigned long long)a.raw, a.size); z += tn(a.t) + b + " ;"; } log("grab %x %s.%s args %s", f.rva, cname(method_get_class(m)).c_str(), method_get_name(m), z.c_str()); }
    std::vector<char*> more; for (auto& a : cur.a) refsIn(a.t, a.kind ? a.at : (char*)&a.raw, more); uint32_t id = mid(m); for (auto& a : cur.a) clsOf(class_from_type(a.t)); capture({}, more);
    cur.sample = ++sample; w<uint8_t>('E'); w<uint32_t>(sample); w<uint32_t>(id); w<uint32_t>(f.rva); w<int32_t>(frameOf); w<int32_t>(f.seen); static auto ft = ic<float (*)()>("UnityEngine.Time::get_time"), fd = ic<float (*)()>("UnityEngine.Time::get_deltaTime"), ff = ic<float (*)()>("UnityEngine.Time::get_fixedDeltaTime"), fs = ic<float (*)()>("UnityEngine.Time::get_timeScale"), fx = ic<float (*)()>("UnityEngine.Time::get_fixedTime"); static auto fc = ic<int (*)()>("UnityEngine.Time::get_frameCount"); w(ft()); w(fd()); w(ff()); w(fs()); w(fx()); w<int32_t>(fc());
    w<uint8_t>((uint8_t)cur.a.size()); for (auto& a : cur.a) { w<uint8_t>((uint8_t)a.kind); w<uint32_t>(clsOf(class_from_type(a.t))->id); w<uint8_t>((uint8_t)tcode(a.t)); w<uint16_t>((uint16_t)a.size); if (a.kind) w<uint64_t>((uint64_t)a.at); wv(a.t, a.kind ? a.at : (char*)&a.raw, a.size); }
    cur.back = *ret; *ret = (uint64_t)&grabLeave; calls.push_back(std::move(cur));
  } catch (std::exception& e) { log("grab error %x: %s", f.rva, e.what()); armed = false; }
  busy = false; return f.tramp;
}
uint64_t grabExit(uint64_t* v) {
  Cur cur = std::move(calls.back()); calls.pop_back(); if (!out) return cur.back; busy = true; try { std::vector<char*> more; char* rp = cur.hidden ? cur.hidden : isStruct(cur.ret) || cur.rsize ? (tcode(cur.ret) == 12 || tcode(cur.ret) == 13 ? (char*)(v + 2) : (char*)v) : nullptr; if (rp) refsIn(cur.ret, rp, more); for (auto& a : cur.a) if (a.kind) refsIn(a.t, a.at, more); else refsIn(a.t, (char*)&a.raw, more); if (cur.rsize) clsOf(class_from_type(cur.ret)); capture({}, more);
    w<uint8_t>('X'); w<uint32_t>(cur.sample); w<uint8_t>(cur.rsize ? (uint8_t)tcode(cur.ret) : 1); w<uint32_t>(cur.rsize ? clsOf(class_from_type(cur.ret))->id : 0); w<uint16_t>((uint16_t)(rp ? cur.rsize : 0)); if (rp) wv(cur.ret, rp, cur.rsize); for (auto& a : cur.a) if (a.kind) { w<uint16_t>((uint16_t)a.size); wv(a.t, a.at, a.size); }
    if (limit && written > (size_t)limit << 20) { log("grab: reached %d MB, stopping", limit); armed = false; }
  } catch (std::exception& e) { log("grab error (exit): %s", e.what()); armed = false; } busy = false; return cur.back;
}
// ---------- per frame: capture the whole heap at the start of each logic frame, then record which script functions the engine calls in that frame, in order ----------
// 'T' frame, five times, render frame count, waiting coroutines (who started it, iterator, what it waits for, time of its last step); 'V' depth, method, object, first argument
struct Co { char *owner, *it, *cur; float at; }; static std::vector<Co> waits; static std::unordered_map<char*, char*> coOf; // coOf: Coroutine object to iterator
static float nowS() { static auto ft = ic<float (*)()>("UnityEngine.Time::get_time"); return ft(); }
static O (*oStart)(O, O, M); static O myStart(O self, O it, M m) { size_t i = 0; for (; i < waits.size(); i++) if (waits[i].it == (char*)it) break; if (i == waits.size()) waits.push_back({(char*)self, (char*)it, nullptr, nowS()}); O r = oStart(self, it, m); if (r) coOf[(char*)r] = (char*)it; return r; }
static void drop(char* it) { for (size_t i = 0; i < waits.size(); i++) if (waits[i].it == it) { waits.erase(waits.begin() + i); return; } }
static void (*oStopC)(O, O, M); static void myStopC(O self, O c, M m) { auto f = coOf.find((char*)c); if (f != coOf.end()) { drop(f->second); coOf.erase(f); } oStopC(self, c, m); }
static void (*oStopE)(O, O, M); static void myStopE(O self, O it, M m) { drop((char*)it); oStopE(self, it, m); }
static void (*oStopA)(O, M); static void myStopA(O self, M m) { for (size_t i = waits.size(); i--;) if (waits[i].owner == (char*)self) waits.erase(waits.begin() + i); oStopA(self, m); }
static int deepV; static char *p0, *p1; static O (*oInv)(M, void*, void**, O*);
static std::unordered_map<char*, int> awoken; static bool told_; // Scripts whose Awake (1) or Start (2) was called. Unused pool entries may not have been called yet
static O myInv(M m, void* obj, void** args, O* ex) {
  char* r = (char*)__builtin_return_address(0); if (GetCurrentThreadId() != mainT || r < p0 || r >= p1) return oInv(m, obj, args, ex); static M step; if (!step) step = mth(cls("UnityEngine.SetupCoroutine"), "InvokeMoveNext", 2); int n = method_get_param_count(m); char* a0 = nullptr; if (n && args) { T t = method_get_param(m, 0); int c = tcode(t); if (isRefCode(c)) a0 = (char*)args[0]; }
  if (every && out && armed && !busy) { busy = true; uint32_t id = mid(m); w<uint8_t>('V'); w<uint8_t>((uint8_t)deepV); w<uint32_t>(id); w<uint64_t>((uint64_t)obj); w<uint64_t>((uint64_t)a0); w<uint32_t>((uint32_t)(r - p0)); busy = false; }
  if (m == step && a0) { bool known = false; char* own = nullptr; for (auto& c : waits) { known |= c.it == a0; if (c.cur == a0) own = c.owner; } if (!known && own) waits.push_back({own, a0, nullptr, nowS()}); } // An iterator yielded inside a coroutine; the engine starts it as a coroutine itself
  if (!n && obj && !told_) { static std::unordered_map<M, int> kindOf; auto it = kindOf.find(m); if (it == kindOf.end()) { Y(const char*, method_get_name, (M)); const char* q = method_get_name(m); it = kindOf.emplace(m, !strcmp(q, "Awake") ? 1 : !strcmp(q, "Start") ? 2 : 0).first; } if (it->second) awoken[(char*)obj] |= it->second; }
  deepV++; O v = oInv(m, obj, args, ex); deepV--; if (m == step && a0) { bool more = **(bool**)args[1]; if (!more) drop(a0); else { static M gc = mth(cls("System.Collections.IEnumerator"), "get_Current", 0); O z = nullptr; char* cur = (char*)oInv(object_get_virtual_method((O)a0, gc), a0, nullptr, &z); for (auto& c : waits) if (c.it == a0) { c.cur = cur; c.at = nowS(); } } }
  return v;
}
void grabCo() {
  static bool on; if (on) return; on = true; mainT = GetCurrentThreadId(); const char* mb = "UnityEngine.MonoBehaviour"; oStart = (O (*)(O, O, M))hookM(mb, "StartCoroutine", 1, (void*)&myStart, "System.Collections.IEnumerator"); oStopC = (void (*)(O, O, M))hookM(mb, "StopCoroutine", 1, (void*)&myStopC, "UnityEngine.Coroutine"); oStopE = (void (*)(O, O, M))hookM(mb, "StopCoroutine", 1, (void*)&myStopE, "System.Collections.IEnumerator"); oStopA = (void (*)(O, M))hookM(mb, "StopAllCoroutines", 0, (void*)&myStopA);
  char* u = (char*)GetModuleHandleA("UnityPlayer.dll"); p0 = u; p1 = u + ((IMAGE_NT_HEADERS*)(u + ((IMAGE_DOS_HEADER*)u)->e_lfanew))->OptionalHeader.SizeOfImage; hookInto((void**)&oInv, (void*)GetProcAddress(GA, "il2cpp_runtime_invoke"), (void*)&myInv, "il2cpp_runtime_invoke");
}
// The opening snapshot must be self-contained: data normally read after the start (baked animation events and mount points) is read into the original's cache first
static std::string loadList; static std::set<std::string> loadSeen; static std::vector<std::pair<std::string, char*>> preload; static O (*oNewPool)(O, O, void*, M);
static void loadNote(const std::string& n) { if (loadSeen.insert(n).second) { std::ofstream(loadList, std::ios::app) << n << "\n"; log("frames: prefab loaded mid-battle %s", n.c_str()); } }
static O (*oNewObj)(O, O, M); static O myNewObj(O self, O pool, M m) { loadNote(text(at<O>(self, "name"))); return oNewObj(self, pool, m); } // The pool ran out, so create one more from the prefab
static O myNewPool(O self, O name, void* opt, M m) { loadNote(text(name)); return oNewPool(self, name, opt, m); }
static void warm() {
  K h = cls("Torappu.Battle.BakeMuzzleDataHolder"); O holder = inv(mth(class_get_parent(h), "get_instanceOrNull", 0), nullptr, {}); if (!holder) { log("frames: no cache of baked data"); return; }
  int n = 0, ok = 0; std::set<std::string> done; auto touch = [&](int type, const std::string& id, O prefix) { try { O i = str(id); O p = scall("Torappu.Battle.ResourceRouter", "GetBakeMuzzleDataPath", {&type, i, prefix}); if (!p || !done.insert(text(p)).second) return; n++; ok += unbox<bool>(call(holder, "Touch", {p})); } catch (std::exception& e) { log("frames: cannot read baked data %s", e.what()); } };
  O pools = at<O>(inv(mth(class_get_parent(cls("Torappu.ObjectPool.PoolManager")), "get_instanceOrNull", 0), nullptr, {}), "m_pools"); O ents = at<O>(pools, "_entries"); int cnt = at<int>(pools, "_count"); K e = class_get_element_class(object_get_class(ents)); int w0 = class_value_size(e, nullptr), ko = (int)field_get_offset(fld(e, "key")) - 16;
  const std::string enemy = "battle/prefabs/enemies/", skin = "battle/prefabs/skins/character/"; for (int i = 0; i < cnt; i++) { O k = *(O*)((char*)ents + 32 + (size_t)i * w0 + ko); if (!k) continue; std::string s = text(k); if (!s.compare(0, enemy.size(), enemy)) touch(1, s.substr(enemy.size()), nullptr); }
  log("frames: %d baked data files, %d read", n, ok);
  // Prefabs first used mid-battle (projectiles, effects): names noted in the previous run are loaded at the start this time and go into the sample
  O pm = inv(mth(class_get_parent(cls("Torappu.ObjectPool.PoolManager")), "get_instanceOrNull", 0), nullptr, {}), loader = at<O>(pm, "m_assetLoader"); M load = nullptr; { Y(M, class_get_methods, (K, void**)); Y(T, method_get_return_type, (M)); Y(uint32_t, method_get_param_count, (M)); Y(const char*, method_get_name, (M)); for (K k = object_get_class(loader); k && !load; k = class_get_parent(k)) { void* i = nullptr; while (M m = class_get_methods(k, &i)) if (!strcmp(method_get_name(m), "LoadAsset") && method_get_param_count(m) == 1 && tn(method_get_return_type(m)) == "UnityEngine.Object") { load = m; break; } } } if (!load) fail("LoadAsset not found"); std::ifstream in(loadList); std::string line; int got = 0;
  while (std::getline(in, line)) if (!line.empty() && loadSeen.insert(line).second) { O i = str(line), g = inv(load, loader, {i}); if (!g) { log("frames: cannot load prefab %s", line.c_str()); continue; } keep(g); preload.push_back({line, (char*)g}); got++; } if (got) log("frames: %d prefabs preloaded", got);
}
void grabFrame(int f) {
  frameOf = f; if (!every || !out || !armed || busy) return; busy = true; std::vector<char*> more; static auto cgo = ic<void* (*)(void*)>("UnityEngine.Component::get_gameObject"); static auto hier = ic<bool (*)(void*)>("UnityEngine.GameObject::get_activeInHierarchy");
  for (size_t i = waits.size(); i--;) if (!*(void**)(waits[i].owner + 16) || !hier(cgo(waits[i].owner))) waits.erase(waits.begin() + i); for (auto& [n, g] : preload) more.push_back(g); for (auto& c : waits) { more.push_back(c.owner); more.push_back(c.it); more.push_back(c.cur); } capture({}, more);
  if (!told_) { told_ = true; w<uint8_t>('W'); w<uint32_t>((uint32_t)awoken.size()); for (auto& [o, k] : awoken) { w<uint64_t>((uint64_t)o); w<uint8_t>((uint8_t)k); } log("frames: %d scripts had Awake/Start called", (int)awoken.size()); }
  if (!preload.empty()) { for (auto& [n, g] : preload) { w<uint8_t>('A'); ws(n); w<uint64_t>((uint64_t)g); } preload.clear(); }
  { static auto rs = ic<void (*)(uint32_t*)>("UnityEngine.Random::get_state_Injected"); static uint32_t last[4]; uint32_t v[4]; rs(v); if (memcmp(v, last, 16)) { memcpy(last, v, 16); w<uint8_t>('R'); fwrite(v, 1, 16, out); written += 16; } } // Unity's own random numbers
  if (static bool told = false; !told) { told = true; static auto as = ic<bool (*)()>("UnityEngine.Physics2D::get_autoSyncTransforms"), qh = ic<bool (*)()>("UnityEngine.Physics2D::get_queriesHitTriggers"), qs = ic<bool (*)()>("UnityEngine.Physics2D::get_queriesStartInColliders"), cd = ic<bool (*)()>("UnityEngine.Physics2D::get_callbacksOnDisable"), rc = ic<bool (*)()>("UnityEngine.Physics2D::get_reuseCollisionCallbacks"); static auto lm = ic<int (*)(int)>("UnityEngine.Physics2D::GetLayerCollisionMask_Internal"); w<uint8_t>('Q'); w<uint8_t>(as()); w<uint8_t>(qh()); w<uint8_t>(qs()); w<uint8_t>(cd()); w<uint8_t>((uint8_t)(rc() | (ic<int (*)()>("UnityEngine.Physics2D::get_simulationMode")() << 1))); for (int i = 0; i < 32; i++) w<int32_t>(lm(i)); { std::string t; char c[96]; for (const char* k : {"velocityThreshold", "maxLinearCorrection", "maxTranslationSpeed", "baumgarteScale", "baumgarteTOIScale", "timeToSleep", "linearSleepTolerance", "angularSleepTolerance", "defaultContactOffset"}) { snprintf(c, sizeof c, "%s=%.9g ", k, ic<float (*)()>((std::string("UnityEngine.Physics2D::get_") + k).c_str())()); t += c; } for (const char* k : {"velocityIterations", "positionIterations"}) { snprintf(c, sizeof c, "%s=%d ", k, ic<int (*)()>((std::string("UnityEngine.Physics2D::get_") + k).c_str())()); t += c; } FILE* f = fopen("Z:/tmp/nh/phys2d.txt", "w"); fputs(t.c_str(), f); fclose(f); } } // Physics switches and which layers collide
  // 'K' camera: screen rectangle (four floats), pixel rectangle (four ints), camera matrix, world-to-clip matrix. The original asks the camera which way an enemy moving up or down should face
  { static O cc = inv(mth(class_get_parent(cls("Torappu.Battle.CameraController")), "get_instance", 0), nullptr, {}); static char last[2][0xA0]; int q = 0; for (const char* n : {"_fakeCamera", "_camera"}) { O cam = cc ? at<O>(cc, n) : nullptr; void* nat = cam ? *(void**)((char*)cam + 16) : nullptr; char b[0xA0] = {}; if (nat) { ((void (*)(void*, void*, int, bool))(p0 + 0x2e86e0))(b, nat, 2, true); if (memcmp(b, last[q], 0xA0)) { memcpy(last[q], b, 0xA0); w<uint8_t>('K'); w<uint64_t>((uint64_t)cam); fwrite(b, 1, 0xA0, out); written += 0xA0; } } q++; } }
  static auto ft = ic<float (*)()>("UnityEngine.Time::get_time"), fd = ic<float (*)()>("UnityEngine.Time::get_deltaTime"), ff = ic<float (*)()>("UnityEngine.Time::get_fixedDeltaTime"), fs = ic<float (*)()>("UnityEngine.Time::get_timeScale"), fx = ic<float (*)()>("UnityEngine.Time::get_fixedTime"); static auto fc = ic<int (*)()>("UnityEngine.Time::get_frameCount");
  tellWorld(); w<uint8_t>('T'); w<int32_t>(f); static auto td = ic<double (*)()>("UnityEngine.Time::get_timeAsDouble"); w(ft()); w(fd()); w(ff()); w(fs()); w(fx()); w<int32_t>(fc()); w<double>(td()); w<uint16_t>((uint16_t)waits.size()); for (auto& c : waits) { w<uint64_t>((uint64_t)c.owner); w<uint64_t>((uint64_t)c.it); w<uint64_t>((uint64_t)c.cur); w(c.at); } if (limit && written > (size_t)limit << 20) armed = false; busy = false;
}
void grabStart(const J& g) {
  if (out) return; out = fopen(g.at("out").get<std::string>().c_str(), "wb"); if (!out) fail("cannot write the grab file"); setvbuf(out, nullptr, _IOFBF, 1 << 22); fwrite("ARKGRAB2", 1, 8, out); mainT = GetCurrentThreadId(); per = g.value("per", 3); if (auto off = (void (*)())GetProcAddress(GA, "il2cpp_gc_disable")) off(); /* after a collection addresses are reused, and the comparison would mistake new objects for old ones */ if (g.value("every", false)) { loadList = g.at("out").get<std::string>() + ".load"; static bool hooked = false; if (!hooked) { hooked = true; oNewPool = (decltype(oNewPool))hookAddr((void*)((char*)GetModuleHandleA("GameAssembly.dll") + 0x2ac0160), (void*)&myNewPool, "new object pool"); oNewObj = (decltype(oNewObj))hookAddr((void*)((char*)GetModuleHandleA("GameAssembly.dll") + 0x2ac9220), (void*)&myNewObj, "pool growth"); } warm(); } deepest = g.value("deep", 16); limit = g.value("mb", 0); every = g.value("every", false); LARGE_INTEGER t0, t1, fq; QueryPerformanceFrequency(&fq); QueryPerformanceCounter(&t0);
  std::ifstream f(g.at("classes").get<std::string>()); std::string l; while (std::getline(f, l)) { while (!l.empty() && l.back() == '\r') l.pop_back(); if (!l.empty()) full.insert(l); }
  Build<0>::on("UnityEngine.Object::Internal_CloneSingle"); Build<1>::on("UnityEngine.Object::Internal_CloneSingleWithParent"); Build<2>::on("UnityEngine.Object::Internal_InstantiateSingle_Injected"); Build<3>::on("UnityEngine.Object::Internal_InstantiateSingleWithParent_Injected"); Build<4>::on("UnityEngine.GameObject::Internal_AddComponentWithType"); Build<5>::on("UnityEngine.GameObject::Internal_CreateGameObject");
  // Functions with identical machine code are merged into one address: there is no telling which was called and the arguments do not match, so these are not sampled
  if (g.contains("stop")) for (auto& x : g["stop"]) stops.insert(x.get<std::string>());
  std::unordered_map<uint32_t, int> owners; { size_t n; void** as = domain_get_assemblies(domain_get(), &n); for (size_t i = 0; i < n; i++) { void* im = assembly_get_image(as[i]); size_t c = image_get_class_count(im); for (size_t j = 0; j < c; j++) if (K k = image_get_class(im, j)) { void* it = nullptr; while (M m = class_get_methods(k, &it)) if (void* p = addr(m)) owners[(uint32_t)((char*)p - (char*)GA)]++; } } }
  std::unordered_map<uint32_t, M> at; for (auto& n : full) { K k = tryCls(n.c_str()); if (!k) continue; void* i = nullptr; M m; while ((m = class_get_methods(k, &i))) if (void* a = addr(m)) at.insert({(uint32_t)((char*)a - (char*)GA), m}); }
  int bad = 0; for (auto& x : g.at("funcs")) { uint32_t r = strtoul(x.get<std::string>().c_str(), nullptr, 16); auto it = at.find(r); if (it == at.end() || owners[r] > 1) { bad++; continue; } { M m = it->second; bool g2 = guarded(method_get_return_type(m)) || guarded(class_get_type(method_get_class(m))); for (int j = 0, n = method_get_param_count(m); j < n; j++) g2 |= guarded(method_get_param(m, j)); if (g2) { bad++; continue; } } /* functions with protected types in parameters or return value are not sampled */ fns.push_back({r, nullptr, it->second, 0, per, 0}); }
  char* code = (char*)VirtualAlloc(nullptr, fns.size() * 32 + 4096, MEM_RESERVE | MEM_COMMIT, PAGE_EXECUTE_READWRITE); int no = 0; for (size_t i = 0; i < fns.size(); i++) { uint8_t* p = (uint8_t*)code + i * 32; p[0] = 0x68; *(uint32_t*)(p + 1) = (uint32_t)i; p[5] = 0xff; p[6] = 0x25; *(uint32_t*)(p + 7) = 0; *(uint64_t*)(p + 11) = (uint64_t)&grabCommon; char* t = (char*)GA + fns[i].rva; if (MH_CreateHook(t, p, &fns[i].tramp) != MH_OK) { fns[i].left = 0; no++; continue; } MH_QueueEnableHook(t); }
  for (auto& n : full) { K k = tryCls(n.c_str()); if (!k) continue; Y(bool, class_is_generic, (K)) if (class_is_generic(k)) continue; std::string s = class_get_name(k); static const std::set<std::string> tables = {"RangeDB", "BattleMiscDB", "GameDataConstsDB", "BuffDB", "StoryDB", "EPBreakBuffDB", "BuffTemplateDB", "ExtraBattleLogDB"}; if (s.size() > 2 && !s.compare(s.size() - 2, 2, "DB") && !tables.count(s)) continue; /* battle logic does not read the other data tables directly, and they are too big */ for (K q = k; q; q = class_get_parent(q)) { Cls* c = clsOf(q); if (c->ssize && std::find(statics.begin(), statics.end(), c) == statics.end()) statics.push_back(c); } }
  if (g.contains("typeptrs")) { std::ifstream tf(g["typeptrs"].get<std::string>()); int solved = 0, made = 0; Y(K, class_from_system_type, (O)) static M ga = mth(cls("System.Type"), "GetGenericArguments", 0), mk = mth(cls("System.Type"), "MakeGenericType", 1);
    while (std::getline(tf, l)) { if (l.empty()) continue; char t = l[0] == 'm' || l[0] == 'r' ? l[0] : 'k'; uint64_t* sl = (uint64_t*)((char*)GA + strtoul(l.c_str() + (t != 'k'), nullptr, 16)); if (*sl & 1) { ((void* (*)(void*))((char*)GA + 0x4a64c0))(sl); solved++; } // Slots are resolved only when code first uses them, so resolve them here beforehand
      uint64_t p = *sl; if (!p || (p & 7) || p < 0x10000 || IsBadReadPtr((void*)p, 0x100)) continue; K k = (K)p; if (t != 'k') k = *(K*)((char*)p + 0x20);
      if (t == 'r') { O ex = nullptr, self = type_get_object(class_get_type(k)); O arr = runtime_invoke(object_get_virtual_method(self, ga), self, nullptr, &ex); if (ex || !arr) continue; O open = typeOf("Hypergryph.ToolKits.GenericPool`1"); void* av[] = {arr}; O ty = runtime_invoke(object_get_virtual_method(open, mk), open, av, &ex); if (ex || !ty) continue; k = class_from_system_type(ty); made++; }
      Cls* c = clsOf(k); if (c->ssize && std::find(statics.begin(), statics.end(), c) == statics.end()) statics.push_back(c); }
    log("grab: resolved %d type slots, built %d object pool classes", solved, made); } // Static data of generic classes: found through type pointers referenced by the code
  { static M rc = mth(cls("System.Runtime.CompilerServices.RuntimeHelpers"), "RunClassConstructor", 1); int ran = 0, bad2 = 0; Y(bool, class_is_generic, (K)) // Classes not used yet have empty static data; C# does not run static constructors, so run them all here first
    static auto class_get_method_from_name = (M (*)(K, const char*, int))GetProcAddress(GA, "il2cpp_class_get_method_from_name"); auto init = [&](K k) { std::string ns = class_get_namespace(k); for (K q = k; ns.empty() && q; q = class_get_declaring_type(q)) ns = class_get_namespace(q); if (ns.compare(0, 7, "Torappu") && ns.compare(0, 5, "Spine") && !ns.empty()) return; for (const char* a : {"Torappu.UI", "Torappu.AVG", "Torappu.Audio", "Torappu.Battle.UI", "Torappu.Lua"}) if (!ns.compare(0, strlen(a), a)) return; if (!class_get_method_from_name(k, ".cctor", 0)) return; void* h = class_get_type(k); void* a[] = {&h}; O ex = nullptr; runtime_invoke(rc, nullptr, a, &ex); if (ex) bad2++; else ran++; };
    for (auto& n : full) { K k = tryCls(n.c_str()); if (k && !class_is_generic(k)) init(k); } for (Cls* c : statics) init(c->k); log("grab: ran the static constructors of %d classes, %d threw", ran, bad2); for (Cls* c : order) c->sdata = nullptr; }
  capture({}, {}); size_t base = written; if (oVA) { delta = true; scan(); todo.clear(); for (auto& [o, e] : seen) e.dirty = false; log("grab: watching %ld heap blocks and %zu Unity objects in the scene", nHeap, live.size()); } w<uint8_t>('.'); int e = MH_ApplyQueued(); QueryPerformanceCounter(&t1); log("grab: %zu functions, %d not found, %d not hooked (%d); %zu classes with static data, %zu initial objects, %.1f MB, %.0f ms", fns.size(), bad, no, e, statics.size(), nObj, base / 1048576.0, 1000.0 * (t1.QuadPart - t0.QuadPart) / fq.QuadPart); armed = true;
}
J grabStop() { if (!out) return nullptr; armed = false; fclose(out); out = nullptr; int hit = 0, never = 0; J miss = J::array(); for (auto& f : fns) { if (f.seen) hit++; else { never++; char b[16]; snprintf(b, 16, "%x", f.rva); miss.push_back(b); } } log("grab done: %d samples, %d functions reached, %.1f MB; %zu captures, written pages %.0f ms (%zu pages), Unity objects %.0f, walk %.0f", sample, hit, written / 1048576.0, nCap, msScan, nDirty, msLive, msWalk); return {{"samples", sample}, {"hit", hit}, {"never", miss}}; }
