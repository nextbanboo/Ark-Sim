#include <map>
#include <string>
// Profiling: look every so often at which functions the main thread is running and write them to a file (only when ARK_PROF is set)
#include "il2.h"
#include "host.h"
#include <atomic>
#include <cstdio>
#include <thread>
#include <vector>
static std::atomic<bool> stopIt; static std::thread th; static DWORD tid; static void* jb[5];
// Walking the stack sometimes hits a frame that is changing; just skip that sample
static void recover() { __builtin_longjmp(jb, 1); }
static LONG WINAPI onBad(EXCEPTION_POINTERS* e) { if (!tid || GetCurrentThreadId() != tid) return EXCEPTION_CONTINUE_SEARCH; e->ContextRecord->Rip = (DWORD64)&recover; e->ContextRecord->Rsp &= ~15ull; e->ContextRecord->Rsp -= 8; return EXCEPTION_CONTINUE_EXECUTION; }
void profStart(const char* path) {
  AddVectoredExceptionHandler(1, onBad); HANDLE main; DuplicateHandle(GetCurrentProcess(), GetCurrentThread(), GetCurrentProcess(), &main, 0, FALSE, DUPLICATE_SAME_ACCESS); std::string file = path; auto* tib = (NT_TIB*)NtCurrentTeb(); uint64_t top = (uint64_t)tib->StackBase, low = top - (16 << 20);
  th = std::thread([main, file, top, low] {
    std::vector<uint32_t> out; out.reserve(1 << 24); uint64_t ga = (uint64_t)il2::GA, up = (uint64_t)UP; SetThreadPriority(GetCurrentThread(), THREAD_PRIORITY_TIME_CRITICAL); tid = GetCurrentThreadId();
    const bool all = !getenv("ARK_PROFBATTLE"); while (!stopIt) { Sleep(1); if (!all && !inBattle) continue; if (SuspendThread(main) == (DWORD)-1) break; CONTEXT c; c.ContextFlags = CONTEXT_FULL; static uint64_t rip[96]; static int n; n = 0;
      if (!__builtin_setjmp(jb) && GetThreadContext(main, &c)) while (n < 96 && c.Rip && c.Rsp >= low && c.Rsp + 512 < top) { rip[n++] = c.Rip; DWORD64 base; PRUNTIME_FUNCTION f = RtlLookupFunctionEntry(c.Rip, &base, nullptr); if (!f) { c.Rip = *(DWORD64*)c.Rsp; c.Rsp += 8; } else { void* hd; DWORD64 ef; RtlVirtualUnwind(0, base, c.Rip, f, &c, &hd, &ef, nullptr); } }
      ResumeThread(main); out.push_back(n); for (int i = 0; i < n; i++) { uint64_t p = rip[i]; if (p >= ga && p < ga + 0x9a43000) out.push_back((uint32_t)(p - ga)); else if (p >= up && p < up + 0x2000000) out.push_back((uint32_t)(p - up) | 0x80000000u); else out.push_back(0xffffffffu); } }
    FILE* f = fopen(file.c_str(), "wb"); fwrite(out.data(), 4, out.size(), f); fclose(f); });
}
void profStop() { if (th.joinable()) { stopIt = true; th.join(); } }
// Debug: with ARK_RND=1, print the call stack of anyone using a random source other than the two current ones
#include "il2.h"
static bool strange(O self) { using namespace il2; const char* bc = "Torappu.Battle.BattleController"; return self != sget<O>(bc, "s_randomImp") && self != sget<O>(bc, "s_randomTrivial"); }
static void tellRnd(const char* what, O self) { static std::map<std::string, int> seen; void* f[24]; int n = CaptureStackBackTrace(2, 24, f, nullptr); std::string s; for (int i = 0; i < n && i < 9; i++) s += " < " + where(f[i]).substr(0, 90); bool odd = strange(self); if (seen[s]++ < 1) il2::log("random %p %p %p %s %s%s", self, il2::sget<O>("Torappu.Battle.BattleController", "s_randomImp"), il2::sget<O>("Torappu.Battle.BattleController", "s_randomTrivial"), what, odd ? " [another random source]" : "", s.c_str()); }
static float (*rf)(O, float, float, M); static float mrf(O s, float a, float b, M m) { tellRnd("Range(float)", s); return rf(s, a, b, m); }
static int64_t (*rq)(O, int64_t, int64_t, M); static int64_t mrq(O s, int64_t a, int64_t b, M m) { tellRnd("Range(FP)", s); return rq(s, a, b, m); }
static int (*ri)(O, int, int, M); static int mri(O s, int a, int b, M m) { tellRnd("Range(int)", s); return ri(s, a, b, m); }
static int (*rn)(O, int, int, M); static int mrn(O s, int a, int b, M m) { tellRnd("Next2", s); return rn(s, a, b, m); }
static float (*rv)(O, M); static float mrv(O s, M m) { tellRnd("Value", s); return rv(s, m); }
void rndProbe() { using namespace il2; K k = cls("Torappu.Battle.BattleRandomWrapper"); rf = (decltype(rf))hookAddr(addr(mth(k, "Range", 2, "Single")), (void*)&mrf, "rf"); rq = (decltype(rq))hookAddr(addr(mth(k, "Range", 2, "FP")), (void*)&mrq, "rq"); ri = (decltype(ri))hookAddr(addr(mth(k, "Range", 2, "Int32")), (void*)&mri, "ri"); rn = (decltype(rn))hookAddr(addr(mth(k, "Next", 2, "Int32")), (void*)&mrn, "rn"); rv = (decltype(rv))hookAddr(addr(mth(k, "Value", 0)), (void*)&mrv, "rv"); }
