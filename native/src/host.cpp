// The arksim host: a standard Unity engine plus the game's GameAssembly.dll, with no window, GPU or network.
#include <winsock2.h>
#include <windows.h>
#include <mmsystem.h>
#include "il2.h"
#include "bundle.h"
#include "MinHook.h"
#include "host.h"
#include "jobs.h"
#include "state.h"
#include <algorithm>
#include <cstring>
#include <fstream>
#include <set>
using namespace il2;
HMODULE UP; std::string gameData, dataDir, cacheDir;
// ---------- symbols and crashes ----------
struct Sym { uint32_t rva; std::string name; }; static std::vector<Sym> syms;
static void loadSyms() { if (!syms.empty()) return; std::ifstream f("sym.txt"); std::string l; while (std::getline(f, l)) { size_t p = l.find(' '); syms.push_back({(uint32_t)strtoul(l.c_str(), 0, 16), l.substr(p + 1)}); } if (syms.empty()) syms.push_back({0, "?"}); }
std::string where(void* a) { char b[600]; uint64_t p = (uint64_t)a, g = (uint64_t)GA, u = (uint64_t)UP;
  if (g && p > g && p < g + 0x9a43000) { loadSyms(); uint32_t r = p - g; auto it = std::upper_bound(syms.begin(), syms.end(), r, [](uint32_t v, const Sym& s) { return v < s.rva; }); if (it != syms.begin()) --it; snprintf(b, sizeof b, "GA+%x %s+%x", r, it->name.c_str(), r - it->rva); }
  else if (u && p > u && p < u + 0x2000000) snprintf(b, sizeof b, "UP+%x", (uint32_t)(p - u));
  else { MEMORY_BASIC_INFORMATION m; snprintf(b, sizeof b, "%p", a); if (VirtualQuery(a, &m, sizeof m) && m.State == MEM_COMMIT && m.Type == MEM_IMAGE) { auto* i = (char*)m.AllocationBase; auto* h = (IMAGE_NT_HEADERS*)(i + ((IMAGE_DOS_HEADER*)i)->e_lfanew); uint32_t e = h->OptionalHeader.DataDirectory[0].VirtualAddress; snprintf(b, sizeof b, "%s+%x", e ? i + *(uint32_t*)(i + e + 12) : i == (char*)GetModuleHandleA(nullptr) ? "arksim" : "?", (uint32_t)((char*)a - i)); } } return b; }
void stack(CONTEXT c, int max) { if (c.Rip < 65536) { log("  jumped to a null address"); c.Rip = *(DWORD64*)c.Rsp; c.Rsp += 8; } for (int i = 0; i < max && c.Rip; i++) { log("  #%d %s", i, where((void*)c.Rip).c_str()); DWORD64 base; UNWIND_HISTORY_TABLE h{}; PRUNTIME_FUNCTION f = RtlLookupFunctionEntry(c.Rip, &base, &h); if (!f) { c.Rip = *(DWORD64*)c.Rsp; c.Rsp += 8; continue; } void* hd; DWORD64 est; RtlVirtualUnwind(0, base, c.Rip, f, &c, &hd, &est, 0); } }
void here(int max) { CONTEXT c; RtlCaptureContext(&c); stack(c, max); }
static void crash(EXCEPTION_POINTERS* e) { static LONG once; if (InterlockedIncrement(&once) > 1) return; log("crash %08lx rw %llu address %llx", e->ExceptionRecord->ExceptionCode, (unsigned long long)e->ExceptionRecord->ExceptionInformation[0], (unsigned long long)e->ExceptionRecord->ExceptionInformation[1]); { const CONTEXT& c = *e->ContextRecord; log("  rax %llx rcx %llx rdx %llx rbx %llx rsp %llx rbp %llx rsi %llx rdi %llx r8 %llx r9 %llx r10 %llx r11 %llx r12 %llx r13 %llx r14 %llx r15 %llx", c.Rax, c.Rcx, c.Rdx, c.Rbx, c.Rsp, c.Rbp, c.Rsi, c.Rdi, c.R8, c.R9, c.R10, c.R11, c.R12, c.R13, c.R14, c.R15); } stack(*e->ContextRecord, 48); TerminateProcess(GetCurrentProcess(), 3); }
static LONG WINAPI onException(EXCEPTION_POINTERS* e) { // The engine and the game never catch these themselves. Those in system DLLs may be caught there, so let them pass first and treat them as a crash only if nobody does
  DWORD c = e->ExceptionRecord->ExceptionCode; if (c != 0xC0000005 && c != 0xC000001D && c != 0x80000003 && c != 0xC0000094) return EXCEPTION_CONTINUE_SEARCH;
  MEMORY_BASIC_INFORMATION m; void* at = e->ExceptionRecord->ExceptionAddress; if (VirtualQuery(at, &m, sizeof m) && m.Type == MEM_IMAGE && m.AllocationBase != GA && m.AllocationBase != UP && m.AllocationBase != GetModuleHandleA(0)) return EXCEPTION_CONTINUE_SEARCH; crash(e); return EXCEPTION_CONTINUE_SEARCH;
}
static LONG WINAPI onUnhandled(EXCEPTION_POINTERS* e) { crash(e); return EXCEPTION_EXECUTE_HANDLER; }
static LPTOP_LEVEL_EXCEPTION_FILTER WINAPI keepFilter(LPTOP_LEVEL_EXCEPTION_FILTER) { return nullptr; } // Keep the engine from replacing the one above
// ---------- hooks ----------
// Put the address of the original into *slot first, then enable. It may be called right after enabling: the hook library closes handles after resuming other threads and can hit NtClose at that very moment
void hookInto(void** slot, void* target, void* mine, const char* what) { MH_STATUS s = MH_CreateHook(target, mine, slot); if (s == MH_OK) s = MH_EnableHook(target); if (s != MH_OK) fail("hooking %s failed: %s", what, MH_StatusToString(s)); }
void* hookAddr(void* target, void* mine, const char* what) { void* o = nullptr; hookInto(&o, target, mine, what); return o; }
void* hookM(const char* k, const char* m, int argc, void* mine, const char* sig) { return hookAddr(addr(mth(cls(k), m, argc, sig)), mine, m); }
static uint64_t zero() { return 0; }
void skip(const char* k, const char* m, int argc, const char* sig) { hookM(k, m, argc, (void*)&zero, sig); }
void skipAll(const char* k, std::initializer_list<const char*> names) { K c = cls(k); for (const char* n : names) { bool any = false; void* i = nullptr; while (M m = class_get_methods(c, &i)) if (!strcmp(method_get_name(m), n)) { hookAddr(addr(m), (void*)&zero, n); any = true; } if (!any) fail("no %s.%s", k, n); } }
// ---------- asset bundles: converted to the standard form on first use ----------
static std::set<std::string> missing;
// The asset folder the engine sees is its own data folder (manifests only). Bundles are read from the game folder, converted to the standard form and put in the cache.
static std::string mapped(const std::string& p) {
  std::string s = p, d = dataDir + "/"; for (char& c : s) if (c == '\\') c = '/'; if (s.compare(0, d.size(), d)) return p; std::string rel = s.substr(d.size()), name; for (char c : rel) name += c == '/' ? '~' : c; std::string dst = cacheDir + "/" + name;
  if (GetFileAttributesA(dst.c_str()) != INVALID_FILE_ATTRIBUTES) return dst;
  // A bundle can be in the install folder or in the update folder. Names contain a content hash, so the same name means the same file.
  const std::string a = "StreamingAssets/AB/Windows/", b = "PersistentData/Bundles/"; std::string alt = !rel.compare(0, a.size(), a) ? b + rel.substr(a.size()) : !rel.compare(0, b.size(), b) ? a + rel.substr(b.size()) : rel;
  try { if (fixBundle(gameData + "/" + rel, dst) || fixBundle(gameData + "/" + alt, dst)) return dst; } catch (std::exception& e) { log("conversion failed %s", e.what()); return p; }
  if (missing.insert(rel).second) { log("missing bundle %s", rel.c_str()); std::ofstream(getenv("ARK_MISSING") ? getenv("ARK_MISSING") : "missing.txt", std::ios::app) << rel << "\n"; } return p;
}
// The game decides between an updated bundle and the installed one by whether it exists in the update folder with the right size, so let it look at the real game folder (read-only) when it checks bundle files
static void (*oInfo)(O, O, M); static void myInfo(O self, O path, M m) {
  std::string s = text(path), d = dataDir + "/"; for (char& c : s) if (c == '\\') c = '/';
  oInfo(self, s.size() > 3 && !s.compare(0, d.size(), d) && !s.compare(s.size() - 3, 3, ".ab") ? str(gameData + "/" + s.substr(d.size())) : path, m);
}
typedef O (*LF)(O, uint32_t, uint64_t); static LF oLoad;
static O myLoad(O p, uint32_t, uint64_t off) { return oLoad(str(mapped(text(p))), 0, off); }
// ---------- four interfaces the standard engine lacks ----------
typedef bool (*Pop)(O, O, O, void*, int, float, float, int, bool, bool, int, int, int, int, bool, int, float, float, float, float, bool, bool, uint32_t*); static Pop oPop;
static bool myPop(O g, O s, O f, void* c, int fs, float sc, float ls, int st, bool rt, bool bf, int mn, int mx, int vo, int ho, bool ub, int an, float ex, float ey, float px, float py, bool go, bool ag, bool hg, uint32_t* er) { return oPop(g, s, f, c, fs, sc, ls, st, rt, bf, mn, mx, vo, ho, ub, an, ex, ey, px, py, go, ag, er); }
static void compat() {
  const char* p = "UnityEngine.TextGenerator::Populate_Internal_Injected(System.String,UnityEngine.Font,UnityEngine.Color&,System.Int32,System.Single,System.Single,UnityEngine.FontStyle,System.Boolean,System.Boolean,System.Int32,System.Int32,System.Int32,System.Int32,System.Boolean,UnityEngine.TextAnchor,System.Single,System.Single,System.Single,System.Single,System.Boolean,System.Boolean,System.Boolean,System.UInt32&)";
  oPop = (Pop)resolve_icall(p); add_internal_call(p, (void*)&myPop);
  for (const char* n : {"UnityEngine.TextGenerator::SetHgPunctuationLineBreakingRules(System.String)", "UnityEngine.Camera::set_depthCopy(System.Boolean)", "UnityEngine.Camera::get_scalableRT()"}) add_internal_call(n, (void*)&zero);
}
// ---------- player prefs in the registry: always treated as unset, and never written ----------
static int prefInt(O, int d) { return d; } static float prefFloat(O, float d) { return d; } static O prefString(O, O d) { return d; } static bool prefHas(O) { return false; } static bool prefSet() { return true; } static void prefNone() {}
static void noPrefs() {
  auto put = [](const char* n, void* f) { if (resolve_icall(n)) add_internal_call(n, f); else log("no internal call %s", n); }; const std::string p = "UnityEngine.PlayerPrefs::";
  static const std::pair<const char*, void*> all[] = {{"GetInt(System.String,System.Int32)", (void*)&prefInt}, {"GetFloat(System.String,System.Single)", (void*)&prefFloat}, {"GetString(System.String,System.String)", (void*)&prefString}, {"HasKey(System.String)", (void*)&prefHas}, {"TrySetInt(System.String,System.Int32)", (void*)&prefSet}, {"TrySetFloat(System.String,System.Single)", (void*)&prefSet}, {"TrySetSetString(System.String,System.String)", (void*)&prefSet}, {"DeleteKey(System.String)", (void*)&prefNone}, {"DeleteAll()", (void*)&prefNone}, {"Save()", (void*)&prefNone}};
  static std::vector<std::string> names; names.reserve(16); for (auto& [n, f] : all) { names.push_back(p + n); put(names.back().c_str(), f); }
}
// ---------- per-frame steps ----------
static std::vector<std::pair<std::string, std::function<bool()>>> steps; static size_t cur; int frameNo;
void step(const char* name, std::function<bool()> f) { steps.push_back({name, f}); }
void jump(const char* name) { for (size_t i = 0; i < steps.size(); i++) if (steps[i].first == name) { cur = i - 1; return; } fail("no step %s", name); }
void quit(int code) { profStop(); log("exit %d", code); fflush(stdout); TerminateProcess(GetCurrentProcess(), code); }
static void frame() {
  static bool in; if (in) return; in = true; frameNo++;
  try { while (cur < steps.size()) { static size_t shown = ~0ull; if (shown != cur) { shown = cur; log("[frame %d] step %s", frameNo, il2::tr(steps[cur].first.c_str())); } if (!steps[cur].second()) break; cur++; } if (cur == steps.size()) quit(0); }
  catch (std::exception& e) { log("step %s failed: %s", il2::tr(steps[cur].first.c_str()), e.what()); quit(2); }
  in = false;
}
void paceNext(); static void (*oTasks)(void*); bool inBattle; static void myTasks(void* m) { if (!inBattle) oTasks(m); frame(); if (inBattle) paceNext(); }
template <int N> struct Raise { static void* o; static void mine() { log("null reference %d", N); CONTEXT c; RtlCaptureContext(&c); for (int i = 0; i < 1; i++) { DWORD64 b; void* h; DWORD64 e; auto f = RtlLookupFunctionEntry(c.Rip, &b, nullptr); RtlVirtualUnwind(0, b, c.Rip, f, &c, &h, &e, nullptr); }
  log("  at %s", where((void*)c.Rip).c_str()); auto obj = [](DWORD64 v) -> std::string { MEMORY_BASIC_INFORMATION m; if (v < 65536 || v & 7 || !VirtualQuery((void*)v, &m, sizeof m) || m.State != MEM_COMMIT) return ""; K k = *(K*)v; if ((DWORD64)k < 65536 || (DWORD64)k & 7 || !VirtualQuery(k, &m, sizeof m) || m.State != MEM_COMMIT || (*(K*)((char*)k + 0x40) != k && *(K*)((char*)k + 0x48) != k)) return ""; return cname(k); };
  DWORD64 r[] = {c.Rbx, c.Rbp, c.Rsi, c.Rdi, c.R12, c.R13, c.R14, c.R15}; const char* n[] = {"rbx", "rbp", "rsi", "rdi", "r12", "r13", "r14", "r15"}; for (int i = 0; i < 8; i++) { std::string t = obj(r[i]); if (t.empty()) continue; log("  %s %s", n[i], t.c_str()); for (int q = 2; q < 24; q++) log("     +%x %llx %s", q * 8, (unsigned long long)((DWORD64*)r[i])[q], obj(((DWORD64*)r[i])[q]).c_str()); }
  ((void (*)())o)(); } }; template <int N> void* Raise<N>::o;
// Incremental GC marks every reference write, which costs a few percent. It is not needed here, so turn it off right at startup. The address of the switch is taken from the exported function il2cpp_gc_is_incremental: jump, function, read of the switch
static void plainGC() {
  auto to = [](uint8_t* p) { return p + 5 + *(int32_t*)(p + 1); }; auto* p = (uint8_t*)GetProcAddress(GA, "il2cpp_gc_is_incremental"); if (*p == 0xE9) p = to(p); for (int i = 0; i < 12; i++) if (p[i] == 0xE8) { p = to(p + i); break; }
  if (p[0] != 0x8B || p[1] != 0x05 || p[6] != 0xC3) { log("the incremental GC switch was not found, this will be a little slower"); return; } *(int*)(p + 6 + *(int32_t*)(p + 2)) = 0;
}
static int (*oInit)(const char*); static int myInit(const char* d) {
  int r = oInit(d); log("il2cpp init %d", r); plainGC();
  try { load(GetModuleHandleA("GameAssembly.dll")); compat(); noPrefs();
    oTasks = (void (*)(void*))hookM("UnityEngine.UnitySynchronizationContext", "ExecuteTasks", 0, (void*)&myTasks);
    oInfo = (void (*)(O, O, M))hookM("System.IO.FileInfo", ".ctor", 1, (void*)&myInfo, "String");
    const char* lf = "UnityEngine.AssetBundle::LoadFromFile_Internal(System.String,System.UInt32,System.UInt64)"; oLoad = (LF)resolve_icall(lf); add_internal_call(lf, (void*)&myLoad);
    if (getenv("ARK_NRE")) { Raise<1>::o = hookAddr((char*)GA + 0x4a6660, (void*)&Raise<1>::mine, "raise"); Raise<2>::o = hookAddr((char*)GA + 0x4a6670, (void*)&Raise<2>::mine, "raise"); }
    plan(); }
  catch (std::exception& e) { log("startup error: %s", e.what()); quit(2); }
  return r;
}
// ---------- cleanup: a full one after every battle is too slow (half of the time), so do a real one only every so many battles ----------
// Normally assets and bundles stay loaded, since another squad or stage will probably need them. Unload requests are noted and carried out at cleanup.
static std::vector<int> kept; static O keeper; static M unloadM; static void (*oUnloadAsset)(O, int, M); static bool cleaning = true;
static void myUnloadAsset(O self, int id, M m) { if (cleaning) { oUnloadAsset(self, id, m); return; } keeper = self; unloadM = m; kept.push_back(id); }
void keepAssets() { oUnloadAsset = (void (*)(O, int, M))hookM("Torappu.Resource.AB.ABResourceManager", "_UnloadAssetImpl", 1, (void*)&myUnloadAsset); }
void cleanUp(bool on) { cleaning = on; if (!on) return; std::vector<int> v; v.swap(kept); for (int id : v) oUnloadAsset(keeper, id, unloadM); }
static void (*oUnload)(bool, bool); static void myUnload(bool a, bool b) { if (cleaning) oUnload(a, b); }
static void (*oGC)(int); static void myGC(int g) { if (cleaning) oGC(g); } void gcNow() { oGC(0); }
// ---------- network off: every network call fails ----------
static int netFail() { static int n; if (!n++) log("blocked an attempt to use the network"); WSASetLastError(WSAENETDOWN); return -1; }
static int dnsFail() { netFail(); return WSAHOST_NOT_FOUND; } static void* httpFail() { netFail(); SetLastError(12029); return nullptr; }
static void offline() {
  auto cut = [](const char* dll, std::initializer_list<const char*> names, void* f) { HMODULE m = LoadLibraryA(dll); for (const char* n : names) if (void* t = m ? (void*)GetProcAddress(m, n) : nullptr) hookAddr(t, f, n); };
  cut("ws2_32.dll", {"connect", "WSAConnect", "sendto", "WSASendTo"}, (void*)&netFail); cut("ws2_32.dll", {"getaddrinfo", "GetAddrInfoW", "GetAddrInfoExW"}, (void*)&dnsFail); cut("winhttp.dll", {"WinHttpConnect"}, (void*)&httpFail); cut("wininet.dll", {"InternetConnectW", "InternetConnectA"}, (void*)&httpFail);
}
// ---------- the screen is fixed at 1280×720 (no window shown). The rules for which way enemies face use the screen size ----------
static decltype(&CreateWindowExW) oWindow;
static HWND WINAPI myWindow(DWORD ex, LPCWSTR k, LPCWSTR t, DWORD st, int x, int y, int w, int h, HWND p, HMENU m, HINSTANCE i, LPVOID a) {
  HWND r = oWindow(ex, k, t, st, x, y, w, h, p, m, i, a); wchar_t n[64] = L""; if (r) GetClassNameW(r, n, 64); if (wcscmp(n, L"Unity.BatchModeWindow")) return r;
  RECT o, c; GetWindowRect(r, &o); GetClientRect(r, &c); SetWindowPos(r, 0, 0, 0, o.right - o.left - c.right + 1280, o.bottom - o.top - c.bottom + 720, SWP_NOACTIVATE | SWP_NOZORDER | SWP_NOREDRAW | SWP_NOSENDCHANGING); return r;
}
// ---------- things the main loop asks the system every frame: without a window there is no need during battle ----------
static decltype(&PeekMessageA) oPeek; static BOOL WINAPI myPeek(LPMSG m, HWND h, UINT a, UINT b, UINT f) { static int n; if (inBattle && ++n % 256) return FALSE; stateTouch(m, sizeof *m); return oPeek(m, h, a, b, f); }
static MMRESULT WINAPI noPeriod(UINT) { return 0; }
// Windows treats a process without a window as a background program: lower clock speed and waits rounded to 15 ms. Tell it not to
static void fullSpeed() {
  struct { ULONG version, control, state; } p{1, 1 | 4, 0}; auto set = (BOOL(WINAPI*)(HANDLE, int, LPVOID, DWORD))GetProcAddress(GetModuleHandleA("kernel32.dll"), "SetProcessInformation"); if (set) set(GetCurrentProcess(), 4, &p, sizeof p);
  if (auto f = (MMRESULT(WINAPI*)(UINT))GetProcAddress(LoadLibraryA("winmm.dll"), "timeBeginPeriod")) f(1);
}
int main(int argc, char** argv) {
  char me[MAX_PATH]; GetModuleFileNameA(0, me, MAX_PATH); std::string home = me; for (char& c : home) if (c == '\\') c = '/'; home = home.substr(0, home.rfind('/')); SetCurrentDirectoryA(home.c_str());
  { std::ifstream f(home + "/game.txt"); std::getline(f, gameData); while (!gameData.empty() && (gameData.back() == '\r' || gameData.back() == ' ')) gameData.pop_back(); } dataDir = home + "/data"; cacheDir = home + "/cache"; CreateDirectoryA(cacheDir.c_str(), 0);
  if (getenv("ARK_SERVE")) grabOutput(); // Standard output is reserved for the interface and must be replaced before the engine loads
  log("start"); fullSpeed();
  if (getenv("ARK_EXTRATHREADS")) for (int i = 0; i < 4; i++) CreateThread(nullptr, 0, [](void*) -> DWORD { Sleep(INFINITE); return 0; }, nullptr, 0, nullptr); // For testing: on real Windows a process starts with a few system threads
  AddVectoredExceptionHandler(1, onException); SetUnhandledExceptionFilter(onUnhandled); MH_Initialize(); hookAddr((void*)&SetUnhandledExceptionFilter, (void*)&keepFilter, "SetUnhandledExceptionFilter"); stateInit(); { extern void grabWatch(); grabWatch(); } UP = LoadLibraryA("UnityPlayer.dll"); GA = LoadLibraryA("GameAssembly.dll"); if (!UP || !GA) { log("load failed %lu", GetLastError()); return 1; } log("engine and game code loaded");
  offline(); oPeek = (decltype(oPeek))hookAddr((void*)&PeekMessageA, (void*)&myPeek, "PeekMessageA"); for (const char* n : {"timeBeginPeriod", "timeEndPeriod"}) hookAddr((void*)GetProcAddress(LoadLibraryA("winmm.dll"), n), (void*)&noPeriod, n); oUnload = (void (*)(bool, bool))hookAddr((char*)UP + 0x4a3c50, (void*)&myUnload, "GarbageCollectSharedAssets"); oGC = (void (*)(int))hookAddr((void*)GetProcAddress(GA, "il2cpp_gc_collect"), (void*)&myGC, "il2cpp_gc_collect"); oWindow = (decltype(oWindow))hookAddr((void*)&CreateWindowExW, (void*)&myWindow, "CreateWindowExW"); oInit = (int (*)(const char*))hookAddr((void*)GetProcAddress(GA, "il2cpp_init"), (void*)&myInit, "il2cpp_init");
  log("hooks installed, entering the engine"); auto um = (int (*)(HINSTANCE, HINSTANCE, LPWSTR, int))GetProcAddress(UP, "UnityMain"); return um(GetModuleHandleA(0), 0, GetCommandLineW(), 0);
}
