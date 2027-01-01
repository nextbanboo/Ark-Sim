// How it works: when saving, writable memory is made read-only. Whoever first writes to a block has it copied away and unlocked first (copy on write).
// When restoring, the saved blocks are copied back, and the registers and stack of the main thread are put back as they were. A helper thread does the copying while the main thread waits.
// The engine's other threads are all waiting for work during battle. Before saving or restoring, make sure they really are; for a restore they must be at the same place as when saving, otherwise it is abandoned.
#include "state.h"
#include "host.h"
#include "il2.h"
#include <winternl.h>
#include <tlhelp32.h>
#include <intrin.h>
#include <cstring>
#include <algorithm>
using std::max; using std::min;
constexpr size_t CH = 16384, MAXSNAP = 100; // 16 KB per block
typedef NTSTATUS(NTAPI* AllocF)(HANDLE, PVOID*, ULONG_PTR, PSIZE_T, ULONG, ULONG); typedef NTSTATUS(NTAPI* FreeF)(HANDLE, PVOID*, PSIZE_T, ULONG); typedef NTSTATUS(NTAPI* CloseF)(HANDLE);
static AllocF oAlloc; static FreeF oFree; static CloseF oClose;
static void die(int c) { il2::log("snapshot module error %d", c); TerminateProcess(GetCurrentProcess(), c); }
template <class V, size_t N> struct List { V v[N]; uint32_t n; void add(const V& x) { if (n >= N) die(77); v[n++] = x; } void erase(uint32_t i) { v[i] = v[--n]; } };
struct Region { char* base; size_t size; DWORD prot; uint32_t first; int since; uint32_t chunks() const { return (uint32_t)((size + CH - 1) / CH); } }; // since: the snapshot after which it was registered
struct Range { char* base; size_t size; int snap; };  // Allocations and frees after a given snapshot
struct Block { char* base; size_t size; };
struct Other { DWORD id; HANDLE h; char* top; uint64_t rip, rsp; };
struct Snap { uint32_t start, regions, chunks, closed, gone; size_t eager; CONTEXT ctx; char* sp; size_t stackSize; uint32_t othersN; Other others[256]; };
struct Shared { // All of this lives in memory that a restore does not touch
  HMODULE nt;   volatile long cmd, parked, resumed, holder, closer; volatile int arg; HANDLE go, main; DWORD mainId; bool active; int top; char *stackTop, *mainTeb; size_t faults; double saveMs, loadMs;
  List<Other, 256> threads; bool failed, check; Block sys[2]; DWORD helperId; Snap snap[MAXSNAP]; List<Region, 16384> reg; uint32_t order[16384], ordered; List<Block, 4096> eager; List<Block, 2048> ours, skip; List<Range, 65536> fresh, committed, freed, gone; List<HANDLE, 262144> closed;
  char* data; size_t dataCap; uint32_t* ent; uint32_t entN, entCap; char* side; size_t sideAt, sideCap; uint8_t* writable; int8_t* mark; uint32_t chunks, chunkCap;
};
static Shared* X; static void* handlerEntry;
static long me() { return (long)__readgsdword(0x48); }
struct Lock { bool got; Lock() { if (X->holder == me()) { got = false; return; } while (_InterlockedCompareExchange(&X->holder, me(), 0)) _mm_pause(); got = true; } ~Lock() { if (got) _InterlockedExchange(&X->holder, 0); } };
static bool on(HANDLE h) { return X && X->active && h == GetCurrentProcess() && X->holder != me(); } // The helper's own operations are not tracked
static bool overlaps(char* a, size_t n, char* b, size_t m) { return a < b + m && b < a + n; }
static double nowMs() { LARGE_INTEGER t, f; QueryPerformanceCounter(&t); QueryPerformanceFrequency(&f); return 1000.0 * t.QuadPart / f.QuadPart; }

static void* raw(size_t bytes, bool commit) { PVOID p = nullptr; SIZE_T n = bytes; if (oAlloc(GetCurrentProcess(), &p, 0, &n, MEM_RESERVE | (commit ? MEM_COMMIT : 0) | MEM_TOP_DOWN, PAGE_READWRITE) < 0) die(78); if (X) X->ours.add({(char*)p, n}); return p; }
static void grow(char* base, size_t& cap, size_t want, size_t step = 64ull << 20) { if (want <= cap) return; size_t to = (want + step) & ~(step - 1); PVOID p = base + cap; SIZE_T n = to - cap; if (oAlloc(GetCurrentProcess(), &p, 0, &n, MEM_COMMIT, PAGE_READWRITE) < 0) die(79); cap = to; }
char* stateKeep(size_t bytes) { return (char*)raw(bytes, true); } char* stateReserve(size_t bytes) { return (char*)raw(bytes, false); } void stateGrow(char* base, size_t& cap, size_t want) { grow(base, cap, want, 1 << 20); }

static Region* regionOf(char* a) { // Sorted by address, binary search
  if (X->ordered != X->reg.n) { X->ordered = X->reg.n; for (uint32_t i = 0; i < X->reg.n; i++) X->order[i] = i; std::sort(X->order, X->order + X->reg.n, [](uint32_t p, uint32_t q) { return X->reg.v[p].base < X->reg.v[q].base; }); }
  uint32_t lo = 0, hi = X->reg.n; while (lo < hi) { uint32_t m = (lo + hi) / 2; if (X->reg.v[X->order[m]].base <= a) lo = m + 1; else hi = m; } if (!lo) return nullptr; Region& r = X->reg.v[X->order[lo - 1]]; return a < r.base + r.size ? &r : nullptr;
}
static Region* regionOfChunk(uint32_t c) { uint32_t lo = 0, hi = X->reg.n; while (lo < hi) { uint32_t m = (lo + hi) / 2; if (X->reg.v[m].first <= c) lo = m + 1; else hi = m; } if (!lo || c >= X->reg.v[lo - 1].first + X->reg.v[lo - 1].chunks()) die(90); return &X->reg.v[lo - 1]; }
static char* chunk(const Region& r, uint32_t k, size_t* n) { *n = min(CH, r.size - k * CH); return r.base + k * CH; }
static void store(uint32_t c, const char* at, size_t n) { grow(X->data, X->dataCap, (X->entN + 1ull) * CH); if (X->entN >= X->entCap) die(80); memcpy(X->data + X->entN * CH, at, n); X->ent[X->entN++] = c; X->mark[c] = (int8_t)X->top; }
static bool touch(char* a) { // Someone wants to write to this block: save the original first, then unlock it
  Region* r = regionOf(a); if (!r) return false; uint32_t k = (uint32_t)((a - r->base) / CH), c = r->first + k; if (X->writable[c]) return true; size_t n; char* p = chunk(*r, k, &n); store(c, p, n);
  PVOID b = p; DWORD o; if (!VirtualProtect(b, n, r->prot, &o)) die(81); X->writable[c] = 1; X->faults++; X->ent[X->entCap - 200 + (X->faults % 64) * 2] = (uint32_t)((uint64_t)a >> 32); X->ent[X->entCap - 200 + (X->faults % 64) * 2 + 1] = (uint32_t)(uint64_t)a; return true;
}
static void touchAll(char* a, size_t n) { for (char* p = a; p < a + n; p = (char*)(((uintptr_t)p + 4096) & ~4095ull)) touch(p); }
static LONG CALLBACK onFault(EXCEPTION_POINTERS* e) {
  if (!X || e->ExceptionRecord->ExceptionCode != EXCEPTION_ACCESS_VIOLATION || e->ExceptionRecord->ExceptionInformation[0] != 1) return EXCEPTION_CONTINUE_SEARCH;
  char* a = (char*)e->ExceptionRecord->ExceptionInformation[1]; Lock l; if (X->active && touch(a)) return EXCEPTION_CONTINUE_EXECUTION; // If the helper is saving or discarding a snapshot, wait for it to finish
  MEMORY_BASIC_INFORMATION m; DWORD ok = PAGE_READWRITE | PAGE_WRITECOPY | PAGE_EXECUTE_READWRITE | PAGE_EXECUTE_WRITECOPY; // After waiting, the snapshot turned out to be discarded (the GC thread can run into this): the page is unlocked already, so just retry
  return VirtualQuery(a, &m, sizeof m) && m.State == MEM_COMMIT && (m.Protect & ok) && !(m.Protect & PAGE_GUARD) ? EXCEPTION_CONTINUE_EXECUTION : EXCEPTION_CONTINUE_SEARCH;
}

// ---------- allocations, frees and handle closes after a snapshot ----------
typedef NTSTATUS(NTAPI* AllocExF)(HANDLE, PVOID*, PSIZE_T, ULONG, ULONG, PVOID, ULONG); static AllocExF oAllocEx; // Newer Windows versions sometimes use this one
template <class R> static NTSTATUS allocate(HANDLE h, PVOID* base, PSIZE_T size, ULONG type, R real) {
  if (!on(h)) return real();
  Lock l; if ((type & MEM_RESERVE) || !*base) { NTSTATUS s = real(); if (s >= 0) X->fresh.add({(char*)*base, *size, X->top}); return s; }
  // Commit within an existing reservation: note the pages that are really new; pages that were "fake freed" must be zeroed
  char* a = (char*)((uintptr_t)*base & ~4095ull); size_t n = (((uintptr_t)*base + *size + 4095) & ~4095ull) - (uintptr_t)a;
  for (char* p = a; p < a + n;) { MEMORY_BASIC_INFORMATION m; if (!VirtualQuery(p, &m, sizeof m)) break; size_t k = min((size_t)((char*)m.BaseAddress + m.RegionSize - p), (size_t)(a + n - p)); if (m.State == MEM_RESERVE) X->committed.add({p, k, X->top}); else if (m.State == MEM_COMMIT) touchAll(p, k); p += k; } // Committing again would make read-only pages writable, so track and unlock them first
  for (uint32_t i = 0; i < X->gone.n;) { Range d = X->gone.v[i]; if (!overlaps(d.base, d.size, a, n)) { i++; continue; } char *b = max(d.base, a), *e = min(d.base + d.size, a + n); memset(b, 0, e - b); X->gone.erase(i); if (b > d.base) X->gone.add({d.base, (size_t)(b - d.base), d.snap}); if (d.base + d.size > e) X->gone.add({e, (size_t)(d.base + d.size - e), d.snap}); }
  return real();
}
static NTSTATUS NTAPI myAlloc(HANDLE h, PVOID* base, ULONG_PTR z, PSIZE_T size, ULONG type, ULONG prot) { return allocate(h, base, size, type, [&] { return oAlloc(h, base, z, size, type, prot); }); }
static NTSTATUS NTAPI myAllocEx(HANDLE h, PVOID* base, PSIZE_T size, ULONG type, ULONG prot, PVOID more, ULONG n) { return allocate(h, base, size, type, [&] { return oAllocEx(h, base, size, type, prot, more, n); }); }
static NTSTATUS NTAPI myFree(HANDLE h, PVOID* base, PSIZE_T size, ULONG type) {
  if (!on(h)) return oFree(h, base, size, type);
  Lock l; char* a = (char*)*base; for (uint32_t i = 0; i < X->fresh.n; i++) { Range& f = X->fresh.v[i]; if (f.snap == X->top && a >= f.base && a < f.base + f.size) { NTSTATUS s = oFree(h, base, size, type); if ((type & MEM_RELEASE) && s >= 0) X->fresh.erase(i); return s; } } // Allocated after the snapshot, so really free it
  if (type & MEM_RELEASE) { X->freed.add({a, 0, X->top}); return 0; } // The snapshot still contains it: do not really free it yet
  // Decommit: the range may include pages that were never committed. Note only the committed ones, otherwise a later commit would zero pages that do not exist. Size 0 means from here to the end of the block
  MEMORY_BASIC_INFORMATION m; char *b = (char*)((uintptr_t)a & ~4095ull), *e = (char*)(((uintptr_t)a + *size + 4095) & ~4095ull); if (!*size) { VirtualQuery(a, &m, sizeof m); void* whole = m.AllocationBase; for (e = b; VirtualQuery(e, &m, sizeof m) && m.AllocationBase == whole;) e = (char*)m.BaseAddress + m.RegionSize; }
  for (char* p = b; p < e && VirtualQuery(p, &m, sizeof m);) { char* q = min((char*)m.BaseAddress + m.RegionSize, e); if (m.State == MEM_COMMIT) X->gone.add({p, (size_t)(q - p), X->top}); p = q; } return 0;
}
static NTSTATUS NTAPI myClose(HANDLE h) { if (!on(GetCurrentProcess()) || X->closer == me()) return oClose(h); Lock l; X->closed.add(h); return 0; } // The snapshot may still need it; really close it when the snapshot is discarded
static void pretouch(void* b, size_t n) { if (!X || !X->active || !b || X->holder == me()) return; Lock l; touchAll((char*)b, n); }
void stateTouch(void* b, size_t n) { pretouch(b, n); }
// A kernel write to a read-only page simply fails (onFault is not called), so the places these system calls write to must be unlocked first. IO: which parameter is the status block; BUF, LEN: the buffer and its size (a negative LEN means that fixed size)
typedef NTSTATUS(NTAPI* Any)(void*, void*, void*, void*, void*, void*, void*, void*, void*, void*, void*, void*);
template <int IO, int BUF, int LEN, int N> struct Writes {
  static Any o; static NTSTATUS NTAPI mine(void* a, void* b, void* c, void* d, void* e, void* f, void* g, void* h, void* i, void* j, void* k, void* l) { if (X && X->active) { void* v[] = {a, b, c, d, e, f, g, h, i, j, k, l}; if (IO >= 0) pretouch(v[IO & 15], 16); if (BUF >= 0) pretouch(v[BUF & 15], LEN < 0 ? -LEN : (uint32_t)(size_t)v[LEN & 15]); } return o(a, b, c, d, e, f, g, h, i, j, k, l); }
  static void on(const char* name) { if (void* f = (void*)GetProcAddress(X->nt, name)) hookInto((void**)&o, f, (void*)&mine, name); }
}; template <int IO, int BUF, int LEN, int N> Any Writes<IO, BUF, LEN, N>::o;

// ---------- registering which memory to manage ----------
static void whole(char* p) { MEMORY_BASIC_INFORMATION m; if (!VirtualQuery(p, &m, sizeof m) || !m.AllocationBase) return; char *a = (char*)m.AllocationBase, *e = a; while (VirtualQuery(e, &m, sizeof m) && m.AllocationBase == a) e += m.RegionSize; X->skip.add({a, (size_t)(e - a)}); }
struct ThreadInfo { NTSTATUS status; int pad; char* teb; uint64_t process, id; char rest[16]; };
template <class V> static void eachThread(V f) { // Threads alive in this process; close the handle when done
  HMODULE n = X->nt; static auto q = (NTSTATUS(NTAPI*)(HANDLE, int, PVOID, ULONG, PULONG))GetProcAddress(n, "NtQueryInformationThread"); static auto next = (NTSTATUS(NTAPI*)(HANDLE, HANDLE, ACCESS_MASK, ULONG, ULONG, PHANDLE))GetProcAddress(n, "NtGetNextThread");
  auto one = [&](HANDLE h) { ThreadInfo b{}; if (q(h, 0, &b, sizeof b, nullptr) < 0 || !b.teb) die(86); if (b.status == STILL_ACTIVE) f(b); };
  if (next) { HANDLE h = nullptr, k; while (next(GetCurrentProcess(), h, THREAD_QUERY_INFORMATION, 0, 0, &k) >= 0) { if (h) oClose(h); h = k; one(h); } if (h) oClose(h); return; }
  HANDLE s = CreateToolhelp32Snapshot(TH32CS_SNAPTHREAD, 0); THREADENTRY32 t{}; t.dwSize = sizeof t; for (BOOL k = Thread32First(s, &t); k; k = Thread32Next(s, &t)) if (t.th32OwnerProcessID == GetCurrentProcessId()) if (HANDLE h = OpenThread(THREAD_QUERY_INFORMATION, FALSE, t.th32ThreadID)) { one(h); oClose(h); } oClose(s);
}
static bool sameThreads() { // Whether any thread was created or exited
  uint32_t n = 0; bool ok = true; eachThread([&](const ThreadInfo& b) { if (b.id == X->mainId || b.id == X->helperId) return; n++; bool in = false; for (uint32_t i = 0; i < X->threads.n; i++) in |= X->threads.v[i].id == b.id; ok &= in; }); return ok && n == X->threads.n;
}
static void others() { // Stacks and thread blocks of other threads are left alone; the main thread's stack and TLS are copied separately
  bool wine = GetProcAddress(X->nt, "wine_get_version");
  eachThread([&](const ThreadInfo& b) {
    char *top = *(char**)(b.teb + 8), *bottom = *(char**)(b.teb + 0x1478); X->skip.add({bottom, (size_t)(top - bottom)}); whole(b.teb); if (wine) whole(*(char**)(b.teb + 0x370)); // Wine keeps the kernel stacks of threads in normal memory too
    if (b.id != X->mainId && b.id != X->helperId) { HANDLE h = OpenThread(THREAD_ALL_ACCESS, FALSE, (DWORD)b.id); if (!h) die(91); X->threads.add({(DWORD)b.id, h, top, 0, 0}); }
    if (b.id != X->mainId && b.id != X->helperId) { X->eager.add({b.teb + 0x1480, 0x200}); X->eager.add({b.teb + 0x1780, 8}); X->eager.add({b.teb + 0x17c8, 8}); } // Pointers in thread slots point to memory that gets rewound, so they must be rewound too
    if (b.id == X->mainId) { X->stackTop = top; X->mainTeb = b.teb; X->eager.add({b.teb + 0x68, 4}); X->eager.add({b.teb + 0x1480, 0x200}); X->eager.add({b.teb + 0x1780, 8}); X->eager.add({b.teb + 0x17c8, 8}); } }); // Last error, TLS slots, TLS expansion slots, FLS
  char* peb = *(char**)((char*)NtCurrentTeb() + 0x60); X->skip.add({peb, 0x1000}); X->eager.add({peb + 0x80, 8}); X->eager.add({peb + 0xe8, 8}); X->eager.add({peb + 0x240, 0x80}); if (!X->stackTop) die(87); // Which TLS slots are taken and how many heaps exist is stored in the process block
}
static bool excluded(char* b, size_t n) { for (uint32_t i = 0; i < X->ours.n; i++) if (overlaps(b, n, X->ours.v[i].base, X->ours.v[i].size)) return true; for (uint32_t i = 0; i < X->skip.n; i++) if (overlaps(b, n, X->skip.v[i].base, X->skip.v[i].size)) return true; return false; }
static void enroll(bool first, int since) {
  HMODULE own[] = {GetModuleHandleA("GameAssembly.dll"), GetModuleHandleA("UnityPlayer.dll"), GetModuleHandleA("baselib.dll"), GetModuleHandleA(nullptr)}; MEMORY_BASIC_INFORMATION m; uint32_t old = X->reg.n; void* lastImage = nullptr;
  for (char* a = nullptr; VirtualQuery(a, &m, sizeof m); a = (char*)m.BaseAddress + m.RegionSize) {
    DWORD p = m.Protect; if (m.State != MEM_COMMIT || (m.Type != MEM_PRIVATE && m.Type != MEM_IMAGE) || !(p == PAGE_READWRITE || p == PAGE_WRITECOPY || p == PAGE_EXECUTE_READWRITE || p == PAGE_EXECUTE_WRITECOPY)) continue;
    char *b = (char*)m.BaseAddress, *e = b + m.RegionSize; if (excluded(b, e - b)) continue; bool mine = m.Type == MEM_PRIVATE; for (HMODULE h : own) mine |= m.AllocationBase == h;
    if (!mine) { if (!first) continue; Block* last = X->eager.n ? &X->eager.v[X->eager.n - 1] : nullptr; if (last && last->base + last->size == b) last->size += e - b; else X->eager.add({b, (size_t)(e - b)}); continue; } // Data of system DLLs is small, so copy all of it every time
    if (p == PAGE_WRITECOPY) p = PAGE_READWRITE; if (p == PAGE_EXECUTE_WRITECOPY) p = PAGE_EXECUTE_READWRITE; // Written and unwritten pages of an image have different protection values that mean the same
    while (b < e) { char* n = e; bool in = false; for (uint32_t i = 0; i < old; i++) { Region& r = X->reg.v[i]; if (r.base + r.size <= b || r.base >= e) continue; if (b >= r.base && b < r.base + r.size) { n = min(e, r.base + r.size); in = true; break; } if (r.base > b && r.base < n) n = r.base; } if (!in) { Region* last = X->reg.n > old && m.Type == MEM_IMAGE ? &X->reg.v[X->reg.n - 1] : nullptr; if (last && last->base + last->size == b && last->prot == p && lastImage == m.AllocationBase) { X->chunks -= last->chunks(); last->size += n - b; } else X->reg.add({b, (size_t)(n - b), p, X->chunks, since}); X->chunks += X->reg.v[X->reg.n - 1].chunks(); lastImage = m.Type == MEM_IMAGE ? m.AllocationBase : nullptr; } b = n; }
  }
  X->ordered = ~0u; if (X->chunks > X->chunkCap) die(82);
}

struct MapRow { char* b; size_t n; DWORD state, prot, type; }; static MapRow* mapA() { return *(MapRow**)(X->ent + X->entCap - 310); }
static uint32_t mapOf(MapRow* o) { uint32_t n = 0; MEMORY_BASIC_INFORMATION m; for (char* a = nullptr; VirtualQuery(a, &m, sizeof m); a = (char*)m.BaseAddress + m.RegionSize) { if (excluded((char*)m.BaseAddress, m.RegionSize)) continue; DWORD p = m.State == MEM_COMMIT ? m.Protect : 0; if (p == PAGE_READONLY || p == PAGE_WRITECOPY) p = PAGE_READWRITE; if (n && o[n - 1].b + o[n - 1].n == (char*)m.BaseAddress && o[n - 1].state == m.State && o[n - 1].prot == p && o[n - 1].type == m.Type) o[n - 1].n += m.RegionSize; else o[n++] = {(char*)m.BaseAddress, m.RegionSize, m.State, p, m.Type}; } return n; }
// Self-check (debug): copy everything when saving and compare byte by byte after restoring
static char* whole_; static void auditSave() { if (!X->check) return; size_t b = 0; for (uint32_t i = 0; i < X->reg.n; i++) b += X->reg.v[i].size; whole_ = (char*)raw(b, true); for (uint32_t i = 0; i < X->reg.n; i++) { memcpy(whole_, X->reg.v[i].base, X->reg.v[i].size); whole_ += X->reg.v[i].size; } whole_ -= b; *(char**)(X->ent + X->entCap - 300) = whole_; MapRow* rows = (MapRow*)raw(200000 * 32, true); *(MapRow**)(X->ent + X->entCap - 310) = rows; *(uint32_t*)(X->ent + X->entCap - 312) = mapOf(rows); char* tb = (char*)raw(0x4000, true); *(char**)(X->ent + X->entCap - 320) = tb; memcpy(tb, X->mainTeb, 0x2000); char* peb = *(char**)((char*)NtCurrentTeb() + 0x60); memcpy(tb + 0x2000, peb, 0x1000); }
static void auditLoad() { if (!X->check) return;
  { char* tb = *(char**)(X->ent + X->entCap - 320); char* t = X->mainTeb; char* peb = *(char**)((char*)NtCurrentTeb() + 0x60); for (int i = 0; i < 0x2000; i += 8) if (memcmp(tb + i, t + i, 8)) il2::log("   TEB+%x was %llx now %llx", i, *(unsigned long long*)(tb + i), *(unsigned long long*)(t + i)); for (int i = 0; i < 0x1000; i += 8) if (memcmp(tb + 0x2000 + i, peb + i, 8)) il2::log("   PEB+%x was %llx now %llx", i, *(unsigned long long*)(tb + 0x2000 + i), *(unsigned long long*)(peb + i)); }
  { MapRow* a = mapA(); MapRow* b = a + 100000; uint32_t na = *(uint32_t*)(X->ent + X->entCap - 312), nb = mapOf(b), i = 0, j = 0, shown = 0; while (i < na || j < nb) { if (i < na && j < nb && !memcmp(&a[i], &b[j], sizeof(MapRow))) { i++; j++; continue; } if (shown++ > 12) break; if (i < na) il2::log("   was %p+%zx %lx %lx %lx", a[i].b, a[i].n, a[i].state, a[i].prot, a[i].type); if (j < nb) il2::log("   now %p+%zx %lx %lx %lx", b[j].b, b[j].n, b[j].state, b[j].prot, b[j].type); if (i < na && j < nb) { char *ea = a[i].b + a[i].n, *eb = b[j].b + b[j].n; if (ea <= eb) i++; if (eb <= ea) j++; } else { i++; j++; } } }
 char* w = *(char**)(X->ent + X->entCap - 300); uint32_t* out = X->ent + X->entCap - 400; out[0] = 0; for (uint32_t i = 0; i < X->reg.n; i++) { Region& r = X->reg.v[i]; for (size_t p = 0; p < r.size; p += 4096) { MEMORY_BASIC_INFORMATION m; if (!(p % CH)) if (!VirtualQuery(r.base + p, &m, sizeof m) || m.State != MEM_COMMIT) { if (out[0] < 30) { out[1 + out[0] * 3] = (uint32_t)((uint64_t)(r.base + p) >> 32); out[2 + out[0] * 3] = (uint32_t)(uint64_t)(r.base + p); out[3 + out[0] * 3] = 999999; out[0]++; } p += CH - 4096; continue; } if (memcmp(r.base + p, w + p, 4096)) { if (out[0] < 30) { size_t q = 0; while (r.base[p + q] == w[p + q]) q++; out[1 + out[0] * 3] = (uint32_t)((uint64_t)(r.base + p + q) >> 32); out[2 + out[0] * 3] = (uint32_t)(uint64_t)(r.base + p + q); out[3 + out[0] * 3] = X->writable[r.first + p / CH]; out[0]++; } } } w += r.size; } }
// ---------- the helper thread ----------
// This thread's own slots are not rewound, so it must not call functions that quietly allocate memory for a thread (getenv, printf and the like): after a restore that memory would belong to someone else.
static bool sample(Other& t) { if (SuspendThread(t.h) == (DWORD)-1) return false; CONTEXT c; c.ContextFlags = CONTEXT_CONTROL; bool ok = GetThreadContext(t.h, &c); ResumeThread(t.h); t.rip = c.Rip; t.rsp = c.Rsp; bool in = false; for (auto& b : X->sys) in |= b.base && (char*)c.Rip >= b.base && (char*)c.Rip < b.base + b.size; return ok && in; } // Stopped inside a system call
static void nap(double ms) { for (double t = nowMs(); nowMs() - t < ms;) SwitchToThread(); } // No Sleep: on real Windows, Sleep(1) can take 15 ms
static bool idle(int ms) { // Look twice with a pause in between; only if every thread is at the same place inside a system call both times does it count as idle
  if (!X->sys[0].base) { int k = 0; for (const char* d : {"ntdll.dll", "win32u.dll"}) if (char* a = (char*)GetModuleHandleA(d)) X->sys[k++] = {a, ((IMAGE_NT_HEADERS*)(a + ((IMAGE_DOS_HEADER*)a)->e_lfanew))->OptionalHeader.SizeOfImage}; }
  Other was[256]; for (double end = nowMs() + ms;;) { bool ok = true; for (uint32_t i = 0; i < X->threads.n; i++) { ok &= sample(X->threads.v[i]); was[i] = X->threads.v[i]; } if (ok) { nap(0.5); for (uint32_t i = 0; i < X->threads.n && ok; i++) ok = sample(X->threads.v[i]) && X->threads.v[i].rip == was[i].rip && X->threads.v[i].rsp == was[i].rsp; if (ok) return sameThreads(); } if (nowMs() > end) return false; nap(0.5); }
}
static void put(const void* p, size_t n) { grow(X->side, X->sideCap, X->sideAt + n); memcpy(X->side + X->sideAt, p, n); X->sideAt += n; }
static void save() {
  double t = nowMs(); bool first = !X->active; int k = ++X->top; if (k >= (int)MAXSNAP) die(83); Snap& s = X->snap[k]; if (first) { X->eager.n = X->skip.n = X->threads.n = 0; X->stackTop = nullptr; others(); } if (!idle(2000)) { X->top--; X->failed = true; return; } enroll(first, k);
  s = {}; s.start = X->entN; s.regions = X->reg.n; s.chunks = X->chunks; s.closed = X->closed.n; s.gone = X->gone.n; s.eager = X->sideAt; s.ctx.ContextFlags = CONTEXT_FULL; if (!GetThreadContext(X->main, &s.ctx)) die(88); s.sp = (char*)(s.ctx.Rsp - 256); s.stackSize = X->stackTop - s.sp;
  for (uint32_t i = 0; i < X->eager.n; i++) put(X->eager.v[i].base, X->eager.v[i].size); put(X->gone.v, X->gone.n * sizeof(Range)); put(s.sp, s.stackSize); s.othersN = X->threads.n; for (uint32_t i = 0; i < s.othersN; i++) { Other& t = s.others[i] = X->threads.v[i]; put((char*)t.rsp, t.top - (char*)t.rsp); }
  for (uint32_t i = 0; i < X->reg.n; i++) { Region& r = X->reg.v[i]; uint32_t cn = r.chunks(); size_t n;
    if (r.since == k) { memset(X->writable + r.first, 0, cn); memset(X->mark + r.first, -1, cn); DWORD o; if (!VirtualProtect(r.base, r.size, (r.prot & 0xf0) ? PAGE_EXECUTE_READ : PAGE_READONLY, &o)) die(84); } // Newly registered: make it read-only
    else for (uint32_t c = 0; c < cn; c++) if (X->writable[r.first + c]) { char* p = chunk(r, c, &n); store(r.first + c, p, n); } } // Already unlocked: just save another copy
  // When the system dispatches an exception it counts references on registered handlers, and that counter is in the heap. Unlock these places first, otherwise handling a write to a read-only page would itself write to one
  X->active = true; char* head = (char*)handlerEntry; char* e = head; for (int i = 0; i < 64; i++) { touch(e); char* refs = *(char**)(e + 16); MEMORY_BASIC_INFORMATION m; if (VirtualQuery(refs, &m, sizeof m) && m.State == MEM_COMMIT) touch(refs); e = *(char**)e; if (e == head) break; }
  X->saveMs = nowMs() - t; if (k == 0) auditSave();
}
static void tell() { if (getenv("ARK_STATEDBG")) for (uint32_t i = 0; i < X->threads.n; i++) { Other& t = X->threads.v[i]; uint64_t* sp = (uint64_t*)t.rsp; std::string up; for (int q = 0; q < 200 && (char*)(sp + q) < t.top; q++) { std::string w = where((void*)sp[q]); if (w[0] == 'U' || w[0] == 'G') { up += " " + w.substr(0, 60); if (up.size() > 200) break; } } il2::log("  thread %lu ntdll+%llx stack %zu bytes %s", t.id, (unsigned long long)(t.rip - (uint64_t)X->sys[0].base), (size_t)(t.top - (char*)t.rsp), up.c_str()); } StateInfo i = stateInfo(); il2::log("snapshot %d: %zu ranges, %.0f MB tracked, %.1f MB stored, %zu copies on write, %.1f ms", X->top, i.regions, i.protectedBytes / 1048576.0, i.savedBytes / 1048576.0, i.faults, i.saveMs); }
static void load(int k) {
  { uint32_t c[] = {X->entN, X->reg.n, X->fresh.n, X->committed.n, X->freed.n, X->gone.n, X->closed.n, (uint32_t)X->top}; memcpy(X->ent + X->entCap - 8, c, sizeof c); }
  double t = nowMs(); if (k < 0 || k > X->top) die(89); Snap& s = X->snap[k]; if (!idle(200)) { X->failed = true; return; } for (uint32_t i = 0; i < s.othersN; i++) if (X->threads.v[i].rip != s.others[i].rip || X->threads.v[i].rsp != s.others[i].rsp) { X->failed = true; return; } uint32_t end = k == X->top ? X->entN : X->snap[k + 1].start, all = X->entN, w = end;
  for (uint32_t i = s.start; i < end; i++) X->mark[X->ent[i]] = (int8_t)k;
  for (uint32_t i = end; i < all; i++) { uint32_t c = X->ent[i]; if (c >= s.chunks || X->mark[c] == k) continue; if (w != i) { memcpy(X->data + (size_t)w * CH, X->data + (size_t)i * CH, CH); X->ent[w] = c; } X->mark[c] = (int8_t)k; w++; } // For a block first changed after a later snapshot, its original content then is also its content at this snapshot
  X->entN = w; X->top = k; X->reg.n = s.regions; X->ordered = ~0u; X->chunks = s.chunks; Region* r = nullptr; size_t n;
  for (uint32_t i = s.start; i < w; i++) { uint32_t c = X->ent[i]; if (!r || c < r->first || c >= r->first + r->chunks()) r = regionOfChunk(c); char* p = chunk(*r, c - r->first, &n); memcpy(p, X->data + (size_t)i * CH, n); }
  auto undo = [&](auto& list, ULONG how) { for (uint32_t i = 0; i < list.n;) { if (list.v[i].snap < k) { i++; continue; } if (how) { PVOID b = list.v[i].base; SIZE_T z = how == MEM_RELEASE ? 0 : list.v[i].size; oFree(GetCurrentProcess(), &b, &z, how); } list.erase(i); } };
  undo(X->committed, MEM_DECOMMIT); undo(X->fresh, MEM_RELEASE); undo(X->freed, 0); X->closed.n = s.closed; // Return memory that only came later; what was "freed" later is still there
  size_t at = s.eager; auto get = [&](void* p, size_t z) { memcpy(p, X->side + at, z); at += z; }; for (uint32_t i = 0; i < X->eager.n; i++) get(X->eager.v[i].base, X->eager.v[i].size); X->gone.n = s.gone; get(X->gone.v, s.gone * sizeof(Range)); get(s.sp, s.stackSize); for (uint32_t i = 0; i < s.othersN; i++) get((char*)s.others[i].rsp, s.others[i].top - (char*)s.others[i].rsp); X->sideAt = at;
  if (k == 0) auditLoad(); if (!SetThreadContext(X->main, &s.ctx)) die(85); X->loadMs = nowMs() - t;
}
static void drop() {
  for (uint32_t i = 0; i < X->reg.n; i++) { Region& r = X->reg.v[i]; DWORD o; VirtualProtect(r.base, r.size, r.prot, &o); } auto real = [](auto& list, ULONG how) { for (uint32_t i = 0; i < list.n; i++) { PVOID b = list.v[i].base; SIZE_T z = how == MEM_RELEASE ? 0 : list.v[i].size; oFree(GetCurrentProcess(), &b, &z, how); } list.n = 0; };
  real(X->gone, MEM_DECOMMIT); real(X->freed, MEM_RELEASE); for (uint32_t i = 0; i < X->closed.n; i++) oClose(X->closed.v[i]); X->reg.n = X->ordered = X->fresh.n = X->committed.n = X->closed.n = X->entN = X->chunks = 0; X->sideAt = 0; X->top = -1; X->active = false; for (uint32_t i = 0; i < X->threads.n; i++) oClose(X->threads.v[i].h); X->threads.n = 0;
}
static DWORD WINAPI helper(void*) {
  for (;;) { WaitForSingleObject(X->go, INFINITE); while (!X->parked) _mm_pause(); SuspendThread(X->main); CONTEXT c; c.ContextFlags = CONTEXT_CONTROL; GetThreadContext(X->main, &c); // Read the registers once to make sure it really stopped
    { Lock l; X->failed = false; if (X->cmd == 1) save(); else if (X->cmd == 2) load(X->arg); else drop(); X->resumed = X->cmd == 2 && !X->failed; } X->parked = 0; X->cmd = 0; ResumeThread(X->main); }
}
static __attribute__((noinline)) int ask(int cmd, int arg) { volatile Shared* x = X; x->arg = arg; x->cmd = cmd; SetEvent(X->go); x->parked = 1; while (x->cmd) _mm_pause(); return x->resumed ? -1 - x->top : x->top; }

void stateInit() {
  HMODULE n = GetModuleHandleA("ntdll.dll"); oAlloc = (AllocF)GetProcAddress(n, "NtAllocateVirtualMemory"); auto* x = (Shared*)raw(sizeof(Shared), true); x->top = -1; x->nt = n; x->check = getenv("ARK_STATECHECK"); X = x; X->ours.add({(char*)X, sizeof(Shared)}); X->entCap = X->chunkCap = 1 << 20;
  X->data = (char*)raw(16ull << 30, false); X->side = (char*)raw(2ull << 30, false); X->ent = (uint32_t*)raw(X->entCap * 4ull, true); X->writable = (uint8_t*)raw(X->chunkCap, true); X->mark = (int8_t*)raw(X->chunkCap, true);
  if (getenv("ARK_NOFORK") || !getenv("ARK_SERVE")) return; // Without snapshots, no system function is touched
  auto on = [&](auto& slot, const char* f, void* mine) { hookInto((void**)&slot, (void*)GetProcAddress(n, f), mine, f); }; on(oAlloc, "NtAllocateVirtualMemory", (void*)&myAlloc); if (GetProcAddress(n, "NtAllocateVirtualMemoryEx")) on(oAllocEx, "NtAllocateVirtualMemoryEx", (void*)&myAllocEx); on(oFree, "NtFreeVirtualMemory", (void*)&myFree); on(oClose, "NtClose", (void*)&myClose);
  Writes<4, 5, 6, 0>::on("NtReadFile"); Writes<4, 5, 6, 1>::on("NtQueryDirectoryFile"); Writes<4, 5, 6, 2>::on("NtQueryDirectoryFileEx"); Writes<1, 2, 3, 0>::on("NtQueryInformationFile"); Writes<1, 2, 3, 1>::on("NtQueryVolumeInformationFile"); Writes<4, 8, 9, 0>::on("NtDeviceIoControlFile"); Writes<4, 8, 9, 1>::on("NtFsControlFile"); Writes<4, -1, 0, 0>::on("NtWriteFile"); Writes<3, 0, -8, 0>::on("NtCreateFile"); Writes<3, 0, -8, 1>::on("NtOpenFile"); Writes<5, 3, 4, 0>::on("NtQueryValueKey"); Writes<-1, 1, -40, 0>::on("NtQueryAttributesFile"); Writes<-1, 1, -56, 0>::on("NtQueryFullAttributesFile");
}
int stateSave() {
  if (getenv("ARK_STATEDBG")) where((char*)il2::GA + 0x660000); // Read the function name table in first
  if (!X->main) { X->mainId = GetCurrentThreadId(); DuplicateHandle(GetCurrentProcess(), GetCurrentThread(), GetCurrentProcess(), &X->main, 0, FALSE, DUPLICATE_SAME_ACCESS); X->go = CreateEventA(nullptr, FALSE, FALSE, nullptr); handlerEntry = AddVectoredExceptionHandler(1, onFault); CreateThread(nullptr, 1 << 20, helper, nullptr, 0, &X->helperId); Sleep(50); }
  if (getenv("ARK_GCDROP")) { using namespace il2; // For testing: create a batch of garbage objects so the GC thread is destroying them just as the snapshot is discarded
    static K k = cls("UnityEngine.TextGenerator"); static M c = mth(k, ".ctor", 0); for (int i = 0; i < 3000; i++) { O o = object_new(k); inv(c, o, {}); } }
  int r = ask(1, 0); if (X->failed) { il2::log("other engine threads never came to rest, no snapshot this time"); return -1000; } if (r >= 0) tell(); else { if (getenv("ARK_STATECHECK")) { uint32_t* o = X->ent + X->entCap - 400; il2::log("self-check: %u places differ", o[0]); for (uint32_t i = 0; i < o[0]; i++) { char* a = (char*)(((uint64_t)o[1 + i * 3] << 32) | o[2 + i * 3]); MEMORY_BASIC_INFORMATION m; VirtualQuery(a, &m, sizeof m); il2::log("   %s writable %u region %p+%zx state %lx protect %lx type %lx", where(a).c_str(), o[3 + i * 3], m.AllocationBase, (size_t)(a - (char*)m.AllocationBase), m.State, m.Protect, m.Type); } } uint32_t* c = X->ent + X->entCap - 8; il2::log("restored %d in %.1f ms | before: blocks %u regions %u new reserve %u new commit %u to free %u fake free %u to close %u top %u last %08x%08x", -1 - r, X->loadMs, c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7], X->ent[X->entCap - 200 + (X->faults % 64) * 2], X->ent[X->entCap - 200 + (X->faults % 64) * 2 + 1]); } return r;
}
void stateLoad(int k) { ask(2, k); il2::log("cannot restore %d: other threads stopped elsewhere", k); }
void stateDrop() { if (!X || !X->active) return; if (getenv("ARK_GCDROP")) { gcNow(); static unsigned seed = 1; seed = seed * 1103515245 + 12345; double t = nowMs(); while (nowMs() - t < (seed >> 16) % 100 / 50.0) _mm_pause(); } ask(3, 0); } // ARK_GCDROP: deliberately make it collide with the GC thread, for testing
void stateCloseNow(bool on) { X->closer = on ? me() : 0; }
int stateCount() { return X ? X->top + 1 : 0; }
StateInfo stateInfo() { size_t b = 0; for (uint32_t i = 0; i < X->reg.n; i++) b += X->reg.v[i].size; return {X->reg.n, b, X->entN * CH, X->faults, X->saveMs, X->loadMs}; }
