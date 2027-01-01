#include "il2.h"
#include <cstdarg>
#include <mutex>
namespace il2 {
#define X(r,n,a) r(*n)a;
IL2_API(X)
#undef X
HMODULE GA; static FILE* lf;
// The log only goes to a file (stdout is reserved for the interface); each line starts with milliseconds since startup
void log(const char* f, ...) { static std::mutex mu; std::lock_guard<std::mutex> g(mu); static DWORD t0 = GetTickCount(); char b[8192]; va_list v; va_start(v, f); vsnprintf(b, sizeof b, tr(f), v); va_end(v); if (!lf) lf = fopen(getenv("ARK_LOG") ? getenv("ARK_LOG") : "arksim.log", "w"); if (lf) { fprintf(lf, "%7lu %s\n", GetTickCount() - t0, b); fflush(lf); } }
void fail(const char* f, ...) { char b[8192]; va_list v; va_start(v, f); vsnprintf(b, sizeof b, tr(f), v); va_end(v); throw std::runtime_error(b); }
void load(HMODULE ga) { GA = ga;
#define X(r,n,a) n = (r(*)a)GetProcAddress(ga, "il2cpp_" #n); if (!n) log("missing export il2cpp_%s", #n);
IL2_API(X)
#undef X
}
static std::unordered_map<std::string, K> kc; static std::vector<void*> images;
K tryCls(const char* full) {
  auto it = kc.find(full); if (it != kc.end()) return it->second;
  if (images.empty()) { size_t n; void** a = domain_get_assemblies(domain_get(), &n); for (size_t i = 0; i < n; i++) images.push_back(assembly_get_image(a[i])); }
  std::string s = full, nest; size_t p = s.find('+'); if (p != std::string::npos) { nest = s.substr(p + 1); s = s.substr(0, p); }
  size_t d = s.rfind('.'); std::string ns = d == std::string::npos ? "" : s.substr(0, d), nm = d == std::string::npos ? s : s.substr(d + 1);
  K k = nullptr; for (void* im : images) if ((k = class_from_name(im, ns.c_str(), nm.c_str()))) break;
  while (k && !nest.empty()) { p = nest.find('+'); std::string one = nest.substr(0, p); nest = p == std::string::npos ? "" : nest.substr(p + 1); void* i = nullptr; K q, r = nullptr; while ((q = class_get_nested_types(k, &i))) if (one == class_get_name(q)) { r = q; break; } k = r; }
  if (k) kc[full] = k; return k;
}
K cls(const char* full) { K k = tryCls(full); if (!k) fail("class not found %s", full); return k; }
std::string cname(K k) { std::string s = class_get_name(k); for (K o; (o = class_get_declaring_type(k)); k = o) s = std::string(class_get_name(o)) + "+" + s; const char* n = class_get_namespace(k); return *n ? std::string(n) + "." + s : s; }
M tryMth(K k, const char* name, int argc, const char* sig) {
  for (; k; k = class_get_parent(k)) { void* i = nullptr; M m; while ((m = class_get_methods(k, &i))) { if (strcmp(method_get_name(m), name)) continue; int c = method_get_param_count(m); if (argc >= 0 && c != argc) continue;
    bool ok = true; std::string w = sig ? sig : ""; for (int i = 0; ok && !w.empty(); i++) { size_t e = w.find(','); std::string one = w.substr(0, e); w = e == std::string::npos ? "" : w.substr(e + 1); if (i >= c) { ok = false; break; } char* t = type_get_name(method_get_param(m, i)); ok = strstr(t, one.c_str()); free(t); } if (ok) return m; } }
  return nullptr;
}
M mth(K k, const char* name, int argc, const char* sig) { M m = tryMth(k, name, argc, sig); if (!m) fail("method not found %s.%s/%d %s", cname(k).c_str(), name, argc, sig ? sig : ""); return m; }
O inv(M m, void* self, std::initializer_list<void*> a) {
  std::vector<void*> v(a); v.push_back(nullptr); O ex = nullptr; O r = runtime_invoke(m, self, v.data(), &ex);
  if (ex) { std::string b(16384, 0); format_exception(ex, &b[0], 16384); std::string s = b.c_str(); b.assign(16384, 0); format_stack_trace(ex, &b[0], 16384); fail("%s.%s threw %s\n%s", cname(method_get_class(m)).c_str(), method_get_name(m), s.c_str(), b.c_str()); }
  return r;
}
O call(O obj, const char* name, std::initializer_list<void*> a, const char* sig) { if (!obj) fail("%s called on a null object", name); K k = object_get_class(obj); M m = mth(k, name, (int)a.size(), sig); M v = object_get_virtual_method(obj, m); if (v) m = v; return inv(m, class_is_valuetype(method_get_class(m)) ? object_unbox(obj) : obj, a); }
O scall(const char* klass, const char* name, std::initializer_list<void*> a, const char* sig) { return inv(mth(cls(klass), name, (int)a.size(), sig), nullptr, a); }
O str(const std::string& s) { return string_new(s.c_str()); }
std::string text(O s) { if (!s) return "(null)"; int n = string_length(s); wchar_t* c = string_chars(s); int z = WideCharToMultiByte(CP_UTF8, 0, c, n, 0, 0, 0, 0); std::string r(z, 0); WideCharToMultiByte(CP_UTF8, 0, c, n, &r[0], z, 0, 0); return r; }
std::string show(O o) { return o ? text(call(o, "ToString")) : "null"; }
F fld(K k, const char* name) { for (K q = k; q; q = class_get_parent(q)) { void* i = nullptr; F f; while ((f = class_get_fields(q, &i))) { const char* n = field_get_name(f); if (!strcmp(n, name)) return f; if (*n == '<') { size_t l = strlen(name); if (!strncmp(n + 1, name, l) && n[l + 1] == '>') return f; } } } fail("field not found %s.%s", cname(k).c_str(), name); }
void sset(const char* klass, const char* name, void* value) { K k = cls(klass); runtime_class_init(k); field_static_set_value(fld(k, name), value); }
O make(const char* klass, bool ctor) { K k = cls(klass); O o = object_new(k); if (ctor) runtime_object_init(o); return keep(o); }
O typeOf(const char* klass) { return type_get_object(class_get_type(cls(klass))); }
O singleton(const char* klass) { return keep(scall(klass, "get_instance")); }
O keep(O o) { if (o) gchandle_new(o, true); return o; }
void* addr(M m) { return *(void**)m; }
}
