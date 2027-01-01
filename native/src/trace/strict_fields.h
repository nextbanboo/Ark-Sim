#pragma once
#include <cstring>
#include <vector>
template <class V> V strict_bytes(const void* p, size_t off = 0) { V v; memcpy(&v, (const char*)p + off, sizeof v); return v; }
inline std::vector<void*> strict_reference_array(void* a, int n) { std::vector<void*> r(n); memcpy(r.data(), (char*)a + 0x20, 8 * n); return r; }
