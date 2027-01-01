// Lets the recording code of battle_inspector use this host's il2cpp wrapper directly.
#pragma once
#include "../il2.h"
#include <cstring>
#include <map>
namespace ark::il2cpp {
struct Runtime {
  using P = void*; using Args = std::initializer_list<void*>;
  P checked_class(P o) { if (!o) throw std::runtime_error(il2::tr("null object")); return il2::object_get_class((O)o); }
  P find(const char* ns, const char* name) { return il2::cls((std::string(ns) + "." + name).c_str()); }
  F field(P k, const char* n) { static std::map<std::pair<P, std::string>, F> c; auto key = std::make_pair(k, std::string(n)); auto i = c.find(key); return i != c.end() ? i->second : c[key] = il2::fld(k, n); }
  template <class V> V get(P o, const char* n) { V v; memcpy(&v, (char*)o + il2::field_get_offset(field(checked_class(o), n)), sizeof v); return v; }
  template <class V> V static_value(P k, const char* n) { V v{}; il2::runtime_class_init(k); il2::field_static_get_value(field(k, n), &v); return v; }
  P method(P k, const char* n, int argc = -1, std::initializer_list<const char*> t = {}) { return il2::mth(k, n, argc, t.size() ? *t.begin() : nullptr); }
  P invoke(P m, P self, Args a = {}) { return il2::inv(m, self, a); }
  P call(P o, const char* n, Args a = {}) { return il2::call((O)o, n, a); }
  size_t array_length(P a) { return il2::array_length((O)a); }
  std::string string(P s) { return s ? il2::text((O)s) : std::string(); }
  template <class V> V unbox(P o) { return il2::unbox<V>((O)o); }
  P string_new(const char* s) { return il2::string_new(s); }
  int enum_value(P k, const char* n) { int v = 0; il2::field_static_get_value(il2::fld(k, n), &v); return v; }
  P class_from_type(P t) { return il2::class_from_type(t); } P method_param(P m, int i) { return il2::method_get_param(m, i); } P class_parent(P k) { return il2::class_get_parent(k); }
  P class_fields(P k, void** i) { return il2::class_get_fields(k, i); } P field_type(P f) { return il2::field_get_type(f); } P class_type(P k) { return il2::class_get_type(k); }
  std::string type(P t) { char* s = il2::type_get_name(t); std::string r = s; il2::free(s); return r; }
  const char* field_name(P f) { return il2::field_get_name(f); } const char* class_name(P k) { return il2::class_get_name(k); }
  bool class_assignable(P a, P b) { return il2::class_is_assignable_from(a, b); }
  void field_get(P o, P f, void* v) { static void (*g)(P, P, void*) = (void (*)(P, P, void*))GetProcAddress(il2::GA, "il2cpp_field_get_value"); g(o, f, v); }
  std::string klass_name(P k) { std::string n = il2::class_get_namespace(k); return n.empty() ? il2::class_get_name(k) : n + "." + il2::class_get_name(k); }
};
}
