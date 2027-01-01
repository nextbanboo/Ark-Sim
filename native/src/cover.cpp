// Which original functions a battle used (to scope the rewrite). Every function entry gets a breakpoint that is recorded and removed on first hit, so it costs almost nothing.
#include "il2.h"
#include "host.h"
#include <algorithm>
#include <fstream>
#include <vector>
struct Spot { uint8_t* at; uint8_t was; bool set; }; static std::vector<Spot> spots; static std::vector<uint32_t> hits; static bool armed;
static uint32_t stk[8]; static int nStk = -1; static std::vector<std::vector<void*>> stacks; // Debug ARK_STK=address,address: who called these functions the first time
static void walk(CONTEXT c) { std::vector<void*> v; for (int i = 0; i < 40 && c.Rip; i++) { v.push_back((void*)c.Rip); DWORD64 base; auto* f = RtlLookupFunctionEntry(c.Rip, &base, nullptr); if (!f) { c.Rip = *(DWORD64*)c.Rsp; c.Rsp += 8; continue; } void* h; DWORD64 e; RtlVirtualUnwind(UNW_FLAG_NHANDLER, base, c.Rip, f, &c, &h, &e, nullptr); } stacks.push_back(v); }
static LONG CALLBACK onBreak(EXCEPTION_POINTERS* e) {
  if (!armed || e->ExceptionRecord->ExceptionCode != EXCEPTION_BREAKPOINT) return EXCEPTION_CONTINUE_SEARCH; auto* p = (uint8_t*)e->ExceptionRecord->ExceptionAddress; auto it = std::lower_bound(spots.begin(), spots.end(), p, [](const Spot& s, uint8_t* v) { return s.at < v; });
  if (it == spots.end() || it->at != p) return EXCEPTION_CONTINUE_SEARCH; if (it->set) { it->set = false; *p = it->was; hits.push_back((uint32_t)(p - (uint8_t*)il2::GA)); for (int i = 0; i < nStk; i++) if (hits.back() == stk[i]) walk(*e->ContextRecord); } e->ContextRecord->Rip = (DWORD64)p; return EXCEPTION_CONTINUE_EXECUTION;
}
// Debug ARK_USTK=address: who calls this UnityPlayer function, every time
static void* (*oUfn)(void*, void*, void*, void*); static void* myUfn(void* a, void* b, void* c, void* d) { if (armed) { CONTEXT x; RtlCaptureContext(&x); walk(x); } return oUfn(a, b, c, d); }
void* hookAddr(void*, void*, const char*);
// Debug ARK_COLLOG=1: when colliders are built and torn down and bodies moved in this frame, in order. The number is the instance id
static int idOf(void* o) { return o ? *(int*)((char*)o + 8) : 0; } static char (*oMake)(void*, void*); static void (*oDrop)(void*, int, bool); static void (*oSetX)(void*, float*, float);
static char myMake(void* c, void* b) { char r = oMake(c, b); if (armed) il2::log("obj create %d %d", idOf(c), (int)r); return r; }
static void myDrop(void* c, int m, bool x) { if (armed) il2::log("obj drop %d mode %d", idOf(c), m); oDrop(c, m, x); }
static void mySetX(void* b, float* p, float a) { if (armed) il2::log("obj move %d %.9g,%.9g", idOf(*(void**)((char*)b + 0xc0)), p[0], p[1]); oSetX(b, p, a); }
// Debug ARK_RND=1: who used Unity's random numbers in this frame, every time
static float (*oRf)(float, float, void*); static int (*oRi)(int, int, void*); static float (*oRv)(void*);
static void rnd() { if (armed) { CONTEXT x; RtlCaptureContext(&x); walk(x); } } static float myRf(float a, float b, void* m) { rnd(); return oRf(a, b, m); } static int myRi(int a, int b, void* m) { rnd(); return oRi(a, b, m); } static float myRv(void* m) { rnd(); return oRv(m); }
// Debug ARK_QUEUE=1: which queue each native type is awakened in after cloning (0x640b40), and the script execution order (0x640c80)
static void queues() {
  static bool done = false; if (done || !getenv("ARK_QUEUE")) return; done = true; char* u = (char*)GetModuleHandleA("UnityPlayer.dll"); uint64_t n = *(uint64_t*)(u + 0x1aee790); char** t = (char**)(u + 0x1aee798); char* mgr = *(char**)(u + 0x1b41a10); int* q = *(int**)mgr;
  for (uint64_t i = 0; i < n && i < 2000; i++) if (t[i]) { int k = *(int*)(t[i] + 0x30); il2::log("queue %s %d %d base %d count %d", *(char**)(t[i] + 0x10), q[k * 2], q[k * 2 + 1], k, *(int*)(t[i] + 0x34)); }
}
void coverStart() {
  queues();
  static bool rh = false; if (!rh && getenv("ARK_RND")) { rh = true; char* g = (char*)il2::GA; oRf = (decltype(oRf))hookAddr(g + 0x6EC5BB0, (void*)myRf, "rnd"); oRi = (decltype(oRi))hookAddr(g + 0x6EC5B70, (void*)myRi, "rnd"); oRv = (decltype(oRv))hookAddr(g + 0x6EC5C00, (void*)myRv, "rnd"); }
  static bool uh = false; if (!uh) { uh = true; if (getenv("ARK_COLLOG")) { char* u = (char*)GetModuleHandleA("UnityPlayer.dll"); oMake = (decltype(oMake))hookAddr(u + 0xb52d90, (void*)myMake, "collog"); oDrop = (decltype(oDrop))hookAddr(u + 0xb52b90, (void*)myDrop, "collog"); oSetX = (decltype(oSetX))hookAddr(u + 0xb7e5c0, (void*)mySetX, "collog"); } if (const char* q = getenv("ARK_USTK")) oUfn = (decltype(oUfn))hookAddr((char*)GetModuleHandleA("UnityPlayer.dll") + strtoul(q, nullptr, 16), (void*)myUfn, "ustk"); }
  if (nStk < 0) { nStk = 0; if (const char* q = getenv("ARK_STK")) for (char* t = (char*)q; *t && nStk < 8;) { stk[nStk++] = strtoul(t, &t, 16); if (*t == ',') t++; } }
  if (spots.empty()) { std::ifstream f("sym.txt"); std::string l; auto* h = (IMAGE_NT_HEADERS*)((char*)il2::GA + ((IMAGE_DOS_HEADER*)il2::GA)->e_lfanew); auto* q = IMAGE_FIRST_SECTION(h);
    while (std::getline(f, l)) { uint32_t v = strtoul(l.c_str(), 0, 16); for (int i = 0; i < h->FileHeader.NumberOfSections; i++) if ((q[i].Characteristics & IMAGE_SCN_MEM_EXECUTE) && v >= q[i].VirtualAddress && v < q[i].VirtualAddress + q[i].Misc.VirtualSize) spots.push_back({(uint8_t*)il2::GA + v, 0, false}); } std::sort(spots.begin(), spots.end(), [](const Spot& a, const Spot& b) { return a.at < b.at; }); spots.erase(std::unique(spots.begin(), spots.end(), [](const Spot& a, const Spot& b) { return a.at == b.at; }), spots.end());
    if (spots.empty()) il2::fail("sym.txt is missing"); DWORD o; VirtualProtect(spots.front().at, spots.back().at - spots.front().at + 16, PAGE_EXECUTE_READWRITE, &o); AddVectoredExceptionHandler(1, onBreak); }
  hits.clear(); hits.reserve(100000); for (auto& s : spots) { if (s.set || *s.at == 0xCC) continue; s.was = *s.at; s.set = true; } armed = true; for (auto& s : spots) if (s.set) *s.at = 0xCC;
}
std::string where(void*); std::vector<uint32_t> coverStop() { if (!armed) return {}; for (auto& s : spots) if (s.set) { *s.at = s.was; s.set = false; } armed = false; for (auto& v : stacks) { il2::log("called by:"); for (void* q : v) il2::log("    %s", where(q).c_str()); } stacks.clear(); return hits; }
