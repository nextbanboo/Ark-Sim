#include <windows.h>
// The game's asset bundles use a modified LZ4 (nibbles of the token swapped, the two offset bytes swapped) that the standard engine does not accept.
// This converts it back to the standard form in place: nothing is decompressed and the length stays the same; only block flags and the directory change.
#include "bundle.h"
#include "il2.h"
#include "state.h"
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <stdexcept>
#include <vector>
typedef std::vector<uint8_t> B;
static void fix(uint8_t* b, size_t n) {
  size_t i = 0;
  while (i < n) {
    unsigned lit = b[i] & 15, mat = b[i] >> 4; b[i] = lit << 4 | mat; i++;
    if (lit == 15) { while (b[i] == 255) { lit += 255; i++; } lit += b[i++]; }
    i += lit; if (i >= n) break;
    uint8_t t = b[i]; b[i] = b[i + 1]; b[i + 1] = t; i += 2;
    if (mat == 15) { while (b[i] == 255) i++; i++; }
  }
}
static B unlz4(const uint8_t* s, size_t n, size_t out) {
  B d; d.reserve(out); const uint8_t* e = s + n;
  while (s < e) { unsigned t = *s++, l = t >> 4; if (l == 15) { uint8_t c; do { c = *s++; l += c; } while (c == 255); } d.insert(d.end(), s, s + l); s += l; if (s >= e) break;
    unsigned off = s[0] | s[1] << 8; s += 2; unsigned m = t & 15; if (m == 15) { uint8_t c; do { c = *s++; m += c; } while (c == 255); } m += 4; size_t p = d.size() - off; while (m--) d.push_back(d[p++]); }
  if (d.size() != out) throw std::runtime_error(il2::tr("wrong directory size after decompression")); return d;
}
struct R { const uint8_t* p; uint64_t be(int n) { uint64_t v = 0; while (n--) v = v << 8 | *p++; return v; } };
static void put(B& b, uint64_t v, int n) { while (n--) b.push_back(v >> (8 * n)); }
bool fixBundle(const std::string& src, const std::string& dst) {
  FILE* f = fopen(src.c_str(), "rb"); if (!f) return false; fseek(f, 0, SEEK_END); size_t n = ftell(f); fseek(f, 0, SEEK_SET); B a(n); fread(a.data(), 1, n, f); fclose(f);
  if (n < 50 || memcmp(a.data(), "UnityFS", 8)) throw std::runtime_error(il2::tr("not UnityFS: ") + src);
  R r{a.data() + 8}; int ver = r.be(4); const uint8_t* s = r.p; while (*r.p++); while (*r.p++); B head(a.data(), a.data() + 12); head.insert(head.end(), s, r.p);
  r.be(8); uint32_t c = r.be(4), u = r.be(4), fl = r.be(4); size_t pos = r.p - a.data(); if (ver >= 7) pos = (pos + 15) & ~15ull;
  bool tail = fl & 0x80; size_t ip = tail ? n - c : pos, data = tail ? pos : pos + c; if (fl & 0x200) data = (data + 15) & ~15ull;
  int ct = fl & 63; B info; if (ct == 4) fix(a.data() + ip, c); if (ct == 0) info.assign(a.data() + ip, a.data() + ip + c); else if (ct >= 2) info = unlz4(a.data() + ip, c, u); else throw std::runtime_error(il2::tr("directory is LZMA: ") + src);
  R q{info.data() + 16}; uint32_t cnt = q.be(4); size_t at = data;
  for (uint32_t i = 0; i < cnt; i++) { q.be(4); uint32_t cs = q.be(4); uint8_t* fp = (uint8_t*)q.p; uint32_t bf = q.be(2); if ((bf & 63) == 4) { fix(a.data() + at, cs); bf = (bf & ~63u) | 3; fp[0] = bf >> 8; fp[1] = bf; } at += cs; }
  // The directory is uncompressed and placed at the front
  uint32_t nf = fl & ~(63u | 0x80u); B o = head; size_t hs = o.size() + 20; size_t ds = ver >= 7 ? (hs + 15) & ~15ull : hs; size_t dd = ds + info.size(); if (nf & 0x200) dd = (dd + 15) & ~15ull;
  put(o, dd + (at - data), 8); put(o, info.size(), 4); put(o, info.size(), 4); put(o, nf, 4); o.resize(ds, 0); o.insert(o.end(), info.begin(), info.end()); o.resize(dd, 0); o.insert(o.end(), a.data() + data, a.data() + at);
  std::string tmp = dst + "." + std::to_string(GetCurrentProcessId()) + ".tmp"; stateCloseNow(true); f = fopen(tmp.c_str(), "wb"); bool ok = f && fwrite(o.data(), 1, o.size(), f) == o.size(); if (f) ok &= !fclose(f);
  ok = ok && MoveFileExA(tmp.c_str(), dst.c_str(), MOVEFILE_REPLACE_EXISTING); DWORD why = GetLastError(); if (!ok) DeleteFileA(tmp.c_str()); stateCloseNow(false);
  if (!ok && GetFileAttributesA(dst.c_str()) == INVALID_FILE_ATTRIBUTES) throw std::runtime_error(il2::tr("cannot write ") + dst + il2::tr(", error ") + std::to_string(why)); return true; // With several processes running, another one may have put it there already
}
#ifdef TEST
int main(int c, char** v) { puts(fixBundle(v[1], v[2]) ? "ok" : "missing"); }
#endif
